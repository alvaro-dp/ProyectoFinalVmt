namespace VmtFabric.Api.Domain.Entities;

public class Cliente
{
    public int ClienteId { get; set; }
    public string NombreEmpresa { get; set; } = string.Empty;
    public string? Industria { get; set; } 
    public string Ruc { get; set; } = string.Empty;
    public string? CorreoContacto { get; set; }
    public decimal TarifaPromedioHora { get; set; }
    public bool Estado { get; set; } 
    public DateTime FechaRegistro { get; set; }
}