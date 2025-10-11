using System.Threading;
using System.Threading.Tasks;

namespace BankSystem.Domain.Interfaces
{
    /// <summary>
    /// Unidad de trabajo para coordinar cambios atómicos entre varios repositorios.
    /// Implementación típica en la capa de Infraestructura (p.ej., EF Core DbContext).
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Persiste todos los cambios pendientes en una transacción.
        /// Devuelve el número de registros afectados.
        /// </summary>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Ejecuta una operación dentro de una transacción.
        /// La implementación debe iniciar/confirmar/rehacer según corresponda.
        /// </summary>
        Task ExecuteInTransactionAsync(
            Func<CancellationToken, Task> operation,
            CancellationToken cancellationToken = default);
    }
}
