using MediatR;
using OrganizationAnnouncement.Application.Common.Interfaces;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountByIsPublished;

public class GetAnnouncementCountByIsPublishedQueryHandler
    : IRequestHandler<GetAnnouncementCountByIsPublishedQuery, int>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public GetAnnouncementCountByIsPublishedQueryHandler(
        IUnitOfWork unitOfWork, ICurrentUser currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<int> Handle(
        GetAnnouncementCountByIsPublishedQuery request,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Announcements
            .CountAsync(request.OrganizationUnitId, true, _currentUser.UserId, _currentUser.Role);
    }
}
