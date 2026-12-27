namespace OrganizationAnnouncement.Application.Announcements.Queries;

public class GetAllAnnouncementsQuery
{
    public string? Title { get; set; }
    public bool? IsPublished { get; set; }
    public int? OrganizationUnitId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public bool? IsRead { get; set; }
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}