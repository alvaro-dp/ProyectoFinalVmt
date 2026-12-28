namespace VmtFabric.Api.Domain.Entities;

public class AreaOrganizacional
{
    public int AreaId { get; set;}
    public string NombreArea { get; set; } = string.Empty;
    public string? Descripcion {get; set; }

}