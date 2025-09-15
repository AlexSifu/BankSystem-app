using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using BankSystem.Application.Interfaces;

namespace BankSystem.Application.Services;

public class ReporteService : IReporteService
{
    private readonly IClienteRepository _repoCliente;
    private readonly ICuentaRepository _repoCuenta;
    private readonly IMovimientoRepository _repoMov;

    public ReporteService(
        IClienteRepository repoCliente,
        ICuentaRepository repoCuenta,
        IMovimientoRepository repoMov)
    {
        _repoCliente = repoCliente;
        _repoCuenta = repoCuenta;
        _repoMov = repoMov;
    }

    public async Task<object> GenerarReporte(int clienteId, DateTime inicio, DateTime fin, bool pdf)
    {
        // Traer cliente con persona
        var cliente = await _repoCliente.GetByIdAsync(clienteId);
        if (cliente == null) throw new KeyNotFoundException("Cliente no encontrado.");

        // Traer cuentas del cliente
        var cuentas = (await _repoCuenta.GetAllAsync()).Where(c => c.ClienteId == clienteId).ToList();

        // Traer movimientos filtrados por cuenta y rango de fechas
        var movimientos = (await _repoMov.GetAllAsync())
            .Where(m => cuentas.Any(c => c.CuentaId == m.CuentaId) &&
                        m.Fecha.Date >= inicio.Date &&
                        m.Fecha.Date <= fin.Date)
            .ToList();

        // ✅ Proyección con saldo inicial calculado y tipoMovimiento explícito
        var listado = (from c in cuentas
                       from m in movimientos.Where(x => x.CuentaId == c.CuentaId)
                       select new
                       {
                           Fecha = m.Fecha.ToString("dd/MM/yyyy"),
                           Cliente = cliente.Persona?.Nombre ?? "(Sin nombre)",
                           NumeroCuenta = c.NumeroCuenta,
                           Tipo = c.TipoCuenta,
                           SaldoInicial = m.TipoMovimiento == "Deposito"
                                           ? m.Saldo - m.Valor
                                           : m.Saldo + m.Valor,
                           Estado = c.Estado,
                           Movimiento = m.Valor * (m.TipoMovimiento == "Retiro" ? -1 : 1),
                           SaldoDisponible = m.Saldo,
                           TipoMovimiento = m.TipoMovimiento
                       }).ToList();

        // Si no es PDF devolvemos JSON
        if (!pdf)
        {
            return new
            {
                Cliente = cliente.Persona?.Nombre ?? "(Sin nombre)",
                FechaInicio = inicio,
                FechaFin = fin,
                Movimientos = listado
            };
        }

        // Generar PDF en memoria
        using var ms = new MemoryStream();
        using var writer = new PdfWriter(ms);
        using var pdfDoc = new PdfDocument(writer);
        using var document = new Document(pdfDoc);

        document.Add(new Paragraph($"Reporte de Cliente: {cliente.Persona?.Nombre ?? "(Sin nombre)"}"));
        document.Add(new Paragraph($"Rango: {inicio:dd/MM/yyyy} - {fin:dd/MM/yyyy}"));

        // Tabla con encabezados
        var table = new Table(9, false);
        table.AddHeaderCell("Fecha");
        table.AddHeaderCell("Cliente");
        table.AddHeaderCell("Número Cuenta");
        table.AddHeaderCell("Tipo");
        table.AddHeaderCell("Saldo Inicial");
        table.AddHeaderCell("Estado");
        table.AddHeaderCell("Movimiento");
        table.AddHeaderCell("Saldo Disponible");
        table.AddHeaderCell("Tipo Movimiento");

        foreach (var item in listado)
        {
            table.AddCell(item.Fecha);
            table.AddCell(item.Cliente);
            table.AddCell(item.NumeroCuenta);
            table.AddCell(item.Tipo);
            table.AddCell(item.SaldoInicial.ToString("F2"));
            table.AddCell(item.Estado ? "True" : "False");
            table.AddCell(item.Movimiento.ToString("F2"));
            table.AddCell(item.SaldoDisponible.ToString("F2"));
            table.AddCell(item.TipoMovimiento);
        }

        document.Add(table);
        document.Close();

        var base64Pdf = Convert.ToBase64String(ms.ToArray());

        return new { ReporteBase64 = base64Pdf };
    }
}
