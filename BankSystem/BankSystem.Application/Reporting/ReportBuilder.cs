using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Reporting;

public sealed class ReportBuilder : IReportBuilder
{
    private readonly IClienteRepository _clienteRepo;
    private readonly ICuentaRepository _cuentaRepo;
    private readonly IMovimientoRepository _movRepo;

    private static readonly string[] Depositos = new[] { "Deposito", "Depósito" };

    public ReportBuilder(
        IClienteRepository clienteRepo,
        ICuentaRepository cuentaRepo,
        IMovimientoRepository movRepo)
    {
        _clienteRepo = clienteRepo;
        _cuentaRepo = cuentaRepo;
        _movRepo = movRepo;
    }

    public async Task<ReportPayload> BuildAsync(int clienteId, DateTime inicio, DateTime fin, CancellationToken ct = default)
    {
        var cliente = await _clienteRepo.GetByIdAsync(clienteId);
        if (cliente is null) throw new KeyNotFoundException("Cliente no encontrado.");

        var cuentas = (await _cuentaRepo.GetAllAsync()).Where(c => c.ClienteId == clienteId).ToList();

        var movimientos = (await _movRepo.GetAllAsync())
            .Where(m => m.Fecha.Date >= inicio.Date && m.Fecha.Date <= fin.Date
                        && cuentas.Any(c => c.CuentaId == m.CuentaId))
            .ToList();

        var filas = (from c in cuentas
                     from m in movimientos.Where(x => x.CuentaId == c.CuentaId)
                     let saldoInicial = Depositos.Contains(m.TipoMovimiento)
                                        ? m.Saldo - m.Valor   // antes del depósito
                                        : m.Saldo + m.Valor   // antes del retiro
                     select new ReportRow
                     {
                         Fecha = m.Fecha.ToString("dd/MM/yyyy"),
                         Cliente = cliente.Persona?.Nombre ?? "(Sin nombre)",
                         NumeroCuenta = c.NumeroCuenta,
                         Tipo = c.TipoCuenta,
                         SaldoInicial = saldoInicial,
                         Estado = c.Estado,
                         Movimiento = Depositos.Contains(m.TipoMovimiento) ? m.Valor : -m.Valor,
                         SaldoDisponible = m.Saldo,
                         TipoMovimiento = m.TipoMovimiento
                     })
                     .OrderBy(r => r.Fecha) // opcional
                     .ToList();

        return new ReportPayload
        {
            Cliente = cliente.Persona?.Nombre ?? "(Sin nombre)",
            FechaInicio = inicio,
            FechaFin = fin,
            Movimientos = filas
        };
    }
}
