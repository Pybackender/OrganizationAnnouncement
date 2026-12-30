using OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementCountByUnitQuery;

namespace OrganizationAnnouncement.Api.Controllers.Announcements.Requests;

public class GetAnnouncementCountByUnitRequest
{
    public GetAnnouncementCountByUnitQuery ToQuery(
        int organizationUnitId)
    {
        return new GetAnnouncementCountByUnitQuery
        {
            OrganizationUnitId = organizationUnitId,
        };
    }
}