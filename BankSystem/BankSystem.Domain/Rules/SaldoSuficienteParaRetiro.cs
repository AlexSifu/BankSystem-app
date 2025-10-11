using BankSystem.Domain.Abstractions;
using BankSystem.Domain.ValueObjects;

namespace BankSystem.Domain.Rules;

/// <summary>
/// Regla: saldo suficiente al retirar.
/// </summary>
public static class SaldoSuficienteParaRetiro
{
    public const string ErrorCode = "Saldo.Insuficiente";

    public static void Check(decimal saldoActual, decimal montoRetiro)
    {
        if (montoRetiro <= 0)
            throw DomainException.With("Movimiento.MontoInvalido", "El monto debe ser mayor a 0.");

        if (saldoActual < montoRetiro)
            throw DomainException.With(ErrorCode, "Saldo insuficiente para realizar el retiro.");
    }

    // Overload si adoptas VO Dinero
    public static void Check(Dinero saldoActual, Dinero montoRetiro)
    {
        if (montoRetiro.Valor <= 0)
            throw DomainException.With("Movimiento.MontoInvalido", "El monto debe ser mayor a 0.");

        if (saldoActual < montoRetiro)
            throw DomainException.With(ErrorCode, "Saldo insuficiente para realizar el retiro.");
    }
}
