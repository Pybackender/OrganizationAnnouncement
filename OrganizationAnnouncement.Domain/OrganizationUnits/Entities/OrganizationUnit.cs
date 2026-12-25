namespace OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.Users.Entities;
using OrganizationAnnouncement.Domain.Announcement.Entities;
public class OrganizationUnit
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Parent unit
    public int? ParentId { get; set; }
    public OrganizationUnit? Parent { get; set; }

    // Child units
    public ICollection<OrganizationUnit> Children { get; set; }
        = new List<OrganizationUnit>();

    // Unit manager
    public int? ManagerUserId { get; set; }

    public User? Manager { get; set; }

    public ICollection<Announcement> Announcements{get;set;} = new List<Announcement>();
}


