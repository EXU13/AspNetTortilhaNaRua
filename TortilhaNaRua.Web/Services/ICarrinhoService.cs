using TortilhaNaRua.Core.Models;

namespace TortilhaNaRua.Web.Services
{
    public interface ICarrinhoService
    {
        List<ItemPedido> GetCarrinho();
        void SetCarrinho(List<ItemPedido> carrinho);
        void AddItem(int produtoId, int quantidade = 1);
        void RemoveItem(int produtoId);
        List<ItemPedido> GetCarrinhoWithProducts();
    }
}