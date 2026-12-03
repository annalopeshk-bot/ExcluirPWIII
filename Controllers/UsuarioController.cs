
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using ProjetoCadastroMVC.Data;
using ProjetoCadastroMVC.Models;
using ProjetoCadastroMVC.ViewModels;

namespace ProjetoCadastroMVC.Controllers
{
    [Route("[controller]/[action]")]
    public class UsuarioController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IPasswordHasher<Usuario> _hasher;

        public UsuarioController(
            DatabaseContext context,
            IPasswordHasher<Usuario> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(CadastroViewModel dados)
        {
            if (!ModelState.IsValid)
                return View(dados);

            string email = dados.Email.Trim().ToLower();

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.Email == email);

            if (existe)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                return View(dados);
            }

            var usuario = new Usuario
            {
                Nome = dados.Nome.Trim(),
                Email = email
            };

            usuario.SenhaHash = _hasher.HashPassword(
                usuario, dados.Senha);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel dados)
        {
            if (!ModelState.IsValid)
                return View(dados);

            string email = dados.Email.Trim().ToLower();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha incorretos.");
                return View(dados);
            }

            var resultado = _hasher.VerifyHashedPassword(
                usuario, usuario.SenhaHash, dados.Senha);

            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha incorretos.");
                return View(dados);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email)
            };

            var identidade = new ClaimsIdentity(
                claims, "Cookies");

            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync("Cookies", principal);

            return RedirectToAction("Index", "Home");
        }
    }
}
