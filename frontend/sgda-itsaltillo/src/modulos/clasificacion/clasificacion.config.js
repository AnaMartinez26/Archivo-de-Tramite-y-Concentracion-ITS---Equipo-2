import { f, c, ID } from '../helpers.js';
import { api } from './clasificacion.api.js';

export default {
  path: '/clasificacion',
  title: 'Jerarquización de Información',
  sub: 'Cuadro General de Clasificación Archivística',
  icon: 'Network',
  extra: 'tree',
  select: 1,
  api,

  fields: [
    f('nombre', 'Nombre del Valor Archivístico', 'text', {
      req: 1,
      ph: 'Ingresa el nombre'
    }),
    f('padre', 'Clasificación Padre', 'select', {
      dyn: 1,
      ph: 'Ninguna (nivel Fondo)'
    }),
    f('descripcion', 'Descripción de la Serie', 'textarea', {
      ph: 'Describe la serie'
    }),
    f('plazo', 'Plazo de Conservación (años)', 'number', {
      ph: 'Años',
      min: 0,
      step: 1
    }),
    f('destino', 'Destino Final', 'select', {
      options: [
        'Destrucción',
        'Conservación Permanente'
      ],
      ph: 'Seleccionar destino'
    }),
    f('fundamento', 'Fundamento Normativo', 'text', {
      ph: 'Ingresa el fundamento normativo'
    })
  ],

  cols: [
    ID,
    c('nombre', 'Nombre'),
    c('padre', 'Clasificación Padre'),
    c('plazo', 'Plazo (años)'),
    c('destino', 'Destino Final')
  ],

  btns: [
    { l: 'Agregar Nivel/Serie', a: 'save', p: 1, i: 'Plus' },
    { l: 'Modificar Estructura', a: 'edit', i: 'Pencil' },
    { l: 'Eliminar Nivel', a: 'del', d: 1, i: 'Trash2' },
    { l: 'Sincronizar Árbol', a: 'sync', i: 'RefreshCw' }
  ]
};
