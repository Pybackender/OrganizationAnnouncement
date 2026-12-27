namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class UpdateAnnouncementCommand
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string Role { get; set; } = string.Empty;
}