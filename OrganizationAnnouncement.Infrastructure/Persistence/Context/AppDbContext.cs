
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrganizationUnit>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            // Self-referencing relationship
            entity.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

        });

        modelBuilder.Entity<OrganizationUnit>()
        .HasOne(p => p.Manager)
        .WithMany(p => p.ManagedUnits)
        .HasForeignKey(p => p.ManagerUserId)
        .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<User>()
        .HasMany(p => p.Announcements)
        .WithOne(p => p.User)
        .HasForeignKey(p => p.UserId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrganizationUnit>()
        .HasMany(p => p.Announcements)
        .WithOne(p => p.OrganizationUnit)
        .HasForeignKey(p => p.OrganizationUnitId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
