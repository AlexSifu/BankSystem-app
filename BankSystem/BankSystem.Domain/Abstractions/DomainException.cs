namespace BankSystem.Domain.Abstractions;

/// <summary>
/// Excepción semántica de dominio. Úsala para reglas incumplidas.
/// </summary>
public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string code, string message) : base(message)
        => Code = code;

    public static DomainException With(string code, string message)
        => new(code, message);
}
