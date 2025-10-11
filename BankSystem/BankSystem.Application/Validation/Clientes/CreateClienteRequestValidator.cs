using FluentValidation;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Validation.Clientes;

public sealed class CreateClienteRequestValidator : AbstractValidator<CreateClienteRequest>
{
    public CreateClienteRequestValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Genero).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Edad).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Identificacion).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Direccion).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Telefono).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Contrasena).NotEmpty().MinimumLength(4);
        RuleFor(x => x.Estado).NotNull();
    }
}
