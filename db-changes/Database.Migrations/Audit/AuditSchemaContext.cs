using System;
using System.Collections.Generic;
using AIWorkHub.Database.Migrations.Audit.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIWorkHub.Database.Migrations.Audit;

public partial class AuditSchemaContext : DbContext
{
    public AuditSchemaContext(DbContextOptions<AuditSchemaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AiActionLog> AiActionLogs { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<DataAccessLog> DataAccessLogs { get; set; }

    public virtual DbSet<SecurityEvent> SecurityEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiActionLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ai_action_logs_pkey");

            entity.ToTable("ai_action_logs");

            entity.HasIndex(e => e.ActionType, "idx_ai_action_logs_action");

            entity.HasIndex(e => e.AgentRunId, "idx_ai_action_logs_agent");

            entity.HasIndex(e => e.OccurredAt, "idx_ai_action_logs_occurred");

            entity.HasIndex(e => e.TenantId, "idx_ai_action_logs_tenant");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ActionStatus)
                .HasMaxLength(30)
                .HasColumnName("action_status");
            entity.Property(e => e.ActionType)
                .HasMaxLength(150)
                .HasColumnName("action_type");
            entity.Property(e => e.AgentRunId)
                .HasMaxLength(200)
                .HasColumnName("agent_run_id");
            entity.Property(e => e.ApprovalRequestId).HasColumnName("approval_request_id");
            entity.Property(e => e.InputMetadata)
                .HasColumnType("jsonb")
                .HasColumnName("input_metadata");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("occurred_at");
            entity.Property(e => e.OutputMetadata)
                .HasColumnType("jsonb")
                .HasColumnName("output_metadata");
            entity.Property(e => e.TargetId).HasColumnName("target_id");
            entity.Property(e => e.TargetType)
                .HasMaxLength(100)
                .HasColumnName("target_type");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.ToolName)
                .HasMaxLength(200)
                .HasColumnName("tool_name");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_logs_pkey");

            entity.ToTable("audit_logs");

            entity.HasIndex(e => new { e.TenantId, e.ActorUserId }, "idx_audit_logs_actor");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "idx_audit_logs_entity");

            entity.HasIndex(e => e.OccurredAt, "idx_audit_logs_occurred_at");

            entity.HasIndex(e => e.TenantId, "idx_audit_logs_tenant");

            entity.HasIndex(e => e.EventId, "ux_audit_logs_event_id")
                .IsUnique()
                .HasFilter("(event_id IS NOT NULL)");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(150)
                .HasColumnName("action");
            entity.Property(e => e.ActorUserId).HasColumnName("actor_user_id");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(100)
                .HasColumnName("entity_type");
            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.NewValues)
                .HasColumnType("jsonb")
                .HasColumnName("new_values");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("occurred_at");
            entity.Property(e => e.OldValues)
                .HasColumnType("jsonb")
                .HasColumnName("old_values");
            entity.Property(e => e.Source)
                .HasMaxLength(50)
                .HasColumnName("source");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
        });

        modelBuilder.Entity<DataAccessLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("data_access_logs_pkey");

            entity.ToTable("data_access_logs");

            entity.HasIndex(e => e.OccurredAt, "idx_data_access_logs_occurred");

            entity.HasIndex(e => new { e.ResourceType, e.ResourceId }, "idx_data_access_logs_resource");

            entity.HasIndex(e => e.TenantId, "idx_data_access_logs_tenant");

            entity.HasIndex(e => e.UserId, "idx_data_access_logs_user");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AccessResult)
                .HasMaxLength(30)
                .HasColumnName("access_result");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("occurred_at");
            entity.Property(e => e.Operation)
                .HasMaxLength(100)
                .HasColumnName("operation");
            entity.Property(e => e.ResourceId).HasColumnName("resource_id");
            entity.Property(e => e.ResourceType)
                .HasMaxLength(100)
                .HasColumnName("resource_type");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(150)
                .HasColumnName("service_name");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<SecurityEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("security_events_pkey");

            entity.ToTable("security_events");

            entity.HasIndex(e => e.OccurredAt, "idx_security_events_occurred");

            entity.HasIndex(e => e.Severity, "idx_security_events_severity");

            entity.HasIndex(e => e.TenantId, "idx_security_events_tenant");

            entity.HasIndex(e => e.EventType, "idx_security_events_type");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.EventType)
                .HasMaxLength(100)
                .HasColumnName("event_type");
            entity.Property(e => e.Metadata)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("occurred_at");
            entity.Property(e => e.Severity)
                .HasMaxLength(30)
                .HasDefaultValueSql("'INFO'::character varying")
                .HasColumnName("severity");
            entity.Property(e => e.SourceIp).HasColumnName("source_ip");
            entity.Property(e => e.TenantId).HasColumnName("tenant_id");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
