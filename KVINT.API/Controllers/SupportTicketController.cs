using System.Security.Claims;
using KVINT.Core.DTOs.Support;
using KVINT.Core.Enums;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SupportTicketController : ControllerBase
{
    private readonly ISupportTicketService _supportTicketService;

    public SupportTicketController(ISupportTicketService supportTicketService)
    {
        _supportTicketService = supportTicketService;
    }

    private int GetCustomerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetUserName() =>
        User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

    private string GetUserRole() =>
        User.IsInRole("Admin") ? "Admin" : "Customer";

    // GET: api/supportticket/my
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetMine()
    {
        var tickets = await _supportTicketService.GetByCustomerIdAsync(GetCustomerId());
        return Ok(tickets);
    }

    // GET: api/supportticket (admin)
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<SupportTicketDto>>> GetAll([FromQuery] TicketStatus? status = null)
    {
        var tickets = await _supportTicketService.GetAllAsync(status);
        return Ok(tickets);
    }

    // GET: api/supportticket/5
    [HttpGet("{id}")]
    public async Task<ActionResult<SupportTicketDto>> GetById(int id)
    {
        var ticket = await _supportTicketService.GetWithMessagesAsync(id);
        return ticket != null ? Ok(ticket) : NotFound();
    }

    // POST: api/supportticket
    [HttpPost]
    public async Task<ActionResult<SupportTicketDto>> Create([FromBody] CreateSupportTicketDto dto)
    {
        var created = await _supportTicketService.CreateAsync(GetCustomerId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // POST: api/supportticket/5/messages
    [HttpPost("{id}/messages")]
    public async Task<ActionResult<SupportMessageDto>> AddMessage(int id, [FromBody] CreateSupportMessageDto dto)
    {
        var message = await _supportTicketService.AddMessageAsync(
            id, GetCustomerId(), GetUserRole(), GetUserName(), dto);
        return Ok(message);
    }

    // PATCH: api/supportticket/5/close
    [HttpPatch("{id}/close")]
    public async Task<IActionResult> Close(int id, [FromBody] CloseTicketRequest? request = null)
    {
        var success = await _supportTicketService.CloseAsync(id, request?.SatisfactionRating, request?.Comment);
        return success ? Ok(new { success = true }) : NotFound();
    }

    // PATCH: api/supportticket/5/status (admin)
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusRequest request)
    {
        var success = await _supportTicketService.UpdateStatusAsync(id, request.Status);
        return success ? Ok(new { success = true }) : NotFound();
    }
}

public class CloseTicketRequest
{
    public int? SatisfactionRating { get; set; }
    public string? Comment { get; set; }
}

public class UpdateTicketStatusRequest
{
    public TicketStatus Status { get; set; }
}
