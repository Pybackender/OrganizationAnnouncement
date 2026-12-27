using FluentValidation;

using OrganizationAnnouncement.Application.Announcements.DTOs;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.Announcements.Commands.CreateAnnouncement;

public class CreateAnnouncementCommandHandler
{
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateAnnouncementCommand> _validator;

    public CreateAnnouncementCommandHandler(
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateAnnouncementCommand> validator)
    {
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<AnnouncementDto> HandleAsync(
        CreateAnnouncementCommand command)
    {
        var validationResult = await _validator.ValidateAsync(command);
        if (!validationResult.IsValid)
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage)));

        var organizationUnit = await _organizationUnitRepository
            .GetByIdAsync(command.OrganizationUnitId);

        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (command.Role == "Admin")
        {
            // Admin can create announcement for any unit.
        }
        else if (command.Role == "Manager")
        {
            if (organizationUnit.ManagerUserId != command.UserId)
                throw new ForbiddenException("Access denied");
        }
        else
        {
            throw new ForbiddenException(
                "You are not allowed to create announcements");
        }

        var announcement = new Announcement(
            command.Title,
            command.Content,
            command.UserId,
            command.OrganizationUnitId);

        await _repository.AddAsync(announcement);
        await _unitOfWork.SaveChangesAsync();

        return new AnnouncementDto
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Content = announcement.Content,
            CreatedAt = announcement.CreatedAt,
            IsPublished = announcement.IsPublished,
            UserId = announcement.UserId,
            OrganizationUnitId = announcement.OrganizationUnitId
        };
    }
}
