using MediatR;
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
    private readonly ISender _sender;

    public OrganizationUnitController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _sender.Send(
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

        var result = await _sender.Send(query);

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

        var result = await _sender.Send(query);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync(
        CreateOrganizationUnitRequest request)
    {
        var result = await _sender.Send(request.ToCommand());

        return Ok(result);
    }

    [HttpGet("ByManagerId/{managerUserId}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetByManagerIdAsync(int managerUserId)
    {
        var query = new GetOrganizationUnitsByManagerIdQuery
        {
            ManagerUserId = managerUserId
        };

        var result = await _sender.Send(query);

        return Ok(result);
    }

    [HttpGet("{Id}/check-access")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> CheckAccessAsync(int Id)
    {
        var query = new CheckOrganizationUnitAccessQuery
        {
            OrganizationUnitId = Id
        };

        var hasAccess = await _sender.Send(query);

        if (!hasAccess)
            return Forbid();

        return Ok(new { message = "Access granted" });
    }
}
