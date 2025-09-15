using BankSystem.Application.DTOs;
using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Services;

public class MovimientoService : IMovimientoService
{
    private readonly IMovimientoRepository _repo;
    private readonly ICuentaRepository _cuentaRepo;

    public MovimientoService(IMovimientoRepository repo, ICuentaRepository cuentaRepo)
    {
        _repo = repo;
        _cuentaRepo = cuentaRepo;
    }

    public async Task<IEnumerable<MovimientoDto>> GetAllAsync()
    {
        var movimientos = await _repo.GetAllAsync();
        return movimientos.Select(m => new MovimientoDto
        {
            MovimientoId = m.MovimientoId,
            Fecha = m.Fecha,
            TipoMovimiento = m.TipoMovimiento,
            Valor = m.Valor,
            Saldo = m.Saldo,
            CuentaId = m.CuentaId,
            NumeroCuenta = m.Cuenta?.NumeroCuenta ?? "(Sin número)",
            ClienteNombre = m.Cuenta?.Cliente?.Persona?.Nombre ?? "(Sin nombre)" 
        });
    }

    public async Task<MovimientoDto?> GetByIdAsync(int id)
    {
        var mov = await _repo.GetByIdAsync(id);
        if (mov == null) return null;

        return new MovimientoDto
        {
            MovimientoId = mov.MovimientoId,
            Fecha = mov.Fecha,
            TipoMovimiento = mov.TipoMovimiento,
            Valor = mov.Valor,
            Saldo = mov.Saldo,
            CuentaId = mov.CuentaId,
            NumeroCuenta = mov.Cuenta?.NumeroCuenta ?? "(Sin número)",
            ClienteNombre = mov.Cuenta?.Cliente?.Persona?.Nombre ?? "(Sin nombre)" 
        };
    }

    public async Task<MovimientoDto> CreateAsync(MovimientoRequest request)
    {
        // Buscar cuenta ya sea por CuentaId o NumeroCuenta
        var cuenta = request.CuentaId.HasValue
            ? await _cuentaRepo.GetByIdAsync(request.CuentaId.Value)
            : await _cuentaRepo.GetByNumeroCuentaAsync(request.NumeroCuenta!);

        if (cuenta == null)
            throw new KeyNotFoundException("Cuenta no encontrada.");

        if (!cuenta.Estado)
            throw new InvalidOperationException("La cuenta está desactivada y no permite movimientos.");

        decimal nuevoSaldo = cuenta.SaldoInicial;

        if (request.TipoMovimiento == "Deposito")
            nuevoSaldo += request.Valor;
        else if (request.TipoMovimiento == "Retiro")
        {
            if (cuenta.SaldoInicial < request.Valor)
                throw new InvalidOperationException("Saldo insuficiente.");
            nuevoSaldo -= request.Valor;
        }

        cuenta.SaldoInicial = nuevoSaldo;
        await _cuentaRepo.UpdateAsync(cuenta);

        var mov = new Movimiento
        {
            CuentaId = cuenta.CuentaId,
            Fecha = DateTime.Now,
            TipoMovimiento = request.TipoMovimiento,
            Valor = request.Valor,
            Saldo = nuevoSaldo
        };

        var created = await _repo.AddAsync(mov);

        return new MovimientoDto
        {
            MovimientoId = created.MovimientoId,
            Fecha = created.Fecha,
            TipoMovimiento = created.TipoMovimiento,
            Valor = created.Valor,
            Saldo = created.Saldo,
            CuentaId = created.CuentaId,
            NumeroCuenta = cuenta.NumeroCuenta, 
            ClienteNombre = cuenta.Cliente?.Persona?.Nombre ?? "(Sin nombre)"
        };
    }

    public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
}
