using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountUnPublished;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class GetAnnouncementCountUnPublishedRequest
{
    public GetAnnouncementCountUnPublishedQuery ToQuery(int organizationUnitId)
    {
        return new GetAnnouncementCountUnPublishedQuery()
        {
            OrganizationUnitId = organizationUnitId
        };
    }
}