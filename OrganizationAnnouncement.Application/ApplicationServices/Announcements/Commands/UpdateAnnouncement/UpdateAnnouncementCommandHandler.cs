using MediatR;

using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.UpdateAnnouncement;

public class UpdateAnnouncementCommandHandler : IRequestHandler<UpdateAnnouncementCommand>
{
    private readonly ICurrentUser _currentUser;
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateAnnouncementCommand> _validator;

    public UpdateAnnouncementCommandHandler(
        ICurrentUser currentUser,
        IAnnouncementRepository repository,
        IOrganizationUnitRepository organizationUnitRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateAnnouncementCommand> validator)
    {
        _currentUser = currentUser;
        _repository = repository;
        _organizationUnitRepository = organizationUnitRepository;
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

        var announcement = await _repository.GetByIdAsync(command.Id);
        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        var organizationUnit = await _organizationUnitRepository
            .GetByIdAsync(announcement.OrganizationUnitId);
        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (_currentUser.Role == "Admin")
        {
            // Admin can update any announcement.
        }
        else if (_currentUser.Role == "Manager")
        {
            if (!await _organizationUnitRepository.IsUnitManagedByUserAsync(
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
