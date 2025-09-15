using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuentasController : ControllerBase
{
    private readonly ICuentaService _cuentaService;

    public CuentasController(ICuentaService cuentaService)
    {
        _cuentaService = cuentaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _cuentaService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var cuenta = await _cuentaService.GetByIdAsync(id);
        return cuenta == null ? NotFound() : Ok(cuenta);
    }

    [HttpGet("por-numero/{numeroCuenta}")]
    public async Task<IActionResult> GetByNumeroCuenta(string numeroCuenta)
    {
        var cuenta = await _cuentaService.GetByNumeroCuentaAsync(numeroCuenta);
        return cuenta == null ? NotFound("Cuenta no encontrada.") : Ok(cuenta);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCuentaRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var cuenta = await _cuentaService.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = cuenta.CuentaId }, cuenta);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCuentaRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _cuentaService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _cuentaService.DeleteAsync(id);
        return NoContent();
    }
}
