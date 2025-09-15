using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _reporteService;

    public ReportesController(IReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    [HttpGet]
    public async Task<IActionResult> Generar([FromQuery] ReporteRequest request)
    {
        var reporte = await _reporteService.GenerarReporte(
            request.ClienteId,
            request.FechaInicio,
            request.FechaFin,
            request.Pdf);

        return Ok(reporte);
    }
}
