using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SweetShop.Application.DTOs.Ticket;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketController : ControllerBase
{
    private readonly ITicketService _service;
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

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

        var result = await _service.GetAllAsync(userId);

        return result.ToActionResult();
    }

    #endregion

    #region [ Create ]

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTicketDto dto)
    {
        var result = await _service.CreateAsync(CurrentUserId, dto);

        return result.ToActionResult();
    }

    #endregion

    #region [ Reply ]

    [HttpPut("{id}/reply")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reply(
        int id,
        [FromBody] ReplyTicketDto dto)
    {
        var result = await _service.ReplyAsync(
            id,
            CurrentUserId,
            dto);

        return result.ToActionResult();
    }

    #endregion
}
