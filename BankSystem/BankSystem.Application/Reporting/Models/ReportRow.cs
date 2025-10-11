namespace BankSystem.Application.Reporting;

public sealed class ReportRow
{
    public required string Fecha { get; init; }                // "dd/MM/yyyy"
    public required string Cliente { get; init; }
    public required string NumeroCuenta { get; init; }
    public required string Tipo { get; init; }                 // Ahorros/Corriente
    public required decimal SaldoInicial { get; init; }
    public required bool Estado { get; init; }
    public required decimal Movimiento { get; init; }          // signo +/-
    public required decimal SaldoDisponible { get; init; }
    public required string TipoMovimiento { get; init; }       // Deposito/Retiro
}
