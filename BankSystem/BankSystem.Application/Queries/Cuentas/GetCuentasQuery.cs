using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Queries.Cuentas;

public sealed class GetCuentasQuery
{
    private readonly ICuentaRepository _repo;

    public GetCuentasQuery(ICuentaRepository repo)
    {
        _repo = repo;
    }

    public async Task<Result<IEnumerable<CuentaDto>>> ExecuteAsync(CancellationToken ct = default)
    {
        var cuentas = await _repo.GetAllAsync();

        var dtos = cuentas.Select(c => new CuentaDto
        {
            CuentaId = c.CuentaId,
            NumeroCuenta = c.NumeroCuenta,
            TipoCuenta = c.TipoCuenta,
            SaldoInicial = c.SaldoInicial,
            Estado = c.Estado,
            ClienteId = c.ClienteId,
            ClienteNombre = c.Cliente?.Persona?.Nombre ?? "(Sin nombre)"
        });

        return Result<IEnumerable<CuentaDto>>.Ok(dtos);
    }
}
