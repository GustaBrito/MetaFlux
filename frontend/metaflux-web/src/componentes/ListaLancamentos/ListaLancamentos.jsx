function ListaLancamentos({ itens = [], onEditar, onExcluir }) {
  if (!itens.length) {
    return <p className="lista-vazia">Sem lancamentos recentes.</p>;
  }

  return (
    <ul className="lista-lancamentos">
      {itens.map((item) => {
        const valor = Number(item.valor ?? 0);
        const ehDespesa = item.tipo === "Despesa";

        return (
          <li key={item.id} className="item-lancamento">
            <div>
              <strong>{item.descricao}</strong>
              <small>{item.data}</small>
            </div>
            <div className="acoes-lancamento">
              <span className={ehDespesa ? "valor-negativo" : "valor-positivo"}>
                {new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" }).format(valor)}
              </span>
              {onEditar ? (
                <button type="button" className="btn btn-sm btn-outline-primary" onClick={() => onEditar(item)}>
                  Editar
                </button>
              ) : null}
              {onExcluir ? (
                <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => onExcluir(item.id)}>
                  Excluir
                </button>
              ) : null}
            </div>
          </li>
        );
      })}
    </ul>
  );
}

export default ListaLancamentos;
