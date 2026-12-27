using OrganizationAnnouncement.Application.OrganizationUnits.Queries;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries.CheckOrganizationUnitAccess;

public class CheckOrganizationUnitAccessQueryHandler
{
    private readonly IOrganizationUnitRepository _repository;

    public CheckOrganizationUnitAccessQueryHandler(
        IOrganizationUnitRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(
        CheckOrganizationUnitAccessQuery query)
    {
        return await _repository.IsUnitManagedByUserAsync(
            query.OrganizationUnitId,
            query.ManagerUserId);
    }
}
