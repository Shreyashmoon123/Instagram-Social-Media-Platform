using Instagram.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Instagram.Infrastructure.Configurations;

public class PostMediaConfiguration : IEntityTypeConfiguration<PostMedia>
{
    public void Configure(EntityTypeBuilder<PostMedia> builder)
    {
        builder.ToTable("PostMedia");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.MediaUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.MediaType)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(m => m.Position)
            .IsRequired();

        builder.Property(m => m.CreatedAt)
            .IsRequired();

        builder.HasIndex(m => new { m.PostId, m.Position })
            .IsUnique();
    }
}