using System.Data;
using BankSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BankSystem.Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly BankDbContext _context;
    private IDbContextTransaction? _tx;

    public UnitOfWork(BankDbContext context) => _context = context;

    public async Task BeginTransactionAsync(
        IsolationLevel isolation = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
    {
        if (_tx != null) return;
        _tx = await _context.Database.BeginTransactionAsync(isolation, ct);
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_tx == null) return;
        await _context.SaveChangesAsync(ct);
        await _tx.CommitAsync(ct);
        await _tx.DisposeAsync();
        _tx = null;
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_tx == null) return;
        await _tx.RollbackAsync(ct);
        await _tx.DisposeAsync();
        _tx = null;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken ct = default)
    {
        await BeginTransactionAsync(ct: ct);
        try
        {
            await action(ct);
            await CommitAsync(ct);
        }
        catch
        {
            await RollbackAsync(ct);
            throw;
        }
    }

    public void Dispose()
    {
        _tx?.Dispose();
        _context.Dispose();
    }
}
