using BankSystem.Domain.Abstractions;
using BankSystem.Domain.Entities;

namespace BankSystem.Domain.Rules;

/// <summary>
/// Regla: la cuenta debe estar activa para operar.
/// </summary>
public static class CuentaDebeEstarActiva
{
    public const string ErrorCode = "Cuenta.Inactiva";

    public static void Check(Cuenta cuenta)
    {
        if (cuenta is null)
            throw DomainException.With("Cuenta.NoExiste", "La cuenta no existe.");

        if (!cuenta.Estado)
            throw DomainException.With(ErrorCode, "La cuenta está desactivada y no permite movimientos.");
    }
}
