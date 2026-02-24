import { useEffect, useState } from "react";
import { obterMensagemErro } from "../../api/errosApi";
import {
  criarInvestimento,
  listarInvestimentos,
  registrarAporteInvestimento,
  registrarResgateInvestimento
} from "../../api/investimentosApi";
import { obterUsuarioId } from "../../api/sessao";
import { useNotificacoes } from "../../componentes/Notificacoes/NotificacoesContexto";
import "./PaginaInvestimentos.css";

function PaginaInvestimentos() {
  const [itens, setItens] = useState([]);
  const [mensagem, setMensagem] = useState("");
  const [investimentoForm, setInvestimentoForm] = useState({
    nome: "",
    rendimentoPercentualMensal: ""
  });
  const [movForm, setMovForm] = useState({
    investimentoId: "",
    tipo: "aporte",
    valor: "",
    data: new Date().toISOString().slice(0, 10)
  });

  const usuarioId = obterUsuarioId();
  const notificacoes = useNotificacoes();

  async function carregar() {
    if (!usuarioId) {
      setMensagem("Faca login na aba Perfil para usar investimentos.");
      setItens([]);
      return;
    }

    try {
      const dados = await listarInvestimentos(usuarioId);
      setItens(dados);
      setMensagem("");
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Nao foi possivel carregar investimentos.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  useEffect(() => {
    carregar();
  }, [usuarioId]);

  async function enviarInvestimento(e) {
    e.preventDefault();
    if (!usuarioId) {
      const msg = "Faca login antes de criar investimentos.";
      setMensagem(msg);
      notificacoes.aviso(msg);
      return;
    }

    try {
      await criarInvestimento({
        usuarioId,
        nome: investimentoForm.nome,
        rendimentoPercentualMensal: Number(investimentoForm.rendimentoPercentualMensal)
      });

      setInvestimentoForm({ nome: "", rendimentoPercentualMensal: "" });
      await carregar();
      const msg = "Investimento criado.";
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao criar investimento.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  async function enviarMovimentacao(e) {
    e.preventDefault();
    if (!movForm.investimentoId) {
      const msg = "Selecione um investimento.";
      setMensagem(msg);
      notificacoes.aviso(msg);
      return;
    }

    try {
      const payload = {
        investimentoId: movForm.investimentoId,
        valor: Number(movForm.valor),
        data: movForm.data
      };

      if (movForm.tipo === "resgate") {
        await registrarResgateInvestimento(movForm.investimentoId, payload);
      } else {
        await registrarAporteInvestimento(movForm.investimentoId, payload);
      }

      setMovForm({
        investimentoId: movForm.investimentoId,
        tipo: movForm.tipo,
        valor: "",
        data: new Date().toISOString().slice(0, 10)
      });
      const msg = "Movimentacao registrada.";
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao registrar movimentacao.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  return (
    <main className="container pagina-base pb-5">
      <h1 className="titulo-pagina">Investimentos</h1>
      {mensagem ? <p className="mensagem-investimentos">{mensagem}</p> : null}

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">Novo investimento</h2>
        <form onSubmit={enviarInvestimento} className="d-grid gap-2">
          <input
            className="form-control"
            placeholder="Nome"
            value={investimentoForm.nome}
            onChange={(e) => setInvestimentoForm({ ...investimentoForm, nome: e.target.value })}
          />
          <input
            className="form-control"
            type="number"
            min="0"
            step="0.01"
            placeholder="Rendimento mensal (%)"
            value={investimentoForm.rendimentoPercentualMensal}
            onChange={(e) => setInvestimentoForm({ ...investimentoForm, rendimentoPercentualMensal: e.target.value })}
          />
          <button type="submit" className="btn btn-roxo">
            Criar investimento
          </button>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">Aporte ou resgate</h2>
        <form onSubmit={enviarMovimentacao} className="d-grid gap-2">
          <select
            className="form-select"
            value={movForm.investimentoId}
            onChange={(e) => setMovForm({ ...movForm, investimentoId: e.target.value })}
          >
            <option value="">Selecione o investimento</option>
            {itens.map((investimento) => (
              <option key={investimento.id} value={investimento.id}>
                {investimento.nome}
              </option>
            ))}
          </select>

          <select
            className="form-select"
            value={movForm.tipo}
            onChange={(e) => setMovForm({ ...movForm, tipo: e.target.value })}
          >
            <option value="aporte">Aporte</option>
            <option value="resgate">Resgate</option>
          </select>

          <input
            className="form-control"
            type="number"
            min="0"
            step="0.01"
            placeholder="Valor"
            value={movForm.valor}
            onChange={(e) => setMovForm({ ...movForm, valor: e.target.value })}
          />

          <input
            className="form-control"
            type="date"
            value={movForm.data}
            onChange={(e) => setMovForm({ ...movForm, data: e.target.value })}
          />

          <button type="submit" className="btn btn-outline-secondary">
            Registrar movimentacao
          </button>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve">
        <h2 className="h6">Carteira</h2>
        {!itens.length ? <p className="mb-0">Sem investimentos cadastrados.</p> : null}
        <ul className="lista-investimentos">
          {itens.map((investimento) => (
            <li key={investimento.id} className="item-investimento">
              <strong>{investimento.nome}</strong>
              <span>Rendimento: {Number(investimento.rendimentoPercentualMensal ?? 0).toFixed(2)}% a.m.</span>
            </li>
          ))}
        </ul>
      </section>
    </main>
  );
}

export default PaginaInvestimentos;
