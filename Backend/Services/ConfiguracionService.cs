using Backend.Helpers;
using Backend.Models.DTOs.Common;
using Backend.Models.DTOs.Configuracion;
using Backend.Models.Entities;
using Backend.Repositories.Interfaces;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class ConfiguracionService : IConfiguracionService
{
    private const int MaxLongitudClave = 50;
    private const int MaxLongitudValor = 255;

    private readonly IConfiguracionRepository _repo;

    public ConfiguracionService(IConfiguracionRepository repo) => _repo = repo;

    public async Task<List<ConfiguracionDto>> ObtenerTodasAsync() =>
        (await _repo.ObtenerTodasAsync()).Select(ToDto).ToList();

    public async Task<ServiceResult<ConfiguracionDto>> GuardarParametroAsync(CrearConfiguracionDto dto)
    {
        var clave = dto.Clave.Trim();
        if (string.IsNullOrWhiteSpace(clave))
            return ServiceResult<ConfiguracionDto>.Error("La clave del parámetro es obligatoria.", 400);

        if (clave.Length > MaxLongitudClave)
            return ServiceResult<ConfiguracionDto>.Error($"La clave no puede exceder {MaxLongitudClave} caracteres.", 400);

        var valor = Normalizar(dto.Valor);
        if (valor is not null && valor.Length > MaxLongitudValor)
            return ServiceResult<ConfiguracionDto>.Error($"El valor no puede exceder {MaxLongitudValor} caracteres.", 400);

        var existente = await _repo.ObtenerPorClaveAsync(clave);
        int statusCode = 200;

        if (existente is null)
        {
            existente = new Configuracion { Clave = clave, Valor = valor };
            await _repo.AgregarAsync(existente);
            statusCode = 201;
        }
        else
        {
            existente.Valor = valor;
        }

        try
        {
            await _repo.GuardarCambiosAsync();
        }
        catch (DbUpdateException ex) when (SqlExceptionHelper.EsClaveDuplicada(ex))
        {
            return ServiceResult<ConfiguracionDto>.Error("Ya existe un parámetro con esa clave.", 409);
        }

        return ServiceResult<ConfiguracionDto>.Ok(ToDto(existente), "Parámetro guardado correctamente.", statusCode);
    }

    public async Task<ServiceResult<List<ConfiguracionDto>>> ActualizarParametrosAsync(ActualizarConfiguracionDto dto)
    {
        if (dto.Parametros is null || dto.Parametros.Count == 0)
            return ServiceResult<List<ConfiguracionDto>>.Error("No se recibieron parámetros para actualizar.", 400);

        var normalizados = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (var (claveRaw, valorRaw) in dto.Parametros)
        {
            var clave = claveRaw?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(clave))
                return ServiceResult<List<ConfiguracionDto>>.Error("Las claves de configuración no pueden estar vacías.", 400);

            if (clave.Length > MaxLongitudClave)
                return ServiceResult<List<ConfiguracionDto>>.Error($"La clave '{clave}' excede {MaxLongitudClave} caracteres.", 400);

            var valor = Normalizar(valorRaw);
            if (valor is not null && valor.Length > MaxLongitudValor)
                return ServiceResult<List<ConfiguracionDto>>.Error($"El valor de '{clave}' excede {MaxLongitudValor} caracteres.", 400);

            normalizados[clave] = valor;
        }

        var actuales = await _repo.ObtenerTodasParaEdicionAsync();
        var mapaActuales = actuales.ToDictionary(c => c.Clave, StringComparer.OrdinalIgnoreCase);

        foreach (var (clave, valor) in normalizados)
        {
            if (mapaActuales.TryGetValue(clave, out var entidad))
            {
                entidad.Valor = valor;
            }
            else
            {
                await _repo.AgregarAsync(new Configuracion
                {
                    Clave = clave,
                    Valor = valor
                });
            }
        }

        try
        {
            await _repo.GuardarCambiosAsync();
        }
        catch (DbUpdateException)
        {
            return ServiceResult<List<ConfiguracionDto>>.Error("No fue posible guardar los parámetros de configuración.", 409);
        }

        var resultado = await ObtenerTodasAsync();
        return ServiceResult<List<ConfiguracionDto>>.Ok(resultado, "Configuración guardada correctamente.");
    }

    private static string? Normalizar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static ConfiguracionDto ToDto(Configuracion c) => new()
    {
        Id = c.Id,
        Clave = c.Clave,
        Valor = c.Valor
    };
}
