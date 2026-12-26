namespace VmtFabric.Api.Contracts.Clientes;

public record CrearClienteRequest(
    string NombreEmpresa,
    string? Industria,
    string Ruc,
    string? CorreoContacto,
    decimal TarifaPromedioHora
);

public record ActualizarClienteRequest(
    string NombreEmpresa,
    string? Industria,
    string Ruc,
    string? CorreoContacto,
    decimal TarifaPromedioHora
);

public record ClienteDto(
    string Id,
    string NombreEmpresa,
    string? Industria,
    string Ruc,
    string? CorreoContacto,
    decimal TarifaPromedioHora
);

public record ClienteResponse(
    int ClienteId,
    string NombreEmpresa,
    string? Industria,
    string Ruc,
    string? CorreoContacto,
    decimal TarifaPromedioHora,
    bool Estado,
    DateTime FechaRegistro
);