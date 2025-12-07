namespace TortilhaNaRua.Core.Models
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public string MetodoPagamento { get; set; }
        public string StatusPagamento { get; set; }

        public Pedido Pedido { get; set; }
    }
}
