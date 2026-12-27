using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Configurations;

public class OrganizationUnitConfiguration
    : IEntityTypeConfiguration<OrganizationUnit>
{
    public void Configure(EntityTypeBuilder<OrganizationUnit> entity)
    {
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        // Parent - Children
        entity.HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Manager - ManagedUnits
        entity.HasOne(x => x.Manager)
            .WithMany(x => x.ManagedUnits)
            .HasForeignKey(x => x.ManagerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Private backing fields
        entity.Navigation(x => x.Children)
            .HasField("_children")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        entity.Navigation(x => x.Announcements)
            .HasField("_announcements")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
