using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;

public class GetOrganizationUnitsByManagerIdQueryHandler
{
    private readonly IOrganizationUnitRepository _repository;

    public GetOrganizationUnitsByManagerIdQueryHandler(
        IOrganizationUnitRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetOrganizationUnitsByManagerIdQueryResponse> HandleAsync(
        GetOrganizationUnitsByManagerIdQuery query)
    {
        var organizationUnits = await _repository.GetByManagerIdAsync(
            query.ManagerUserId);

        var response = organizationUnits.Select(unit => new OrganizationUnitDto
        {
            Id = unit.Id,
            Name = unit.Name,
            ParentId = unit.ParentId,
            ManagerUserId = unit.ManagerUserId
        });

        return new GetOrganizationUnitsByManagerIdQueryResponse(response);
    }
}