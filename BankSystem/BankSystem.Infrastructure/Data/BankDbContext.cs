using BankSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.Data;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

    public DbSet<Persona> Personas { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Cuenta> Cuentas { get; set; }
    public DbSet<Movimiento> Movimientos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Persona
        modelBuilder.Entity<Persona>()
            .ToTable("Personas")
            .HasKey(p => p.Id);

        // Cliente
        modelBuilder.Entity<Cliente>()
            .ToTable("Clientes")
            .HasKey(c => c.ClienteId);

        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Persona)
            .WithOne()
            .HasForeignKey<Cliente>(c => c.PersonaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Cuenta
        modelBuilder.Entity<Cuenta>()
            .ToTable("Cuentas")
            .HasKey(c => c.CuentaId);

        modelBuilder.Entity<Cuenta>()
            .HasOne(c => c.Cliente)
            .WithMany()
            .HasForeignKey(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Movimiento
        modelBuilder.Entity<Movimiento>()
            .ToTable("Movimientos")
            .HasKey(m => m.MovimientoId);

        modelBuilder.Entity<Movimiento>()
            .HasOne(m => m.Cuenta)
            .WithMany()
            .HasForeignKey(m => m.CuentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
