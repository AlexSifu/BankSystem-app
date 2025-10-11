using AutoMapper;
using BankSystem.Application.Common;
using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Clientes;

public sealed class Create
{
    private readonly IClienteRepository _repo;
    private readonly IMapper _mapper;

    public Create(IClienteRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<Result<ClienteDto>> ExecuteAsync(CreateClienteRequest request, CancellationToken ct = default)
    {
        // (Opcional) Validaciones de negocio simples aquí

        var entity = new Cliente
        {
            Persona = new Persona
            {
                Nombre = request.Nombre,
                Genero = request.Genero,
                Edad = request.Edad,
                Identificacion = request.Identificacion,
                Direccion = request.Direccion,
                Telefono = request.Telefono
            },
            Contrasena = request.Contrasena,
            Estado = request.Estado
        };

        var created = await _repo.AddAsync(entity);
        var dto = _mapper.Map<ClienteDto>(created);
        return Result<ClienteDto>.Ok(dto, "Cliente creado.");
    }
}
