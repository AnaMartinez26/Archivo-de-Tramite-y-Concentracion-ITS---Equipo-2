using System.Collections.Concurrent;

namespace Backend.Helpers;

// Controla la revocación en memoria de tokens JWT cerrados (logout) o invalidados por cambio de estado/contraseña.
public class TokenRevocationService
{
    private readonly ConcurrentDictionary<string, DateTime> _jtiRevocados = new();
    private readonly ConcurrentDictionary<int, long> _usuariosInvalidadosEpoch = new();

    public void RevocarToken(string? jti, DateTime expiraUtc)
    {
        if (string.IsNullOrWhiteSpace(jti)) return;
        LimpiarExpirados();
        _jtiRevocados[jti] = expiraUtc;
    }

    public bool EstaTokenRevocado(string? jti)
    {
        if (string.IsNullOrWhiteSpace(jti)) return false;
        if (!_jtiRevocados.TryGetValue(jti, out var expira)) return false;

        if (expira <= DateTime.UtcNow)
        {
            _jtiRevocados.TryRemove(jti, out _);
            return false;
        }
        return true;
    }

    public void InvalidarSesionesUsuario(int idUsuario)
    {
        if (idUsuario <= 0) return;
        _usuariosInvalidadosEpoch[idUsuario] = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public bool EstaSesionUsuarioInvalidada(int idUsuario, long? tokenIatEpoch)
    {
        if (idUsuario <= 0 || tokenIatEpoch is null) return false;
        return _usuariosInvalidadosEpoch.TryGetValue(idUsuario, out var corteEpoch) &&
               tokenIatEpoch.Value <= corteEpoch;
    }

    private void LimpiarExpirados()
    {
        var ahora = DateTime.UtcNow;
        foreach (var (jti, expira) in _jtiRevocados)
        {
            if (expira <= ahora)
            {
                _jtiRevocados.TryRemove(jti, out _);
            }
        }
    }
}
