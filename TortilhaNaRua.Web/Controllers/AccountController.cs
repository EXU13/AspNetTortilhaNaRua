using Microsoft.AspNetCore.Mvc;
using TortilhaNaRua.Data.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using TortilhaNaRua.Core.Enums;
using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace TortilhaNaRua.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly TortilhaNaRuaDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly ILogger<AccountController> _logger;

        public AccountController(TortilhaNaRuaDbContext context, IPasswordHasher<Usuario> passwordHasher, ILogger<AccountController> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string senha, string returnUrl = null)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario != null && !string.IsNullOrEmpty(senha))
            {
                var result = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
                if (result == PasswordVerificationResult.Success)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                        new Claim(ClaimTypes.Name, usuario.Nome),
                        new Claim("TipoUsuario", usuario.TipoUsuario.ToString())
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
                    await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    if (usuario.TipoUsuario == TipoUsuario.Admin)
                    {
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    }
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError(string.Empty, "Login ou senha inválidos.");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Usuario model, string senha)
        {
            if (ModelState.IsValid)
            {
                var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (usuarioExistente != null)
                {
                    ModelState.AddModelError("Email", "Este email já está cadastrado.");
                    return View(model);
                }

                var usuario = new Usuario
                {
                    Nome = model.Nome,
                    Email = model.Email,
                    TipoUsuario = TipoUsuario.Cliente
                };

                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senha);

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(model);
        }
    }
}
