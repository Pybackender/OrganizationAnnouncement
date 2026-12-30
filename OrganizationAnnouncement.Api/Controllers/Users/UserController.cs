using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Api.Controllers.Users.Requests;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Commands.CreateUser;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Queries;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Queries.GetUserById;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Queries.Login;

namespace OrganizationAnnouncement.Api.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ISender _sender;

    public UserController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var query = new GetUserByIdQuery
        {
            Id = id
        };

        var result = await _sender.Send(query);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync(CreateUserRequest request)
    {
        var result = await _sender.Send(request.ToCommand());

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginRequest request)
    {
        var result = await _sender.Send(request.ToQuery());

        return Ok(result);
    }
}
