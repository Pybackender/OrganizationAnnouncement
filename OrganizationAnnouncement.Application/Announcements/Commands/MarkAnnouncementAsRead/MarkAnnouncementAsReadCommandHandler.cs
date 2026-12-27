using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;

public class MarkAnnouncementAsReadCommandHandler
{
    private readonly IAnnouncementRepository _announcementRepository;
    private readonly IAnnouncementReadRepository _readRepository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkAnnouncementAsReadCommandHandler(
        IAnnouncementRepository announcementRepository,
        IAnnouncementReadRepository readRepository,
        IOrganizationUnitRepository organizationUnitRepository,
        IUnitOfWork unitOfWork)
    {
        _announcementRepository = announcementRepository;
        _readRepository = readRepository;
        _organizationUnitRepository = organizationUnitRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(MarkAnnouncementAsReadCommand command)
    {
        var announcement = await _announcementRepository
            .GetByIdAsync(command.AnnouncementId);

        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        if (command.Role == "Admin")
        {
            // Admin can read all announcements.
        }
        else if (command.Role == "Manager")
        {
            var organizationUnit = await _organizationUnitRepository
                .GetByIdAsync(announcement.OrganizationUnitId);

            if (organizationUnit == null)
                throw new NotFoundException("Organization unit not found");

            if (organizationUnit.ManagerUserId != command.UserId)
                throw new ForbiddenException("Access denied");
        }
        else if (command.Role == "User")
        {
            if (!announcement.IsPublished)
                throw new ForbiddenException("Announcement is not published");
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        var alreadyRead = await _readRepository.ExistsAsync(
            command.UserId,
            command.AnnouncementId);

        if (alreadyRead)
            return;

        var announcementRead = new AnnouncementRead(
            command.UserId,
            command.AnnouncementId);

        await _readRepository.AddAsync(announcementRead);

        await _unitOfWork.SaveChangesAsync();
    }
}