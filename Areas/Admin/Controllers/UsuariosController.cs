using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Helpers;
using PulsoCia.Models;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")] // somente administradores gerenciam usuários
public class UsuariosController : AdminController
{
    private readonly AppDbContext _db;
    public UsuariosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Usuarios.OrderBy(u => u.Nome).ToListAsync());

    public IActionResult Criar() => View("Form", new Usuario());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Usuario u, string? senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
            ModelState.AddModelError("", "Informe uma senha com pelo menos 6 caracteres.");
        if (await _db.Usuarios.AnyAsync(x => x.Email == u.Email))
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        if (u.Perfil != "Admin" && u.Perfil != "Vendedor")
            ModelState.AddModelError("Perfil", "Perfil inválido.");
        if (!ModelState.IsValid) return View("Form", u);

        u.SenhaHash = SenhaHelper.Hash(senha!);
        _db.Usuarios.Add(u);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Usuário cadastrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        return u == null ? NotFound() : View("Form", u);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Usuario form, string? senha)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(senha) && senha.Length < 6)
            ModelState.AddModelError("", "A nova senha deve ter pelo menos 6 caracteres.");
        if (await _db.Usuarios.AnyAsync(x => x.Email == form.Email && x.Id != id))
            ModelState.AddModelError("Email", "Este e-mail já está em uso.");
        if (form.Perfil != "Admin" && form.Perfil != "Vendedor")
            ModelState.AddModelError("Perfil", "Perfil inválido.");
        if (!ModelState.IsValid) { form.Id = id; return View("Form", form); }

        u.Nome = form.Nome; u.Email = form.Email; u.Perfil = form.Perfil;
        if (!string.IsNullOrWhiteSpace(senha)) u.SenhaHash = SenhaHelper.Hash(senha);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Usuário atualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u == null) return NotFound();
        if (u.Email == User.FindFirstValue(ClaimTypes.Email))
        {
            TempData["Erro"] = "Você não pode excluir o seu próprio usuário.";
            return RedirectToAction(nameof(Index));
        }
        _db.Usuarios.Remove(u);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Usuário excluído.";
        return RedirectToAction(nameof(Index));
    }
}
