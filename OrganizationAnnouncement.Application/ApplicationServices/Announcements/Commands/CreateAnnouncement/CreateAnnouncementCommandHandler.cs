using MediatR;
using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.DTOs;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Entities;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.CreateAnnouncement;

public class CreateAnnouncementCommandHandler : IRequestHandler<CreateAnnouncementCommand, AnnouncementDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateAnnouncementCommand> _validator;

    public CreateAnnouncementCommandHandler(
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IValidator<CreateAnnouncementCommand> validator)
    {
        _currentUser = currentUser;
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

        var organizationUnit = await _unitOfWork.OrganizationUnits
            .GetByIdAsync(command.OrganizationUnitId);

        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (_currentUser.Role == "Manager")
        {
            var hasAccess = await _unitOfWork.OrganizationUnits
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

        await _unitOfWork.Announcements.AddAsync(announcement);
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
