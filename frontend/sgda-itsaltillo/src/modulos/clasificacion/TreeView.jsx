import { Icon } from '../../componentes/ui/index.js';

const NIVELES = ['Fondo', 'Sección', 'Serie', 'Subserie'];

export function TreeView({ rows }) {
  const idsExistentes = new Set(rows.map(r => r.id));

  const obtenerHijos = idPadre =>
    rows.filter(r =>
      idPadre === null
        ? r.id_padre == null || !idsExistentes.has(r.id_padre)
        : r.id_padre === idPadre
    );

  const visitados = new Set();

  const recorrer = (idPadre, prof) =>
    obtenerHijos(idPadre).flatMap(r => {
      if (visitados.has(r.id)) return [];
      visitados.add(r.id);

      return [
        <li key={r.id} style={{ marginLeft: prof * 22 }}>
          <span className="lv">
            <Icon name={prof ? 'CornerDownRight' : 'Folder'} /> {NIVELES[Math.min(prof, 3)]}
          </span>
          <b className="node">{r.nombre}</b>
        </li>,
        ...recorrer(r.id, prof + 1)
      ];
    });

  const nodos = recorrer(null, 0);

  return (
    <div className="card pad">
      <h3>Estructura archivística</h3>
      <ul className="tree">
        {nodos.length
          ? nodos
          : NIVELES.map((nivel, i) => (
              <li key={nivel} style={{ marginLeft: i * 22 }}>
                <span className="lv">
                  <Icon name={i ? 'CornerDownRight' : 'Folder'} /> {nivel}
                </span>
                <em className="ph">[ {nivel} sin definir ]</em>
              </li>
            ))}
      </ul>
    </div>
  );
}
