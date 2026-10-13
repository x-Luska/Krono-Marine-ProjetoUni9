using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Helpers;
using PulsoCia.Models;
using PulsoCia.ViewModels;

namespace PulsoCia.Controllers;

public class ContaController : Controller
{
    private readonly AppDbContext _db;
    public ContaController(AppDbContext db) => _db = db;

    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        // 1) Tenta como funcionário (área restrita)
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == vm.Email);
        if (usuario != null && SenhaHelper.Verificar(vm.Senha, usuario.SenhaHash))
        {
            await Entrar(usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil);
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        // 2) Tenta como cliente (área pública)
        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Email == vm.Email);
        if (cliente != null && SenhaHelper.Verificar(vm.Senha, cliente.SenhaHash))
        {
            await Entrar(cliente.Id, cliente.Nome, cliente.Email, "Cliente");
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl)) return Redirect(vm.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError("", "E-mail ou senha incorretos.");
        return View(vm);
    }

    public IActionResult Cadastro() => View(new CadastroViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastro(CadastroViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        if (await _db.Clientes.AnyAsync(c => c.Email == vm.Email) || await _db.Usuarios.AnyAsync(u => u.Email == vm.Email))
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            return View(vm);
        }
        var cliente = new Cliente
        {
            Nome = vm.Nome, Email = vm.Email, Telefone = vm.Telefone, Endereco = vm.Endereco,
            SenhaHash = SenhaHelper.Hash(vm.Senha)
        };
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        await Entrar(cliente.Id, cliente.Nome, cliente.Email, "Cliente");
        TempData["Sucesso"] = "Cadastro realizado! Bem-vindo(a) à Krono Marine.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AcessoNegado() => View();

    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> MeusPedidos()
    {
        var clienteId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pedidos = await _db.Pedidos.Include(p => p.Itens).ThenInclude(i => i.Produto)
            .Where(p => p.ClienteId == clienteId).OrderByDescending(p => p.DataPedido).ToListAsync();
        return View(pedidos);
    }

    private async Task Entrar(int id, string nome, string email, string perfil)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.ToString()),
            new(ClaimTypes.Name, nome),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Role, perfil)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    }
}
