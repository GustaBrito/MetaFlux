import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { listarLancamentos } from "../../api/lancamentosApi";
import { obterResumoMensal } from "../../api/resumoMensalApi";
import { obterUsuarioId } from "../../api/sessao";
import ListaLancamentos from "../../componentes/ListaLancamentos/ListaLancamentos";
import "../../componentes/ListaLancamentos/ListaLancamentos.css";
import "./PaginaHome.css";

function formatarMoeda(valor) {
  return new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" }).format(valor ?? 0);
}

function PaginaHome() {
  const navigate = useNavigate();
  const [resumo, setResumo] = useState({ saldoAtual: 0, saldoEstimado: 0, receitasPrevistas: 0, despesasVariaveisPrevistas: 0 });
  const [recentes, setRecentes] = useState([]);
  const [mensagem, setMensagem] = useState("");

  const usuarioId = obterUsuarioId();

  const atalhos = useMemo(
    () => [
      { rotulo: "Area Pix", simbolo: "◈", acao: () => navigate("/lancamentos") },
      { rotulo: "Lancar", simbolo: "▦", acao: () => navigate("/lancamentos") },
      { rotulo: "Metas", simbolo: "◎", acao: () => navigate("/metas") },
      { rotulo: "Investir", simbolo: "↗", acao: () => navigate("/investimentos") },
      { rotulo: "Perfil", simbolo: "◉", acao: () => navigate("/perfil") }
    ],
    [navigate]
  );

  useEffect(() => {
    async function carregar() {
      if (!usuarioId) {
        setMensagem("Faça login em Perfil para carregar seus dados.");
        setResumo({ saldoAtual: 0, saldoEstimado: 0, receitasPrevistas: 0, despesasVariaveisPrevistas: 0 });
        setRecentes([]);
        return;
      }

      try {
        const dataReferencia = new Date();
        const [resumoAtual, lancamentos] = await Promise.all([
          obterResumoMensal({ usuarioId, dataReferencia }),
          listarLancamentos({ usuarioId, dataReferencia })
        ]);

        setResumo(resumoAtual);
        setRecentes(lancamentos.slice(0, 6));
        setMensagem("");
      } catch {
        setMensagem("Nao foi possível carregar resumo e lançamentos.");
      }
    }

    carregar();
  }, [usuarioId]);

  return (
    <main className="home-metaflux">
      <header className="topo-roxo">
        <div className="topo-linha">
          <button className="avatar-acao" onClick={() => navigate("/perfil")} type="button">
            MF
          </button>
          <div className="topo-icones">
            <button type="button" className="icone-topo" aria-label="Visibilidade">
              ◔
            </button>
            <button type="button" className="icone-topo" aria-label="Ajuda">
              ?
            </button>
            <button type="button" className="icone-topo" aria-label="Perfil" onClick={() => navigate("/perfil")}>
              ⊕
            </button>
          </div>
        </div>
        <h1 className="saudacao">Ola, {usuarioId ? "Cliente Metaflux" : "entre na sua conta"}</h1>
      </header>

      <section className="bloco-conta">
        <div className="conta-cabecalho">
          <span>Conta</span>
          <span className="seta">›</span>
        </div>
        <p className="saldo-valor">{formatarMoeda(resumo.saldoAtual)}</p>

        <div className="atalhos-horizontais">
          {atalhos.map((item) => (
            <button key={item.rotulo} className="atalho-item" onClick={item.acao} type="button">
              <span className="atalho-icone">{item.simbolo}</span>
              <span className="atalho-rotulo">{item.rotulo}</span>
            </button>
          ))}
        </div>

        <button className="meus-cartoes" type="button" onClick={() => navigate("/lancamentos")}>
          <span>◫</span>
          <span>Meus lancamentos</span>
        </button>

        <div className="carrossel-blocos">
          <article className="promo-bloco">
            <p>Estimativa do mes</p>
            <strong>{formatarMoeda(resumo.saldoEstimado)}</strong>
          </article>
          <article className="promo-bloco">
            <p>Receitas previstas</p>
            <strong>{formatarMoeda(resumo.receitasPrevistas)}</strong>
          </article>
          <article className="promo-bloco">
            <p>Despesas variaveis</p>
            <strong>{formatarMoeda(resumo.despesasVariaveisPrevistas)}</strong>
          </article>
        </div>
      </section>

      <section className="secao-lista">
        <div className="titulo-secao-linha">
          <h2>Lancamentos recentes</h2>
          <button type="button" onClick={() => navigate("/lancamentos")}>
            Ver todos
          </button>
        </div>
        {mensagem ? <p className="mensagem-home">{mensagem}</p> : null}
        <ListaLancamentos itens={recentes} />
      </section>
    </main>
  );
}

export default PaginaHome;
