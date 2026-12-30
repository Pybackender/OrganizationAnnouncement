using MediatR;

using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;

public class GetDescendantsOrganizationUnitsQueryHandler : IRequestHandler<GetDescendantsOrganizationUnitsQuery, global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits.GetDescendantsOrganizationUnitsQueryResponse>
{
    private readonly IOrganizationUnitRepository _repository;

    public GetDescendantsOrganizationUnitsQueryHandler(
        IOrganizationUnitRepository repository)
    {
        _repository = repository;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits.GetDescendantsOrganizationUnitsQueryResponse> Handle(GetDescendantsOrganizationUnitsQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetDescendantsOrganizationUnitsQueryResponse> HandleAsync(
        GetDescendantsOrganizationUnitsQuery query)
    {
        var organizationUnits = await _repository.GetDescendantsAsync(query.ParentId);

        var response = organizationUnits.Select(unit => new OrganizationUnitDto
        {
            Id = unit.Id,
            Name = unit.Name,
            ParentId = unit.ParentId,
            ManagerUserId = unit.ManagerUserId
        });

        return new GetDescendantsOrganizationUnitsQueryResponse(response);
    }
}