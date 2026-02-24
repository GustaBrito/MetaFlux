import { createContext, useCallback, useContext, useMemo, useState } from "react";
import "./Notificacoes.css";

const NotificacoesContexto = createContext(null);

function Toasts({ itens, aoFechar }) {
  return (
    <div className="toasts-metaflux" role="status" aria-live="polite">
      {itens.map((item) => (
        <div key={item.id} className={`toast-metaflux toast-${item.tipo}`}>
          <span>{item.mensagem}</span>
          <button type="button" onClick={() => aoFechar(item.id)} aria-label="Fechar notificacao">
            x
          </button>
        </div>
      ))}
    </div>
  );
}

export function NotificacoesProvider({ children }) {
  const [itens, setItens] = useState([]);

  const remover = useCallback((id) => {
    setItens((atual) => atual.filter((item) => item.id !== id));
  }, []);

  const notificar = useCallback(
    (tipo, mensagem) => {
      const id = crypto?.randomUUID ? crypto.randomUUID() : `${Date.now()}-${Math.random()}`;
      setItens((atual) => [...atual, { id, tipo, mensagem }]);
      setTimeout(() => remover(id), 4500);
    },
    [remover]
  );

  const valor = useMemo(
    () => ({
      sucesso: (mensagem) => notificar("sucesso", mensagem),
      erro: (mensagem) => notificar("erro", mensagem),
      aviso: (mensagem) => notificar("aviso", mensagem)
    }),
    [notificar]
  );

  return (
    <NotificacoesContexto.Provider value={valor}>
      {children}
      <Toasts itens={itens} aoFechar={remover} />
    </NotificacoesContexto.Provider>
  );
}

export function useNotificacoes() {
  const contexto = useContext(NotificacoesContexto);
  if (!contexto) {
    throw new Error("useNotificacoes deve ser usado dentro de NotificacoesProvider.");
  }

  return contexto;
}
