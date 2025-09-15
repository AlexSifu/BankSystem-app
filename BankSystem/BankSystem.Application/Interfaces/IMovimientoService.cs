using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Interfaces;

public interface IMovimientoService
{
    Task<IEnumerable<MovimientoDto>> GetAllAsync();
    Task<MovimientoDto?> GetByIdAsync(int id);
    Task<MovimientoDto> CreateAsync(MovimientoRequest request);
    Task DeleteAsync(int id);
}
