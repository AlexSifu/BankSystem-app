using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Queries.Cuentas;

public sealed class GetCuentaByNumeroQuery
{
    private readonly ICuentaRepository _repo;

    public GetCuentaByNumeroQuery(ICuentaRepository repo)
    {
        _repo = repo;
    }

    public async Task<Result<CuentaDto>> ExecuteAsync(string numeroCuenta, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(numeroCuenta))
            return Result<CuentaDto>.Fail(Error.Validation(nameof(numeroCuenta), "Número de cuenta requerido."));

        var cuenta = await _repo.GetByNumeroCuentaAsync(numeroCuenta);
        if (cuenta is null)
            return Result<CuentaDto>.Fail(Error.NotFound("Cuenta", numeroCuenta));

        var dto = new CuentaDto
        {
            CuentaId = cuenta.CuentaId,
            NumeroCuenta = cuenta.NumeroCuenta,
            TipoCuenta = cuenta.TipoCuenta,
            SaldoInicial = cuenta.SaldoInicial,
            Estado = cuenta.Estado,
            ClienteId = cuenta.ClienteId,
            ClienteNombre = cuenta.Cliente?.Persona?.Nombre ?? "(Sin nombre)"
        };

        return Result<CuentaDto>.Ok(dto);
    }
}
