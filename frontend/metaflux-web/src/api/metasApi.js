import clienteHttp from "./clienteHttp";

export async function listarMetas(usuarioId) {
  const resposta = await clienteHttp.get("/metas", { params: { usuarioId } });
  return resposta.data;
}

export async function criarMeta(payload) {
  const resposta = await clienteHttp.post("/metas", payload);
  return resposta.data;
}

export async function obterProgressoMeta(id) {
  const resposta = await clienteHttp.get(`/metas/${id}/progresso`);
  return resposta.data;
}

export async function registrarAporteMeta(id, payload) {
  const resposta = await clienteHttp.post(`/metas/${id}/aporte`, payload);
  return resposta.data;
}
