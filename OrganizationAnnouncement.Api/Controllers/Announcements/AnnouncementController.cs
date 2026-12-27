using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Api.Controllers.Announcements.Requests;
using OrganizationAnnouncement.Application.Announcements.Queries.GetAllAnnouncements;
using OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementById;
using OrganizationAnnouncement.Application.Announcements.Commands.CreateAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.UpdateAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.DeleteAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.PublishAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.UnpublishAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;
using OrganizationAnnouncement.Application.Announcements.Queries.GetUnreadAnnouncementCount;

namespace OrganizationAnnouncement.Api.Controllers.Announcements;

[ApiController]
[Route("api/[controller]")]
public class AnnouncementController : ControllerBase
{
    private readonly GetAllAnnouncementsQueryHandler _getAllHandler;
    private readonly GetAnnouncementByIdQueryHandler _getByIdHandler;

    private readonly CreateAnnouncementCommandHandler _createHandler;
    private readonly UpdateAnnouncementCommandHandler _updateHandler;
    private readonly DeleteAnnouncementCommandHandler _deleteHandler;
    private readonly PublishAnnouncementCommandHandler _publishHandler;
    private readonly UnpublishAnnouncementCommandHandler _unpublishHandler;
    private readonly MarkAnnouncementAsReadCommandHandler _markAsReadHandler;
    private readonly GetUnreadAnnouncementCountQueryHandler _getUnreadCountHandler;

    public AnnouncementController(
        GetAllAnnouncementsQueryHandler getAllHandler,
        GetAnnouncementByIdQueryHandler getByIdHandler,
        CreateAnnouncementCommandHandler createHandler,
        UpdateAnnouncementCommandHandler updateHandler,
        DeleteAnnouncementCommandHandler deleteHandler,
        PublishAnnouncementCommandHandler publishHandler,
        UnpublishAnnouncementCommandHandler unpublishHandler,
        MarkAnnouncementAsReadCommandHandler markAsReadHandler,
        GetUnreadAnnouncementCountQueryHandler getUnreadCountHandler)
    {
        _getAllHandler = getAllHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _publishHandler = publishHandler;
        _unpublishHandler = unpublishHandler;
        _markAsReadHandler = markAsReadHandler;
        _getUnreadCountHandler = getUnreadCountHandler;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] GetAllAnnouncementsRequest request)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var query = request.ToQuery(userId, role);
        var result = await _getAllHandler.HandleAsync(query);

        return Ok(result);
    }

    [HttpGet("ById/{Id}")]
    [Authorize]
    public async Task<IActionResult> GetByIdAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var request = new GetAnnouncementByIdRequest();
        var query = request.ToQuery(Id, userId, role);
        var result = await _getByIdHandler.HandleAsync(query);

        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddAsync(
        [FromBody] CreateAnnouncementRequest request)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var command = request.ToCommand(userId, role);
        var result = await _createHandler.HandleAsync(command);

        return Ok(result);
    }

    [HttpPut("{Id}")]
    [Authorize]
    public async Task<IActionResult> UpdateAsync(
        int Id,
        [FromBody] UpdateAnnouncementRequest request)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var command = request.ToCommand(Id, userId, role);
        await _updateHandler.HandleAsync(command);

        return NoContent();
    }

    [HttpDelete("delete/{Id}")]
    [Authorize]
    public async Task<IActionResult> DeleteAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var request = new DeleteAnnouncementRequest();
        var command = request.ToCommand(Id, userId, role);

        await _deleteHandler.HandleAsync(command);

        return NoContent();
    }

    [HttpPut("{Id}/publish")]
    [Authorize]
    public async Task<IActionResult> PublishAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var request = new PublishAnnouncementRequest();
        var command = request.ToCommand(Id, userId, role);

        await _publishHandler.HandleAsync(command);

        return NoContent();
    }

    [HttpPut("{Id}/unpublish")]
    [Authorize]
    public async Task<IActionResult> UnpublishAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var request = new UnpublishAnnouncementRequest();
        var command = request.ToCommand(Id, userId, role);

        await _unpublishHandler.HandleAsync(command);

        return NoContent();
    }

    [HttpPut("{Id}/read")]
    [Authorize]
    public async Task<IActionResult> MarkAsReadAsync(int Id)
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var command = new MarkAnnouncementAsReadCommand
        {
            AnnouncementId = Id,
            UserId = userId,
            Role = role
        };

        await _markAsReadHandler.HandleAsync(command);

        return NoContent();
    }


    [HttpGet("unread-count")]
    [Authorize]
    public async Task<IActionResult> GetUnreadCountAsync()
    {
        var userValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(userValue, out var userId) ||
            string.IsNullOrEmpty(role))
            return Unauthorized();

        var query = new GetUnreadAnnouncementCountQuery
        {
            UserId = userId,
            Role = role
        };

        var result = await _getUnreadCountHandler.HandleAsync(query);

        return Ok(result);
    }

}