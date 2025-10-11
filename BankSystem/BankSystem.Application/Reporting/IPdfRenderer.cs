namespace BankSystem.Application.Reporting;

public interface IPdfRenderer
{
    /// <summary>Convierte el dataset del reporte a PDF (base64).</summary>
    string RenderBase64(ReportPayload payload);
}
