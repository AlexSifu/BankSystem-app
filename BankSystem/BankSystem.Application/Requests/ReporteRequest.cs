namespace BankSystem.Application.Requests;

public class ReporteRequest
{
    public int ClienteId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public bool Pdf { get; set; } = false;
}
