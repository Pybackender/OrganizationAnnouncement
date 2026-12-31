using AnnouncementEntity = OrganizationAnnouncement.Domain.Announcement.Entities.Announcement;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.Users.Enums;
using OrganizationAnnouncement.Domain.Announcement.Entities;

namespace OrganizationAnnouncement.Domain.Users.Entities;

public class User
{
    private readonly List<OrganizationUnit> _managedUnits = new();
    private readonly List<AnnouncementEntity> _announcements = new();

    public int Id { get; set; }

    public string FullName { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; } = UserRole.User;

    public int? OrganizationUnitId { get; private set; }

    public OrganizationUnit? OrganizationUnit { get; private set; }


    public IReadOnlyCollection<OrganizationUnit> ManagedUnits
        => _managedUnits.AsReadOnly();

    public IReadOnlyCollection<AnnouncementEntity> Announcements
        => _announcements.AsReadOnly();


    private readonly List<AnnouncementRead> _announcementReads = new();

    public IReadOnlyCollection<AnnouncementRead> AnnouncementReads => _announcementReads.AsReadOnly();

    public User()
    {
    }

    public User(string fullName, string username, string passwordHash)
    {
        FullName = fullName;
        Username = username;
        PasswordHash = passwordHash;
        Role = UserRole.User;
    }
}
