function CartaoSaldo({ valor = 0 }) {
  return (
    <section className="cartao-saldo card mb-3">
      <div className="card-body">
        <small>Saldo atual</small>
        <h2>R$ {valor.toLocaleString("pt-BR", { minimumFractionDigits: 2 })}</h2>
      </div>
    </section>
  );
}

export default CartaoSaldo;
