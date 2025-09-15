using Xunit;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BankSystem.Application.Services;
using BankSystem.Application.Requests;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;

namespace BankSystem.Tests
{
    public class MovimientoServiceTests
    {
        private readonly Mock<IMovimientoRepository> _movRepoMock;
        private readonly Mock<ICuentaRepository> _cuentaRepoMock;
        private readonly MovimientoService _service;

        public MovimientoServiceTests()
        {
            _movRepoMock = new Mock<IMovimientoRepository>();
            _cuentaRepoMock = new Mock<ICuentaRepository>();
            _service = new MovimientoService(_movRepoMock.Object, _cuentaRepoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMovimientos()
        {
            _movRepoMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Movimiento>
                {
                    new Movimiento { MovimientoId = 1, Valor = 100, Saldo = 500, TipoMovimiento = "Deposito", CuentaId = 1 }
                });

            var result = await _service.GetAllAsync();

            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task CreateAsync_Deposito_UpdatesSaldo()
        {
            var cuenta = new Cuenta { CuentaId = 1, SaldoInicial = 200 };
            var request = new MovimientoRequest
            {
                CuentaId = 1,
                TipoMovimiento = "Deposito",
                Valor = 100
            };

            _cuentaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cuenta);
            _movRepoMock.Setup(r => r.AddAsync(It.IsAny<Movimiento>()))
                .ReturnsAsync((Movimiento m) =>
                {
                    m.MovimientoId = 1;
                    return m;
                });

            var result = await _service.CreateAsync(request);

            Assert.Equal(300, result.Saldo);
            Assert.Equal("Deposito", result.TipoMovimiento);
        }

        [Fact]
        public async Task CreateAsync_Retiro_SaldoInsuficiente_Throws()
        {
            var cuenta = new Cuenta { CuentaId = 1, SaldoInicial = 50 };
            var request = new MovimientoRequest
            {
                CuentaId = 1,
                TipoMovimiento = "Retiro",
                Valor = 100
            };

            _cuentaRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cuenta);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
        }

        [Fact]
        public async Task DeleteAsync_CallsRepositoryDelete()
        {
            await _service.DeleteAsync(1);

            _movRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }
    }
}
