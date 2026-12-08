import { useId, useState } from 'react';
import { Button } from './Button.jsx';

export function TagInput({ id, value, onChange, placeholder, ph }) {
  const [texto, setTexto] = useState('');

  const agregar = () => {
    const nuevo = texto.trim();
    if (nuevo && !value.includes(nuevo)) onChange([...value, nuevo]);
    setTexto('');
  };

  return (
    <div>
      <div className="row">
        <input
          id={id}
          value={texto}
          placeholder={placeholder || ph}
          onChange={e => setTexto(e.target.value)}
          onKeyDown={e => {
            if (e.key === 'Enter' && !e.nativeEvent?.isComposing) {
              e.preventDefault();
              agregar();
            }
          }}
        />
        <Button icon="Plus" onClick={agregar}>Agregar</Button>
      </div>
      <div className="chips">
        {value.map(x => (
          <span key={x} className="chip">
            {x}
            <button
              type="button"
              aria-label={'Quitar ' + x}
              onClick={() => onChange(value.filter(y => y !== x))}
            >
              ×
            </button>
          </span>
        ))}
      </div>
    </div>
  );
}

export function Field({ field, f, value, onChange, error }) {
  const def = field || f;
  const id = useId();
  const errorId = `${id}-err`;
  const nombreCampo = def.k || def.name;
  const valor = value ?? (def.type === 'tags' ? [] : '');
  const placeholder = def.placeholder || def.ph;
  const esRequerido = Boolean(def.required || def.req);
  const alCambiar = e => onChange(e.target.value);
  const ariaProps = {
    name: nombreCampo,
    required: esRequerido || undefined,
    'aria-invalid': error ? true : undefined,
    'aria-describedby': error ? errorId : undefined
  };

  let control;

  if (def.type === 'select') {
    const textoVacio =
      def.options?.length === 0
        ? 'Sin opciones disponibles'
        : placeholder || 'Seleccionar';

    control = (
      <select id={id} value={valor} onChange={alCambiar} {...ariaProps}>
        <option value="">{textoVacio}</option>
        {(def.options || []).map(o => {
          const objeto = typeof o === 'object' && o !== null;
          const optionValue = objeto ? String(o.value) : String(o);
          const optionLabel = objeto ? o.label : o;

          return (
            <option key={optionValue} value={optionValue}>
              {optionLabel}
            </option>
          );
        })}
      </select>
    );
  } else if (def.type === 'textarea') {
    control = (
      <textarea
        id={id}
        rows={3}
        value={valor}
        placeholder={placeholder}
        onChange={alCambiar}
        {...ariaProps}
      />
    );
  } else if (def.type === 'tags') {
    control = (
      <TagInput
        id={id}
        value={valor}
        onChange={onChange}
        placeholder={placeholder}
      />
    );
  } else {
    control = (
      <input
        id={id}
        type={def.type || 'text'}
        value={valor}
        placeholder={placeholder}
        onChange={alCambiar}
        autoComplete="off"
        min={def.min}
        max={def.max}
        step={def.step}
        {...ariaProps}
      />
    );
  }

  return (
    <div className={'fld' + (error ? ' err' : '')}>
      <label htmlFor={id}>
        {def.label}
        {esRequerido && <span aria-hidden="true"> *</span>}
      </label>
      {control}
      {error && (
        <small id={errorId} role="alert">
          {error}
        </small>
      )}
    </div>
  );
}
