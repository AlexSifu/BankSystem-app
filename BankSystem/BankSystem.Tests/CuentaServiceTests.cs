using Xunit;
using Moq;
using System.Threading.Tasks;
using System.Collections.Generic;
using BankSystem.Application.Services;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Tests
{
    public class CuentaServiceTests
    {
        private readonly Mock<ICuentaRepository> _cuentaRepoMock;
        private readonly CuentaService _service;

        public CuentaServiceTests()
        {
            _cuentaRepoMock = new Mock<ICuentaRepository>();
            _service = new CuentaService(_cuentaRepoMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnCuenta()
        {
            // Arrange
            var request = new CreateCuentaRequest
            {
                NumeroCuenta = "123456789",
                TipoCuenta = "Ahorros",
                SaldoInicial = 1000m,
                ClienteId = 1
            };

            var cuenta = new Cuenta
            {
                CuentaId = 1,
                NumeroCuenta = request.NumeroCuenta,
                TipoCuenta = request.TipoCuenta,
                SaldoInicial = request.SaldoInicial,
                Estado = true,
                ClienteId = request.ClienteId
            };

            _cuentaRepoMock.Setup(r => r.AddAsync(It.IsAny<Cuenta>()))
                .ReturnsAsync(cuenta);

            // Act
            var result = await _service.CreateAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("123456789", result.NumeroCuenta);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnCuentas()
        {
            // Arrange
            var cuentas = new List<Cuenta>
            {
                new Cuenta { CuentaId = 1, NumeroCuenta = "123", TipoCuenta = "Ahorros", SaldoInicial = 1000, Estado = true, ClienteId = 1 },
                new Cuenta { CuentaId = 2, NumeroCuenta = "456", TipoCuenta = "Corriente", SaldoInicial = 2000, Estado = true, ClienteId = 2 }
            };

            _cuentaRepoMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(cuentas);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCuenta()
        {
            // Arrange
            var cuenta = new Cuenta
            {
                CuentaId = 1,
                NumeroCuenta = "123456789",
                TipoCuenta = "Ahorros",
                SaldoInicial = 1000,
                Estado = true,
                ClienteId = 1
            };

            _cuentaRepoMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(cuenta);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.CuentaId);
        }
    }
}
