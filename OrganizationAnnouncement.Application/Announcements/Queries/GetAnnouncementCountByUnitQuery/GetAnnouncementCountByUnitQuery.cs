using MediatR;
namespace OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementCountByUnitQuery;
public class GetAnnouncementCountByUnitQuery : IRequest<int>
{
    public int OrganizationUnitId{get;set;}
}