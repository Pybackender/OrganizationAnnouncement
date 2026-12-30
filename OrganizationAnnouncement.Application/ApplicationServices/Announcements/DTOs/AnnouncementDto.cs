namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;

public class AnnouncementDto
{
    public int Id{get;set;}
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public bool IsPublished { get; set; }

    public int UserId { get; set; }
    public int OrganizationUnitId { get; set; }
}