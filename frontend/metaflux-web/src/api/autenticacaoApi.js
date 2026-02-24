import clienteHttp from "./clienteHttp";

export async function registrar(payload) {
  const resposta = await clienteHttp.post("/autenticacao/registrar", payload);
  return resposta.data;
}

export async function entrar(payload) {
  const resposta = await clienteHttp.post("/autenticacao/entrar", payload);
  return resposta.data;
}

export async function atualizarToken(payload) {
  const resposta = await clienteHttp.post("/autenticacao/atualizar-token", payload);
  return resposta.data;
}
