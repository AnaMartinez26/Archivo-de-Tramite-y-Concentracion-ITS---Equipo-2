using Backend.Models.DTOs.Common;
using Backend.Models.DTOs.Configuracion;

namespace Backend.Services.Interfaces;

public interface IConfiguracionService
{
    Task<List<ConfiguracionDto>> ObtenerTodasAsync();

    Task<ServiceResult<ConfiguracionDto>> GuardarParametroAsync(CrearConfiguracionDto dto);

    Task<ServiceResult<List<ConfiguracionDto>>> ActualizarParametrosAsync(ActualizarConfiguracionDto dto);
}
