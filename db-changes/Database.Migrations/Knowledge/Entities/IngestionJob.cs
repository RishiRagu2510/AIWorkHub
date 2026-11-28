using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Knowledge.Entities;

public partial class IngestionJob
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long? SourceId { get; set; }

    public long? DocumentId { get; set; }

    public string JobType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int DocumentsProcessed { get; set; }

    public int ChunksCreated { get; set; }

    public int EmbeddingsCreated { get; set; }

    public string? ErrorMessage { get; set; }

    public string Metadata { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Document? Document { get; set; }

    public virtual KnowledgeSource? Source { get; set; }
}
