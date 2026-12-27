using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Domain.Announcement.Entities;

public class AnnouncementRead
{
    public int Id { get; private set; }

    public int UserId { get; private set; }

    public User User { get; private set; } = null!;

    public int AnnouncementId { get; private set; }

    public Announcement Announcement { get; private set; } = null!;

    public DateTime ReadAt { get; private set; }

    private AnnouncementRead()
    {
    }

    public AnnouncementRead(int userId, int announcementId)
    {
        UserId = userId;
        AnnouncementId = announcementId;
        ReadAt = DateTime.UtcNow;
    }

}