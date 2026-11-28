using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using NpgsqlTypes;
using Pgvector;

#nullable disable

namespace AIWorkHub.Database.Migrations.Knowledge.Migrations
{
    /// <inheritdoc />
    public partial class InitialKnowledgeSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "knowledge_sources",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    source_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    external_system = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    external_reference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    configuration = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("knowledge_sources_pkey", x => x.id);
                    table.CheckConstraint("ck_knowledge_sources_status", "status IN ('ACTIVE', 'INACTIVE', 'ERROR')");
                    table.CheckConstraint("ck_knowledge_sources_type", "source_type IN ('DOCUMENTATION', 'JIRA', 'SERVICE_MANAGEMENT', 'GITHUB', 'FILE', 'URL', 'MANUAL')");
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    source_id = table.Column<long>(type: "bigint", nullable: false),
                    external_document_id = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    document_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    mime_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    uri = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'ACTIVE'::character varying"),
                    checksum = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    allowed_roles = table.Column<List<string>>(type: "text[]", nullable: false, defaultValueSql: "'{}'::text[]"),
                    uploaded_by = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("documents_pkey", x => x.id);
                    table.CheckConstraint("ck_documents_status", "status IN ('ACTIVE', 'ARCHIVED', 'DELETED', 'ERROR')");
                    table.ForeignKey(
                        name: "fk_documents_source",
                        column: x => x.source_id,
                        principalTable: "knowledge_sources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_versions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    document_id = table.Column<long>(type: "bigint", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    checksum = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    content_format = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'TEXT'::character varying"),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_versions_pkey", x => x.id);
                    table.UniqueConstraint("uq_document_versions", x => new { x.document_id, x.version_number });
                    table.CheckConstraint("ck_document_versions_format", "content_format IN ('TEXT', 'MARKDOWN', 'HTML', 'JSON')");
                    table.CheckConstraint("ck_document_versions_number", "(version_number > 0)");
                    table.ForeignKey(
                        name: "fk_document_versions_document",
                        column: x => x.document_id,
                        principalTable: "documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ingestion_jobs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    source_id = table.Column<long>(type: "bigint", nullable: true),
                    document_id = table.Column<long>(type: "bigint", nullable: true),
                    job_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'QUEUED'::character varying"),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    documents_processed = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    chunks_created = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    embeddings_created = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0"),
                    error_message = table.Column<string>(type: "text", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ingestion_jobs_pkey", x => x.id);
                    table.CheckConstraint("ck_ingestion_jobs_status", "status IN ('QUEUED', 'RUNNING', 'COMPLETED', 'FAILED', 'CANCELLED')");
                    table.CheckConstraint("ck_ingestion_jobs_type", "job_type IN ('FULL_SYNC', 'INCREMENTAL_SYNC', 'DOCUMENT_INGESTION', 'REINDEX')");
                    table.ForeignKey(
                        name: "fk_ingestion_jobs_document",
                        column: x => x.document_id,
                        principalTable: "documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_ingestion_jobs_source",
                        column: x => x.source_id,
                        principalTable: "knowledge_sources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "document_chunks",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    document_version_id = table.Column<long>(type: "bigint", nullable: false),
                    chunk_index = table.Column<int>(type: "integer", nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    token_count = table.Column<int>(type: "integer", nullable: true),
                    start_offset = table.Column<int>(type: "integer", nullable: true),
                    end_offset = table.Column<int>(type: "integer", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    search_vector = table.Column<NpgsqlTsVector>(type: "tsvector", nullable: true, computedColumnSql: "to_tsvector('english'::regconfig, content)", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("document_chunks_pkey", x => x.id);
                    table.UniqueConstraint("uq_document_chunks_version_index", x => new { x.document_version_id, x.chunk_index });
                    table.CheckConstraint("ck_document_chunks_index", "(chunk_index >= 0)");
                    table.CheckConstraint("ck_document_chunks_token_count", "((token_count IS NULL) OR (token_count >= 0))");
                    table.ForeignKey(
                        name: "fk_document_chunks_version",
                        column: x => x.document_version_id,
                        principalTable: "document_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "embeddings",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    document_chunk_id = table.Column<long>(type: "bigint", nullable: false),
                    embedding_model = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    embedding_provider = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    embedding_dimension = table.Column<int>(type: "integer", nullable: false),
                    embedding = table.Column<Vector>(type: "vector", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("embeddings_pkey", x => x.id);
                    table.CheckConstraint("ck_embeddings_dimension", "(embedding_dimension > 0)");
                    table.ForeignKey(
                        name: "fk_embeddings_chunk",
                        column: x => x.document_chunk_id,
                        principalTable: "document_chunks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_document_chunks_search",
                table: "document_chunks",
                column: "search_vector")
                .Annotation("Npgsql:IndexMethod", "gin");

            migrationBuilder.CreateIndex(
                name: "idx_document_chunks_tenant_id",
                table: "document_chunks",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_document_chunks_version_id",
                table: "document_chunks",
                column: "document_version_id");

            migrationBuilder.CreateIndex(
                name: "idx_document_versions_created_at",
                table: "document_versions",
                columns: new[] { "document_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "idx_document_versions_document_id",
                table: "document_versions",
                column: "document_id");

            migrationBuilder.CreateIndex(
                name: "idx_documents_external_id",
                table: "documents",
                columns: new[] { "source_id", "external_document_id" });

            migrationBuilder.CreateIndex(
                name: "idx_documents_source_id",
                table: "documents",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "idx_documents_status",
                table: "documents",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "idx_documents_tenant_id",
                table: "documents",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_embeddings_chunk_id",
                table: "embeddings",
                column: "document_chunk_id");

            migrationBuilder.CreateIndex(
                name: "idx_embeddings_model",
                table: "embeddings",
                columns: new[] { "tenant_id", "embedding_model" });

            migrationBuilder.CreateIndex(
                name: "idx_ingestion_jobs_created_at",
                table: "ingestion_jobs",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "idx_ingestion_jobs_source_id",
                table: "ingestion_jobs",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "idx_ingestion_jobs_status",
                table: "ingestion_jobs",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "idx_ingestion_jobs_tenant_id",
                table: "ingestion_jobs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_ingestion_jobs_document_id",
                table: "ingestion_jobs",
                column: "document_id");

            migrationBuilder.CreateIndex(
                name: "idx_knowledge_sources_status",
                table: "knowledge_sources",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "idx_knowledge_sources_tenant_id",
                table: "knowledge_sources",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_knowledge_sources_type",
                table: "knowledge_sources",
                columns: new[] { "tenant_id", "source_type" });

            migrationBuilder.CreateIndex(
                name: "uq_knowledge_sources_company_documents",
                table: "knowledge_sources",
                column: "tenant_id",
                unique: true,
                filter: "(((source_type)::text = 'FILE'::text) AND ((name)::text = 'Company documents'::text))");

            // PostgreSQL expression indexes and trigger functions have no EF model equivalent.
            migrationBuilder.Sql("CREATE UNIQUE INDEX uq_documents_uploaded_title ON public.documents USING btree (source_id, lower((title)::text)) WHERE (uploaded_by IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Initial schema adoption is forward-only; restore a backup to roll back.");
    }
}
