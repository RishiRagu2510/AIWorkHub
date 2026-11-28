using System;
using System.Collections.Generic;
using Pgvector;

namespace AIWorkHub.Database.Migrations.Knowledge.Entities;

public partial class Embedding
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long DocumentChunkId { get; set; }

    public string EmbeddingModel { get; set; } = null!;

    public string? EmbeddingProvider { get; set; }

    public int EmbeddingDimension { get; set; }

    public Vector Embedding1 { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual DocumentChunk DocumentChunk { get; set; } = null!;
}
