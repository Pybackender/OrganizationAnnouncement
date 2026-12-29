using MediatR;

using FluentValidation;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.OrganizationUnits.Commands;
using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Domain.Users.Repositories;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Commands.CreateOrganizationUnit;

public class CreateOrganizationUnitCommandHandler : IRequestHandler<CreateOrganizationUnitCommand, global::OrganizationAnnouncement.Application.OrganizationUnits.DTOs.CreateOrganizationUnitDto>
{
    private readonly IOrganizationUnitRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateOrganizationUnitCommand> _validator;

    public CreateOrganizationUnitCommandHandler(
        IOrganizationUnitRepository repository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateOrganizationUnitCommand> validator)
    {
        _repository = repository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public Task<global::OrganizationAnnouncement.Application.OrganizationUnits.DTOs.CreateOrganizationUnitDto> Handle(CreateOrganizationUnitCommand request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<CreateOrganizationUnitDto> HandleAsync(
        CreateOrganizationUnitCommand command)
    {
        var validationResult = await _validator.ValidateAsync(command);

        if (!validationResult.IsValid)
        {
            throw new BadRequestException(
                string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage)));
        }

        if (command.ParentId.HasValue)
        {
            var parent = await _repository.GetByIdAsync(command.ParentId.Value);

            if (parent == null)
                throw new NotFoundException("Parent unit not found");
        }

        if (command.ManagerUserId.HasValue)
        {
            var manager = await _userRepository.GetByIdAsync(
                command.ManagerUserId.Value);

            if (manager == null)
                throw new NotFoundException("Manager user not found");
        }

        var organizationUnit = new OrganizationUnit(
            command.Name,
            command.ParentId,
            command.ManagerUserId);

        await _repository.AddAsync(organizationUnit);
        await _unitOfWork.SaveChangesAsync();

        return new CreateOrganizationUnitDto
        {
            Id = organizationUnit.Id,
            Name = organizationUnit.Name,
            ParentId = organizationUnit.ParentId,
            ManagerUserId = organizationUnit.ManagerUserId
        };
    }
}
