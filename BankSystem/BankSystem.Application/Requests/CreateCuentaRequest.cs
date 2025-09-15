namespace BankSystem.Application.Requests;

public class CreateCuentaRequest
{
    public int ClienteId { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
    public string TipoCuenta { get; set; } = string.Empty; // "Ahorros" | "Corriente"
    public decimal SaldoInicial { get; set; }
    public bool Estado { get; set; }=true;
}
