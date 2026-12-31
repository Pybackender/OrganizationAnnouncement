using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;


using OrganizationAnnouncement.Application.Common.Exceptions;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount;

public class GetUnreadAnnouncementCountQueryHandler : IRequestHandler<GetUnreadAnnouncementCountQuery, global::OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount.GetUnreadAnnouncementCountQueryResponse>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public GetUnreadAnnouncementCountQueryHandler(
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetUnreadAnnouncementCount.GetUnreadAnnouncementCountQueryResponse> Handle(GetUnreadAnnouncementCountQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<GetUnreadAnnouncementCountQueryResponse> HandleAsync(
        GetUnreadAnnouncementCountQuery query)
    {
        if (_currentUser.Role != "Admin" &&
            _currentUser.Role != "Manager" &&
            _currentUser.Role != "User")
        {
            throw new ForbiddenException("Invalid role");
        }

        var unreadCount = await _unitOfWork.AnnouncementReads.CountUnreadAsync(
            _currentUser.UserId,
            _currentUser.Role);

        return new GetUnreadAnnouncementCountQueryResponse(unreadCount);
    }
}
