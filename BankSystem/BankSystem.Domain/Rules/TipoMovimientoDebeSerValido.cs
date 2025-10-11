using BankSystem.Domain.Abstractions;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Rules;

/// <summary>
/// Regla: tipo de movimiento válido.
/// </summary>
public static class TipoMovimientoDebeSerValido
{
    public const string ErrorCode = "Movimiento.TipoInvalido";

    public static void Check(MovimientoTipo tipo)
    {
        if (!Enum.IsDefined(typeof(MovimientoTipo), tipo))
            throw DomainException.With(ErrorCode, "Tipo de movimiento inválido.");
    }

    /// <summary>
    /// Permite validar cadenas provenientes de la capa API sin romper nada.
    /// </summary>
    public static MovimientoTipo Parse(string? tipoString)
    {
        if (string.IsNullOrWhiteSpace(tipoString))
            throw DomainException.With(ErrorCode, "Tipo de movimiento es requerido.");

        // Acepta "Deposito"/"Depósito" y "Retiro" (case-insensitive)
        var normalized = tipoString.Trim()
                                   .Replace("é", "e", StringComparison.OrdinalIgnoreCase);

        if (normalized.Equals("deposito", StringComparison.OrdinalIgnoreCase))
            return MovimientoTipo.Deposito;

        if (normalized.Equals("retiro", StringComparison.OrdinalIgnoreCase))
            return MovimientoTipo.Retiro;

        throw DomainException.With(ErrorCode, $"Tipo de movimiento no reconocido: '{tipoString}'.");
    }
}
