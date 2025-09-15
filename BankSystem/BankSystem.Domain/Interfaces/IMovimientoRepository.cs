using BankSystem.Domain.Entities;

namespace BankSystem.Domain.Interfaces;

public interface IMovimientoRepository : IGenericRepository<Movimiento>
{
    Task<IEnumerable<Movimiento>> GetByCuentaIdAsync(int cuentaId);
}
