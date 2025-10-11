using FluentValidation;

namespace BankSystem.Application.Validation.Cuentas;

public sealed class UpdateEstadoCuentaValidator : AbstractValidator<(int cuentaId, bool estado)>
{
    public UpdateEstadoCuentaValidator()
    {
        RuleFor(x => x.cuentaId).GreaterThan(0);
        // estado es boolean; 
    }
}
