using BankSystem.Application.DTOs;
using BankSystem.Application.Requests;

namespace BankSystem.Application.Interfaces;

public interface IReporteService
{
    Task<object> GenerarReporte(int clienteId, DateTime inicio, DateTime fin, bool pdf);
}
