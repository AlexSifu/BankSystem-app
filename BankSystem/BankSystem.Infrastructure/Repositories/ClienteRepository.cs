using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;
using BankSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.Repositories;

public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
{
    public ClienteRepository(BankDbContext context) : base(context) { }

    public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
    {
        return await _context.Clientes
            .Include(c => c.Persona)
            .FirstOrDefaultAsync(c => c.Persona!.Identificacion == identificacion);
    }

    public override async Task<IEnumerable<Cliente>> GetAllAsync()
    {
        return await _context.Clientes
            .Include(c => c.Persona)
            .ToListAsync();
    }

    public override async Task<Cliente?> GetByIdAsync(int id)
    {
        return await _context.Clientes
            .Include(c => c.Persona)
            .FirstOrDefaultAsync(c => c.ClienteId == id);
    }
}
