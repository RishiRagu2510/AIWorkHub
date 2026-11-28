using System;
using System.Collections.Generic;
using NpgsqlTypes;

namespace AIWorkHub.Database.Migrations.Knowledge.Entities;

public partial class DocumentChunk
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long DocumentVersionId { get; set; }

    public int ChunkIndex { get; set; }

    public string Content { get; set; } = null!;

    public int? TokenCount { get; set; }

    public int? StartOffset { get; set; }

    public int? EndOffset { get; set; }

    public string Metadata { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public NpgsqlTsVector? SearchVector { get; set; }

    public virtual DocumentVersion DocumentVersion { get; set; } = null!;

    public virtual ICollection<Embedding> Embeddings { get; set; } = new List<Embedding>();
}
