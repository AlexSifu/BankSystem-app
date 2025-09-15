using System.ComponentModel.DataAnnotations;

namespace BankSystem.Domain.Entities;

public class Movimiento
{
    [Key]
    public int MovimientoId { get; set; }

    [Required]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Required, MaxLength(20)]
    public string TipoMovimiento { get; set; } = string.Empty; // "Deposito" o "Retiro"

    [Required]
    public decimal Valor { get; set; }

    [Required]
    public decimal Saldo { get; set; }

    [Required]
    public int CuentaId { get; set; }

    // 🔗 Relación
    public Cuenta? Cuenta { get; set; }
}
