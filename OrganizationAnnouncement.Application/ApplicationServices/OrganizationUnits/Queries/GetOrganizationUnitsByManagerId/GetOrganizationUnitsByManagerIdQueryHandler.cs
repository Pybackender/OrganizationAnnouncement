using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;

public class GetOrganizationUnitsByManagerIdQueryHandler
    : IRequestHandler<GetOrganizationUnitsByManagerIdQuery,
        GetOrganizationUnitsByManagerIdQueryResponse>
{
    private readonly IOrganizationUnitRepository _repository;
    private readonly ICurrentUser _currentUser;

    public GetOrganizationUnitsByManagerIdQueryHandler(
        IOrganizationUnitRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<GetOrganizationUnitsByManagerIdQueryResponse> Handle(
        GetOrganizationUnitsByManagerIdQuery request,
        CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetOrganizationUnitsByManagerIdQueryResponse> HandleAsync(
        GetOrganizationUnitsByManagerIdQuery query)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId <= 0)
            throw new UnauthorizedException("User is not authenticated.");

        if (_currentUser.Role != "Manager" ||
            query.ManagerUserId != _currentUser.UserId)
            throw new ForbiddenException("Access denied.");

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
