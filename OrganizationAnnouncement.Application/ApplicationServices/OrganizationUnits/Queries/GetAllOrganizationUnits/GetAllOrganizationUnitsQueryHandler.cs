using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;

using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetAllOrganizationUnits;

public class GetAllOrganizationUnitsQueryHandler : IRequestHandler<GetAllOrganizationUnitsQuery, global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetAllOrganizationUnits.GetAllOrganizationUnitsQueryResponse>
{

    private readonly IUnitOfWork _unitOfWork;

    public GetAllOrganizationUnitsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetAllOrganizationUnits.GetAllOrganizationUnitsQueryResponse> Handle(GetAllOrganizationUnitsQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetAllOrganizationUnitsQueryResponse> HandleAsync(
        GetAllOrganizationUnitsQuery query)
    {
        var organizationUnits = await _unitOfWork.OrganizationUnits.GetAllAsync();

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