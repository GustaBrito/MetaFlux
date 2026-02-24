import clienteHttp from "./clienteHttp";

function formatarMesReferencia(data) {
  const ano = data.getFullYear();
  const mes = String(data.getMonth() + 1).padStart(2, "0");
  return `${ano}-${mes}`;
}

export async function listarLancamentos({ usuarioId, dataReferencia = new Date() }) {
  const resposta = await clienteHttp.get("/lancamentos", {
    params: {
      usuarioId,
      mes: formatarMesReferencia(dataReferencia)
    }
  });

  return resposta.data;
}

export async function criarLancamento(payload) {
  const resposta = await clienteHttp.post("/lancamentos", payload);
  return resposta.data;
}

export async function atualizarLancamento(id, payload) {
  await clienteHttp.put(`/lancamentos/${id}`, payload);
}

export async function excluirLancamento(id) {
  await clienteHttp.delete(`/lancamentos/${id}`);
}
