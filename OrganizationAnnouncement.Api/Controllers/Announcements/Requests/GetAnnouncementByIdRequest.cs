using OrganizationAnnouncement.Application.Announcements.Queries;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class GetAnnouncementByIdRequest
{
    public GetAnnouncementByIdQuery ToQuery(
        int id,
        int userId,
        string role)
    {
        return new GetAnnouncementByIdQuery
        {
            Id = id,
            UserId = userId,
            Role = role
        };
    }
}