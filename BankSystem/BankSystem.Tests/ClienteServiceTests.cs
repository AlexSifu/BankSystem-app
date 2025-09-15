using Xunit;
using Moq;
using BankSystem.Application.Services;
using BankSystem.Application.Interfaces;
using BankSystem.Application.Requests;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BankSystem.Tests
{
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _repoMock;
        private readonly ClienteService _service;

        public ClienteServiceTests()
        {
            _repoMock = new Mock<IClienteRepository>();
            _service = new ClienteService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsClientes()
        {
            _repoMock.Setup(r => r.GetAllAsync())
                     .ReturnsAsync(new List<Cliente> { new Cliente { ClienteId = 1, Contrasena = "123", Estado = true } });

            var result = await _service.GetAllAsync();

            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task CreateAsync_AddsCliente()
        {
            var request = new CreateClienteRequest
            {
                Nombre = "Juan Perez",
                Genero = "M",
                Edad = 30,
                Identificacion = "123456789",
                Direccion = "Av. Siempre Viva",
                Telefono = "099999999",
                Contrasena = "secreta",
                Estado = true
            };

            var cliente = new Cliente { ClienteId = 1, Contrasena = "secreta", Estado = true };

            _repoMock.Setup(r => r.AddAsync(It.IsAny<Cliente>())).ReturnsAsync(cliente);

            var result = await _service.CreateAsync(request);

            Assert.Equal(cliente.ClienteId, result.ClienteId);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_CallsRepositoryUpdate()
        {
            var request = new CreateClienteRequest
            {
                Nombre = "Juan Perez",
                Genero = "M",
                Edad = 30,
                Identificacion = "123456789",
                Direccion = "Av. Siempre Viva",
                Telefono = "099999999",
                Contrasena = "secreta",
                Estado = true
            };

            var cliente = new Cliente { ClienteId = 1, Contrasena = "secreta", Estado = true };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);

            await _service.UpdateAsync(1, request);

            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Cliente>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_CallsRepositoryDelete()
        {
            await _service.DeleteAsync(1);

            _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
        }
    }
}
