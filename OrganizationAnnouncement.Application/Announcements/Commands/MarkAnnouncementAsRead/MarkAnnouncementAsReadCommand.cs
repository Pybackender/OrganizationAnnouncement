namespace OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;

public class MarkAnnouncementAsReadCommand
{
    public int AnnouncementId { get; set; }

    public int UserId { get; set; }

    public string Role { get; set; } = string.Empty;
}