using MediatR;
using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.CreateAnnouncement;

public class CreateAnnouncementCommandHandler : IRequestHandler<CreateAnnouncementCommand, AnnouncementDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateAnnouncementCommand> _validator;

    public CreateAnnouncementCommandHandler(
        ICurrentUser currentUser,
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateAnnouncementCommand> validator)
    {
        _currentUser = currentUser;
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public Task<AnnouncementDto> Handle(
        CreateAnnouncementCommand request,
        CancellationToken cancellationToken)
    {
        return HandleAsync(request);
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

        if (_currentUser.Role == "Manager")
        {
            var hasAccess = await _organizationUnitRepository
                .IsUnitManagedByUserAsync(
                    command.OrganizationUnitId,
                    _currentUser.UserId);

            if (!hasAccess)
                throw new ForbiddenException("Access denied");
        }
        else if (_currentUser.Role != "Admin")
        {
            throw new ForbiddenException(
                "You are not allowed to create announcements");
        }

        var announcement = new Announcement(
            command.Title,
            command.Content,
            _currentUser.UserId,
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
