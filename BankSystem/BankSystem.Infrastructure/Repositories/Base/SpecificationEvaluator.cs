using System.Linq.Expressions;
using BankSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.Repositories.Base;

/// <summary>
/// Aplica una ISpecification<T> sobre un IQueryable<T>.
/// Soporta: Criteria, Include(s), OrderBy, OrderByDescending, Skip/Take y AsNoTracking.
/// </summary>
internal static class SpecificationEvaluator
{
    public static IQueryable<T> GetQuery<T>(
        IQueryable<T> inputQuery,
        ISpecification<T> spec) where T : class
    {
        var query = inputQuery;

        // Filtro principal
        if (spec.Criteria != null)
            query = query.Where(spec.Criteria);

        // Includes (expresiones fuertemente tipadas)
        if (spec.Includes != null)
        {
            foreach (var include in spec.Includes)
                query = query.Include(include);
        }

        // Order by
        if (spec.OrderBy != null)
            query = query.OrderBy(spec.OrderBy);

        if (spec.OrderByDescending != null)
            query = query.OrderByDescending(spec.OrderByDescending);

        // Paginación
        if (spec.Skip.HasValue)
            query = query.Skip(spec.Skip.Value);

        if (spec.Take.HasValue)
            query = query.Take(spec.Take.Value);

        // Tracking
        if (spec.AsNoTracking)
            query = query.AsNoTracking();

        return query;
    }
}
