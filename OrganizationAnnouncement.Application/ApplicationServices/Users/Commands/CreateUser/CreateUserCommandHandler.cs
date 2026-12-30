using MediatR;

using FluentValidation;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Commands;
using OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs;
using OrganizationAnnouncement.Domain.Users.Entities;
using OrganizationAnnouncement.Domain.Users.Enums;
using OrganizationAnnouncement.Domain.Users.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, global::OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs.UserDto>
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateUserCommand> _validator;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(
        IUserRepository repository,
        IUnitOfWork unitOfWork,
        IValidator<CreateUserCommand> validator,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _validator = validator;
        _passwordHasher = passwordHasher;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs.UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<UserDto> HandleAsync(CreateUserCommand command)
    {
        var validationResult = await _validator.ValidateAsync(command);

        if (!validationResult.IsValid)
            throw new BadRequestException(
                string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage)));

        var exists = await _repository.ExistsByUsernameAsync(command.Username);

        if (exists)
            throw new ConflictException("Username already exists");

        var user = new User(
            command.FullName,
            command.Username,
            _passwordHasher.HashPassword(command.Password));

        await _repository.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username
        };
    }
}
