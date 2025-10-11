using AutoMapper;
using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Cuentas;

public sealed class UpdateEstado
{
    private readonly ICuentaRepository _repo;
    private readonly IMapper _mapper;

    public UpdateEstado(ICuentaRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<Result<CuentaDto>> ExecuteAsync(int cuentaId, bool nuevoEstado, CancellationToken ct = default)
    {
        var cuenta = await _repo.GetByIdAsync(cuentaId);
        if (cuenta is null)
            return Result<CuentaDto>.Fail(Error.NotFound("Cuenta", cuentaId.ToString()));

        cuenta.Estado = nuevoEstado;
        await _repo.UpdateAsync(cuenta);

        var dto = _mapper.Map<CuentaDto>(cuenta);
        return Result<CuentaDto>.Ok(dto, "Estado de cuenta actualizado.");
    }
}
