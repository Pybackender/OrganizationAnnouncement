using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementCountByIsPublished;

public class GetAnnouncementCountByIsPublishedQuery : IRequest<int>
{
    public int OrganizationUnitId{get;set;}
}