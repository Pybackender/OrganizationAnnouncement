using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountByUnitQuery;

public class GetAnnouncementCountByUnitQueryHandler : IRequestHandler<GetAnnouncementCountByUnitQuery, int>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public GetAnnouncementCountByUnitQueryHandler(ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }
    public async Task<int> Handle(
    GetAnnouncementCountByUnitQuery request,
    CancellationToken cancellationToken)
    {
        return await _unitOfWork.Announcements.CountAsync(request.OrganizationUnitId, null, _currentUser.UserId, _currentUser.Role);
    }
}