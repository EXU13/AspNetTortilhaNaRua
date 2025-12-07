using TortilhaNaRua.Core.Enums;

namespace TortilhaNaRua.Core.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public DateTime Data { get; set; }
        public StatusPedido Status { get; set; }
        public decimal Total { get; set; }

        public Usuario Usuario { get; set; }
        public Pagamento Pagamento { get; set; }
        public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }
}
