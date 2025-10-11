using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankSystem.Application.Common;

/// <summary>
/// Resultado estándar para comandos/queries. Evita devolver nulls y
/// unifica la forma de reportar éxito/fracaso con mensajes y errores.
/// </summary>
public class Result
{
    public bool Succeeded { get; init; }
    public string? Message { get; init; }
    public IReadOnlyList<Error> Errors { get; init; } = Array.Empty<Error>();

    public static Result Ok(string? message = null) => new() { Succeeded = true, Message = message };

    public static Result Fail(string message, params Error[] errors) =>
        new() { Succeeded = false, Message = message, Errors = errors };

    public static Result Fail(params Error[] errors) =>
        new() { Succeeded = false, Errors = errors };
}

/// <summary>Resultado con valor de retorno tipado.</summary>
public class Result<T> : Result
{
    public T? Value { get; init; }

    public static Result<T> Ok(T value, string? message = null) =>
        new() { Succeeded = true, Value = value, Message = message };

    public new static Result<T> Fail(string message, params Error[] errors) =>
        new() { Succeeded = false, Message = message, Errors = errors };

    public new static Result<T> Fail(params Error[] errors) =>
        new() { Succeeded = false, Errors = errors };
}

