function CartaoEstimativaMes({ valor = 0 }) {
  return (
    <section className="cartao-estimativa card mb-3">
      <div className="card-body">
        <small>Estimativa do mes</small>
        <h3>R$ {valor.toLocaleString("pt-BR", { minimumFractionDigits: 2 })}</h3>
      </div>
    </section>
  );
}

export default CartaoEstimativaMes;
