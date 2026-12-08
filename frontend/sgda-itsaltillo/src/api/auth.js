// Endpoints de autenticación
import { apiFetch } from './cliente.js';
import { setSesion, setUsuario, clearSesion, getToken } from './sesion.js';

export async function loginApi(usuario, password) {
  const json = await apiFetch('/auth/login', {
    method: 'POST',
    body: JSON.stringify({ usuario: usuario.trim(), password })
  });
  if (json?.data) setSesion(json.data);
  return json;
}

export async function logoutApi(motivo = 'manual') {
  const token = getToken();
  try {
    if (token) {
      await apiFetch('/auth/logout', { method: 'POST' });
    }
  } catch {
    // Si el servidor no responde, igual se destruye la sesión local
  } finally {
    clearSesion(motivo);
  }
}

export async function fetchMeApi() {
  const json = await apiFetch('/auth/me');
  if (json?.data) setUsuario(json.data);
  return json?.data;
}
