using MediatR;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountByIsPublished;

public class GetAnnouncementCountByIsPublishedQueryHandler : IRequestHandler<GetAnnouncementCountByIsPublishedQuery,int>
{

    private readonly IAnnouncementRepository _repository;

    public GetAnnouncementCountByIsPublishedQueryHandler(IAnnouncementRepository announcementReadRepository)
    {
        _repository = announcementReadRepository;
    }
    public async Task<int> Handle(GetAnnouncementCountByIsPublishedQuery getAnnouncementCountByIsPublishedQuery,
    CancellationToken cancellationToken)
    {
        return await _repository.CountIsPublished(getAnnouncementCountByIsPublishedQuery.OrganizationUnitId);
    }
}