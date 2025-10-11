using BankSystem.Application.Common;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Cuentas;

public sealed class Delete
{
    private readonly ICuentaRepository _repo;

    public Delete(ICuentaRepository repo) => _repo = repo;

    public async Task<Result> ExecuteAsync(int id, CancellationToken ct = default)
    {
        await _repo.DeleteAsync(id);
        return Result.Ok("Cuenta eliminada.");
    }
}
