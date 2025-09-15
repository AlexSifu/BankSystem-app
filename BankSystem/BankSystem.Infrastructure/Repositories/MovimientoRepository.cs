using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;
using BankSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.Repositories;

public class MovimientoRepository : GenericRepository<Movimiento>, IMovimientoRepository
{
    public MovimientoRepository(BankDbContext context) : base(context) { }

    public async Task<IEnumerable<Movimiento>> GetByCuentaIdAsync(int cuentaId)
    {
        return await _context.Movimientos
            .Where(m => m.CuentaId == cuentaId)
            .ToListAsync();
    }
    public override async Task<IEnumerable<Movimiento>> GetAllAsync()
    {
        return await _context.Movimientos
            .Include(m => m.Cuenta)
            .ThenInclude(c => c.Cliente)
            .ThenInclude(cl => cl.Persona)
            .ToListAsync();
    }

    public override async Task<Movimiento?> GetByIdAsync(int id)
    {
        return await _context.Movimientos
            .Include(m => m.Cuenta)
            .ThenInclude(c => c.Cliente)
            .ThenInclude(cl => cl.Persona)
            .FirstOrDefaultAsync(m => m.MovimientoId == id);
    }
}
