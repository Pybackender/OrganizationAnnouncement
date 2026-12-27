using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetAllOrganizationUnits;

public class GetAllOrganizationUnitsQueryHandler
{
    private readonly IOrganizationUnitRepository _repository;

    public GetAllOrganizationUnitsQueryHandler(
        IOrganizationUnitRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetAllOrganizationUnitsQueryResponse> HandleAsync(
        GetAllOrganizationUnitsQuery query)
    {
        var organizationUnits = await _repository.GetAllAsync();

        var response = organizationUnits.Select(unit => new OrganizationUnitDto
        {
            Id = unit.Id,
            Name = unit.Name,
            ParentId = unit.ParentId,
            ManagerUserId = unit.ManagerUserId
        });

        return new GetAllOrganizationUnitsQueryResponse(response);
    }
}