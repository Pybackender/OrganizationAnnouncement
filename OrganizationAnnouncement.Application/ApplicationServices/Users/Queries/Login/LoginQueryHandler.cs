using MediatR;

using FluentValidation;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Services;
using OrganizationAnnouncement.Domain.Users.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Queries.Login;

public class LoginQueryHandler : IRequestHandler<LoginQuery, global::OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs.LoginResponseDto>
{
    private readonly IUserRepository _repository;
    private readonly ITokenService _tokenService;
    private readonly IValidator<LoginQuery> _validator;
    private readonly IPasswordHasher _passwordHasher;

    public LoginQueryHandler(
        IUserRepository repository,
        ITokenService tokenService,
        IValidator<LoginQuery> validator,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _tokenService = tokenService;
        _validator = validator;
        _passwordHasher = passwordHasher;
    }

    public Task<global::OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs.LoginResponseDto> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<LoginResponseDto> HandleAsync(LoginQuery query)
    {
        var validationResult = await _validator.ValidateAsync(query);

        if (!validationResult.IsValid)
            throw new BadRequestException(
                string.Join("; ", validationResult.Errors.Select(x => x.ErrorMessage)));

        var user = await _repository.GetByUsernameAsync(query.Username);

        if (user == null ||
            !_passwordHasher.VerifyPassword(query.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username or password");
        }

        var token = _tokenService.GenerateToken(
            user.Id,
            user.Username,
            user.Role);

        return new LoginResponseDto
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username
            }
        };
    }
}
