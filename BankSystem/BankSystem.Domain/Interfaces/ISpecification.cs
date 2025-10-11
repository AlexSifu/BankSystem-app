using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BankSystem.Domain.Interfaces
{
    /// <summary>
    /// Contrato de especificación para encapsular criterios de consulta,
    /// includes y ordenamientos sin exponer detalles de infraestructura.
    /// </summary>
    public interface ISpecification<T>
    {
        /// <summary>Filtro principal.</summary>
        Expression<Func<T, bool>>? Criteria { get; }

        /// <summary>Includes fuertemente tipados (expresiones).</summary>
        IList<Expression<Func<T, object>>> Includes { get; }

        /// <summary>Includes por cadena (cuando la expresión no es práctica).</summary>
        IList<string> IncludeStrings { get; }

        /// <summary>Orden ascendente.</summary>
        Expression<Func<T, object>>? OrderBy { get; }

        /// <summary>Orden descendente.</summary>
        Expression<Func<T, object>>? OrderByDescending { get; }

        /// <summary>Paginación: cantidad a tomar.</summary>
        int? Take { get; }

        /// <summary>Paginación: cantidad a omitir.</summary>
        int? Skip { get; }

        /// <summary>Indica si la paginación está activa.</summary>
        bool IsPagingEnabled { get; }

        bool AsNoTracking { get; }

    }
}
