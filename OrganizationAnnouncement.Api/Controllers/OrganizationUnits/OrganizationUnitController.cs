using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Api.Controllers.OrganizationUnits.Requests;
using OrganizationAnnouncement.Application.OrganizationUnits.Commands.CreateOrganizationUnit;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetAllOrganizationUnits;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitById;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.CheckOrganizationUnitAccess;

namespace OrganizationAnnouncement.Api.Controllers.OrganizationUnits;

[ApiController]
[Route("api/[controller]")]
public class OrganizationUnitController : ControllerBase
{
    private readonly CreateOrganizationUnitCommandHandler _createHandler;
    private readonly GetAllOrganizationUnitsQueryHandler _getAllHandler;
    private readonly GetOrganizationUnitByIdQueryHandler _getByIdHandler;
    private readonly GetDescendantsOrganizationUnitsQueryHandler _getDescendantsHandler;
    private readonly GetOrganizationUnitsByManagerIdQueryHandler _getByManagerIdHandler;
    private readonly CheckOrganizationUnitAccessQueryHandler _checkAccessHandler;

    public OrganizationUnitController(
        CreateOrganizationUnitCommandHandler createHandler,
        GetAllOrganizationUnitsQueryHandler getAllHandler,
        GetOrganizationUnitByIdQueryHandler getByIdHandler,
        GetDescendantsOrganizationUnitsQueryHandler getDescendantsHandler,
        GetOrganizationUnitsByManagerIdQueryHandler getByManagerIdHandler,
        CheckOrganizationUnitAccessQueryHandler checkAccessHandler)
    {
        _createHandler = createHandler;
        _getAllHandler = getAllHandler;
        _getByIdHandler = getByIdHandler;
        _getDescendantsHandler = getDescendantsHandler;
        _getByManagerIdHandler = getByManagerIdHandler;
        _checkAccessHandler = checkAccessHandler;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _getAllHandler.HandleAsync(
            new GetAllOrganizationUnitsQuery());

        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var query = new GetOrganizationUnitByIdQuery
        {
            Id = id
        };

        var result = await _getByIdHandler.HandleAsync(query);

        return Ok(result);
    }

    [HttpGet("{parentId}/descendants")]
    [Authorize]
    public async Task<IActionResult> GetDescendantsAsync(int parentId)
    {
        var query = new GetDescendantsOrganizationUnitsQuery
        {
            ParentId = parentId
        };

        var result = await _getDescendantsHandler.HandleAsync(query);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync(
        CreateOrganizationUnitRequest request)
    {
        var result = await _createHandler.HandleAsync(request.ToCommand());

        return Ok(result);
    }

    [HttpGet("ByManagerId/{managerUserId}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetByManagerIdAsync(int managerUserId)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var authenticatedManagerId))
        {
            return Unauthorized();
        }

        if (managerUserId != authenticatedManagerId)
            return Forbid();

        var query = new GetOrganizationUnitsByManagerIdQuery
        {
            ManagerUserId = authenticatedManagerId
        };

        var result = await _getByManagerIdHandler.HandleAsync(query);

        return Ok(result);
    }

    [HttpGet("{Id}/check-access")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> CheckAccessAsync(int Id)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var managerId))
        {
            return Unauthorized();
        }

        var query = new CheckOrganizationUnitAccessQuery
        {
            OrganizationUnitId = Id,
            ManagerUserId = managerId
        };

        var hasAccess = await _checkAccessHandler.HandleAsync(query);

        if (!hasAccess)
            return Forbid();

        return Ok(new { message = "Access granted" });
    }
}
