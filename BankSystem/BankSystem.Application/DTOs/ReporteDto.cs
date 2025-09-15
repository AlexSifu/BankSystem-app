namespace BankSystem.Application.DTOs;

public class ReporteDto
{
    public string Cliente { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    public IEnumerable<CuentaReporteDto> Cuentas { get; set; } = new List<CuentaReporteDto>();
}

public class CuentaReporteDto
{
    public int CuentaId { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
    public string TipoCuenta { get; set; } = string.Empty;
    public decimal SaldoInicial { get; set; }
    public IEnumerable<MovimientoDto> Movimientos { get; set; } = new List<MovimientoDto>();
}
