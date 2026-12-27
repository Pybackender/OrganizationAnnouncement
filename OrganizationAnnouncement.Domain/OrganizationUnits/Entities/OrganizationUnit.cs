using AnnouncementEntity = OrganizationAnnouncement.Domain.Announcement.Entities.Announcement;
using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Domain.OrganizationUnits.Entities;

public class OrganizationUnit
{
    private readonly List<OrganizationUnit> _children = new();

    private readonly List<AnnouncementEntity> _announcements = new();

    public int Id { get; set; }

    public string Name { get; private set; } = string.Empty;

    public int? ParentId { get; set; }

    public OrganizationUnit? Parent { get; set; }

    public IReadOnlyCollection<OrganizationUnit> Children
        => _children.AsReadOnly();

    public int? ManagerUserId { get; set; }

    public User? Manager { get; set; }

    public IReadOnlyCollection<AnnouncementEntity> Announcements
        => _announcements.AsReadOnly();

    public OrganizationUnit()
    {
    }

    public OrganizationUnit(
        string name,
        int? parentId,
        int? managerUserId)
    {
        Name = name;
        ParentId = parentId;
        ManagerUserId = managerUserId;
    }

    public void Rename(string name)
    {
        Name = name;
    }
}
