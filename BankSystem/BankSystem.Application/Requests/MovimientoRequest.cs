namespace BankSystem.Application.Requests;

public class MovimientoRequest
{
    public int? CuentaId { get; set; }      
    public string? NumeroCuenta { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty; // "Deposito" | "Retiro"
    public decimal Valor { get; set; }
}
