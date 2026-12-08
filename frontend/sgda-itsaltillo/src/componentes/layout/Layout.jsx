import { useState, useEffect, useRef } from 'react';
import { NavLink, Link, Outlet, useLocation, useNavigate } from '../../router/router.jsx';
import { Icon, useToast } from '../ui/index.js';
import { MODS } from '../../modulos/index.js';
import { filtrarModulosPorRol } from '../../modulos/roles.config.js';
import {
  getUsuario,
  isAuthenticated,
  registrarActividad,
  obtenerMilisegundosInactivo,
  onSesionCerrada,
  INACTIVIDAD_MAX_MS,
  AVISO_INACTIVIDAD_MS
} from '../../api/sesion.js';
import { logoutApi } from '../../api/auth.js';
import LogoImg from '../../assets/its-logo.png';

export const Logo = () => (
  <div className="logo" title="Instituto Tecnológico de Saltillo">
    <img src={LogoImg} alt="Instituto Tecnológico de Saltillo" />
  </div>
);

export const PageTitle = ({ cu, title, sub }) => (
  <div className="pt">
    <h1>{cu ? `${cu}: ${title}` : title}</h1>
    {sub && <p>{sub}</p>}
  </div>
);

export default function Layout() {
  const [menuAbierto, setMenuAbierto] = useState(false);
  const { pathname } = useLocation();
  const nav = useNavigate();
  const toast = useToast();
  const avisoMostradoRef = useRef(false);
  const cerrandoRef = useRef(false);
  const usuario = getUsuario();
  const modulosVisibles = filtrarModulosPorRol(MODS, usuario?.rol);
  const moduloActual = MODS.find(x => x.path === pathname);

  // Vigila inactividad del usuario (cierre automático a los 10 minutos)
  useEffect(() => {
    let ultimoMouseMs = 0;

    const marcarActividad = () => {
      avisoMostradoRef.current = false;
      registrarActividad();
    };

    const marcarMouse = () => {
      const ahora = Date.now();
      if (ahora - ultimoMouseMs < 5000) return;
      ultimoMouseMs = ahora;
      marcarActividad();
    };

    const verificarInactividad = () => {
      if (cerrandoRef.current) return;

      if (!isAuthenticated()) {
        cerrandoRef.current = true;
        toast('Tu sesión se cerró automáticamente por inactividad.', 'err');
        nav('/login', { replace: true });
        return;
      }

      const inactivoMs = obtenerMilisegundosInactivo();
      if (inactivoMs >= INACTIVIDAD_MAX_MS) {
        cerrandoRef.current = true;
        logoutApi('inactividad').finally(() => {
          toast('Tu sesión se cerró automáticamente tras 10 minutos de inactividad.', 'err');
          nav('/login', { replace: true });
        });
      } else if (inactivoMs >= AVISO_INACTIVIDAD_MS && !avisoMostradoRef.current) {
        avisoMostradoRef.current = true;
        toast('Por seguridad, tu sesión se cerrará en 1 minuto por inactividad.', 'info');
      }
    };

    const alVisibilidadOFoco = () => verificarInactividad();

    const eventosDirectos = ['pointerdown', 'keydown', 'wheel', 'touchstart'];
    eventosDirectos.forEach(ev =>
      window.addEventListener(ev, marcarActividad, { passive: true })
    );
    window.addEventListener('mousemove', marcarMouse, { passive: true });
    window.addEventListener('focus', alVisibilidadOFoco);
    document.addEventListener('visibilitychange', alVisibilidadOFoco);

    const intervalo = window.setInterval(verificarInactividad, 5000);

    const desuscribir = onSesionCerrada(motivo => {
      if (cerrandoRef.current) return;
      cerrandoRef.current = true;
      if (motivo === 'inactividad') {
        toast('Tu sesión se cerró automáticamente tras 10 minutos de inactividad.', 'err');
      } else if (motivo === 'expirada') {
        toast('Tu sesión ha expirado. Inicia sesión nuevamente.', 'err');
      }
      nav('/login', { replace: true });
    });

    return () => {
      eventosDirectos.forEach(ev => window.removeEventListener(ev, marcarActividad));
      window.removeEventListener('mousemove', marcarMouse);
      window.removeEventListener('focus', alVisibilidadOFoco);
      document.removeEventListener('visibilitychange', alVisibilidadOFoco);
      window.clearInterval(intervalo);
      desuscribir();
    };
  }, []);

  const salir = async ev => {
    ev.preventDefault();
    cerrandoRef.current = true;
    await logoutApi('manual');
    toast('Sesión cerrada correctamente', 'info');
    nav('/login', { replace: true });
  };

  return (
    <div className="app">
      <aside className={'side' + (menuAbierto ? ' open' : '')} aria-label="Navegación principal">
        <div className="brand">
          <Logo />
          <div>
            <b>Instituto Tecnológico de Saltillo</b>
            <small>Archivo de Concentración</small>
          </div>
        </div>
        <nav onClick={() => setMenuAbierto(false)}>
          <NavLink to="/dashboard">
            <Icon name="Home" />
            Inicio
          </NavLink>
          {modulosVisibles.map(x => (
            <NavLink key={x.path} to={x.path}>
              <Icon name={x.icon} />
              {x.cu ? `${x.cu} ${x.title}` : x.title}
            </NavLink>
          ))}
        </nav>
      </aside>
      <div className="main">
        <header className="top">
          <button
            className="burger"
            aria-label="Abrir menú"
            aria-expanded={menuAbierto}
            onClick={() => setMenuAbierto(!menuAbierto)}
          >
            <Icon name="Menu" size={22} />
          </button>
          <span className="sys">Sistema de Gestión Digital de Archivos</span>
          {usuario && (
            <span className="usr" title={usuario.correo}>
              <Icon name="Users" size={15} />
              <b>{usuario.nombreCompleto || usuario.nombre}</b>
            </span>
          )}
          <a href="#/login" className="out" onClick={salir}>
            <Icon name="LogOut" />
            Cerrar sesión
          </a>
        </header>
        <main>
          <nav className="crumb" aria-label="Ruta">
            <Link to="/dashboard">Inicio</Link>
            {moduloActual && (
              <>
                <Icon name="ChevronRight" size={14} />
                <span>{moduloActual.cu || moduloActual.title}</span>
              </>
            )}
          </nav>
          <Outlet />
        </main>
      </div>
    </div>
  );
}
