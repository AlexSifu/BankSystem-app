using AutoMapper;
using BankSystem.Application.Common;
using BankSystem.Application.Common.Mapping;
using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;
using BankSystem.Application.Common; // Constants
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Movimientos;

public sealed class CreateMovimientoById
{
    private readonly IMovimientoRepository _movRepo;
    private readonly ICuentaRepository _ctaRepo;
    private readonly IMapper _mapper;

    public CreateMovimientoById(IMovimientoRepository movRepo, ICuentaRepository ctaRepo, IMapper mapper)
    {
        _movRepo = movRepo;
        _ctaRepo = ctaRepo;
        _mapper = mapper;
    }

    public async Task<Result<MovimientoDto>> ExecuteAsync(MovimientoRequest request, CancellationToken ct = default)

    {
        if (!request.CuentaId.HasValue)
            return Result<MovimientoDto>.Fail(Error.Validation(nameof(request.CuentaId), "CuentaId es requerido."));

        var cuenta = await _ctaRepo.GetByIdAsync(request.CuentaId.Value);
        if (cuenta is null)
            return Result<MovimientoDto>.Fail(Error.NotFound("Cuenta", request.CuentaId.Value.ToString()));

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
