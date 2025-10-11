namespace BankSystem.Application.Requests;

public sealed class UpdateEstadoCuentaRequest
{
    /// <summary>
    /// Estado de la cuenta. true = activa, false = inactiva.
    /// </summary>
    public bool Estado { get; set; }
}
