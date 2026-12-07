using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags", table =>
            table.HasCheckConstraint("ck_tags_color", "color IS NULL OR color ~ '^#[0-9A-Fa-f]{6}$'"));

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.UserId).HasColumnName("user_id");
        builder.Property(t => t.Name).HasColumnName("name").HasMaxLength(50);
        builder.Property(t => t.Color).HasColumnName("color").HasMaxLength(7);

        builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.Tags)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => new { t.UserId, t.Name }).IsUnique().HasDatabaseName("uq_tags_user_name");
    }
}
