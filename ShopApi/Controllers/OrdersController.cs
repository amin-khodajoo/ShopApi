using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs.Order;
using ShopApi.Interfaces;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole("admin");

    #region [ Ctor ]
    public OrdersController(IOrderService service)
    {
        _service = service;
    }
    #endregion

    #region [ GetAll ]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (IsAdmin)
            return Ok(await _service.GetAllAsync());

        return Ok(await _service.GetMyOrdersAsync(CurrentUserId));
    }
    #endregion
    
    #region [ GetById ]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _service.GetByIdAsync(
            id,
            CurrentUserId,
            IsAdmin);

        if (order == null)
            return NotFound();

        return Ok(order);
    }
    #endregion

    #region [ Create ]
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        try
        {
            var order = await _service.CreateAsync(CurrentUserId,dto);

            return CreatedAtAction(nameof(GetById),new { id = order.Id },order);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    #endregion

    #region [ Cancel ]
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _service.CancelAsync(
                id,
                CurrentUserId,
                IsAdmin);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    #endregion
}