using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace BankSystem.Application.Reporting;

public sealed class PdfRenderer : IPdfRenderer
{
    public string RenderBase64(ReportPayload payload)
    {
        using var ms = new MemoryStream();
        using var writer = new PdfWriter(ms);
        using var pdfDoc = new PdfDocument(writer);
        using var doc = new Document(pdfDoc);

        doc.Add(new Paragraph($"Reporte de Cliente: {payload.Cliente}"));
        doc.Add(new Paragraph($"Rango: {payload.FechaInicio:dd/MM/yyyy} - {payload.FechaFin:dd/MM/yyyy}"));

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

        foreach (var r in payload.Movimientos)
        {
            table.AddCell(r.Fecha);
            table.AddCell(r.Cliente);
            table.AddCell(r.NumeroCuenta);
            table.AddCell(r.Tipo);
            table.AddCell(r.SaldoInicial.ToString("F2"));
            table.AddCell(r.Estado ? "True" : "False");
            table.AddCell(r.Movimiento.ToString("F2"));
            table.AddCell(r.SaldoDisponible.ToString("F2"));
            table.AddCell(r.TipoMovimiento);
        }

        doc.Add(table);
        doc.Close();
        return Convert.ToBase64String(ms.ToArray());
    }
}
