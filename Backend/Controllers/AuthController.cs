using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Backend.Helpers;
using Backend.Models.DTOs.Auth;
using Backend.Models.DTOs.Common;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IUsuarioService _usuarios;
    private readonly TokenRevocationService _revocacion;
    private readonly LoginAttemptService _intentos;

    public AuthController(
        IAuthService auth,
        IUsuarioService usuarios,
        TokenRevocationService revocacion,
        LoginAttemptService intentos)
    {
        _auth = auth;
        _usuarios = usuarios;
        _revocacion = revocacion;
        _intentos = intentos;
    }

    // POST api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var identificador = dto.Usuario?.Trim() ?? string.Empty;

        if (_intentos.EstaBloqueado(identificador, ip, out var segundos))
        {
            var minutos = Math.Max(1, (int)Math.Ceiling(segundos / 60.0));
            HttpContext.Items["AuditoriaAccion"] = "Bloqueo Login";
            HttpContext.Items["AuditoriaForzar"] = true;
            HttpContext.Items["AuditoriaDescripcion"] =
                $"Intento bloqueado temporalmente por exceso de fallos para '{identificador}'.";

            return StatusCode(
                StatusCodes.Status429TooManyRequests,
                ApiResponse<LoginResponseDto>.Fail(
                    $"Demasiados intentos fallidos. Por seguridad, espera {minutos} minuto(s) antes de volver a intentarlo."));
        }

        var resultado = await _auth.LoginAsync(dto);

        if (resultado.Exito && resultado.Data?.Usuario is not null)
        {
            _intentos.LimpiarCuenta(identificador, ip);
            var usr = resultado.Data.Usuario;
            HttpContext.Items["AuditoriaUsuarioId"] = usr.Id;
            HttpContext.Items["AuditoriaDescripcion"] =
                $"Inicio de sesión exitoso de '{usr.Correo}' (Empleado #{usr.NumEmpleado})";

            return Ok(ApiResponse<LoginResponseDto>.Ok(resultado.Data, resultado.Mensaje));
        }

        if (resultado.StatusCode == StatusCodes.Status401Unauthorized)
        {
            _intentos.RegistrarFallo(identificador, ip);
        }

        HttpContext.Items["AuditoriaAccion"] = "Intento Fallido";
        HttpContext.Items["AuditoriaForzar"] = true;
        HttpContext.Items["AuditoriaDescripcion"] =
            $"Intento fallido de inicio de sesión para '{identificador}' ({resultado.Mensaje})";

        return StatusCode(resultado.StatusCode, ApiResponse<LoginResponseDto>.Fail(resultado.Mensaje));
    }

    // POST api/auth/logout -> invalida el token JWT actual en el servidor
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        var jti = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
        var expRaw = User.FindFirstValue(JwtRegisteredClaimNames.Exp);
        var expiraUtc = long.TryParse(expRaw, out var expEpoch)
            ? DateTimeOffset.FromUnixTimeSeconds(expEpoch).UtcDateTime
            : DateTime.UtcNow.AddHours(1);

        _revocacion.RevocarToken(jti, expiraUtc);

        var correo = User.FindFirstValue(ClaimTypes.Email) ?? "usuario";
        HttpContext.Items["AuditoriaAccion"] = "Cierre de Sesión";
        HttpContext.Items["AuditoriaDescripcion"] = $"Cierre de sesión de '{correo}'.";

        return Ok(ApiResponse<bool>.Ok(true, "Sesión cerrada correctamente."));
    }

    // GET api/auth/me  -> datos del usuario dueño del token
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return Unauthorized();

        var resultado = await _usuarios.ObtenerPorIdAsync(id);
        return resultado.Exito
            ? Ok(ApiResponse<object>.Ok(resultado.Data!))
            : StatusCode(resultado.StatusCode, ApiResponse<object>.Fail(resultado.Mensaje));
    }
}
