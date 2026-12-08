import { apiFetch } from '../../api/cliente.js';

const CLAVES = {
  dep: 'nombre_dependencia',
  resp: 'responsable_archivo'
};

export async function obtenerConfiguracion() {
  const res = await apiFetch('/configuracion');
  const lista = Array.isArray(res?.data) ? res.data : [];
  const porClave = {};

  lista.forEach(item => {
    if (item?.clave) {
      porClave[String(item.clave).toLowerCase()] = item.valor ?? '';
    }
  });

  return {
    dep: porClave[CLAVES.dep] ?? '',
    resp: porClave[CLAVES.resp] ?? ''
  };
}

export async function guardarConfiguracion(valores) {
  const dep = String(valores.dep || '').trim();
  const resp = String(valores.resp || '').trim();

  if (dep.length > 255 || resp.length > 255) {
    throw new Error('Los valores de configuración no pueden exceder 255 caracteres.');
  }

  const res = await apiFetch('/configuracion', {
    method: 'PUT',
    body: JSON.stringify({
      parametros: {
        [CLAVES.dep]: dep || null,
        [CLAVES.resp]: resp || null
      }
    })
  });

  return {
    message: res?.message || 'Configuración guardada correctamente.'
  };
}
