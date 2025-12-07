using TortilhaNaRua.Core.Models;
using TortilhaNaRua.Data.Data;
using TortilhaNaRua.Web.Extensions;

namespace TortilhaNaRua.Web.Services
{
    public class CarrinhoService : ICarrinhoService
    {
        private readonly TortilhaNaRuaDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CarrinhoService(TortilhaNaRuaDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        public List<ItemPedido> GetCarrinho()
        {
            var carrinho = Session.Get<List<ItemPedido>>("Carrinho") ?? new List<ItemPedido>();
            return carrinho;
        }

        public List<ItemPedido> GetCarrinhoWithProducts()
        {
            var carrinho = GetCarrinho();
            foreach (var item in carrinho)
            {
                item.Produto = _context.Produtos.Find(item.ProdutoId);
            }
            return carrinho;
        }

        public void SetCarrinho(List<ItemPedido> carrinho)
        {
            Session.Set("Carrinho", carrinho);
        }

        public void AddItem(int produtoId, int quantidade = 1)
        {
            var produto = _context.Produtos.Find(produtoId);
            if (produto == null) throw new InvalidOperationException("Produto não encontrado");

            var carrinho = GetCarrinho();
            var itemExistente = carrinho.FirstOrDefault(i => i.ProdutoId == produtoId);

            if (itemExistente != null)
            {
                itemExistente.Quantidade += quantidade;
                itemExistente.Subtotal = itemExistente.Quantidade * produto.Preco;
            }
            else
            {
                carrinho.Add(new ItemPedido
                {
                    ProdutoId = produtoId,
                    Produto = produto,
                    Quantidade = quantidade,
                    Subtotal = quantidade * produto.Preco
                });
            }

            SetCarrinho(carrinho);
        }

        public void RemoveItem(int produtoId)
        {
            var carrinho = GetCarrinho();
            var item = carrinho.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item != null)
            {
                carrinho.Remove(item);
                SetCarrinho(carrinho);
            }
        }
    }
}