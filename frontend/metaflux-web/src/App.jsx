import { BrowserRouter } from "react-router-dom";
import { NotificacoesProvider } from "./componentes/Notificacoes/NotificacoesContexto";
import Rotas from "./rotas/Rotas";

function App() {
  return (
    <NotificacoesProvider>
      <BrowserRouter>
        <Rotas />
      </BrowserRouter>
    </NotificacoesProvider>
  );
}

export default App;
