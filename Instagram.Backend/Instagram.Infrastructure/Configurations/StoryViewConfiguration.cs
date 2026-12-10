using Instagram.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Instagram.Infrastructure.Configurations;

public class StoryViewConfiguration : IEntityTypeConfiguration<StoryView>
{
    public void Configure(EntityTypeBuilder<StoryView> builder)
    {
        builder.ToTable("StoryViews");

        builder.HasKey(v => new { v.StoryId, v.ViewerUserId });

        builder.Property(v => v.ViewedAt)
            .IsRequired();

        builder.HasOne(v => v.Viewer)
            .WithMany()
            .HasForeignKey(v => v.ViewerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}