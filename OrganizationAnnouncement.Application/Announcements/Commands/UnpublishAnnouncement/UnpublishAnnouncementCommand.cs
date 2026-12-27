namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class UnpublishAnnouncementCommand
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}