using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Domain.Announcement.Entities;

public class Announcement
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public bool IsPublished { get; set; }

    public int UserId{get;set;}
    public User User{get;set;} = null!;

    public int OrganizationUnitId{get;set;}

    public OrganizationUnit OrganizationUnit{get;set;} = null!;


}