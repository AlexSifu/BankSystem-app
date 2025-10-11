using AutoMapper;
using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Cuentas;

public sealed class Create
{
    private readonly ICuentaRepository _repo;
    private readonly IMapper _mapper;

    public Create(ICuentaRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<Result<CuentaDto>> ExecuteAsync(CreateCuentaRequest request, CancellationToken ct = default)
    {
        var entity = new Cuenta
        {
            ClienteId = request.ClienteId,
            NumeroCuenta = request.NumeroCuenta,
            TipoCuenta = request.TipoCuenta,
            SaldoInicial = request.SaldoInicial,
            Estado = true
        };

        var created = await _repo.AddAsync(entity);
        var dto = _mapper.Map<CuentaDto>(created);
        return Result<CuentaDto>.Ok(dto, "Cuenta creada.");
    }
}
