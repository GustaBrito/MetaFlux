import clienteHttp from "./clienteHttp";

function formatarMesReferencia(data) {
  const ano = data.getFullYear();
  const mes = String(data.getMonth() + 1).padStart(2, "0");
  return `${ano}-${mes}`;
}

export async function obterResumoMensal({ usuarioId, dataReferencia = new Date() }) {
  const resposta = await clienteHttp.get("/resumo-mensal", {
    params: {
      usuarioId,
      mes: formatarMesReferencia(dataReferencia)
    }
  });

  return resposta.data;
}
