using Microsoft.EntityFrameworkCore;
using VmtFabric.Api.Contracts.Clientes;
using VmtFabric.Api.Data;
using VmtFabric.Api.Domain.Entities;

namespace VmtFabric.Api.Services;

public class ClienteService
{
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClienteResponse>> ObtenerTodosAsync()
    {
        return await _context.Clientes
            .Select(c => new ClienteResponse
            (
                c.ClienteId,
                c.NombreEmpresa,
                c.Industria,
                c.Ruc,
                c.CorreoContacto,
                c.TarifaPromedioHora,
                c.Estado,
                c.FechaRegistro
            ))
            .ToListAsync();
    }

    public async Task<ClienteResponse?> ObtenerPorIdAsync(int id)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == id);

        if (cliente == null)
            return null;

        return ConvertirAResponse(cliente);
    }
    public async Task<ClienteResponse> CrearAsync(CrearClienteRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.NombreEmpresa))
            throw new ArgumentException("El nombre de la empresa es obligatorio");

        if(string.IsNullOrWhiteSpace(request.Ruc))
            throw new ArgumentException("El RUC es obliatorio");

        if(request.TarifaPromedioHora <= 0)
            throw new ArgumentException("La tarifa promedio por hora debe ser mayor a 0");

        var ruc = request.Ruc.Trim();
        bool rucExiste = await _context.Clientes.AnyAsync(c => c.Ruc == ruc);

        if(rucExiste)
            throw new ArgumentException("Ya existe un cliente con el mismo RUC");

        var cliente = new Cliente
        {
            NombreEmpresa = request.NombreEmpresa.Trim(),
            Industria = request.Industria?.Trim(),
            Ruc = ruc,
            CorreoContacto = request.CorreoContacto?.Trim(),
            TarifaPromedioHora = request.TarifaPromedioHora,
            Estado = true
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return ConvertirAResponse(cliente);
    }

    public async Task<ClienteResponse?> ActulizarAsync
    (int id, ActualizarClienteRequest request)
    {
        var cliente = await _context.Clientes
        .FirstOrDefaultAsync(c => c.ClienteId == id);

        if(cliente == null)
            return null;

        if(string.IsNullOrWhiteSpace(request.NombreEmpresa))
            throw new ArgumentException("El nombre de la empresa es obligatorio");

        if(string.IsNullOrWhiteSpace(request.Ruc))
            throw new ArgumentException("El RUC es obligatorio");

        var ruc = request.Ruc.Trim();
        bool rucExiste = await _context.Clientes.AnyAsync(c => c.Ruc == ruc && c.ClienteId != id);

        if(rucExiste)
            throw new ArgumentException("El RUC ya existe");

        cliente.NombreEmpresa = request.NombreEmpresa.Trim();
        cliente.Industria = request.Industria?.Trim();
        cliente.Ruc = ruc;
        cliente.CorreoContacto = request.CorreoContacto?.Trim();
        cliente.TarifaPromedioHora = request.TarifaPromedioHora;

        await _context.SaveChangesAsync();

        return ConvertirAResponse(cliente);
    }

    public async Task<bool> DesactivarAsync(int id)
    {
        var cliente = await _context.Clientes.
        FirstOrDefaultAsync(c => c.ClienteId == id);

        if(cliente == null)
            return false;

        cliente.Estado = false;

        await _context.SaveChangesAsync();

        return true;
    }

    private static ClienteResponse ConvertirAResponse(Cliente cliente)
    {
        return new ClienteResponse(
            cliente.ClienteId,
            cliente.NombreEmpresa,
            cliente.Industria,
            cliente.Ruc,
            cliente.CorreoContacto,
            cliente.TarifaPromedioHora,
            cliente.Estado,
            cliente.FechaRegistro
        );
    }
}