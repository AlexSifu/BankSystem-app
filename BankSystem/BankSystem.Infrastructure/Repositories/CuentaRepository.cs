using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;
using BankSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.Repositories;

public class CuentaRepository : GenericRepository<Cuenta>, ICuentaRepository
{
    public CuentaRepository(BankDbContext context) : base(context) { }

    public async Task<Cuenta?> GetByNumeroCuentaAsync(string numeroCuenta)
    {
        return await _context.Cuentas
            .Include(c => c.Cliente)
            .ThenInclude(cl => cl.Persona)
            .FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);
    }

    public override async Task<IEnumerable<Cuenta>> GetAllAsync()
    {
        return await _context.Cuentas
            .Include(c => c.Cliente)
            .ThenInclude(cl => cl.Persona)
            .ToListAsync();
    }

    public override async Task<Cuenta?> GetByIdAsync(int id)
    {
        return await _context.Cuentas
            .Include(c => c.Cliente)
            .ThenInclude(cl => cl.Persona)
            .FirstOrDefaultAsync(c => c.CuentaId == id);
    }
}
