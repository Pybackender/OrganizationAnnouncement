using Microsoft.EntityFrameworkCore;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Infrastructure.Persistence.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Announcement> Announcements { get; set; }

    public DbSet<AnnouncementRead> AnnouncementReads { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}