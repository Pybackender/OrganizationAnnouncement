using MediatR;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs;
using OrganizationAnnouncement.Domain.Users.Repositories;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler
    : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUserRepository _repository;
    private readonly ICurrentUser _currentUser;

    public GetUserByIdQueryHandler(
        IUserRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<UserDto> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        return HandleAsync(request);
    }

    public async Task<UserDto> HandleAsync(GetUserByIdQuery query)
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.UserId <= 0 ||
            string.IsNullOrEmpty(_currentUser.Role))
            throw new UnauthorizedException("User is not authenticated.");

        if (_currentUser.Role != "Admin" &&
            query.Id != _currentUser.UserId)
            throw new ForbiddenException("Access denied");

        var user = await _repository.GetByIdAsync(query.Id);

        if (user == null)
            throw new NotFoundException("User not found");

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username
        };
    }
}
