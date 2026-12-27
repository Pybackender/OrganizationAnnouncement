using FluentValidation;
using OrganizationAnnouncement.Application.Announcements.Commands;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Commands.UnpublishAnnouncement;

public class UnpublishAnnouncementCommandHandler
{
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UnpublishAnnouncementCommand> _validator;

    public UnpublishAnnouncementCommandHandler(
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository,
        IUnitOfWork unitOfWork,
        IValidator<UnpublishAnnouncementCommand> validator)
    {
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task HandleAsync(UnpublishAnnouncementCommand command)
    {
        var validationResult = await _validator.ValidateAsync(command);

        if (!validationResult.IsValid)
            throw new BadRequestException(string.Join("; ",
                validationResult.Errors.Select(x => x.ErrorMessage)));

        var announcement = await _repository.GetByIdAsync(command.Id);
        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        var organizationUnit = await _organizationUnitRepository
            .GetByIdAsync(announcement.OrganizationUnitId);
        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (command.Role == "Admin")
        {
            // Admin can unpublish any announcement.
        }
        else if (command.Role == "Manager")
        {
            if (organizationUnit.ManagerUserId != command.UserId)
                throw new ForbiddenException("Access denied");
        }
        else
        {
            throw new ForbiddenException("You are not eligible");
        }

        announcement.Unpublish();

        await _unitOfWork.SaveChangesAsync();
    }
}
