using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects", table =>
            table.HasCheckConstraint("ck_projects_color", "color IS NULL OR color ~ '^#[0-9A-Fa-f]{6}$'"));

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.OwnerId).HasColumnName("owner_id");
        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(150);
        builder.Property(p => p.Description).HasColumnName("description");
        builder.Property(p => p.Color).HasColumnName("color").HasMaxLength(7);
        builder.Property(p => p.IsArchived).HasColumnName("is_archived");
        builder.Property(p => p.SortOrder).HasColumnName("sort_order");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.OwnedProjects)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.OwnerId).HasDatabaseName("ix_projects_owner").HasFilter("is_archived = false");
    }
}
