using Backend.Models.Entities;

namespace Backend.Repositories.Interfaces;

public interface IConfiguracionRepository
{
    Task<List<Configuracion>> ObtenerTodasAsync();

    Task<List<Configuracion>> ObtenerTodasParaEdicionAsync();

    Task<Configuracion?> ObtenerPorClaveAsync(string clave);

    Task AgregarAsync(Configuracion configuracion);

    Task GuardarCambiosAsync();
}
