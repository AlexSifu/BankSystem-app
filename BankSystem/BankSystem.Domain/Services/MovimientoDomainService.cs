using BankSystem.Domain.Abstractions;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Enums;
using BankSystem.Domain.Rules;

namespace BankSystem.Domain.Services;

/// <summary>
/// Orquestador de lógica pura para aplicar un movimiento sobre una cuenta.
/// No accede a BD ni a servicios externos: solo reglas + cálculo.
/// </summary>
public sealed class MovimientoDomainService
{
    public sealed class Outcome
    {
        public decimal SaldoAntes { get; init; }
        public decimal Monto { get; init; }
        public decimal SaldoDespues { get; init; }
        public MovimientoTipo Tipo { get; init; }
    }

    /// <summary>
    /// Aplica un movimiento y devuelve el saldo resultante.
    /// Lanza DomainException si alguna regla se incumple.
    /// </summary>
    public Outcome AplicarMovimiento(Cuenta cuenta, MovimientoTipo tipo, decimal monto)
    {
        if (cuenta is null) throw DomainException.With("Cuenta.Null", "Cuenta no puede ser nula.");
        if (monto <= 0) throw DomainException.With("Movimiento.MontoInvalido", "El monto debe ser mayor a 0.");

        // 1) Reglas de dominio
        CuentaDebeEstarActiva.Check(cuenta);
        TipoMovimientoDebeSerValido.Check(tipo);

        var saldoAntes = cuenta.SaldoInicial;
        var saldoDespues = saldoAntes;

        switch (tipo)
        {
            case MovimientoTipo.Deposito:
                saldoDespues = saldoAntes + monto;
                break;

            case MovimientoTipo.Retiro:
                SaldoSuficienteParaRetiro.Check(saldoAntes, monto);
                saldoDespues = saldoAntes - monto;
                break;

            default:
                throw DomainException.With(TipoMovimientoDebeSerValido.ErrorCode, "Tipo de movimiento inválido.");
        }

        return new Outcome
        {
            SaldoAntes = saldoAntes,
            Monto = monto,
            SaldoDespues = saldoDespues,
            Tipo = tipo
        };
    }
}
