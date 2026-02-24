import { NavLink } from "react-router-dom";
import "./NavegacaoInferior.css";

function NavegacaoInferior() {
  const itens = [
    { to: "/", rotulo: "Home", icone: "⌂" },
    { to: "/lancamentos", rotulo: "Lanc", icone: "▦" },
    { to: "/metas", rotulo: "Metas", icone: "◎" },
    { to: "/investimentos", rotulo: "Inv", icone: "↗" },
    { to: "/perfil", rotulo: "Perfil", icone: "◉" }
  ];

  return (
    <nav className="navegacao-inferior" aria-label="Navegacao principal">
      {itens.map((item) => (
        <NavLink key={item.to} to={item.to} className="nav-item-metaflux">
          <span>{item.icone}</span>
          <small>{item.rotulo}</small>
        </NavLink>
      ))}
    </nav>
  );
}

export default NavegacaoInferior;
