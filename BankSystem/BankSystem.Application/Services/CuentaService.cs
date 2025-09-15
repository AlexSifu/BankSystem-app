using BankSystem.Application.DTOs;
using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Application.Services;

public class CuentaService : ICuentaService
{
    private readonly ICuentaRepository _repo;

    public CuentaService(ICuentaRepository repo) => _repo = repo;

    public async Task<IEnumerable<CuentaDto>> GetAllAsync()
    {
        var cuentas = await _repo.GetAllAsync();
        return cuentas.Select(c => new CuentaDto
        {
            CuentaId = c.CuentaId,
            NumeroCuenta = c.NumeroCuenta,
            TipoCuenta = c.TipoCuenta,
            SaldoInicial = c.SaldoInicial,
            Estado = c.Estado,
            ClienteId = c.ClienteId,
            ClienteNombre = c.Cliente?.Persona?.Nombre ?? "(Sin nombre)" 
        });
    }

    public async Task<CuentaDto?> GetByIdAsync(int id)
    {
        var cuenta = await _repo.GetByIdAsync(id);
        if (cuenta == null) return null;

        return new CuentaDto
        {
            CuentaId = cuenta.CuentaId,
            NumeroCuenta = cuenta.NumeroCuenta,
            TipoCuenta = cuenta.TipoCuenta,
            SaldoInicial = cuenta.SaldoInicial,
            Estado = cuenta.Estado,
            ClienteId = cuenta.ClienteId,
            ClienteNombre = cuenta.Cliente?.Persona?.Nombre ?? "(Sin nombre)" 
        };
    }

    public async Task<CuentaDto> CreateAsync(CreateCuentaRequest request)
    {
        var cuenta = new Cuenta
        {
            ClienteId = request.ClienteId,
            NumeroCuenta = request.NumeroCuenta,
            TipoCuenta = request.TipoCuenta,
            SaldoInicial = request.SaldoInicial,
            Estado = true
        };

        var created = await _repo.AddAsync(cuenta);

        return new CuentaDto
        {
            CuentaId = created.CuentaId,
            NumeroCuenta = created.NumeroCuenta,
            TipoCuenta = created.TipoCuenta,
            SaldoInicial = created.SaldoInicial,
            Estado = created.Estado,
            ClienteId = created.ClienteId
        };
    }

    public async Task UpdateAsync(int id, CreateCuentaRequest request)
    {
        var cuenta = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cuenta no encontrada.");

        cuenta.NumeroCuenta = request.NumeroCuenta;
        cuenta.TipoCuenta = request.TipoCuenta;
        cuenta.SaldoInicial = request.SaldoInicial;
        cuenta.Estado = request.Estado;
        await _repo.UpdateAsync(cuenta);
    }

    public async Task<CuentaDto?> GetByNumeroCuentaAsync(string numeroCuenta)
    {
        var cuenta = await _repo.GetByNumeroCuentaAsync(numeroCuenta);
        if (cuenta == null) return null;

        return new CuentaDto
        {
            CuentaId = cuenta.CuentaId,
            NumeroCuenta = cuenta.NumeroCuenta,
            TipoCuenta = cuenta.TipoCuenta,
            SaldoInicial = cuenta.SaldoInicial,
            Estado = cuenta.Estado,
            ClienteId = cuenta.ClienteId,
            ClienteNombre = cuenta.Cliente?.Persona?.Nombre ?? "(Sin nombre)"
        };
    }


    public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
}
