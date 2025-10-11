using BankSystem.Application.Common;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Commands.Clientes;

public sealed class Delete
{
    private readonly IClienteRepository _repo;

    public Delete(IClienteRepository repo) => _repo = repo;

    public async Task<Result> ExecuteAsync(int id, CancellationToken ct = default)
    {
        await _repo.DeleteAsync(id);
        return Result.Ok("Cliente eliminado.");
    }
}
