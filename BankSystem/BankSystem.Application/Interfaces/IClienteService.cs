using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Interfaces;

public interface IClienteService
{
    Task<IEnumerable<ClienteDto>> GetAllAsync();
    Task<ClienteDto?> GetByIdAsync(int id);
    Task<ClienteDto> CreateAsync(CreateClienteRequest request);
    Task UpdateAsync(int id, CreateClienteRequest request);
    Task DeleteAsync(int id);
}
