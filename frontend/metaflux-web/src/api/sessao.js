export const CHAVE_ACCESS_TOKEN = "metaflux_access_token";
export const CHAVE_REFRESH_TOKEN = "metaflux_refresh_token";
export const CHAVE_USUARIO_ID = "metaflux_usuario_id";
export const CHAVE_CATEGORIA_PADRAO = "metaflux_categoria_padrao";
export const CHAVE_CONTA_PADRAO = "metaflux_conta_padrao";

function lerItem(chave) {
  return localStorage.getItem(chave) ?? "";
}

function gravarItem(chave, valor) {
  if (!valor) {
    localStorage.removeItem(chave);
    return;
  }

  localStorage.setItem(chave, valor);
}

function gerarUuid() {
  if (crypto?.randomUUID) {
    return crypto.randomUUID();
  }

  return "xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx".replace(/[xy]/g, (c) => {
    const r = (Math.random() * 16) | 0;
    const v = c === "x" ? r : (r & 0x3) | 0x8;
    return v.toString(16);
  });
}

function decodificarPayloadJwt(token) {
  try {
    const partes = token.split(".");
    if (partes.length < 2) {
      return null;
    }

    const base64 = partes[1].replace(/-/g, "+").replace(/_/g, "/");
    const json = decodeURIComponent(
      atob(base64)
        .split("")
        .map((c) => `%${`00${c.charCodeAt(0).toString(16)}`.slice(-2)}`)
        .join("")
    );

    return JSON.parse(json);
  } catch {
    return null;
  }
}

export function obterAccessToken() {
  return lerItem(CHAVE_ACCESS_TOKEN);
}

export function obterRefreshToken() {
  return lerItem(CHAVE_REFRESH_TOKEN);
}

export function obterUsuarioId() {
  return lerItem(CHAVE_USUARIO_ID);
}

export function obterCategoriaPadrao() {
  const valor = lerItem(CHAVE_CATEGORIA_PADRAO);
  if (valor) {
    return valor;
  }

  const novo = gerarUuid();
  gravarItem(CHAVE_CATEGORIA_PADRAO, novo);
  return novo;
}

export function obterContaPadrao() {
  const valor = lerItem(CHAVE_CONTA_PADRAO);
  if (valor) {
    return valor;
  }

  const novo = gerarUuid();
  gravarItem(CHAVE_CONTA_PADRAO, novo);
  return novo;
}

export function salvarSessao({ accessToken, refreshToken, usuarioId }) {
  gravarItem(CHAVE_ACCESS_TOKEN, accessToken);
  gravarItem(CHAVE_REFRESH_TOKEN, refreshToken);

  let id = usuarioId ?? "";
  if (!id && accessToken) {
    const payload = decodificarPayloadJwt(accessToken);
    id = payload?.sub ?? "";
  }

  gravarItem(CHAVE_USUARIO_ID, id);
}

export function limparSessao() {
  localStorage.removeItem(CHAVE_ACCESS_TOKEN);
  localStorage.removeItem(CHAVE_REFRESH_TOKEN);
  localStorage.removeItem(CHAVE_USUARIO_ID);
}
