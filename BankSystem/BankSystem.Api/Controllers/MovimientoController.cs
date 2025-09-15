using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientosController : ControllerBase
{
    private readonly IMovimientoService _movimientoService;

    public MovimientosController(IMovimientoService movimientoService)
    {
        _movimientoService = movimientoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _movimientoService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var mov = await _movimientoService.GetByIdAsync(id);
        return mov == null ? NotFound() : Ok(mov);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MovimientoRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var movimiento = await _movimientoService.CreateAsync(request);
            return CreatedAtAction(nameof(Get), new { id = movimiento.MovimientoId }, movimiento);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _movimientoService.DeleteAsync(id);
        return NoContent();
    }
}
