using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Queries.Clientes;

public sealed class GetClientesQuery
{
    private readonly IClienteRepository _repo;

    public GetClientesQuery(IClienteRepository repo)
    {
        _repo = repo;
    }

    public async Task<Result<IEnumerable<ClienteDto>>> ExecuteAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync();

        var dtos = list.Select(c => new ClienteDto
        {
            ClienteId = c.ClienteId,
            Nombre = c.Persona?.Nombre ?? string.Empty,
            Genero = c.Persona?.Genero ?? string.Empty,
            Edad = c.Persona?.Edad ?? 0,
            Identificacion = c.Persona?.Identificacion ?? string.Empty,
            Direccion = c.Persona?.Direccion ?? string.Empty,
            Telefono = c.Persona?.Telefono ?? string.Empty,
            Estado = c.Estado
        });

        return Result<IEnumerable<ClienteDto>>.Ok(dtos);
    }
}
