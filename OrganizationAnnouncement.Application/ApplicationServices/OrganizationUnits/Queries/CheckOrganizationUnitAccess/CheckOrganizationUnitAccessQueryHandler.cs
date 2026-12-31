using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.CheckOrganizationUnitAccess;

public class CheckOrganizationUnitAccessQueryHandler
    : IRequestHandler<CheckOrganizationUnitAccessQuery, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CheckOrganizationUnitAccessQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _unitOfWork = unitOfWork;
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

        return await _unitOfWork.OrganizationUnits.IsUnitManagedByUserAsync(
            query.OrganizationUnitId,
            _currentUser.UserId);
    }
}
