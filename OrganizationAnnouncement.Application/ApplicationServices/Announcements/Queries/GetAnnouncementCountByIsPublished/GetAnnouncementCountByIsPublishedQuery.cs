using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountByIsPublished;

public class GetAnnouncementCountByIsPublishedQuery : IRequest<int>
{
    public int OrganizationUnitId{get;set;}
}