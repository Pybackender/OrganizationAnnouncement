using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountByIsPublished;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class GetAnnouncementCountByIsPublishedRequest
{

    public GetAnnouncementCountByIsPublishedQuery ToQuery(int organizationUnitId)
    {
        return new GetAnnouncementCountByIsPublishedQuery()
        {
            OrganizationUnitId = organizationUnitId
        };
        
    }
}