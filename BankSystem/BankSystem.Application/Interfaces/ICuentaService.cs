using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Interfaces;

public interface ICuentaService
{
    Task<IEnumerable<CuentaDto>> GetAllAsync();
    Task<CuentaDto?> GetByIdAsync(int id);
    Task<CuentaDto> CreateAsync(CreateCuentaRequest request);
    Task UpdateAsync(int id, CreateCuentaRequest request);
    Task DeleteAsync(int id);
    Task<CuentaDto?> GetByNumeroCuentaAsync(string numeroCuenta);

}
