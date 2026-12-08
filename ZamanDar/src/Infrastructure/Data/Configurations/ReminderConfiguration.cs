using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;
using ZamanDar.Domain.Enums;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class ReminderConfiguration : IEntityTypeConfiguration<Reminder>
{
    public void Configure(EntityTypeBuilder<Reminder> builder)
    {
        builder.ToTable("reminders");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.TaskId).HasColumnName("task_id");
        builder.Property(r => r.RemindAt).HasColumnName("remind_at");
        builder.Property(r => r.MinutesBeforeDue).HasColumnName("minutes_before_due");
        builder.Property(r => r.Channel).HasColumnName("channel").HasColumnType("reminder_channel");
        builder.Property(r => r.IsSent).HasColumnName("is_sent");
        builder.Property(r => r.SentAt).HasColumnName("sent_at");

        builder
            .HasOne(r => r.Task)
            .WithMany(t => t.Reminders)
            .HasForeignKey(r => r.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.TaskId).HasDatabaseName("ix_reminders_task");
        builder
            .HasIndex(r => r.RemindAt)
            .HasDatabaseName("ix_reminders_pending")
            .HasFilter("is_sent = false");
    }
}
