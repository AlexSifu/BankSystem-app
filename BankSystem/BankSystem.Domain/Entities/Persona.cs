using System.ComponentModel.DataAnnotations;

namespace BankSystem.Domain.Entities;

public class Persona
{
    [Key]
    public int Id { get; set; }   // 👈 coincide con la BD

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string Genero { get; set; } = string.Empty;

    [Range(0, 120)]
    public int Edad { get; set; }

    [Required, MaxLength(50)]
    public string Identificacion { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Direccion { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;
}
