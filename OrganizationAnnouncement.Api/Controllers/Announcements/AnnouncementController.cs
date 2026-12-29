using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrganizationAnnouncement.Api.Controllers.Announcements.Requests;
using OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;
using OrganizationAnnouncement.Application.Announcements.Queries.GetUnreadAnnouncementCount;

namespace OrganizationAnnouncement.Api.Controllers.Announcements;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnnouncementController : ControllerBase
{
    private readonly ISender _sender;

    public AnnouncementController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] GetAllAnnouncementsRequest request)
    {
        var result = await _sender.Send(request.ToQuery());
        return Ok(result);
    }

    [HttpGet("ById/{Id}")]
    public async Task<IActionResult> GetByIdAsync(int Id)
    {
        var request = new GetAnnouncementByIdRequest();
        var result = await _sender.Send(request.ToQuery(Id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync(
        [FromBody] CreateAnnouncementRequest request)
    {
        var result = await _sender.Send(request.ToCommand());
        return Ok(result);
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateAsync(
        int Id,
        [FromBody] UpdateAnnouncementRequest request)
    {
        await _sender.Send(request.ToCommand(Id));
        return NoContent();
    }

    [HttpDelete("delete/{Id}")]
    public async Task<IActionResult> DeleteAsync(int Id)
    {
        var request = new DeleteAnnouncementRequest();
        await _sender.Send(request.ToCommand(Id));
        return NoContent();
    }

    [HttpPut("{Id}/publish")]
    public async Task<IActionResult> PublishAsync(int Id)
    {
        var request = new PublishAnnouncementRequest();
        await _sender.Send(request.ToCommand(Id));
        return NoContent();
    }

    [HttpPut("{Id}/unpublish")]
    public async Task<IActionResult> UnpublishAsync(int Id)
    {
        var request = new UnpublishAnnouncementRequest();
        await _sender.Send(request.ToCommand(Id));
        return NoContent();
    }

    [HttpPut("{Id}/read")]
    public async Task<IActionResult> MarkAsReadAsync(int Id)
    {
        await _sender.Send(new MarkAnnouncementAsReadCommand
        {
            AnnouncementId = Id
        });

        return NoContent();
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCountAsync()
    {
        var result = await _sender.Send(
            new GetUnreadAnnouncementCountQuery());

        return Ok(result);
    }
}
