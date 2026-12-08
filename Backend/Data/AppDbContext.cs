using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Una propiedad por tabla
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Documento> Documentos { get; set; }
    public DbSet<Expediente> Expedientes { get; set; }
    public DbSet<Caja> Cajas { get; set; }
    public DbSet<Tramite> Tramites { get; set; }
    public DbSet<Clasificacion> Clasificaciones { get; set; }
    public DbSet<Etiqueta> Etiquetas { get; set; }
    public DbSet<Disposicion> Disposiciones { get; set; }
    public DbSet<Prestamo> Prestamos { get; set; }
    public DbSet<Auditoria> Auditorias { get; set; }
    public DbSet<Configuracion> Configuraciones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Carga automáticamente todas las clases de Data/Configurations
        // (UsuarioConfiguration, RolConfiguration, ...)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
