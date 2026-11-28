using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AIWorkHub.Database.Migrations.Knowledge;

public partial class KnowledgeSchemaContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Keep UNIQUE constraints as named alternate keys, not standalone indexes.
        AddUniqueConstraint(modelBuilder, "document_chunks", "uq_document_chunks_version_index", ["document_version_id", "chunk_index"]);
        AddUniqueConstraint(modelBuilder, "document_versions", "uq_document_versions", ["document_id", "version_number"]);

        // Reverse engineering omits CLR-default SQL defaults; retain all database defaults.
        AddDefault(modelBuilder, "document_chunks", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "document_chunks", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "document_versions", "content_format", "'TEXT'::character varying");
        AddDefault(modelBuilder, "document_versions", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "document_versions", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "documents", "allowed_roles", "'{}'::text[]");
        AddDefault(modelBuilder, "documents", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "documents", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "documents", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "documents", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "embeddings", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "ingestion_jobs", "chunks_created", "0");
        AddDefault(modelBuilder, "ingestion_jobs", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "ingestion_jobs", "documents_processed", "0");
        AddDefault(modelBuilder, "ingestion_jobs", "embeddings_created", "0");
        AddDefault(modelBuilder, "ingestion_jobs", "metadata", "'{}'::jsonb");
        AddDefault(modelBuilder, "ingestion_jobs", "status", "'QUEUED'::character varying");
        AddDefault(modelBuilder, "ingestion_jobs", "updated_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "knowledge_sources", "configuration", "'{}'::jsonb");
        AddDefault(modelBuilder, "knowledge_sources", "created_at", "CURRENT_TIMESTAMP");
        AddDefault(modelBuilder, "knowledge_sources", "status", "'ACTIVE'::character varying");
        AddDefault(modelBuilder, "knowledge_sources", "updated_at", "CURRENT_TIMESTAMP");

        AddCheck(modelBuilder, "document_chunks", "ck_document_chunks_index", "(chunk_index >= 0)");
        AddCheck(modelBuilder, "document_chunks", "ck_document_chunks_token_count", "((token_count IS NULL) OR (token_count >= 0))");
        AddCheck(modelBuilder, "document_versions", "ck_document_versions_format", "content_format IN ('TEXT', 'MARKDOWN', 'HTML', 'JSON')");
        AddCheck(modelBuilder, "document_versions", "ck_document_versions_number", "(version_number > 0)");
        AddCheck(modelBuilder, "documents", "ck_documents_status", "status IN ('ACTIVE', 'ARCHIVED', 'DELETED', 'ERROR')");
        AddCheck(modelBuilder, "embeddings", "ck_embeddings_dimension", "(embedding_dimension > 0)");
        AddCheck(modelBuilder, "ingestion_jobs", "ck_ingestion_jobs_status", "status IN ('QUEUED', 'RUNNING', 'COMPLETED', 'FAILED', 'CANCELLED')");
        AddCheck(modelBuilder, "ingestion_jobs", "ck_ingestion_jobs_type", "job_type IN ('FULL_SYNC', 'INCREMENTAL_SYNC', 'DOCUMENT_INGESTION', 'REINDEX')");
        AddCheck(modelBuilder, "knowledge_sources", "ck_knowledge_sources_status", "status IN ('ACTIVE', 'INACTIVE', 'ERROR')");
        AddCheck(modelBuilder, "knowledge_sources", "ck_knowledge_sources_type", "source_type IN ('DOCUMENTATION', 'JIRA', 'SERVICE_MANAGEMENT', 'GITHUB', 'FILE', 'URL', 'MANUAL')");
    }

    private static void AddCheck(ModelBuilder builder, string table, string name, string expression)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        builder.Entity(entity.Name).ToTable(table, t => t.HasCheckConstraint(name, expression));
    }
    private static void AddDefault(ModelBuilder builder, string table, string column, string expression)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        var property = entity.GetProperties().Single(p => p.GetColumnName(StoreObjectIdentifier.Table(table, null)) == column);
        property.SetDefaultValue(null);
        property.SetDefaultValueSql(expression);
    }

    private static void AddUniqueConstraint(ModelBuilder builder, string table, string name, string[] columns)
    {
        var entity = builder.Model.GetEntityTypes().Single(e => e.GetTableName() == table);
        var store = StoreObjectIdentifier.Table(table, null);
        var properties = columns.Select(column => entity.GetProperties().Single(p => p.GetColumnName(store) == column).Name).ToArray();
        var index = entity.GetIndexes().SingleOrDefault(i => i.GetDatabaseName() == name);
        if (index is not null) entity.RemoveIndex(index);
        builder.Entity(entity.Name).HasAlternateKey(properties).HasName(name);
    }

}
