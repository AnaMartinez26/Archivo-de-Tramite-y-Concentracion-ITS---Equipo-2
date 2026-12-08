import { f, c } from '../helpers.js';

// Pantalla: Gestión de Vigencias Documentales
export default {
  path: '/vigencias',
  title: 'Gestión de Vigencias Documentales',
  sub: 'Vigencia de expedientes y alertas',
  icon: 'CalendarClock',
  extra: 'badges',
  select: 1,
  search: 'Búsqueda por número de expediente',
  filters: [
    f('apertura', 'Año de Apertura', 'number', { ph: 'Año', on: 'fecha_inicio' }),
    f('cierre', 'Año de Cierre', 'number', { ph: 'Año', on: 'fecha_vencimiento' }),
    f('estado', 'Alerta de Vencimiento', 'select', {
      options: ['Vigente', 'Próximo a vencer', 'Vencido'],
      ph: 'Todas las alertas'
    })
  ],
  fields: [
    f('numero_expediente', 'Número de Expediente', 'text', {
      req: 1,
      ph: 'Ingresa el número de expediente'
    }),
    f('fecha_inicio', 'Fecha de Inicio', 'date', { req: 1 }),
    f('fecha_vencimiento', 'Fecha de Vencimiento', 'date', { req: 1 })
  ],
  cols: [
    c('numero_expediente', 'Expediente'),
    c('fecha_inicio', 'Fecha de Inicio'),
    c('fecha_vencimiento', 'Fecha de Vencimiento'),
    c('estado', 'Alerta de Vencimiento')
  ],
  btns: [
    { l: 'Registrar Vigencia', a: 'save', p: 1, i: 'Plus' },
    { l: 'Modificar Vigencia', a: 'edit', i: 'Pencil' },
    {
      l: 'Notificar Expedientes Vencidos',
      a: 'vencidos',
      c: 1,
      i: 'BellRing'
    },
    {
      l: 'Generar Alertas',
      a: 'alertas',
      i: 'AlertTriangle'
    }
  ]
};
