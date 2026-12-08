using Backend.Data;
using Backend.Models.Entities;
using Backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories;

public class ConfiguracionRepository : IConfiguracionRepository
{
    private readonly AppDbContext _db;

    public ConfiguracionRepository(AppDbContext db) => _db = db;

    public Task<List<Configuracion>> ObtenerTodasAsync() =>
        _db.Configuraciones
            .AsNoTracking()
            .OrderBy(c => c.Clave)
            .ToListAsync();

    public Task<List<Configuracion>> ObtenerTodasParaEdicionAsync() =>
        _db.Configuraciones
            .OrderBy(c => c.Clave)
            .ToListAsync();

    public Task<Configuracion?> ObtenerPorClaveAsync(string clave) =>
        _db.Configuraciones
            .FirstOrDefaultAsync(c => c.Clave == clave);

    public async Task AgregarAsync(Configuracion configuracion) =>
        await _db.Configuraciones.AddAsync(configuracion);

    public Task GuardarCambiosAsync() =>
        _db.SaveChangesAsync();
}
