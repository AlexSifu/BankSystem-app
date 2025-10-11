using FluentValidation;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Validation.Movimientos
{
    public class MovimientoCreateValidator : AbstractValidator<MovimientoCreateRequest>
    {
        public MovimientoCreateValidator()
        {
            RuleFor(x => x.Valor)
                .GreaterThan(0).WithMessage("El valor debe ser mayor a 0.");

            RuleFor(x => x.TipoMovimiento)
                .NotEmpty().WithMessage("TipoMovimiento es requerido.")
                .Must(t =>
                    string.Equals(t, "Deposito", System.StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(t, "Retiro", System.StringComparison.OrdinalIgnoreCase))
                .WithMessage("TipoMovimiento inválido. Use 'Deposito' o 'Retiro'.");

            // Regla XOR: EXACTAMENTE uno entre CuentaId y NumeroCuenta
            RuleFor(x => x)
                .Must(x => (x.CuentaId.HasValue && string.IsNullOrWhiteSpace(x.NumeroCuenta)) ||
                           (!x.CuentaId.HasValue && !string.IsNullOrWhiteSpace(x.NumeroCuenta)))
                .WithMessage("Debe enviar SOLO uno: CuentaId o NumeroCuenta.");
        }
    }
}
