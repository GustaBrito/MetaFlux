import { Navigate, Route, Routes } from "react-router-dom";
import PaginaHome from "../paginas/PaginaHome/PaginaHome";
import PaginaLancamentos from "../paginas/PaginaLancamentos/PaginaLancamentos";
import PaginaMetas from "../paginas/PaginaMetas/PaginaMetas";
import PaginaInvestimentos from "../paginas/PaginaInvestimentos/PaginaInvestimentos";
import PaginaPerfil from "../paginas/PaginaPerfil/PaginaPerfil";
import NavegacaoInferior from "../componentes/NavegacaoInferior/NavegacaoInferior";

function Rotas() {
  return (
    <div className="app-shell">
      <Routes>
        <Route path="/" element={<PaginaHome />} />
        <Route path="/lancamentos" element={<PaginaLancamentos />} />
        <Route path="/metas" element={<PaginaMetas />} />
        <Route path="/investimentos" element={<PaginaInvestimentos />} />
        <Route path="/perfil" element={<PaginaPerfil />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
      <NavegacaoInferior />
    </div>
  );
}

export default Rotas;
