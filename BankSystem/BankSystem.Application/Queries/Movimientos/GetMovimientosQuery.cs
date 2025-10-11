using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Queries.Movimientos;

public sealed class GetMovimientosQuery
{
    private readonly IMovimientoRepository _movRepo;

    public GetMovimientosQuery(IMovimientoRepository movRepo)
    {
        _movRepo = movRepo;
    }

    public async Task<Result<IEnumerable<MovimientoDto>>> ExecuteAsync(CancellationToken ct = default)
    {
        var movimientos = await _movRepo.GetAllAsync();

        var dtos = movimientos.Select(m => new MovimientoDto
        {
            MovimientoId = m.MovimientoId,
            Fecha = m.Fecha,
            TipoMovimiento = m.TipoMovimiento,
            Valor = m.Valor,
            Saldo = m.Saldo,
            CuentaId = m.CuentaId,
            ClienteNombre = m.Cuenta?.Cliente?.Persona?.Nombre ?? "(Sin nombre)",
            NumeroCuenta = m.Cuenta?.NumeroCuenta // <- si agregaste el campo al DTO
        });

        return Result<IEnumerable<MovimientoDto>>.Ok(dtos);
    }
}
