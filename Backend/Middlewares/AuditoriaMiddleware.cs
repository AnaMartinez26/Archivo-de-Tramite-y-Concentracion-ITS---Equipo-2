using System.Security.Claims;
using Backend.Services.Interfaces;

namespace Backend.Middlewares;

public class AuditoriaMiddleware
{
    private readonly RequestDelegate _next;
    public AuditoriaMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IAuditoriaService auditoriaService)
    {
        await _next(context);

        var path = context.Request.Path.Value ?? string.Empty;
        var method = context.Request.Method;
        var status = context.Response.StatusCode;

        bool forzarRegistro = context.Items.TryGetValue("AuditoriaForzar", out var f) && f is true;

        if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            return;

        if (!forzarRegistro && (status < 200 || status >= 300))
            return;

        if (path.StartsWith("/api/auditoria", StringComparison.OrdinalIgnoreCase))
            return;

        bool esDescargaPdf = method == "GET" && path.EndsWith("/archivo", StringComparison.OrdinalIgnoreCase);
        if (method == "GET" && !esDescargaPdf && !forzarRegistro)
            return;

        string accion = context.Items.TryGetValue("AuditoriaAccion", out var accItem) && accItem is string accPersonalizada
            ? accPersonalizada
            : method switch
            {
                "POST" when path.Contains("/login", StringComparison.OrdinalIgnoreCase) => "Inicio de Sesión",
                "POST" when path.Contains("/logout", StringComparison.OrdinalIgnoreCase) => "Cierre de Sesión",
                "POST" => "Creación",
                "PUT" or "PATCH" => "Modificación",
                "DELETE" => "Eliminación",
                "GET" when esDescargaPdf => "Descarga",
                _ => method
            };

        var segmentos = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        string? tabla = segmentos.Length >= 2 ? segmentos[1] : null;
        string? idRegistro = segmentos.Length >= 3 && int.TryParse(segmentos[2], out _) ? segmentos[2] : null;

        int? idUsuario = int.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)
            ? uid
            : context.Items.TryGetValue("AuditoriaUsuarioId", out var itemUid) && itemUid is int loginUid
                ? loginUid
                : null;
        string? ip = context.Connection.RemoteIpAddress?.ToString();
        string descripcion = context.Items.TryGetValue("AuditoriaDescripcion", out var itemDesc) && itemDesc is string customDesc
            ? customDesc
            : $"{accion} en módulo '{tabla ?? "sistema"}' ({method} {path})";

        await auditoriaService.RegistrarEventoAsync(idUsuario, accion, tabla, idRegistro, descripcion, ip);
    }
}
