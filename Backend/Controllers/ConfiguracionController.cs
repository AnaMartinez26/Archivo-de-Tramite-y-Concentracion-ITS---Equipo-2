using Backend.Models.DTOs.Common;
using Backend.Models.DTOs.Configuracion;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/configuracion")]
[Authorize]
public class ConfiguracionController : ControllerBase
{
    private readonly IConfiguracionService _configuracion;

    public ConfiguracionController(IConfiguracionService configuracion) =>
        _configuracion = configuracion;

    // GET api/configuracion
    [HttpGet]
    public async Task<IActionResult> ObtenerTodas()
    {
        var parametros = await _configuracion.ObtenerTodasAsync();
        return Ok(ApiResponse<List<ConfiguracionDto>>.Ok(parametros));
    }

    // POST api/configuracion
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> GuardarParametro([FromBody] CrearConfiguracionDto dto)
    {
        var r = await _configuracion.GuardarParametroAsync(dto);
        return r.Exito
            ? StatusCode(r.StatusCode, ApiResponse<ConfiguracionDto>.Ok(r.Data!, r.Mensaje))
            : StatusCode(r.StatusCode, ApiResponse<ConfiguracionDto>.Fail(r.Mensaje));
    }

    // PUT api/configuracion
    [HttpPut]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Actualizar([FromBody] ActualizarConfiguracionDto dto)
    {
        var r = await _configuracion.ActualizarParametrosAsync(dto);
        return r.Exito
            ? Ok(ApiResponse<List<ConfiguracionDto>>.Ok(r.Data!, r.Mensaje))
            : StatusCode(r.StatusCode, ApiResponse<List<ConfiguracionDto>>.Fail(r.Mensaje));
    }
}
