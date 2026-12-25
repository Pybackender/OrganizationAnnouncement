namespace OrganizationAnnouncement.Application.Announcements.DTOs;

public class AnnouncementSearchDto
{
    public string? Title { get; set; }
    public bool? IsPublished { get; set; }
    public int? OrganizationUnitId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}