using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Application.Announcements.DTOs;
using OrganizationAnnouncement.Application.Announcements.Services;

namespace OrganizationAnnouncement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnnouncementController : ControllerBase
{
    private readonly IAnnouncementService _service;

    public AnnouncementController(IAnnouncementService announcementService)
    {
        _service = announcementService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllAsync(string? title, bool? isPublished, int? OrganizationUnitId, DateTime? fromDate, DateTime? toDate)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!int.TryParse(userValue, out var userId))
        {
            return Unauthorized();
        }
        if (string.IsNullOrEmpty(role))
        {
            return Unauthorized();
        }
        var result = await _service.GetAllAsync(title, isPublished, OrganizationUnitId, fromDate, toDate, userId, role);
        return Ok(result);
    }

    [HttpGet("ById/{Id}")]
    [Authorize]
    public async Task<IActionResult> GetByIdAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userValue, out var userId))
        {
            return Unauthorized();
        }
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (string.IsNullOrEmpty(role))
        {
            return Unauthorized();
        }
        var result = await _service.GetByIdAsync(Id, userId, role);
        return Ok(result);
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddAsync(CreateAnnouncementDto createAnnouncementDto)
    {
        var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        if (string.IsNullOrEmpty(role))
            return Unauthorized();

        var result = await _service.AddAsync(createAnnouncementDto, userId, role);
        return Ok(result);
    }
    [Authorize]
    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateAsync(int Id, UpdateAnnouncementDto updateAnnouncementDto)
    {
        var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        if (string.IsNullOrEmpty(role))
            return Unauthorized();
        await _service.UpdateAsync(Id, updateAnnouncementDto, userId, role);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("delete/{Id}")]
    public async Task<IActionResult> DeleteAsync(int Id)
    {
        var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        if (string.IsNullOrEmpty(role))
        {
            throw new Exception(" role is null");
        }

        await _service.DeleteAsync(Id, userId, role);
        return NoContent();
    }

    [HttpPut("{Id}/publish")]
    [Authorize]
    public async Task<IActionResult> PublishAsync(int Id)
    {
        var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }
        if (string.IsNullOrEmpty(role))
        {
            throw new Exception(" role is null");
        }
        await _service.PublishAsync(Id, userId, role);
        return NoContent();
    }

    [HttpPut("{Id}/unpublish")]
    [Authorize]
    public async Task<IActionResult> UnpublishAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (!int.TryParse(userValue, out var userId))
        {
            return Unauthorized();
        }
        if (string.IsNullOrEmpty(role))
        {
            throw new Exception(" role is null");
        }
        await _service.UnpublishAsync(Id, userId, role);
        return NoContent();
    }
}