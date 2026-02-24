export function obterMensagemErro(erro, fallback = "Ocorreu um erro na operacao.") {
  const data = erro?.response?.data;

  if (typeof data === "string" && data.trim()) {
    return data;
  }

  if (data?.mensagem) {
    return data.mensagem;
  }

  if (data?.detail) {
    return data.detail;
  }

  if (data?.title) {
    return data.title;
  }

  if (erro?.message) {
    return erro.message;
  }

  return fallback;
}
