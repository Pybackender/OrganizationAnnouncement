using MediatR;

using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById;

public class GetOrganizationUnitByIdQueryHandler : IRequestHandler<GetOrganizationUnitByIdQuery, global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById.GetOrganizationUnitByIdQueryResponse>
{
    private readonly IOrganizationUnitRepository _repository;

    public GetOrganizationUnitByIdQueryHandler(
        IOrganizationUnitRepository repository)
    {
        _repository = repository;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById.GetOrganizationUnitByIdQueryResponse> Handle(GetOrganizationUnitByIdQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetOrganizationUnitByIdQueryResponse> HandleAsync(
        GetOrganizationUnitByIdQuery query)
    {
        var organizationUnit = await _repository.GetByIdAsync(query.Id);

        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        return new GetOrganizationUnitByIdQueryResponse
        {
            Id = organizationUnit.Id,
            Name = organizationUnit.Name,
            ParentId = organizationUnit.ParentId,
            ManagerUserId = organizationUnit.ManagerUserId
        };
    }
}