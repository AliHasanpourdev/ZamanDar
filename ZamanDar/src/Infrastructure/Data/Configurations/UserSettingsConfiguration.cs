using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("user_settings", table =>
        {
            table.HasCheckConstraint("ck_user_settings_default_view", "default_view IN ('list','kanban','calendar')");
            table.HasCheckConstraint("ck_user_settings_week_start", "week_start IN (0,1)");
        });

        builder.HasKey(s => s.UserId);

        builder.Property(s => s.UserId).HasColumnName("user_id").ValueGeneratedNever();
        builder.Property(s => s.DefaultView).HasColumnName("default_view").HasMaxLength(20);
        builder.Property(s => s.WeekStart).HasColumnName("week_start").HasColumnType("smallint");
        builder.Property(s => s.Theme).HasColumnName("theme").HasMaxLength(20);
        builder.Property(s => s.NotificationsEnabled).HasColumnName("notifications_enabled");

        builder
            .HasOne<ApplicationUser>()
            .WithOne(u => u.Settings)
            .HasForeignKey<UserSettings>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
