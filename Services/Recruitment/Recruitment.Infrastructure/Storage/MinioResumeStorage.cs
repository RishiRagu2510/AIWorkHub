using Microsoft.Extensions.Configuration;
using Minio;
using Minio.DataModel.Args;
using Recruitment.Application.Abstractions.Storage;

namespace Recruitment.Infrastructure.Storage;

public class MinioResumeStorage : IResumeStorage
{
    private readonly IConfiguration _config;
    private readonly TenantContext.ITenantContext _tenant;

    public MinioResumeStorage(IConfiguration config, TenantContext.ITenantContext tenant)
    {
        _config = config;
        _tenant = tenant;
    }

    private IMinioClient Client() =>
        new MinioClient()
            .WithEndpoint(_config["Minio:Endpoint"] ?? "localhost:9000")
            .WithCredentials(
                _config["Minio:AccessKey"] ?? "minioadmin",
                _config["Minio:SecretKey"] ?? "minioadmin")
            .WithSSL(_config.GetValue<bool>("Minio:UseSsl"))
            .Build();

    private string Bucket => _config["Minio:ResumeBucket"] ?? "recruitment-resumes";

    public async Task<string> UploadResumeAsync(string fileName, Stream stream, long size, string contentType, CancellationToken ct = default)
    {
        using var client = Client();

        var exists = await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(Bucket), ct);
        if (!exists)
        {
            try
            {
                await client.MakeBucketAsync(new MakeBucketArgs().WithBucket(Bucket), ct);
            }
            catch
            {
                if (!await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(Bucket), ct))
                    throw;
            }
        }

        var tenantSegment = (_tenant.IsAuthenticated && _tenant.TenantId > 0) ? _tenant.TenantId.ToString() : "public";
        var objectKey = $"{tenantSegment}/{Guid.NewGuid():N}_{Path.GetFileName(fileName)}";
        await client.PutObjectAsync(
            new PutObjectArgs()
                .WithBucket(Bucket)
                .WithObject(objectKey)
                .WithStreamData(stream)
                .WithObjectSize(size)
                .WithContentType(contentType),
            ct);

        return $"/resumes/{objectKey}";
    }

    public async Task<byte[]> DownloadResumeAsync(string objectKey, CancellationToken ct = default)
    {
        using var client = Client();
        if (!_tenant.IsAuthenticated || _tenant.TenantId <= 0 ||
            !objectKey.StartsWith($"{_tenant.TenantId}/", StringComparison.Ordinal) || objectKey.Contains(".."))
            throw new UnauthorizedAccessException();
        using var ms = new MemoryStream();

        await client.GetObjectAsync(
            new GetObjectArgs()
                .WithBucket(Bucket)
                .WithObject(objectKey)
                .WithCallbackStream(stream => stream.CopyTo(ms)),
            ct);

        return ms.ToArray();
    }
}
