using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class GetAnnouncementByIdRequest
{
    public GetAnnouncementByIdQuery ToQuery(
        int id)
    {
        return new GetAnnouncementByIdQuery
        {
            Id = id,
        };
    }
}