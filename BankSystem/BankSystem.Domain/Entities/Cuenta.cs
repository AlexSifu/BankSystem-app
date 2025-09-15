using System.ComponentModel.DataAnnotations;

namespace BankSystem.Domain.Entities;

public class Cuenta
{
    [Key]
    public int CuentaId { get; set; }

    [Required, MaxLength(20)]
    public string NumeroCuenta { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string TipoCuenta { get; set; } = string.Empty; // "Ahorros" o "Corriente"

    [Required]
    public decimal SaldoInicial { get; set; }

    [Required]
    public bool Estado { get; set; } = true;

    [Required]
    public int ClienteId { get; set; }

    // 🔗 Relación
    public Cliente? Cliente { get; set; }
}
