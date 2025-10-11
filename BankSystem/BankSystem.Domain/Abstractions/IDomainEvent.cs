namespace BankSystem.Domain.Abstractions;

/// <summary>
/// Marcador para eventos de dominio.
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
