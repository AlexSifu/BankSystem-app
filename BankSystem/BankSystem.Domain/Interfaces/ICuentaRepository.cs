using BankSystem.Domain.Entities;

namespace BankSystem.Domain.Interfaces;

public interface ICuentaRepository : IGenericRepository<Cuenta>
{
    Task<Cuenta?> GetByNumeroCuentaAsync(string numeroCuenta);
}


