using MediatR;

using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.MarkAnnouncementAsRead;

public class MarkAnnouncementAsReadCommandHandler : IRequestHandler<MarkAnnouncementAsReadCommand>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAnnouncementRepository _announcementRepository;
    private readonly IAnnouncementReadRepository _readRepository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkAnnouncementAsReadCommandHandler(
        ICurrentUser currentUser,
        IAnnouncementRepository announcementRepository,
        IAnnouncementReadRepository readRepository,
        IOrganizationUnitRepository organizationUnitRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _announcementRepository = announcementRepository;
        _readRepository = readRepository;
        _organizationUnitRepository = organizationUnitRepository;
        _unitOfWork = unitOfWork;
    }

    public Task Handle(MarkAnnouncementAsReadCommand request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task HandleAsync(MarkAnnouncementAsReadCommand command)
    {
        var announcement = await _announcementRepository
            .GetByIdAsync(command.AnnouncementId);

        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        if (_currentUser.Role == "Admin")
        {
            // Admin can read all announcements.
        }
        else if (_currentUser.Role == "Manager")
        {
            var organizationUnit = await _organizationUnitRepository
                .GetByIdAsync(announcement.OrganizationUnitId);

            if (organizationUnit == null)
                throw new NotFoundException("Organization unit not found");

            if (!await _organizationUnitRepository.IsUnitManagedByUserAsync(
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

        var alreadyRead = await _readRepository.ExistsAsync(
            _currentUser.UserId,
            command.AnnouncementId);

        if (alreadyRead)
            return;

        var announcementRead = new AnnouncementRead(
            _currentUser.UserId,
            command.AnnouncementId);

        await _readRepository.AddAsync(announcementRead);

        await _unitOfWork.SaveChangesAsync();
    }
}