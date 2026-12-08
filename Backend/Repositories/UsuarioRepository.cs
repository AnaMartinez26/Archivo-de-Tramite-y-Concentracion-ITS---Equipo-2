using Backend.Data;
using Backend.Models.Entities;
using Backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _db;

    public UsuarioRepository(AppDbContext db) => _db = db;

    public Task<List<Usuario>> ObtenerTodosAsync() =>
        _db.Usuarios.AsNoTracking()
                    .Include(u => u.Rol)
                    .OrderBy(u => u.Nombre)
                    .ToListAsync();

    public Task<Usuario?> ObtenerPorIdAsync(int id) =>
        _db.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> ObtenerPorCorreoAsync(string correo) =>
        _db.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Correo == correo);

    public Task<Usuario?> ObtenerPorNumEmpleadoAsync(int numEmpleado) =>
        _db.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.NumEmpleado == numEmpleado);

    public Task<bool> ExisteCorreoAsync(string correo) =>
        _db.Usuarios.AnyAsync(u => u.Correo == correo);

    public Task<bool> ExisteNumEmpleadoAsync(int numEmpleado) =>
        _db.Usuarios.AnyAsync(u => u.NumEmpleado == numEmpleado);

    public Task<bool> ExisteRolAsync(int idRol) =>
        _db.Roles.AnyAsync(r => r.Id == idRol);

    public Task<List<Rol>> ObtenerRolesAsync() =>
        _db.Roles.AsNoTracking().OrderBy(r => r.Id).ToListAsync();

    public async Task<bool> TieneRegistrosRelacionadosAsync(int idUsuario) =>
        await _db.Documentos.AnyAsync(d => d.IdUsuarioDigitalizo == idUsuario) ||
        await _db.Prestamos.AnyAsync(p => p.IdSolicitante == idUsuario || p.IdUsuarioRegistra == idUsuario) ||
        await _db.Tramites.AnyAsync(t => t.IdSolicitante == idUsuario || t.IdUsuarioRevisa == idUsuario) ||
        await _db.Disposiciones.AnyAsync(d => d.IdUsuarioAutoriza == idUsuario) ||
        await _db.Auditorias.AnyAsync(a => a.IdUsuario == idUsuario);

    public async Task AgregarAsync(Usuario usuario) =>
        await _db.Usuarios.AddAsync(usuario);

    public void Eliminar(Usuario usuario) =>
        _db.Usuarios.Remove(usuario);

    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
