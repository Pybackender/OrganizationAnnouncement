using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementCountUnPublished;


public class GetAnnouncementCountUnPublishedQuery : IRequest<int>
{
    public int OrganizationUnitId{get;set;}


}