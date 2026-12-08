using System.Collections.Concurrent;

namespace Backend.Helpers;

// Protección contra ataques de fuerza bruta en POST /api/auth/login.
public class LoginAttemptService
{
    private const int MaxIntentosPorCuenta = 5;
    private const int MaxIntentosPorIp = 15;
    private static readonly TimeSpan Ventana = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(5);

    private sealed class RegistroIntentos
    {
        public int Fallos { get; set; }
        public DateTime PrimerFalloUtc { get; set; }
        public DateTime? BloqueadoHastaUtc { get; set; }
        public readonly object Sync = new();
    }

    private readonly ConcurrentDictionary<string, RegistroIntentos> _intentos = new();

    public bool EstaBloqueado(string usuario, string? ip, out int segundosRestantes)
    {
        segundosRestantes = 0;
        var ahora = DateTime.UtcNow;

        foreach (var clave in ObtenerClaves(usuario, ip))
        {
            if (!_intentos.TryGetValue(clave, out var reg)) continue;

            lock (reg.Sync)
            {
                if (reg.BloqueadoHastaUtc.HasValue)
                {
                    if (reg.BloqueadoHastaUtc.Value > ahora)
                    {
                        var seg = (int)Math.Ceiling((reg.BloqueadoHastaUtc.Value - ahora).TotalSeconds);
                        if (seg > segundosRestantes) segundosRestantes = seg;
                    }
                    else
                    {
                        reg.Fallos = 0;
                        reg.BloqueadoHastaUtc = null;
                    }
                }
            }
        }

        return segundosRestantes > 0;
    }

    public void RegistrarFallo(string usuario, string? ip)
    {
        var ahora = DateTime.UtcNow;
        LimpiarAntiguos(ahora);

        RegistrarEnClave(ClaveCuenta(usuario, ip), MaxIntentosPorCuenta, ahora);
        if (!string.IsNullOrWhiteSpace(ip))
        {
            RegistrarEnClave(ClaveIp(ip), MaxIntentosPorIp, ahora);
        }
    }

    public void LimpiarCuenta(string usuario, string? ip)
    {
        _intentos.TryRemove(ClaveCuenta(usuario, ip), out _);
    }

    private void RegistrarEnClave(string clave, int limite, DateTime ahora)
    {
        var reg = _intentos.GetOrAdd(clave, _ => new RegistroIntentos { PrimerFalloUtc = ahora });

        lock (reg.Sync)
        {
            if (reg.BloqueadoHastaUtc.HasValue && reg.BloqueadoHastaUtc.Value <= ahora)
            {
                reg.Fallos = 0;
                reg.BloqueadoHastaUtc = null;
            }

            if (ahora - reg.PrimerFalloUtc > Ventana)
            {
                reg.Fallos = 0;
                reg.PrimerFalloUtc = ahora;
            }

            reg.Fallos++;
            if (reg.Fallos >= limite)
            {
                reg.BloqueadoHastaUtc = ahora.Add(DuracionBloqueo);
            }
        }
    }

    private void LimpiarAntiguos(DateTime ahora)
    {
        if (_intentos.Count < 200) return;

        foreach (var (clave, reg) in _intentos)
        {
            bool expirado;
            lock (reg.Sync)
            {
                expirado = (!reg.BloqueadoHastaUtc.HasValue || reg.BloqueadoHastaUtc.Value <= ahora) &&
                           (ahora - reg.PrimerFalloUtc > Ventana);
            }
            if (expirado) _intentos.TryRemove(clave, out _);
        }
    }

    private static IEnumerable<string> ObtenerClaves(string usuario, string? ip)
    {
        yield return ClaveCuenta(usuario, ip);
        if (!string.IsNullOrWhiteSpace(ip)) yield return ClaveIp(ip);
    }

    private static string ClaveCuenta(string usuario, string? ip) =>
        $"usr:{usuario.Trim().ToLowerInvariant()}|ip:{ip ?? "unknown"}";

    private static string ClaveIp(string ip) =>
        $"ip:{ip}";
}
