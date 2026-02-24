import { useEffect, useState } from "react";
import { obterMensagemErro } from "../../api/errosApi";
import { criarMeta, listarMetas, obterProgressoMeta, registrarAporteMeta } from "../../api/metasApi";
import { obterCategoriaPadrao, obterContaPadrao, obterUsuarioId } from "../../api/sessao";
import { useNotificacoes } from "../../componentes/Notificacoes/NotificacoesContexto";
import "./PaginaMetas.css";

function PaginaMetas() {
  const [metas, setMetas] = useState([]);
  const [mensagem, setMensagem] = useState("");
  const [progresso, setProgresso] = useState({});
  const [metaForm, setMetaForm] = useState({
    titulo: "",
    valorAlvo: "",
    valorInicial: "0",
    dataAlvo: new Date().toISOString().slice(0, 10)
  });
  const [aporteForm, setAporteForm] = useState({
    metaId: "",
    valor: "",
    data: new Date().toISOString().slice(0, 10)
  });

  const usuarioId = obterUsuarioId();
  const notificacoes = useNotificacoes();

  async function carregarMetas() {
    if (!usuarioId) {
      setMensagem("Faca login na aba Perfil para usar metas.");
      setMetas([]);
      return;
    }

    try {
      const dados = await listarMetas(usuarioId);
      setMetas(dados);
      setMensagem("");
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Nao foi possivel carregar metas.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  useEffect(() => {
    carregarMetas();
  }, [usuarioId]);

  async function enviarMeta(e) {
    e.preventDefault();
    if (!usuarioId) {
      const msg = "Faca login antes de criar metas.";
      setMensagem(msg);
      notificacoes.aviso(msg);
      return;
    }

    try {
      await criarMeta({
        usuarioId,
        titulo: metaForm.titulo,
        valorAlvo: Number(metaForm.valorAlvo),
        valorInicial: Number(metaForm.valorInicial),
        dataAlvo: metaForm.dataAlvo
      });

      setMetaForm({
        titulo: "",
        valorAlvo: "",
        valorInicial: "0",
        dataAlvo: new Date().toISOString().slice(0, 10)
      });
      await carregarMetas();
      const msg = "Meta criada.";
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao criar meta.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  async function carregarProgresso(metaId) {
    try {
      const dados = await obterProgressoMeta(metaId);
      setProgresso((atual) => ({ ...atual, [metaId]: dados }));
      notificacoes.sucesso("Progresso carregado.");
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao consultar progresso.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  async function enviarAporte(e) {
    e.preventDefault();
    if (!usuarioId || !aporteForm.metaId) {
      const msg = "Informe a meta e faca login.";
      setMensagem(msg);
      notificacoes.aviso(msg);
      return;
    }

    try {
      await registrarAporteMeta(aporteForm.metaId, {
        usuarioId,
        valor: Number(aporteForm.valor),
        data: aporteForm.data,
        categoriaId: obterCategoriaPadrao(),
        contaId: obterContaPadrao(),
        descricao: "Aporte de meta"
      });

      await carregarProgresso(aporteForm.metaId);
      setAporteForm({
        metaId: aporteForm.metaId,
        valor: "",
        data: new Date().toISOString().slice(0, 10)
      });
      const msg = "Aporte registrado.";
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao registrar aporte.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  return (
    <main className="container pagina-base pb-5">
      <h1 className="titulo-pagina">Metas</h1>
      {mensagem ? <p className="mensagem-metas">{mensagem}</p> : null}

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">Nova meta</h2>
        <form onSubmit={enviarMeta} className="d-grid gap-2">
          <input
            className="form-control"
            placeholder="Titulo"
            value={metaForm.titulo}
            onChange={(e) => setMetaForm({ ...metaForm, titulo: e.target.value })}
          />
          <input
            className="form-control"
            type="number"
            min="0"
            step="0.01"
            placeholder="Valor alvo"
            value={metaForm.valorAlvo}
            onChange={(e) => setMetaForm({ ...metaForm, valorAlvo: e.target.value })}
          />
          <input
            className="form-control"
            type="number"
            min="0"
            step="0.01"
            placeholder="Valor inicial"
            value={metaForm.valorInicial}
            onChange={(e) => setMetaForm({ ...metaForm, valorInicial: e.target.value })}
          />
          <input
            className="form-control"
            type="date"
            value={metaForm.dataAlvo}
            onChange={(e) => setMetaForm({ ...metaForm, dataAlvo: e.target.value })}
          />
          <button type="submit" className="btn btn-roxo">
            Criar meta
          </button>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">Aporte em meta</h2>
        <form onSubmit={enviarAporte} className="d-grid gap-2">
          <select
            className="form-select"
            value={aporteForm.metaId}
            onChange={(e) => setAporteForm({ ...aporteForm, metaId: e.target.value })}
          >
            <option value="">Selecione a meta</option>
            {metas.map((meta) => (
              <option key={meta.id} value={meta.id}>
                {meta.titulo}
              </option>
            ))}
          </select>
          <input
            className="form-control"
            type="number"
            min="0"
            step="0.01"
            placeholder="Valor do aporte"
            value={aporteForm.valor}
            onChange={(e) => setAporteForm({ ...aporteForm, valor: e.target.value })}
          />
          <input
            className="form-control"
            type="date"
            value={aporteForm.data}
            onChange={(e) => setAporteForm({ ...aporteForm, data: e.target.value })}
          />
          <button type="submit" className="btn btn-outline-secondary">
            Registrar aporte
          </button>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve">
        <h2 className="h6">Minhas metas</h2>
        {!metas.length ? <p className="mb-0">Sem metas cadastradas.</p> : null}
        <div className="d-grid gap-2">
          {metas.map((meta) => (
            <article key={meta.id} className="meta-item">
              <div>
                <strong>{meta.titulo}</strong>
                <small>
                  Alvo:{" "}
                  {new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" }).format(Number(meta.valorAlvo ?? 0))}
                </small>
              </div>
              <button type="button" className="btn btn-sm btn-outline-primary" onClick={() => carregarProgresso(meta.id)}>
                Ver progresso
              </button>
              {progresso[meta.id] ? (
                <p className="mb-0">
                  Atual:{" "}
                  {new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" }).format(
                    Number(progresso[meta.id].valorAtual ?? 0)
                  )}{" "}
                  | Falta:{" "}
                  {new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" }).format(
                    Number(progresso[meta.id].valorFaltante ?? 0)
                  )}
                </p>
              ) : null}
            </article>
          ))}
        </div>
      </section>
    </main>
  );
}

export default PaginaMetas;
