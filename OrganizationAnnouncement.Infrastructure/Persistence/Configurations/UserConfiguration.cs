using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.HasKey(x => x.Id);

        entity.HasIndex(x => x.Username).IsUnique();

        entity.Navigation(x => x.ManagedUnits)
            .HasField("_managedUnits")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        entity.Navigation(x => x.Announcements)
            .HasField("_announcements")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
