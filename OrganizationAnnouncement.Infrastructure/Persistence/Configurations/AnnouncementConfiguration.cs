using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrganizationAnnouncement.Domain.Announcement.Entities;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Configurations;

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> entity)
    {
        entity.HasKey(x => x.Id);

        // User relationship
        entity.HasOne(x => x.User)
            .WithMany(x => x.Announcements)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // OrganizationUnit
        entity.HasOne(x => x.OrganizationUnit)
            .WithMany(x => x.Announcements)
            .HasForeignKey(x => x.OrganizationUnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
