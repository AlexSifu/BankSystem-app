using System.Threading;
using System.Threading.Tasks;

namespace BankSystem.Application.Reporting;

public interface IReportBuilder
{
    Task<ReportPayload> BuildAsync(int clienteId, DateTime inicio, DateTime fin, CancellationToken ct = default);
}
