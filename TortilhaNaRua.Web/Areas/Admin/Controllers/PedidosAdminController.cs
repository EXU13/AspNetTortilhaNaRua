using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Data.Data;
using TortilhaNaRua.Core.Enums;
using TortilhaNaRua.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace TortilhaNaRua.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminPolicy")]
    public class PedidosAdminController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;
        private readonly IHubContext<PedidosHub> _pedidosHubContext;

        public PedidosAdminController(TortilhaNaRuaDbContext context, IHubContext<PedidosHub> pedidosHubContext)
        {
            _context = context;
            _pedidosHubContext = pedidosHubContext;
        }

        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Usuario)
                .Where(p => p.Status != StatusPedido.Entregue)
                .OrderBy(p => p.Status)
                .ThenBy(p => p.Data)
                .ToListAsync();
            
            return View(pedidos);
        }

        [HttpPost]
        public async Task<IActionResult> AlterarStatus(int pedidoId, StatusPedido novoStatus)
        {
            var pedido = await _context.Pedidos.FindAsync(pedidoId);
            if (pedido == null) return NotFound();

            pedido.Status = novoStatus;
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();

            await _pedidosHubContext.Clients.Group("AdminGroup").SendAsync("AtualizarStatusAdmin", pedidoId, novoStatus.ToString());
            await _pedidosHubContext.Clients.User(pedido.UsuarioId.ToString()).SendAsync("StatusAtualizado", pedidoId, novoStatus.ToString());
            
            return RedirectToAction(nameof(Index));
        }
    }
}
