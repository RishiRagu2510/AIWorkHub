using System;
using System.Collections.Generic;
using AIWorkHub.Database.Migrations.Knowledge.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Knowledge;

public partial class KnowledgeSchemaContext : DbContext
{
    public KnowledgeSchemaContext(DbContextOptions<KnowledgeSchemaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentChunk> DocumentChunks { get; set; }

    public virtual DbSet<DocumentVersion> DocumentVersions { get; set; }

    public virtual DbSet<Embedding> Embeddings { get; set; }

    public virtual DbSet<IngestionJob> IngestionJobs { get; set; }

    public virtual DbSet<KnowledgeSource> KnowledgeSources { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("documents_pkey");

            entity.ToTable("documents");

            entity.HasIndex(e => new { e.SourceId, e.ExternalDocumentId }, "idx_documents_external_id");

            entity.HasIndex(e => e.SourceId, "idx_documents_source_id");

            entity.HasIndex(e => new { e.TenantId, e.Status }, "idx_documents_status");

            entity.HasIndex(e => e.TenantId, "idx_documents_tenant_id");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AllowedRoles)
                .HasDefaultValueSql("'{}'::text[]")
                .HasColumnName("allowed_roles");
            entity.Property(e => e.Checksum)
                .HasMaxLength(128)
                .HasColumnName("checksum");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentType)
                .HasMaxLength(100)
                .HasColumnName("document_type");
            entity.Property(e => e.ExternalDocumentId)
                .HasMaxLength(500)
                .HasColumnName("external_document_id");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.MimeType)
                .HasMaxLength(200)
                .HasColumnName("mime_type");
            entity.Property(e => e.SourceId).HasColumnName("source_id");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.UploadedBy).HasColumnName("uploaded_by");
            entity.Property(e => e.Uri)
                .HasMaxLength(1000)
                .HasColumnName("uri");

            entity.HasOne(d => d.Source).WithMany(p => p.Documents)
                .HasForeignKey(d => d.SourceId)
                .HasConstraintName("fk_documents_source");
        });

        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_chunks_pkey");

            entity.ToTable("document_chunks");

            entity.HasIndex(e => e.SearchVector, "idx_document_chunks_search").HasMethod("gin");

            entity.HasIndex(e => e.TenantId, "idx_document_chunks_tenant_id");

            entity.HasIndex(e => e.DocumentVersionId, "idx_document_chunks_version_id");

            entity.HasIndex(e => new { e.DocumentVersionId, e.ChunkIndex }, "uq_document_chunks_version_index").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ChunkIndex).HasColumnName("chunk_index");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentVersionId).HasColumnName("document_version_id");
            entity.Property(e => e.EndOffset).HasColumnName("end_offset");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.SearchVector)
                .HasComputedColumnSql("to_tsvector('english'::regconfig, content)", true)
                .HasColumnName("search_vector");
            entity.Property(e => e.StartOffset).HasColumnName("start_offset");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.TokenCount).HasColumnName("token_count");

            entity.HasOne(d => d.DocumentVersion).WithMany(p => p.DocumentChunks)
                .HasForeignKey(d => d.DocumentVersionId)
                .HasConstraintName("fk_document_chunks_version");
        });

        modelBuilder.Entity<DocumentVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("document_versions_pkey");

            entity.ToTable("document_versions");

            entity.HasIndex(e => new { e.DocumentId, e.CreatedAt }, "idx_document_versions_created_at");

            entity.HasIndex(e => e.DocumentId, "idx_document_versions_document_id");

            entity.HasIndex(e => new { e.DocumentId, e.VersionNumber }, "uq_document_versions").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Checksum)
                .HasMaxLength(128)
                .HasColumnName("checksum");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.ContentFormat)
                .HasMaxLength(30)
                .HasDefaultValueSql("'TEXT'::character varying")
                .HasColumnName("content_format");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.VersionNumber).HasColumnName("version_number");

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentVersions)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("fk_document_versions_document");
        });

        modelBuilder.Entity<Embedding>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("embeddings_pkey");

            entity.ToTable("embeddings");

            entity.HasIndex(e => e.DocumentChunkId, "idx_embeddings_chunk_id");

            entity.HasIndex(e => new { e.TenantId, e.EmbeddingModel }, "idx_embeddings_model");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentChunkId).HasColumnName("document_chunk_id");
            entity.Property(e => e.Embedding1).HasColumnName("embedding");
            entity.Property(e => e.EmbeddingDimension).HasColumnName("embedding_dimension");
            entity.Property(e => e.EmbeddingModel)
                .HasMaxLength(200)
                .HasColumnName("embedding_model");
            entity.Property(e => e.EmbeddingProvider)
                .HasMaxLength(100)
                .HasColumnName("embedding_provider");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");

            entity.HasOne(d => d.DocumentChunk).WithMany(p => p.Embeddings)
                .HasForeignKey(d => d.DocumentChunkId)
                .HasConstraintName("fk_embeddings_chunk");
        });

        modelBuilder.Entity<IngestionJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ingestion_jobs_pkey");

            entity.ToTable("ingestion_jobs");

            entity.HasIndex(e => e.CreatedAt, "idx_ingestion_jobs_created_at");

            entity.HasIndex(e => e.SourceId, "idx_ingestion_jobs_source_id");

            entity.HasIndex(e => new { e.TenantId, e.Status }, "idx_ingestion_jobs_status");

            entity.HasIndex(e => e.TenantId, "idx_ingestion_jobs_tenant_id");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ChunksCreated).HasColumnName("chunks_created");
            entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.DocumentsProcessed).HasColumnName("documents_processed");
            entity.Property(e => e.EmbeddingsCreated).HasColumnName("embeddings_created");
            entity.Property(e => e.ErrorMessage).HasColumnName("error_message");
            entity.Property(e => e.JobType)
                .HasMaxLength(50)
                .HasColumnName("job_type");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.SourceId).HasColumnName("source_id");
            entity.Property(e => e.StartedAt).HasColumnName("started_at");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'QUEUED'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Document).WithMany(p => p.IngestionJobs)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_ingestion_jobs_document");

            entity.HasOne(d => d.Source).WithMany(p => p.IngestionJobs)
                .HasForeignKey(d => d.SourceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_ingestion_jobs_source");
        });

        modelBuilder.Entity<KnowledgeSource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("knowledge_sources_pkey");

            entity.ToTable("knowledge_sources");

            entity.HasIndex(e => new { e.TenantId, e.Status }, "idx_knowledge_sources_status");

            entity.HasIndex(e => e.TenantId, "idx_knowledge_sources_tenant_id");

            entity.HasIndex(e => new { e.TenantId, e.SourceType }, "idx_knowledge_sources_type");

            entity.HasIndex(e => e.TenantId, "uq_knowledge_sources_company_documents")
                .IsUnique()
                .HasFilter("(((source_type)::text = 'FILE'::text) AND ((name)::text = 'Company documents'::text))");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Configuration)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("configuration");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ExternalReference)
                .HasMaxLength(500)
                .HasColumnName("external_reference");
            entity.Property(e => e.ExternalSystem)
                .HasMaxLength(100)
                .HasColumnName("external_system");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.SourceType)
                .HasMaxLength(50)
                .HasColumnName("source_type");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'ACTIVE'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
