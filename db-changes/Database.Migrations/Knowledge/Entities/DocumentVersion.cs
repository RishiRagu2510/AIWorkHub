using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Knowledge.Entities;

public partial class DocumentVersion
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long DocumentId { get; set; }

    public int VersionNumber { get; set; }

    public string Content { get; set; } = null!;

    public string? Checksum { get; set; }

    public string ContentFormat { get; set; } = null!;

    public string Metadata { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual ICollection<DocumentChunk> DocumentChunks { get; set; } = new List<DocumentChunk>();
}
