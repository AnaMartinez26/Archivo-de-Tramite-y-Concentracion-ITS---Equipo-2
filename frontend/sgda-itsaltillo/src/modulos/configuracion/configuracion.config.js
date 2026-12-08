import { f } from '../helpers.js';

// Pantalla: Configuración
export default {
  path: '/configuracion',
  cu: '',
  title: 'Configuración',
  sub: 'Parámetros generales del sistema',
  icon: 'Settings',
  fields: [
    f('dep', 'Nombre de la dependencia', 'text', {
      req: 1,
      ph: 'Ej. Instituto Tecnológico de Saltillo — Archivo de Concentración'
    }),
    f('resp', 'Responsable del Archivo de Concentración', 'text', {
      req: 1,
      ph: 'Ingresa el nombre del responsable'
    })
  ],
  btns: [
    { l: 'Guardar Configuración', a: 'cfg', p: 1, i: 'Save' },
    { l: 'Recargar Parámetros', a: 'reload_cfg', i: 'RefreshCw' }
  ]
};
