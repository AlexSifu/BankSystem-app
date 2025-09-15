using Xunit;
using Moq;
using BankSystem.Application.Services;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace BankSystem.Tests
{
    public class ReporteServiceTests
    {
        private readonly Mock<IClienteRepository> _clienteRepoMock;
        private readonly Mock<ICuentaRepository> _cuentaRepoMock;
        private readonly Mock<IMovimientoRepository> _movRepoMock;
        private readonly ReporteService _service;

        public ReporteServiceTests()
        {
            _clienteRepoMock = new Mock<IClienteRepository>();
            _cuentaRepoMock = new Mock<ICuentaRepository>();
            _movRepoMock = new Mock<IMovimientoRepository>();
            _service = new ReporteService(_clienteRepoMock.Object, _cuentaRepoMock.Object, _movRepoMock.Object);
        }

        [Fact]
        public async Task GenerarReporte_ReturnsJson_WhenPdfIsFalse()
        {
            // Arrange
            var cliente = new Cliente
            {
                ClienteId = 1,
                Persona = new Persona { Nombre = "Jose Lema" }
            };

            var cuenta = new Cuenta
            {
                CuentaId = 1,
                ClienteId = 1,
                NumeroCuenta = "225487",
                TipoCuenta = "Corriente",
                SaldoInicial = 100,
                Estado = true
            };

            var movimiento = new Movimiento
            {
                MovimientoId = 1,
                CuentaId = 1,
                Fecha = new DateTime(2025, 9, 14),
                TipoMovimiento = "Deposito",
                Valor = 600,
                Saldo = 700
            };

            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _cuentaRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Cuenta> { cuenta });
            _movRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Movimiento> { movimiento });

            // Act
            var result = await _service.GenerarReporte(1, new DateTime(2025, 9, 13), new DateTime(2025, 9, 15), false);

            // Convertimos a JSON para validarlo
            var json = JsonSerializer.Serialize(result);
            using var doc = JsonDocument.Parse(json);

            // Assert
            Assert.True(doc.RootElement.TryGetProperty("Cliente", out var clienteProp));
            Assert.Equal("Jose Lema", clienteProp.GetString());

            Assert.True(doc.RootElement.TryGetProperty("Movimientos", out var movs));
            Assert.Equal(1, movs.GetArrayLength());
        }

        [Fact]
        public async Task GenerarReporte_ReturnsPdf_WhenPdfIsTrue()
        {
            // Arrange
            var cliente = new Cliente
            {
                ClienteId = 1,
                Persona = new Persona { Nombre = "Marianela Montalvo" }
            };

            var cuenta = new Cuenta
            {
                CuentaId = 1,
                ClienteId = 1,
                NumeroCuenta = "478758",
                TipoCuenta = "Ahorros",
                SaldoInicial = 500,
                Estado = true
            };

            var movimiento = new Movimiento
            {
                MovimientoId = 1,
                CuentaId = 1,
                Fecha = DateTime.Now,
                TipoMovimiento = "Retiro",
                Valor = 100,
                Saldo = 400
            };

            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _cuentaRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Cuenta> { cuenta });
            _movRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Movimiento> { movimiento });

            // Act
            var result = await _service.GenerarReporte(1, DateTime.Now.AddDays(-1), DateTime.Now, true);

            // Convertimos a JSON para validarlo
            var json = JsonSerializer.Serialize(result);
            using var doc = JsonDocument.Parse(json);

            // Assert
            Assert.True(doc.RootElement.TryGetProperty("ReporteBase64", out var reporte));
            string base64 = reporte.GetString();
            Assert.False(string.IsNullOrEmpty(base64));
        }
    }
}
