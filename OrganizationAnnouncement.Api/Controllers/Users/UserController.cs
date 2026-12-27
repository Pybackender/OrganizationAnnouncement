using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Api.Controllers.Users.Requests;
using OrganizationAnnouncement.Application.Users.Commands.CreateUser;
using OrganizationAnnouncement.Application.Users.Queries;
using OrganizationAnnouncement.Application.Users.Queries.GetUserById;
using OrganizationAnnouncement.Application.Users.Queries.Login;

namespace OrganizationAnnouncement.Api.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly CreateUserCommandHandler _createUserHandler;
    private readonly GetUserByIdQueryHandler _getUserByIdHandler;
    private readonly LoginQueryHandler _loginHandler;

    public UserController(
        CreateUserCommandHandler createUserHandler,
        GetUserByIdQueryHandler getUserByIdHandler,
        LoginQueryHandler loginHandler)
    {
        _createUserHandler = createUserHandler;
        _getUserByIdHandler = getUserByIdHandler;
        _loginHandler = loginHandler;
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var authenticatedUserId))
        {
            return Unauthorized();
        }

        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && id != authenticatedUserId)
            return Forbid();

        var query = new GetUserByIdQuery { Id = id };
        var result = await _getUserByIdHandler.HandleAsync(query);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync(CreateUserRequest request)
    {
        var result = await _createUserHandler.HandleAsync(request.ToCommand());

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginRequest request)
    {
        var result = await _loginHandler.HandleAsync(request.ToQuery());

        return Ok(result);
    }
}
