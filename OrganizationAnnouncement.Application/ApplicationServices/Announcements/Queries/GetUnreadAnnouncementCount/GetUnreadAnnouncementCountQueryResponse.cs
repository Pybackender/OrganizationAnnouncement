
namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount;

public class GetUnreadAnnouncementCountQueryResponse
{
    public int UnreadCount { get; set; }

    public GetUnreadAnnouncementCountQueryResponse(int unreadCount)
    {
        UnreadCount = unreadCount;
    }
}
