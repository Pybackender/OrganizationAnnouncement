namespace OrganizationAnnouncement.Domain.Users.Entities;

using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Users.Enums;

public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public ICollection<OrganizationUnit> ManagedUnits { get; set; }
      = new List<OrganizationUnit>();


    public ICollection<Announcement> Announcements{get;set;} = new List<Announcement>();
}