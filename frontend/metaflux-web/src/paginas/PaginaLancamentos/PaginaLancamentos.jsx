import { useEffect, useState } from "react";
import { atualizarLancamento, criarLancamento, excluirLancamento, listarLancamentos } from "../../api/lancamentosApi";
import { obterMensagemErro } from "../../api/errosApi";
import { obterCategoriaPadrao, obterContaPadrao, obterUsuarioId } from "../../api/sessao";
import { useNotificacoes } from "../../componentes/Notificacoes/NotificacoesContexto";
import ListaLancamentos from "../../componentes/ListaLancamentos/ListaLancamentos";
import "../../componentes/ListaLancamentos/ListaLancamentos.css";
import "./PaginaLancamentos.css";

function PaginaLancamentos() {
  const [itens, setItens] = useState([]);
  const [mensagem, setMensagem] = useState("");
  const [edicaoId, setEdicaoId] = useState("");
  const [form, setForm] = useState({
    tipo: "Receita",
    valor: "",
    descricao: "",
    data: new Date().toISOString().slice(0, 10),
    ehRecorrente: false
  });

  const usuarioId = obterUsuarioId();
  const notificacoes = useNotificacoes();

  async function carregar() {
    if (!usuarioId) {
      const msg = "Faca login na aba Perfil para listar lancamentos.";
      setMensagem(msg);
      setItens([]);
      return;
    }

    try {
      const dados = await listarLancamentos({ usuarioId, dataReferencia: new Date() });
      setItens(dados);
      setMensagem("");
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Nao foi possivel carregar lancamentos.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  useEffect(() => {
    carregar();
  }, [usuarioId]);

  function limparFormulario() {
    setEdicaoId("");
    setForm({
      tipo: "Receita",
      valor: "",
      descricao: "",
      data: new Date().toISOString().slice(0, 10),
      ehRecorrente: false
    });
  }

  async function enviar(e) {
    e.preventDefault();
    if (!usuarioId) {
      const msg = "Faca login antes de lancar movimentacoes.";
      setMensagem(msg);
      notificacoes.aviso(msg);
      return;
    }

    const payload = {
      usuarioId,
      tipo: form.tipo,
      valor: Number(form.valor),
      data: form.data,
      descricao: form.descricao,
      categoriaId: obterCategoriaPadrao(),
      contaId: obterContaPadrao(),
      ehRecorrente: form.ehRecorrente,
      recorrenciaId: null
    };

    try {
      if (edicaoId) {
        await atualizarLancamento(edicaoId, payload);
        const msg = "Lancamento atualizado.";
        setMensagem(msg);
        notificacoes.sucesso(msg);
      } else {
        await criarLancamento(payload);
        const msg = "Lancamento criado.";
        setMensagem(msg);
        notificacoes.sucesso(msg);
      }

      limparFormulario();
      await carregar();
    } catch (erro) {
      const msg = obterMensagemErro(erro, edicaoId ? "Falha ao atualizar lancamento." : "Falha ao criar lancamento.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  function editar(item) {
    setEdicaoId(item.id);
    setForm({
      tipo: item.tipo,
      valor: String(item.valor),
      descricao: item.descricao,
      data: item.data,
      ehRecorrente: false
    });
  }

  async function excluir(id) {
    try {
      await excluirLancamento(id);
      if (edicaoId === id) {
        limparFormulario();
      }
      await carregar();
      const msg = "Lancamento removido.";
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao remover lancamento.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  return (
    <main className="container pagina-base pb-5">
      <h1 className="titulo-pagina">Lancamentos</h1>

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">{edicaoId ? "Editar lancamento" : "Novo lancamento"}</h2>
        <form onSubmit={enviar} className="d-grid gap-2">
          <select className="form-select" value={form.tipo} onChange={(e) => setForm({ ...form, tipo: e.target.value })}>
            <option value="Receita">Receita</option>
            <option value="Despesa">Despesa</option>
          </select>
          <input
            className="form-control"
            type="number"
            min="0"
            step="0.01"
            placeholder="Valor"
            value={form.valor}
            onChange={(e) => setForm({ ...form, valor: e.target.value })}
          />
          <input
            className="form-control"
            placeholder="Descricao"
            value={form.descricao}
            onChange={(e) => setForm({ ...form, descricao: e.target.value })}
          />
          <input
            className="form-control"
            type="date"
            value={form.data}
            onChange={(e) => setForm({ ...form, data: e.target.value })}
          />
          <label className="form-check">
            <input
              className="form-check-input"
              type="checkbox"
              checked={form.ehRecorrente}
              onChange={(e) => setForm({ ...form, ehRecorrente: e.target.checked })}
            />
            <span className="form-check-label">Despesa/receita recorrente</span>
          </label>
          <div className="d-flex gap-2">
            <button type="submit" className="btn btn-roxo">
              {edicaoId ? "Atualizar" : "Salvar"}
            </button>
            {edicaoId ? (
              <button type="button" className="btn btn-outline-secondary" onClick={limparFormulario}>
                Cancelar
              </button>
            ) : null}
          </div>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve">
        <h2 className="h6">Mes atual</h2>
        {mensagem ? <p className="mensagem-lancamento">{mensagem}</p> : null}
        <ListaLancamentos itens={itens} onEditar={editar} onExcluir={excluir} />
      </section>
    </main>
  );
}

export default PaginaLancamentos;
