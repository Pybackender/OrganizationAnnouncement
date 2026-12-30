using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountByUnitQuery;

public class GetAnnouncementCountByUnitQueryHandler : IRequestHandler<GetAnnouncementCountByUnitQuery, int>
{
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly ICurrentUser _currentUser;

    public GetAnnouncementCountByUnitQueryHandler(ICurrentUser currentUser,
    IAnnouncementRepository repository,
    IOrganizationUnitRepository organizationUnitRepository)
    {
        _currentUser = currentUser;
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
    }
    public async Task<int> Handle(
    GetAnnouncementCountByUnitQuery request,
    CancellationToken cancellationToken)
    {
        return await _repository.CountByIdAcysn(request.OrganizationUnitId);
    }
}