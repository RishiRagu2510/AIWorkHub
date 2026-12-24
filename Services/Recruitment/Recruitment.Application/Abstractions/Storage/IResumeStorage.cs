namespace Recruitment.Application.Abstractions.Storage;

public interface IResumeStorage
{
    Task<string> UploadResumeAsync(string fileName, Stream stream, long size, string contentType, CancellationToken ct = default);
    Task<byte[]> DownloadResumeAsync(string objectKey, CancellationToken ct = default);
}
