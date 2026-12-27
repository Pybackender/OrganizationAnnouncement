using OrganizationAnnouncement.Domain.Common.Exceptions;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.Users.Entities;

namespace OrganizationAnnouncement.Domain.Announcement.Entities;

public class Announcement
{
    public int Id { get; set; }

    public string Title { get; private set; } = null!;

    public string Content { get; private set; } = null!;

    public DateTime CreatedAt { get; private set; }

    public bool IsPublished { get; private set; }

    public int UserId { get; private set; }

    public User User { get; private set; } = null!;

    public int OrganizationUnitId { get; private set; }

    public OrganizationUnit OrganizationUnit { get; private set; } = null!;

    private readonly List<AnnouncementRead> _announcementReads = new();

    public IReadOnlyCollection<AnnouncementRead> AnnouncementReads => _announcementReads.AsReadOnly();

    public Announcement()
    {
        IsPublished = false;
    }

    public Announcement(
        string title,
        string content,
        int userId,
        int organizationUnitId)
    {
        Title = title;
        Content = content;
        UserId = userId;
        OrganizationUnitId = organizationUnitId;
        CreatedAt = DateTime.UtcNow;
        IsPublished = false;
    }

    public void Publish()
    {
        if (IsPublished)
            throw new DomainException("Announcement is already published");

        IsPublished = true;
    }

    public void Unpublish()
    {
        if (!IsPublished)
            throw new DomainException("Announcement is not published");

        IsPublished = false;
    }

    public void UpdateDetails(string title, string content)
    {
        Title = title;
        Content = content;
    }
}
