using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrganizationAnnouncement.Domain.Announcement.Entities;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Configurations;

public class AnnouncementReadConfiguration : IEntityTypeConfiguration<AnnouncementRead>
{
    public void Configure(EntityTypeBuilder<AnnouncementRead> entity)
    {
        entity.HasKey(x => new { x.UserId, x.AnnouncementId });

        entity.HasOne(x => x.User)
            .WithMany(x => x.AnnouncementReads)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Announcement)
            .WithMany(x => x.AnnouncementReads)
            .HasForeignKey(x => x.AnnouncementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}