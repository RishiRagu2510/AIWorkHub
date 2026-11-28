using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Knowledge.Entities;

public partial class Document
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long SourceId { get; set; }

    public string? ExternalDocumentId { get; set; }

    public string Title { get; set; } = null!;

    public string? DocumentType { get; set; }

    public string? MimeType { get; set; }

    public string? Uri { get; set; }

    public string Status { get; set; } = null!;

    public string? Checksum { get; set; }

    public string Metadata { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public List<string> AllowedRoles { get; set; } = null!;

    public long? UploadedBy { get; set; }

    public virtual ICollection<DocumentVersion> DocumentVersions { get; set; } = new List<DocumentVersion>();

    public virtual ICollection<IngestionJob> IngestionJobs { get; set; } = new List<IngestionJob>();

    public virtual KnowledgeSource Source { get; set; } = null!;
}
