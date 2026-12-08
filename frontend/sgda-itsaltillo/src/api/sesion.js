// Gestión segura de sesión en memoria (sin persistencia en localStorage ni sessionStorage).
// Al cerrar, recargar o salir de la aplicación, la sesión se destruye y exige iniciar sesión nuevamente.

const LEGACY_KEYS = ['satc_token', 'satc_usuario', 'satc_expira'];

// Tiempo máximo sin actividad antes de cerrar sesión automáticamente (10 minutos)
export const INACTIVIDAD_MAX_MS = 10 * 60 * 1000;
// Aviso preventivo 1 minuto antes del cierre automático (9 minutos)
export const AVISO_INACTIVIDAD_MS = 9 * 60 * 1000;

let estadoSesion = {
  token: null,
  expiraMs: 0,
  usuario: null,
  ultimaActividadMs: 0
};

const suscriptoresCierre = new Set();

function limpiarAlmacenamientoNavegador() {
  for (const clave of LEGACY_KEYS) {
    try {
      localStorage.removeItem(clave);
    } catch {
      // Ignorar si el navegador restringe el acceso a localStorage
    }
    try {
      sessionStorage.removeItem(clave);
    } catch {
      // Ignorar si el navegador restringe el acceso a sessionStorage
    }
  }
}

// Purgar cualquier sesión persistida de versiones anteriores al cargar la aplicación
if (typeof window !== 'undefined') {
  limpiarAlmacenamientoNavegador();

  // Evitar que la caché back/forward (bfcache) del navegador restaure una sesión cerrada
  window.addEventListener('pagehide', () => clearSesion('salida'));
  window.addEventListener('pageshow', ev => {
    if (ev.persisted) clearSesion('salida');
  });
}

function notificarCierre(motivo) {
  suscriptoresCierre.forEach(fn => {
    try {
      fn(motivo);
    } catch {
      // Evitar que un suscriptor interrumpa a los demás
    }
  });
}

export function onSesionCerrada(callback) {
  suscriptoresCierre.add(callback);
  return () => suscriptoresCierre.delete(callback);
}

export function registrarActividad() {
  if (!estadoSesion.token) return;
  const ahora = Date.now();
  if (ahora - estadoSesion.ultimaActividadMs >= INACTIVIDAD_MAX_MS) {
    clearSesion('inactividad');
    return;
  }
  estadoSesion.ultimaActividadMs = ahora;
}

export function obtenerMilisegundosInactivo() {
  if (!estadoSesion.token || !estadoSesion.ultimaActividadMs) return 0;
  return Math.max(0, Date.now() - estadoSesion.ultimaActividadMs);
}

export function getToken() {
  if (!estadoSesion.token) return null;

  const ahora = Date.now();
  if (estadoSesion.expiraMs && ahora >= estadoSesion.expiraMs) {
    clearSesion('expirada');
    return null;
  }

  if (
    estadoSesion.ultimaActividadMs &&
    ahora - estadoSesion.ultimaActividadMs >= INACTIVIDAD_MAX_MS
  ) {
    clearSesion('inactividad');
    return null;
  }

  return estadoSesion.token;
}

export function getUsuario() {
  if (!getToken()) return null;
  return estadoSesion.usuario ? { ...estadoSesion.usuario } : null;
}

export function setSesion({ token, expira, usuario }) {
  limpiarAlmacenamientoNavegador();
  if (!token) {
    clearSesion();
    return;
  }

  const ahora = Date.now();
  const expiraParsed = expira ? new Date(expira).getTime() : 0;

  estadoSesion = {
    token,
    expiraMs: Number.isFinite(expiraParsed) && expiraParsed > 0 ? expiraParsed : ahora + 60 * 60 * 1000,
    usuario: usuario ? { ...usuario } : null,
    ultimaActividadMs: ahora
  };
}

export function setUsuario(usuario) {
  if (!estadoSesion.token) return;
  estadoSesion.usuario = usuario ? { ...usuario } : null;
}

export function clearSesion(motivo = 'manual') {
  const teniaSesion = Boolean(estadoSesion.token);
  estadoSesion = {
    token: null,
    expiraMs: 0,
    usuario: null,
    ultimaActividadMs: 0
  };
  limpiarAlmacenamientoNavegador();

  if (teniaSesion && motivo !== 'manual') {
    notificarCierre(motivo);
  }
}

export function isAuthenticated() {
  return Boolean(getToken());
}
