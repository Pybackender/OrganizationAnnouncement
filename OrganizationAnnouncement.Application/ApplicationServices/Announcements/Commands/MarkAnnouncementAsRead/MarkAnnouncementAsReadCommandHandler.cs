using MediatR;

using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Entities;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.MarkAnnouncementAsRead;

public class MarkAnnouncementAsReadCommandHandler : IRequestHandler<MarkAnnouncementAsReadCommand>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public MarkAnnouncementAsReadCommandHandler(
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public Task Handle(MarkAnnouncementAsReadCommand request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task HandleAsync(MarkAnnouncementAsReadCommand command)
    {
        var announcement = await _unitOfWork.Announcements
            .GetByIdAsync(command.AnnouncementId);

        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        if (_currentUser.Role == "Admin")
        {
            // Admin can read all announcements.
        }
        else if (_currentUser.Role == "Manager")
        {
            var organizationUnit = await _unitOfWork.OrganizationUnits
                .GetByIdAsync(announcement.OrganizationUnitId);

            if (organizationUnit == null)
                throw new NotFoundException("Organization unit not found");

            if (!await _unitOfWork.OrganizationUnits.IsUnitManagedByUserAsync(
                announcement.OrganizationUnitId, _currentUser.UserId))
                throw new ForbiddenException("Access denied");
        }
        else if (_currentUser.Role == "User")
        {
            if (!announcement.IsPublished)
                throw new ForbiddenException("Announcement is not published");
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        var alreadyRead = await _unitOfWork.AnnouncementReads.ExistsAsync(
            _currentUser.UserId,
            command.AnnouncementId);

        if (alreadyRead)
            return;

        var announcementRead = new AnnouncementRead(
            _currentUser.UserId,
            command.AnnouncementId);

        await _unitOfWork.AnnouncementReads.AddAsync(announcementRead);

        await _unitOfWork.SaveChangesAsync();
    }
}