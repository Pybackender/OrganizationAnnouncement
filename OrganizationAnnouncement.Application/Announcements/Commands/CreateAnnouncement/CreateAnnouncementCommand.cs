namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class CreateAnnouncementCommand
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int OrganizationUnitId { get; set; }

    public int UserId { get; set; }

    public string Role { get; set; } = string.Empty;
}