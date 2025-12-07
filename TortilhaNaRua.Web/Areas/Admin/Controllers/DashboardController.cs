using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Data.Data;
using TortilhaNaRua.Core.Enums;

namespace TortilhaNaRua.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminPolicy")]
    public class DashboardController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;

        public DashboardController(TortilhaNaRuaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalPedidos = await _context.Pedidos.CountAsync();
            var totalVendido = await _context.Pedidos.SumAsync(p => p.Total);
            var pedidosPendentes = await _context.Pedidos
                .CountAsync(p => p.Status == StatusPedido.Recebido || p.Status == StatusPedido.EmPreparo);

            ViewBag.TotalPedidos = totalPedidos;
            ViewBag.TotalVendido = totalVendido.ToString("C");
            ViewBag.PedidosPendentes = pedidosPendentes;

            return View();
        }
    }
}
