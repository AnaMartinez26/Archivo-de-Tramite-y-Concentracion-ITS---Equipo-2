import { parseUbicacion } from './ubicacion.js';

export function StorageMap({ rows = [] }) {
  if (!rows.length) {
    return (
      <div className="card pad">
        <h3>Mapa del archivo físico</h3>
        <div className="map">
          {[0, 1, 2].map(i => (
            <div key={i} className="aisle">
              <b>Pasillos</b>
              <div className="shelf">
                <small>Estantes</small>
                <div className="bats">
                  {[0, 1, 2].map(j => (
                    <div key={j} className="bat">
                      <small>Baterías</small>
                      <div className="boxes">
                        {[0, 1, 2, 3].map(k => (
                          <i key={k} title="Caja sin asignar">
                            Cajas
                          </i>
                        ))}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          ))}
        </div>
        <p className="note">Representación estructural: sin ubicaciones asignadas.</p>
      </div>
    );
  }

  const porPasillo = new Map();

  rows.forEach(caja => {
    const { pasillo, estante, bateria } = parseUbicacion(caja.ubicacion);
    if (!porPasillo.has(pasillo)) porPasillo.set(pasillo, new Map());
    const estantes = porPasillo.get(pasillo);
    if (!estantes.has(estante)) estantes.set(estante, new Map());
    const baterias = estantes.get(estante);
    if (!baterias.has(bateria)) baterias.set(bateria, []);
    baterias.get(bateria).push(caja);
  });

  return (
    <div className="card pad">
      <h3>Mapa del archivo físico</h3>
      <div className="map">
        {[...porPasillo.entries()].map(([pasillo, estantes]) => (
          <div key={pasillo} className="aisle">
            <b>{pasillo}</b>
            {[...estantes.entries()].map(([estante, baterias]) => (
              <div key={estante} className="shelf">
                <small>{estante}</small>
                <div className="bats">
                  {[...baterias.entries()].map(([bateria, cajas]) => (
                    <div key={bateria} className="bat">
                      <small>{bateria}</small>
                      <div className="boxes">
                        {cajas.map(c => (
                          <i
                            key={c.id}
                            title={`${c.codigo_etiqueta || 'Caja ' + c.numero_caja} · ${c.ocupacion ?? 0}/${c.capacidad || '∞'} exp. (${c.estado})`}
                          >
                            #{c.numero_caja}
                          </i>
                        ))}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>
        ))}
      </div>
      <p className="note">{rows.length} caja(s) distribuida(s) en el archivo físico.</p>
    </div>
  );
}
