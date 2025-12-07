using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Data.Data;

namespace TortilhaNaRua.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class MenuController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;

        public MenuController(TortilhaNaRuaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var produtos = await _context.Produtos.ToListAsync();
            return View(produtos);
        }
    }
}
