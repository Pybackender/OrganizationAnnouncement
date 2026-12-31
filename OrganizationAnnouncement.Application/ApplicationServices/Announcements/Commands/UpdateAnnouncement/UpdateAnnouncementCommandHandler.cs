using MediatR;

using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.UpdateAnnouncement;

public class UpdateAnnouncementCommandHandler : IRequestHandler<UpdateAnnouncementCommand>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateAnnouncementCommand> _validator;

    public UpdateAnnouncementCommandHandler(
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IValidator<UpdateAnnouncementCommand> validator)
    {
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public Task Handle(UpdateAnnouncementCommand request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task HandleAsync(UpdateAnnouncementCommand command)
    {
        var validationResult = await _validator.ValidateAsync(command);
        if (!validationResult.IsValid)
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage)));

        var announcement = await _unitOfWork.Announcements.GetByIdForUpdateAsync(command.Id);
        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        var organizationUnit = await _unitOfWork.OrganizationUnits
            .GetByIdAsync(announcement.OrganizationUnitId);
        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (_currentUser.Role == "Admin")
        {
            // Admin can update any announcement.
        }
        else if (_currentUser.Role == "Manager")
        {
            if (!await _unitOfWork.OrganizationUnits.IsUnitManagedByUserAsync(
                announcement.OrganizationUnitId,
                _currentUser.UserId))
                throw new ForbiddenException("Access denied");
        }
        else
        {
            throw new ForbiddenException("You are not eligible");
        }

        announcement.UpdateDetails(command.Title, command.Content);

        await _unitOfWork.SaveChangesAsync();
    }
}
