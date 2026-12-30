using MediatR;
using OrganizationAnnouncement.Domain.Announcement.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountUnPublished;

public class GetAnnouncementCountUnPublishedQueryHandler : IRequestHandler<GetAnnouncementCountUnPublishedQuery, int>
{
    private readonly IAnnouncementRepository _repository;

    public GetAnnouncementCountUnPublishedQueryHandler(IAnnouncementRepository announcementRepository)
    {
        _repository = announcementRepository;
    }

    public async Task<int> Handle(GetAnnouncementCountUnPublishedQuery getAnnouncementCountUnPublishedQuery,CancellationToken cancellationToken)
    {
        return await _repository.CountUnPublished(getAnnouncementCountUnPublishedQuery.OrganizationUnitId);

    }
}