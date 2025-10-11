namespace BankSystem.Domain.ValueObjects;

/// <summary>
/// VO para el número de cuenta. Inmutable y validado.
/// En BD lo guardas como NVARCHAR(20).
/// Reglas: 6–20 dígitos numéricos.
/// </summary>
public readonly record struct NumeroCuenta
{
    public string Value { get; }

    private NumeroCuenta(string value) => Value = value;

    public static NumeroCuenta Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("El número de cuenta es requerido.", nameof(value));

        var trimmed = value.Trim();

        if (trimmed.Length < 6 || trimmed.Length > 20)
            throw new ArgumentOutOfRangeException(nameof(value), "El número de cuenta debe tener entre 6 y 20 caracteres.");

        if (!trimmed.All(char.IsDigit))
            throw new ArgumentException("El número de cuenta debe contener solo dígitos.", nameof(value));

        return new NumeroCuenta(trimmed);
    }

    public override string ToString() => Value;

    // Azúcar sintáctico para mapear fácilmente en entidades/DTOs
    public static implicit operator string(NumeroCuenta numero) => numero.Value;
    public static explicit operator NumeroCuenta(string value) => Create(value);
}
