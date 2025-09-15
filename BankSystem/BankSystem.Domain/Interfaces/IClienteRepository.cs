using BankSystem.Domain.Entities;

namespace BankSystem.Domain.Interfaces;

public interface IClienteRepository : IGenericRepository<Cliente>
{
    Task<Cliente?> GetByIdentificacionAsync(string identificacion);
}
