namespace BankSystem.Application.Reporting;

public sealed class ReportPayload
{
    public required string Cliente { get; init; }
    public required DateTime FechaInicio { get; init; }
    public required DateTime FechaFin { get; init; }
    public required List<ReportRow> Movimientos { get; init; } = new();
}
