using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.ToTable("activity_logs", table =>
            table.HasCheckConstraint("ck_activity_entity_type", "entity_type IN ('task','project','comment')"));

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id).HasColumnName("id");
        builder.Property(l => l.UserId).HasColumnName("user_id");
        builder.Property(l => l.EntityType).HasColumnName("entity_type").HasMaxLength(30);
        builder.Property(l => l.EntityId).HasColumnName("entity_id");
        builder.Property(l => l.Action).HasColumnName("action").HasMaxLength(50);
        builder.Property(l => l.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
        builder.Property(l => l.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.ActivityLogs)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(l => new { l.EntityType, l.EntityId }).HasDatabaseName("ix_activity_logs_entity");
        builder.HasIndex(l => l.CreatedAt).IsDescending().HasDatabaseName("ix_activity_logs_created");
        builder
            .HasIndex(l => new { l.UserId, l.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_activity_logs_user");
    }
}
