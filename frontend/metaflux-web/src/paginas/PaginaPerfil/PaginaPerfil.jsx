import { useState } from "react";
import { entrar, registrar } from "../../api/autenticacaoApi";
import { obterMensagemErro } from "../../api/errosApi";
import { limparSessao, obterUsuarioId, salvarSessao } from "../../api/sessao";
import { useNotificacoes } from "../../componentes/Notificacoes/NotificacoesContexto";
import "./PaginaPerfil.css";

function PaginaPerfil() {
  const [registro, setRegistro] = useState({ nome: "", email: "", senha: "" });
  const [login, setLogin] = useState({ email: "", senha: "" });
  const [mensagem, setMensagem] = useState("");
  const [usuarioId, setUsuarioId] = useState(obterUsuarioId());
  const notificacoes = useNotificacoes();

  async function enviarRegistro(e) {
    e.preventDefault();
    setMensagem("");

    try {
      const resposta = await registrar(registro);
      const msg = `Registro concluido. Usuario: ${resposta.usuarioId}`;
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao registrar usuario.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  async function enviarLogin(e) {
    e.preventDefault();
    setMensagem("");

    try {
      const resposta = await entrar(login);
      salvarSessao({
        accessToken: resposta.accessToken,
        refreshToken: resposta.refreshToken
      });

      setUsuarioId(obterUsuarioId());
      const msg = "Login realizado com sucesso.";
      setMensagem(msg);
      notificacoes.sucesso(msg);
    } catch (erro) {
      const msg = obterMensagemErro(erro, "Falha ao autenticar.");
      setMensagem(msg);
      notificacoes.erro(msg);
    }
  }

  function sair() {
    limparSessao();
    setUsuarioId("");
    const msg = "Sessao encerrada.";
    setMensagem(msg);
    notificacoes.aviso(msg);
  }

  return (
    <main className="container pagina-base pb-5">
      <h1 className="titulo-pagina">Perfil</h1>

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">Registrar</h2>
        <form onSubmit={enviarRegistro} className="d-grid gap-2">
          <input
            className="form-control"
            placeholder="Nome"
            value={registro.nome}
            onChange={(e) => setRegistro({ ...registro, nome: e.target.value })}
          />
          <input
            className="form-control"
            placeholder="Email"
            type="email"
            value={registro.email}
            onChange={(e) => setRegistro({ ...registro, email: e.target.value })}
          />
          <input
            className="form-control"
            placeholder="Senha"
            type="password"
            value={registro.senha}
            onChange={(e) => setRegistro({ ...registro, senha: e.target.value })}
          />
          <button className="btn btn-roxo" type="submit">
            Registrar
          </button>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve mb-3">
        <h2 className="h6">Entrar</h2>
        <form onSubmit={enviarLogin} className="d-grid gap-2">
          <input
            className="form-control"
            placeholder="Email"
            type="email"
            value={login.email}
            onChange={(e) => setLogin({ ...login, email: e.target.value })}
          />
          <input
            className="form-control"
            placeholder="Senha"
            type="password"
            value={login.senha}
            onChange={(e) => setLogin({ ...login, senha: e.target.value })}
          />
          <button className="btn btn-roxo" type="submit">
            Entrar
          </button>
        </form>
      </section>

      <section className="card p-3 border-0 sombra-leve">
        <p className="mb-2">Usuario autenticado: {usuarioId || "nao"}</p>
        <button className="btn btn-outline-secondary" onClick={sair} type="button">
          Sair
        </button>
        {mensagem ? <p className="mensagem-perfil mt-3">{mensagem}</p> : null}
      </section>
    </main>
  );
}

export default PaginaPerfil;
