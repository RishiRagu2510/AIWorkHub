using System;
using System.Net;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AIWorkHub.Database.Migrations.Audit.Migrations
{
    /// <inheritdoc />
    public partial class InitialAuditSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ai_action_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    user_id = table.Column<long>(type: "bigint", nullable: true),
                    agent_run_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    action_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    tool_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    target_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    target_id = table.Column<long>(type: "bigint", nullable: true),
                    action_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approval_request_id = table.Column<long>(type: "bigint", nullable: true),
                    input_metadata = table.Column<string>(type: "jsonb", nullable: true),
                    output_metadata = table.Column<string>(type: "jsonb", nullable: true),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("ai_action_logs_pkey", x => x.id);
                    table.CheckConstraint("ck_ai_action_logs_status", "action_status IN ('REQUESTED', 'ALLOWED', 'DENIED', 'APPROVAL_REQUIRED', 'APPROVED', 'EXECUTED', 'FAILED')");
                });

            migrationBuilder.CreateTable(
                name: "audit_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    actor_user_id = table.Column<long>(type: "bigint", nullable: true),
                    action = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    entity_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    entity_id = table.Column<long>(type: "bigint", nullable: true),
                    source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    old_values = table.Column<string>(type: "jsonb", nullable: true),
                    new_values = table.Column<string>(type: "jsonb", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    event_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("audit_logs_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "data_access_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    user_id = table.Column<long>(type: "bigint", nullable: true),
                    service_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    operation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    resource_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    resource_id = table.Column<long>(type: "bigint", nullable: true),
                    access_result = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("data_access_logs_pkey", x => x.id);
                    table.CheckConstraint("ck_data_access_logs_result", "access_result IN ('ALLOWED', 'DENIED')");
                });

            migrationBuilder.CreateTable(
                name: "security_events",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    user_id = table.Column<long>(type: "bigint", nullable: true),
                    event_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    severity = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValueSql: "'INFO'::character varying"),
                    source_ip = table.Column<IPAddress>(type: "inet", nullable: true),
                    user_agent = table.Column<string>(type: "text", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("security_events_pkey", x => x.id);
                    table.CheckConstraint("ck_security_events_severity", "severity IN ('INFO', 'WARNING', 'HIGH', 'CRITICAL')");
                });

            migrationBuilder.CreateIndex(
                name: "idx_ai_action_logs_action",
                table: "ai_action_logs",
                column: "action_type");

            migrationBuilder.CreateIndex(
                name: "idx_ai_action_logs_agent",
                table: "ai_action_logs",
                column: "agent_run_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_action_logs_occurred",
                table: "ai_action_logs",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "idx_ai_action_logs_tenant",
                table: "ai_action_logs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_audit_logs_actor",
                table: "audit_logs",
                columns: new[] { "tenant_id", "actor_user_id" });

            migrationBuilder.CreateIndex(
                name: "idx_audit_logs_entity",
                table: "audit_logs",
                columns: new[] { "entity_type", "entity_id" });

            migrationBuilder.CreateIndex(
                name: "idx_audit_logs_occurred_at",
                table: "audit_logs",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "idx_audit_logs_tenant",
                table: "audit_logs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ux_audit_logs_event_id",
                table: "audit_logs",
                column: "event_id",
                unique: true,
                filter: "(event_id IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "idx_data_access_logs_occurred",
                table: "data_access_logs",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "idx_data_access_logs_resource",
                table: "data_access_logs",
                columns: new[] { "resource_type", "resource_id" });

            migrationBuilder.CreateIndex(
                name: "idx_data_access_logs_tenant",
                table: "data_access_logs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_data_access_logs_user",
                table: "data_access_logs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_security_events_occurred",
                table: "security_events",
                column: "occurred_at");

            migrationBuilder.CreateIndex(
                name: "idx_security_events_severity",
                table: "security_events",
                column: "severity");

            migrationBuilder.CreateIndex(
                name: "idx_security_events_tenant",
                table: "security_events",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "idx_security_events_type",
                table: "security_events",
                column: "event_type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Initial schema adoption is forward-only; restore a backup to roll back.");
    }
}
