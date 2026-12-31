using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;

using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById;

public class GetOrganizationUnitByIdQueryHandler : IRequestHandler<GetOrganizationUnitByIdQuery, global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById.GetOrganizationUnitByIdQueryResponse>
{

    private readonly IUnitOfWork _unitOfWork;

    public GetOrganizationUnitByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById.GetOrganizationUnitByIdQueryResponse> Handle(GetOrganizationUnitByIdQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetOrganizationUnitByIdQueryResponse> HandleAsync(
        GetOrganizationUnitByIdQuery query)
    {
        var organizationUnit = await _unitOfWork.OrganizationUnits.GetByIdAsync(query.Id);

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