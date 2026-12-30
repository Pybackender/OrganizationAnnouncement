using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountUnPublished;


public class GetAnnouncementCountUnPublishedQuery : IRequest<int>
{
    public int OrganizationUnitId{get;set;}


}