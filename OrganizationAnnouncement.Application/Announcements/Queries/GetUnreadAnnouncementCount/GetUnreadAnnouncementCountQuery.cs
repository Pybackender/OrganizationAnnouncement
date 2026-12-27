
namespace OrganizationAnnouncement.Application.Announcements.Queries.GetUnreadAnnouncementCount;

public class GetUnreadAnnouncementCountQuery
{
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}
