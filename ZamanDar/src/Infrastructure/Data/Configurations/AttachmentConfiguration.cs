using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZamanDar.Domain.Entities;
using ZamanDar.Infrastructure.Identity;

namespace ZamanDar.Infrastructure.Data.Configurations;

public class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("attachments", table =>
            table.HasCheckConstraint("ck_attachments_size", "size_bytes IS NULL OR size_bytes >= 0"));

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.TaskId).HasColumnName("task_id");
        builder.Property(a => a.UploadedBy).HasColumnName("uploaded_by");
        builder.Property(a => a.FileName).HasColumnName("file_name").HasMaxLength(255);
        builder.Property(a => a.FileUrl).HasColumnName("file_url");
        builder.Property(a => a.MimeType).HasColumnName("mime_type").HasMaxLength(100);
        builder.Property(a => a.SizeBytes).HasColumnName("size_bytes");
        builder.Property(a => a.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder
            .HasOne(a => a.Task)
            .WithMany(t => t.Attachments)
            .HasForeignKey(a => a.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.Attachments)
            .HasForeignKey(a => a.UploadedBy)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.TaskId).HasDatabaseName("ix_attachments_task");
    }
}
