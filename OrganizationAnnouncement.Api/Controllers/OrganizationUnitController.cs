using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Application.OrganizationUnits.Services;

namespace OrganizationAnnouncement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizationUnitController : ControllerBase
{
    private readonly OrganizationUnitService _service;

    public OrganizationUnitController(OrganizationUnitService organizationUnitService)
    {
        _service = organizationUnitService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var units = await _service.GetAllAsync();
        return Ok(units);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var unit = await _service.GetByIdAsync(id);
        return Ok(unit);
    }

    [HttpGet("{parentId}/descendants")]
    [Authorize]
    public async Task<IActionResult> GetDescendantsAsync(int parentId)
    {
        var units = await _service.GetDescendantsAsync(parentId);
        return Ok(units);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync(CreateOrganizationUnitDto dto)
    {
        var util = await _service.AddAsync(dto);

        return Ok(util);
    }

    [HttpGet("ByManagerId/{managerUserId}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetByManagerIdAsync(int managerUserId)
    {
        var manager = await _service.GetByManagerIdAsync(managerUserId);
        return Ok(manager);
    }

    [HttpGet("{Id}/check-access")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> CheckAccessAsync(int Id)
    {
        var managerId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var hasAccess = await _service.IsUnitManagedByUserAsync(
            Id,
            managerId
        );

        if (!hasAccess)
            return Forbid();

        return Ok(new { message = "Access granted" });
    }
}