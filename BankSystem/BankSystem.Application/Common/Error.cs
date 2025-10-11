using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Application.Common;

/// <summary>Representa un error de dominio/aplicación con código y descripción.</summary>
public sealed record Error(string Code, string Description)
{
    public static Error NotFound(string resource, string? key = null) =>
        new($"{resource}.NotFound", key is null ? $"{resource} no encontrado." : $"{resource} '{key}' no encontrado.");

    public static Error Conflict(string code, string description) => new(code, description);

    public static Error Validation(string field, string message) =>
        new($"Validation.{field}", message);

    public static Error Forbidden(string action) =>
        new("Forbidden", $"No tiene permiso para {action}.");

    public static Error Inactive(string resource) =>
        new($"{resource}.Inactive", $"{resource} se encuentra inactivo.");
}

