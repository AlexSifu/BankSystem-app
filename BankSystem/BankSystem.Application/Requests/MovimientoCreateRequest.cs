namespace BankSystem.Application.Requests
{
    public class MovimientoCreateRequest
    {
        // EXACTAMENTE uno de estos dos debe venir informado
        public int? CuentaId { get; set; }
        public string? NumeroCuenta { get; set; }

        // "Deposito" | "Retiro"
        public string TipoMovimiento { get; set; } = string.Empty;

        // > 0
        public decimal Valor { get; set; }
    }
}
