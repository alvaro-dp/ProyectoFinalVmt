using Microsoft.EntityFrameworkCore;
using VmtFabric.Api.Contracts.Clientes;
using VmtFabric.Api.Contracts.AreasOrganizacionales;
using VmtFabric.Api.Data;
using VmtFabric.Api.Services;


var builder = WebApplication.CreateBuilder(args);

// 1. Definir la política de CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. Registrar Entity Framework y SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
 );

// Registrar ClienteService - Servicios de clientes
builder.Services.AddScoped<ClienteService>(); //AddScoped: Registra el servicio en el sistema de dependencias
builder.Services.AddScoped<AreaOrganizacionalService>(); //Registrando el servicio de areas organizacionales

builder.Services.AddOpenApi();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("PermitirAngular");

app.UseHttpsRedirection();

//GRUPO DE RUTAS DE CLIENTES
var clientes = app.MapGroup("/api/clientes"); //crea un grupo de rutas que comenzaran con /apu/clientes
//GET: obtener todos los clientes
clientes.MapGet("/", async (ClienteService service) =>
{
    var resultado = await service.ObtenerTodosAsync();
    return Results.Ok(resultado);
});
//GET: obtener un cliente por id
clientes.MapGet("/{id:int}", async (ClienteService service, int id) =>
{
    var cliente = await service.ObtenerPorIdAsync(id);
    if (cliente == null)
        return (IResult)Results.NotFound("Cliente no encontrado");

    return Results.Ok(cliente);
});
//POST : crear un cliente
clientes.MapPost("/", async (CrearClienteRequest request, ClienteService service) =>
{
    try
    {
        var cliente = await service.CrearAsync(request);
        return (IResult)Results.Created($"/api/clientes/{cliente.ClienteId}", cliente);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
});
// PUT: actualizar un cliente
clientes.MapPut("/{id:int}", async (
    int id, ActualizarClienteRequest request, ClienteService service) =>
{
    try
    {
        var cliente = await service.ActulizarAsync(id, request);

        if (cliente == null)
            return (IResult)Results.NotFound("Cliente no encontrado");

        return Results.Ok(cliente);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
});
// DELETE: desactivar un cliente(no lo eliminamos de sql server)
clientes.MapDelete("/{id:int}", async (int id, ClienteService service) =>
{
    var desactivado = await service.DesactivarAsync(id);

    if (!desactivado)
        return Results.NotFound("Cliente no encontrado");

    return Results.NoContent();
});

// Endpoind para comprobar la conexion con SQLServer
app.MapGet("/api/health/database", async (AppDbContext db) =>
{
    var connected = await db.Database.CanConnectAsync();

    if (!connected)
    {
        return Results.Problem(
            "No se pudo conectar a la base de datos", statusCode: 503
        );
    }
    return Results.Ok(new
    {
        message = "Conexión con Sql Server exitosa"
    });

}
);

// GRUPO DE RUTAS DE AREAS ORGANIZACIONALES
var areas = app.MapGroup("/api/areas-organozacionales");

//GET: obtener todas las areas organizacionales
areas.MapGet("/", async (AreaOrganizacionalService service) =>
{
    var resultado = await service.ObtenerTodasAsync();
    return Results.Ok(resultado);
});

// GET: obtener una area por id
areas.MapGet("/{id:int}", async (int id, AreaOrganizacionalService service) =>
{
    var area = await service.ObtenerPorIdAsync(id);

    if (area == null)
        return Results.NotFound("Area no encontrada");

    return Results.Ok(area);
});

// POST: crear una nueva area
areas.MapPost("/", async (CrearAreaRequest request, AreaOrganizacionalService service) =>
{
    try
    {
        var area = await service.CrearAsync(request);

        return Results.Created($"/api/areas-organozacionales/{area.AreaId}", area);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
});

// PUT: actualizar una area
areas.MapPut("/{id:int}", async (int id, ActualizarAreaRequest request, AreaOrganizacionalService service) =>
{
    try
    {
        var area = await service.ActualizarAsync(id, request);
        if (area == null)
            return Results.NotFound("Area no encontrada");

        return Results.Ok(area);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
});
// DELETE: eliminar una area
areas.MapDelete("/{id:int}", async (int id, AreaOrganizacionalService service) =>
{
    try
    {
        var eliminado = await service.EliminarAsync(id);
        if (!eliminado)
            return Results.NotFound("Area no encontrada");

        return Results.NoContent()
    }
    catch (DbUpdateException)
    {
        return Results.Conflict(new
        {
            mensaje = "No se puede eliminar el área porque tiene registros asociados"
        });
    }
});

app.Run();