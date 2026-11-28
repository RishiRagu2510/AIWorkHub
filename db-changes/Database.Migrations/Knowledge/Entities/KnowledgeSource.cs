using System;
using System.Collections.Generic;

namespace AIWorkHub.Database.Migrations.Knowledge.Entities;

public partial class KnowledgeSource
{
    public long Id { get; set; }

    public long TenantId { get; set; }

    public string SourceType { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? ExternalSystem { get; set; }

    public string? ExternalReference { get; set; }

    public string Configuration { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<IngestionJob> IngestionJobs { get; set; } = new List<IngestionJob>();
}
