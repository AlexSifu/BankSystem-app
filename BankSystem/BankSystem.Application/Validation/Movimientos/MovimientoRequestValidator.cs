using FluentValidation;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Validation.Movimientos;

public sealed class MovimientoRequestValidator : AbstractValidator<MovimientoRequest>
{
    private static readonly string[] TiposValidos = new[] { "Deposito", "Depósito", "Retiro" };

    public MovimientoRequestValidator()
    {
        // Reglas exclusivas: o viene CuentaId o NumeroCuenta (uno de los dos)
        RuleFor(x => new { x.CuentaId, x.NumeroCuenta })
            .Must(x => x.CuentaId.HasValue ^ !string.IsNullOrWhiteSpace(x.NumeroCuenta))
            .WithMessage("Debe especificar CuentaId o NumeroCuenta, pero no ambos.");

        RuleFor(x => x.TipoMovimiento)
            .NotEmpty()
            .Must(t => TiposValidos.Contains(t))
            .WithMessage("TipoMovimiento debe ser 'Deposito'/'Depósito' o 'Retiro'.");

        RuleFor(x => x.Valor).GreaterThan(0);
    }
}
