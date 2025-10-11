using AutoMapper;
using BankSystem.Application.DTOs;
using BankSystem.Domain.Entities;

namespace BankSystem.Application.Common.Mapping;

/// <summary>
/// Perfiles de mapeo Entidades ↔ DTOs. Evita duplicar lógica en servicios.
/// </summary>
public class AppProfile : Profile
{
    public AppProfile()
    {
        // Cliente → ClienteDto
        CreateMap<Cliente, ClienteDto>()
            .ForMember(d => d.Nombre, o => o.MapFrom(s => s.Persona != null ? s.Persona.Nombre : string.Empty))
            .ForMember(d => d.Genero, o => o.MapFrom(s => s.Persona != null ? s.Persona.Genero : string.Empty))
            .ForMember(d => d.Edad, o => o.MapFrom(s => s.Persona != null ? s.Persona.Edad : 0))
            .ForMember(d => d.Identificacion, o => o.MapFrom(s => s.Persona != null ? s.Persona.Identificacion : string.Empty))
            .ForMember(d => d.Direccion, o => o.MapFrom(s => s.Persona != null ? s.Persona.Direccion : string.Empty))
            .ForMember(d => d.Telefono, o => o.MapFrom(s => s.Persona != null ? s.Persona.Telefono : string.Empty));

        // Cuenta → CuentaDto (incluye ClienteNombre)
        CreateMap<Cuenta, CuentaDto>()
            .ForMember(d => d.ClienteNombre, o => o.MapFrom(s => s.Cliente != null && s.Cliente.Persona != null
                                                              ? s.Cliente.Persona.Nombre
                                                              : "(Sin nombre)"));

        // Movimiento → MovimientoDto (incluye ClienteNombre y, si tienes, NumeroCuenta)
        CreateMap<Movimiento, MovimientoDto>()
            .ForMember(d => d.ClienteNombre, o => o.MapFrom(s =>
                s.Cuenta != null && s.Cuenta.Cliente != null && s.Cuenta.Cliente.Persona != null
                    ? s.Cuenta.Cliente.Persona.Nombre
                    : "(Sin nombre)"))
            // Si agregaste NumeroCuenta al DTO, mapea aquí:
            .ForMember(d => d.NumeroCuenta, o => o.MapFrom(s => s.Cuenta != null ? s.Cuenta.NumeroCuenta : null))
            .ForMember(d => d.CuentaId, o => o.MapFrom(s => s.CuentaId));
    }
}
