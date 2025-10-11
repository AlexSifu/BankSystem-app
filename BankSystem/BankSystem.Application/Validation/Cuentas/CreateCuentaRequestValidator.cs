using FluentValidation;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Validation.Cuentas;

public sealed class CreateCuentaRequestValidator : AbstractValidator<CreateCuentaRequest>
{
    private static readonly string[] TiposValidos = new[] { "Ahorros", "Corriente" };

    public CreateCuentaRequestValidator()
    {
        RuleFor(x => x.ClienteId).GreaterThan(0);
        RuleFor(x => x.NumeroCuenta).NotEmpty().MaximumLength(20);
        RuleFor(x => x.TipoCuenta)
            .NotEmpty()
            .Must(t => TiposValidos.Contains(t))
            .WithMessage("TipoCuenta debe ser 'Ahorros' o 'Corriente'.");
        RuleFor(x => x.SaldoInicial).GreaterThanOrEqualTo(0);
    }
}
