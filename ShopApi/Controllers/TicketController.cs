using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs.Ticket;
using ShopApi.Services.Interfaces;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketController : ControllerBase
{
    private readonly ITicketService _service;
    private int CurrentUserId =>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    #region [ Ctor ]
    public TicketController(ITicketService service)
    {
        _service = service;
    }
    #endregion

    #region [ GetAll ]

    /// <summary>
    /// Get all tickets for the admin and get user's tickets for the users
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        bool isAdmin = User.IsInRole("Admin");

        int? userId = isAdmin ? null : CurrentUserId;

        return Ok(await _service.GetAllAsync(userId));
    }

    #endregion

    #region [ Create ]

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTicketDto dto)
    {
        var result = await _service.CreateAsync(CurrentUserId, dto);

        return CreatedAtAction(
            nameof(GetAll),
            new { id = result.Id },
            result);
    }

    #endregion

    #region [ Reply ]

    [HttpPut("{id}/reply")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reply(
        int id,
        [FromBody] ReplyTicketDto dto)
    {
        try
        {
            var result = await _service.ReplyAsync(
                id,
                CurrentUserId,
                dto);

            if (result == null)
                return NotFound("Ticket not found.");

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    #endregion
}