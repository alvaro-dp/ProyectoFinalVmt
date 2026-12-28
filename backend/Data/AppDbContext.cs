using Microsoft.EntityFrameworkCore;
using VmtFabric.Api.Domain.Entities;

namespace VmtFabric.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    //Propiedades
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<AreaOrganizacional> AreasOrganizacionales { get; set; }

    // OnModelCreating configura como EF Core representa las entidades
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //Configuracion de Clientes
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes"); //TOTable() Indica la tabla sql

            entity.HasKey(c => c.ClienteId); //Haskey() Indica la llave primaria

            entity.Property(c => c.ClienteId).HasColumnName("cliente_id");

            entity.Property(c => c.NombreEmpresa).HasColumnName("nombre_empresa")
            .HasColumnType("varchar(150)").IsRequired();

            entity.Property(c => c.Industria).HasColumnName("industria")
            .HasColumnType("varchar(100)");

            entity.Property(c => c.Ruc).HasColumnName("ruc")
            .HasColumnType("varchar(20)").IsRequired();

            entity.HasIndex(c => c.Ruc).IsUnique();

            entity.Property(c => c.CorreoContacto).HasColumnName("correo_contacto")
            .HasColumnType("varchar(150)");

            entity.Property(c => c.TarifaPromedioHora).HasColumnName("tarifa_promedio_hora")
            .HasColumnType("decimal(10,2)")
            .HasDefaultValue(0.00m);

            entity.Property(c => c.Estado).HasColumnName("estado")
            .HasDefaultValue(true);

            entity.Property(c => c.FechaRegistro).HasColumnName("fecha_registro")
            .HasColumnType("datetime2")
            .HasDefaultValueSql("getdate()");

        });
        //Comfiguaracion de Areas organizacionales
        modelBuilder.Entity<AreaOrganizacional>(entity =>
        {
            entity.ToTable("AreasOrganizacionales");

            entity.HasKey(a => a.AreaId);

            entity.Property(a => a.AreaId).HasColumnName("area_id");

            entity.Property(a => a.NombreArea).HasColumnName("nombre_area")
            .HasColumnType("varchar(100)").IsRequired();

            entity.HasIndex(a => a.NombreArea).IsUnique();

            entity.Property(a => a.Descripcion).HasColumnName("descripcion")
            .HasColumnType("varchar(255)");
        });

    }
}