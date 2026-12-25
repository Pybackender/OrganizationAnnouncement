
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Users.DTOs;
using OrganizationAnnouncement.Domain.Users;
using OrganizationAnnouncement.Domain.Users.Entities;
using OrganizationAnnouncement.Domain.Users.Enums;

namespace OrganizationAnnouncement.Application.Users.Services;

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly ITokenService _tokenService;

    public UserService(IUserRepository userRepository, ITokenService tokenService)
    {
        _repository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            throw new NotFoundException("User not found");

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username,
        };
    }

    public async Task<UserDto> AddAsync(CreateUserDto createUserDto)
    {
        if (string.IsNullOrWhiteSpace(createUserDto.FullName))
            throw new BadRequestException("Full name is required");

        if (string.IsNullOrWhiteSpace(createUserDto.Username))
            throw new BadRequestException("Username is required");

        if (string.IsNullOrWhiteSpace(createUserDto.Password))
            throw new BadRequestException("Password is required");

        var exists = await _repository.ExistsByUsernameAsync(createUserDto.Username);

        if (exists)
            throw new ConflictException("Username already exists");

        var user = new User
        {
            FullName = createUserDto.FullName,
            Username = createUserDto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
            Role = UserRole.User,
        };

        await _repository.AddAsync(user);

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username,
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        if (string.IsNullOrWhiteSpace(loginDto.Username))
            throw new BadRequestException("Username is required");

        if (string.IsNullOrWhiteSpace(loginDto.Password))
            throw new BadRequestException("Password is required");

        var userLogin = await _repository.GetByUsernameAsync(loginDto.Username);

        if (userLogin == null)
             throw new UnauthorizedException("Invalid username or password");

        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, userLogin.PasswordHash))
             throw new UnauthorizedException("Invalid username or password");

        var token = _tokenService.GenerateToken(
            userLogin.Id,
            userLogin.Username,
            userLogin.Role
        );

        return new LoginResponseDto
        {
            Token = token,
            User = new UserDto
            {
                Id = userLogin.Id,
                FullName = userLogin.FullName,
                Username = userLogin.Username
            }
        };
    }
}
