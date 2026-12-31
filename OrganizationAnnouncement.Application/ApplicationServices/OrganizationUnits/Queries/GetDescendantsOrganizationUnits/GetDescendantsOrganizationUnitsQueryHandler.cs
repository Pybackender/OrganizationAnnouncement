using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;

using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;

public class GetDescendantsOrganizationUnitsQueryHandler : IRequestHandler<GetDescendantsOrganizationUnitsQuery, global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits.GetDescendantsOrganizationUnitsQueryResponse>
{

    private readonly IUnitOfWork _unitOfWork;

    public GetDescendantsOrganizationUnitsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits.GetDescendantsOrganizationUnitsQueryResponse> Handle(GetDescendantsOrganizationUnitsQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetDescendantsOrganizationUnitsQueryResponse> HandleAsync(
        GetDescendantsOrganizationUnitsQuery query)
    {
        var organizationUnits = await _unitOfWork.OrganizationUnits.GetDescendantsAsync(query.ParentId);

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