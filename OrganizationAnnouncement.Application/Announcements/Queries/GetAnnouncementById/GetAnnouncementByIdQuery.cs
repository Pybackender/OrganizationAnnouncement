namespace OrganizationAnnouncement.Application.Announcements.Queries;

public class GetAnnouncementByIdQuery
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}