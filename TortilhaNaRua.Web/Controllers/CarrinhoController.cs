using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TortilhaNaRua.Core.Enums;
using TortilhaNaRua.Core.Models;
using TortilhaNaRua.Data.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Web.Hubs;
using Microsoft.AspNetCore.SignalR;
using TortilhaNaRua.Web.Extensions;
using TortilhaNaRua.Web.Services;

namespace TortilhaNaRua.Web.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize]
    public class CarrinhoController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;
        private readonly IHubContext<PedidosHub> _pedidosHubContext;
        private readonly ICarrinhoService _carrinhoService;
        private readonly ILogger<CarrinhoController> _logger;

        public CarrinhoController(TortilhaNaRuaDbContext context, IHubContext<PedidosHub> pedidosHubContext, ICarrinhoService carrinhoService, ILogger<CarrinhoController> logger)
        {
            _context = context;
            _pedidosHubContext = pedidosHubContext;
            _carrinhoService = carrinhoService;
            _logger = logger;
        }

        private List<ItemPedido> GetCarrinho() => _carrinhoService.GetCarrinhoWithProducts();

        private void SetCarrinho(List<ItemPedido> carrinho) => _carrinhoService.SetCarrinho(carrinho);

        public IActionResult Index()
        {
            var carrinho = GetCarrinho();
            return View(carrinho);
        }

        public IActionResult Adicionar(int produtoId, int quantidade = 1)
        {
            try
            {
                _carrinhoService.AddItem(produtoId, quantidade);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao adicionar item ao carrinho: {ProdutoId}", produtoId);
                return BadRequest();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Remover(int produtoId)
        {
            _carrinhoService.RemoveItem(produtoId);
            return RedirectToAction("Index");
        }

        public IActionResult Checkout()
        {
            return View(GetCarrinho());
        }

        [HttpPost]
        public async Task<IActionResult> Finalizar(string metodoPagamento)
        {
            var carrinho = GetCarrinho();
            if (!carrinho.Any()) return RedirectToAction("Index");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var total = carrinho.Sum(i => i.Subtotal);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pedido = new Pedido
                {
                    UsuarioId = userId,
                    Data = DateTime.Now,
                    Status = StatusPedido.Recebido,
                    Total = total,
                    Itens = carrinho
                };
                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();

                var pagamento = new Pagamento
                {
                    PedidoId = pedido.Id,
                    MetodoPagamento = metodoPagamento,
                    StatusPagamento = "Aprovado"
                };
                _context.Pagamentos.Add(pagamento);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                HttpContext.Session.Remove("Carrinho");

                await _pedidosHubContext.Clients.Group("AdminGroup").SendAsync("ReceberNovoPedido", pedido.Id);

                return RedirectToAction("Detalhes", "Pedidos", new { id = pedido.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao finalizar pedido para usuário {UserId}", userId);
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao processar o pedido. Tente novamente.");
                return View("Checkout", carrinho);
            }
        }
    }
}
