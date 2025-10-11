namespace BankSystem.Domain.ValueObjects;

/// <summary>
/// VO para manejar importes monetarios con operaciones seguras.
/// Normaliza a 2 decimales y evita errores comunes de precisión.
/// </summary>
public readonly record struct Dinero : IComparable<Dinero>, IComparable
{
    public decimal Valor { get; }

    private Dinero(decimal valor)
    {
        // Redondeo bancario por defecto. Ajusta si tu negocio requiere otro.
        Valor = Math.Round(valor, 2, MidpointRounding.ToEven);
    }

    public static Dinero Create(decimal valor) => new(valor);

    public Dinero Abs() => new(Math.Abs(Valor));

    // Operadores aritméticos
    public static Dinero operator +(Dinero a, Dinero b) => new(a.Valor + b.Valor);
    public static Dinero operator -(Dinero a, Dinero b) => new(a.Valor - b.Valor);
    public static Dinero operator *(Dinero a, decimal factor) => new(a.Valor * factor);
    public static Dinero operator /(Dinero a, decimal divisor)
    {
        if (divisor == 0) throw new DivideByZeroException();
        return new(a.Valor / divisor);
    }

    // Comparaciones
    public static bool operator >(Dinero a, Dinero b) => a.Valor > b.Valor;
    public static bool operator <(Dinero a, Dinero b) => a.Valor < b.Valor;
    public static bool operator >=(Dinero a, Dinero b) => a.Valor >= b.Valor;
    public static bool operator <=(Dinero a, Dinero b) => a.Valor <= b.Valor;

    public int CompareTo(Dinero other) => Valor.CompareTo(other.Valor);
    int IComparable.CompareTo(object? obj)
        => obj is Dinero d ? CompareTo(d) : throw new ArgumentException("Tipo incompatible.");

    public override string ToString() => Valor.ToString("0.00");

    // Conversión para interoperar con capas existentes
    public static implicit operator decimal(Dinero d) => d.Valor;
    public static explicit operator Dinero(decimal v) => Create(v);
}
