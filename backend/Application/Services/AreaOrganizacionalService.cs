using Microsoft.EntityFrameworkCore;
using VmtFabric.Api.Contracts.AreasOrganizacionales;
using VmtFabric.Api.Data;
using VmtFabric.Api.Domain.Entities;

namespace VmtFabric.Api.Services;

public class AreaOrganizacionalService
{
    private readonly AppDbContext _context;

    public AreaOrganizacionalService(AppDbContext context)
    {
        _context = context;
    }

    // Obtener todas las áreas
    public async Task<List<AreaResponse>> ObtenerTodasAsync()
    {
        return await _context.AreasOrganizacionales
            .Select(a => new AreaResponse(
                a.AreaId,
                a.NombreArea,
                a.Descripcion
            ))
            .ToListAsync();
    }

    // Obtener un área por su ID
    public async Task<AreaResponse?> ObtenerPorIdAsync(int id)
    {
        var area = await _context.AreasOrganizacionales
            .FirstOrDefaultAsync(a => a.AreaId == id);

        if (area == null)
            return null;

        return new AreaResponse(
            area.AreaId,
            area.NombreArea,
            area.Descripcion
        );
    }

    // Crear un área
    public async Task<AreaResponse> CrearAsync(CrearAreaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NombreArea))
            throw new ArgumentException("El nombre del área es obligatorio.");

        var nombre = request.NombreArea.Trim();

        var existe = await _context.AreasOrganizacionales
            .AnyAsync(a => a.NombreArea == nombre);

        if (existe)
            throw new ArgumentException("Ya existe un área con ese nombre.");

        var area = new AreaOrganizacional
        {
            NombreArea = nombre,
            Descripcion = request.Descripcion?.Trim()
        };

        _context.AreasOrganizacionales.Add(area);
        await _context.SaveChangesAsync();

        return new AreaResponse(
            area.AreaId,
            area.NombreArea,
            area.Descripcion
        );
    }

    // Actualizar un área
    public async Task<AreaResponse?> ActualizarAsync(
        int id,
        ActualizarAreaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NombreArea))
            throw new ArgumentException("El nombre del área es obligatorio.");

        var area = await _context.AreasOrganizacionales
            .FirstOrDefaultAsync(a => a.AreaId == id);

        if (area == null)
            return null;

        var nombre = request.NombreArea.Trim();

        var existe = await _context.AreasOrganizacionales
            .AnyAsync(a => a.NombreArea == nombre && a.AreaId != id);

        if (existe)
            throw new ArgumentException("Ya existe otra área con ese nombre.");

        area.NombreArea = nombre;
        area.Descripcion = request.Descripcion?.Trim();

        await _context.SaveChangesAsync();

        return new AreaResponse(
            area.AreaId,
            area.NombreArea,
            area.Descripcion
        );
    }

    // Eliminar un área
    public async Task<bool> EliminarAsync(int id)
    {
        var area = await _context.AreasOrganizacionales
            .FirstOrDefaultAsync(a => a.AreaId == id);

        if (area == null)
            return false;

        _context.AreasOrganizacionales.Remove(area);
        await _context.SaveChangesAsync();

        return true;
    }
}
