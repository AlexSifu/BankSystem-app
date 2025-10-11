using AutoMapper;
using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Movimientos;

public sealed class CreateMovimientoByNumero
{
    private readonly IMovimientoRepository _movRepo;
    private readonly ICuentaRepository _ctaRepo;
    private readonly IMapper _mapper;

    public CreateMovimientoByNumero(IMovimientoRepository movRepo, ICuentaRepository ctaRepo, IMapper mapper)
    {
        _movRepo = movRepo;
        _ctaRepo = ctaRepo;
        _mapper = mapper;
    }

    public async Task<Result<MovimientoDto>> ExecuteAsync(MovimientoRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.NumeroCuenta))
            return Result<MovimientoDto>.Fail(Error.Validation(nameof(request.NumeroCuenta), "Número de cuenta es requerido."));

        var cuenta = await _ctaRepo.GetByNumeroCuentaAsync(request.NumeroCuenta);
        if (cuenta is null)
            return Result<MovimientoDto>.Fail(Error.NotFound("Cuenta", request.NumeroCuenta));

        if (!cuenta.Estado)
            return Result<MovimientoDto>.Fail(Error.Inactive("La cuenta"));

        decimal nuevoSaldo = cuenta.SaldoInicial;

        if (request.TipoMovimiento == Constants.Movimientos.Deposito)
        {
            nuevoSaldo += request.Valor;
        }
        else if (request.TipoMovimiento == Constants.Movimientos.Retiro)
        {
            if (cuenta.SaldoInicial < request.Valor)
                return Result<MovimientoDto>.Fail(Error.Conflict("Saldo.Insuficiente", "Saldo insuficiente."));

            nuevoSaldo -= request.Valor;
        }
        else
        {
            return Result<MovimientoDto>.Fail(Error.Validation(nameof(request.TipoMovimiento), "Tipo de movimiento inválido."));
        }

        cuenta.SaldoInicial = nuevoSaldo;
        await _ctaRepo.UpdateAsync(cuenta);

        var mov = new Movimiento
        {
            CuentaId = cuenta.CuentaId,
            Fecha = DateTime.Now,
            TipoMovimiento = request.TipoMovimiento,
            Valor = request.Valor,
            Saldo = nuevoSaldo
        };

        var created = await _movRepo.AddAsync(mov);
        var dto = _mapper.Map<MovimientoDto>(created);
        return Result<MovimientoDto>.Ok(dto, "Movimiento registrado.");
    }
}
