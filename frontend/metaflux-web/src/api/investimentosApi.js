import clienteHttp from "./clienteHttp";

export async function listarInvestimentos(usuarioId) {
  const resposta = await clienteHttp.get("/investimentos", { params: { usuarioId } });
  return resposta.data;
}

export async function criarInvestimento(payload) {
  const resposta = await clienteHttp.post("/investimentos", payload);
  return resposta.data;
}

export async function registrarAporteInvestimento(id, payload) {
  await clienteHttp.post(`/investimentos/${id}/aporte`, payload);
}

export async function registrarResgateInvestimento(id, payload) {
  await clienteHttp.post(`/investimentos/${id}/resgate`, payload);
}
