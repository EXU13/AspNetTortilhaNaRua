using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Core.Models;
using TortilhaNaRua.Core.ViewModels;
using TortilhaNaRua.Data.Data;

namespace TortilhaNaRua.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = "AdminPolicy")]
    public class ProdutosController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProdutosController(TortilhaNaRuaDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Produtos.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProdutoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var produto = new Produto
                {
                    Nome = viewModel.Nome,
                    Descricao = viewModel.Descricao,
                    Preco = viewModel.Preco
                };

                if (viewModel.ImagemUpload != null)
                {
                    produto.ImagemUrl = await ProcessarUpload(viewModel.ImagemUpload);
                }

                _context.Add(produto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound();

            var viewModel = new ProdutoViewModel
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                ImagemUrlAtual = produto.ImagemUrl
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProdutoViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var produto = await _context.Produtos.FindAsync(id);
                if (produto == null) return NotFound();

                produto.Nome = viewModel.Nome;
                produto.Descricao = viewModel.Descricao;
                produto.Preco = viewModel.Preco;

                if (viewModel.ImagemUpload != null)
                {
                    produto.ImagemUrl = await ProcessarUpload(viewModel.ImagemUpload);
                }

                _context.Update(produto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound();

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> ProcessarUpload(IFormFile file)
        {
            // Validate file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".svg" };
            var maxSizeBytes = 5 * 1024 * 1024; // 5 MB

            var fileName = Path.GetFileName(file.FileName);
            var fileExt = Path.GetExtension(fileName)?.ToLowerInvariant();

            if (string.IsNullOrEmpty(fileExt) || !allowedExtensions.Contains(fileExt))
            {
                throw new InvalidOperationException("Tipo de arquivo não permitido.");
            }

            if (file.Length > maxSizeBytes)
            {
                throw new InvalidOperationException("Arquivo muito grande.");
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath ?? string.Empty, "images", "produtos");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/images/produtos/" + uniqueFileName;
        }
    }
}
