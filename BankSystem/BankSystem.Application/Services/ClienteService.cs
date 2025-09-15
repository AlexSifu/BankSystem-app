using BankSystem.Application.DTOs;
using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repo;

    public ClienteService(IClienteRepository repo) => _repo = repo;

    public async Task<IEnumerable<ClienteDto>> GetAllAsync()
    {
        var clientes = await _repo.GetAllAsync();
        return clientes.Select(c => new ClienteDto
        {
            ClienteId = c.ClienteId,
            Nombre = c.Persona?.Nombre ?? "",
            Genero = c.Persona?.Genero ?? "",
            Edad = c.Persona?.Edad ?? 0,
            Identificacion = c.Persona?.Identificacion ?? "",
            Direccion = c.Persona?.Direccion ?? "",
            Telefono = c.Persona?.Telefono ?? "",
            Estado = c.Estado
        });
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _repo.GetByIdAsync(id);
        if (cliente == null) return null;

        return new ClienteDto
        {
            ClienteId = cliente.ClienteId,
            Nombre = cliente.Persona?.Nombre ?? "",
            Genero = cliente.Persona?.Genero ?? "",
            Edad = cliente.Persona?.Edad ?? 0,
            Identificacion = cliente.Persona?.Identificacion ?? "",
            Direccion = cliente.Persona?.Direccion ?? "",
            Telefono = cliente.Persona?.Telefono ?? "",
            Estado = cliente.Estado
        };
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteRequest request)
    {
        var cliente = new Cliente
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
            Estado = request.Estado,
        };

        var created = await _repo.AddAsync(cliente);

        return new ClienteDto
        {
            ClienteId = created.ClienteId,
            Nombre = created.Persona?.Nombre ?? "",
            Genero = created.Persona?.Genero ?? "",
            Edad = created.Persona?.Edad ?? 0,
            Identificacion = created.Persona?.Identificacion ?? "",
            Direccion = created.Persona?.Direccion ?? "",
            Telefono = created.Persona?.Telefono ?? "",
            Estado = created.Estado
        };
    }

    public async Task UpdateAsync(int id, CreateClienteRequest request)
    {
        var cliente = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cliente no encontrado.");

        if (cliente.Persona != null)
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
    }

    public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
}
