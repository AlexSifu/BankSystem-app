namespace BankSystem.Domain.ValueObjects;

/// <summary>
/// VO para un rango de fechas de reportes.
/// Normaliza a fecha (sin hora) y garantiza Inicio <= Fin.
/// </summary>
public readonly record struct RangoFechas
{
    public DateTime Inicio { get; }
    public DateTime Fin { get; }

    private RangoFechas(DateTime inicio, DateTime fin)
    {
        Inicio = inicio.Date;
        Fin = fin.Date;

        if (Inicio > Fin)
            throw new ArgumentException("La fecha de inicio no puede ser mayor a la fecha fin.");
    }

    public static RangoFechas Create(DateTime inicio, DateTime fin) => new(inicio, fin);

    public bool Contiene(DateTime fecha) => fecha.Date >= Inicio && fecha.Date <= Fin;

    public bool SeSolapaCon(RangoFechas otro) =>
        !(Fin < otro.Inicio || Inicio > otro.Fin);

    public override string ToString() => $"{Inicio:yyyy-MM-dd}..{Fin:yyyy-MM-dd}";
}
