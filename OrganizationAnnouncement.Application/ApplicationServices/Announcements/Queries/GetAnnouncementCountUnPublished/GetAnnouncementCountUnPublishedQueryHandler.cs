using OrganizationAnnouncement.Application.Common.Interfaces;
using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementCountUnPublished;

public class GetAnnouncementCountUnPublishedQueryHandler : IRequestHandler<GetAnnouncementCountUnPublishedQuery, int>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public GetAnnouncementCountUnPublishedQueryHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<int> Handle(GetAnnouncementCountUnPublishedQuery getAnnouncementCountUnPublishedQuery,CancellationToken cancellationToken)
    {
        return await _unitOfWork.Announcements.CountAsync(getAnnouncementCountUnPublishedQuery.OrganizationUnitId, false, _currentUser.UserId, _currentUser.Role);

    }
}