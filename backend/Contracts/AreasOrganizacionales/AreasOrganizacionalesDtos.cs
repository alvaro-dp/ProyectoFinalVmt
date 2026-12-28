namespace VmtFabric.Api.Contracts.AreasOrganizacionales;

//Datos que recibimos para crear
public record CrearAreaRequest(
    string NombreArea,
    string? Descripcion
);

//Datos que recibimos para actualizar
public record ActualizarAreaRequest(
    string NombreArea,
    string? Descripcion
);

//datos que devolvemos al consultar
public record AreaResponse(
    int AreaId,
    string NombreArea,
    string? Descripcion
);