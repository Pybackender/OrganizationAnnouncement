using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Application.Users.DTOs;
using OrganizationAnnouncement.Application.Users.Services;

namespace OrganizationAnnouncement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _service;

    public UserController(UserService userService)
    {
        _service = userService;
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetByIdAsync(int Id)
    {
        var user = await _service.GetByIdAsync(Id);
        return Ok(user);

    }
    [HttpPost]
    public async Task<IActionResult> AddAsync(CreateUserDto createUserDto)
    {
        var user = await _service.AddAsync(createUserDto);
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginDto loginDto)
    {
        var login = await _service.LoginAsync(loginDto);
        return Ok(login);
    }
}