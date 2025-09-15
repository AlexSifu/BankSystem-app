using System.ComponentModel.DataAnnotations;

namespace BankSystem.Domain.Entities;

public class Cliente
{
    [Key]
    public int ClienteId { get; set; }

    [Required]
    public int PersonaId { get; set; }

    [Required, MaxLength(200)]
    public string Contrasena { get; set; } = string.Empty;

    [Required]
    public bool Estado { get; set; } = true;

    // 🔗 Relación
    public Persona? Persona { get; set; }
}
