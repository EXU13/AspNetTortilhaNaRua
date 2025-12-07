using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Data.Data;
using System.Security.Claims;

namespace TortilhaNaRua.Web.Controllers
{
    [Authorize]
    public class PedidosController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;

        public PedidosController(TortilhaNaRuaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Historico()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var pedidos = await _context.Pedidos
                .Where(p => p.UsuarioId == userId)
                .OrderByDescending(p => p.Data)
                .ToListAsync();
            return View(pedidos);
        }

        public async Task<IActionResult> Detalhes(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var pedido = await _context.Pedidos
                .Include(p => p.Itens).ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == userId);

            if (pedido == null) return NotFound();
            return View(pedido);
        }
    }
}
