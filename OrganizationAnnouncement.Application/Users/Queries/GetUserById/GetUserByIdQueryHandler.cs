using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Application.Users.DTOs;
using OrganizationAnnouncement.Domain.Users.Repositories;

namespace OrganizationAnnouncement.Application.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler
{
    private readonly IUserRepository _repository;

    public GetUserByIdQueryHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserDto> HandleAsync(GetUserByIdQuery query)
    {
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
