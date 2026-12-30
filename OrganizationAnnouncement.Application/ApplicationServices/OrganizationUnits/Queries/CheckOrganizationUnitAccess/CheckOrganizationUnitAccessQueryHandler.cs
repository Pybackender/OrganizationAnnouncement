using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.CheckOrganizationUnitAccess;

public class CheckOrganizationUnitAccessQueryHandler
    : IRequestHandler<CheckOrganizationUnitAccessQuery, bool>
{
    private readonly IOrganizationUnitRepository _repository;
    private readonly ICurrentUser _currentUser;

    public CheckOrganizationUnitAccessQueryHandler(
        IOrganizationUnitRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<bool> Handle(
        CheckOrganizationUnitAccessQuery request,
        CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<bool> HandleAsync(
        CheckOrganizationUnitAccessQuery query)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId <= 0)
            throw new UnauthorizedException("User is not authenticated.");

        if (_currentUser.Role != "Manager")
            throw new ForbiddenException("Access denied.");

        return await _repository.IsUnitManagedByUserAsync(
            query.OrganizationUnitId,
            _currentUser.UserId);
    }
}
