using AutoMapper;
using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Clientes;

public sealed class Update
{
    private readonly IClienteRepository _repo;
    private readonly IMapper _mapper;

    public Update(IClienteRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<Result<ClienteDto>> ExecuteAsync(int id, CreateClienteRequest request, CancellationToken ct = default)
    {
        var cliente = await _repo.GetByIdAsync(id);
        if (cliente is null)
            return Result<ClienteDto>.Fail(Error.NotFound("Cliente", id.ToString()));

        if (cliente.Persona is not null)
        {
            cliente.Persona.Nombre = request.Nombre;
            cliente.Persona.Genero = request.Genero;
            cliente.Persona.Edad = request.Edad;
            cliente.Persona.Identificacion = request.Identificacion;
            cliente.Persona.Direccion = request.Direccion;
            cliente.Persona.Telefono = request.Telefono;
        }

        cliente.Contrasena = request.Contrasena;
        cliente.Estado = request.Estado;

        await _repo.UpdateAsync(cliente);

        var dto = _mapper.Map<ClienteDto>(cliente);
        return Result<ClienteDto>.Ok(dto, "Cliente actualizado.");
    }
}
