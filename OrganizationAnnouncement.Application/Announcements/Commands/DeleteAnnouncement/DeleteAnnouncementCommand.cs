namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class DeleteAnnouncementCommand
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Role { get; set; } = string.Empty;
}