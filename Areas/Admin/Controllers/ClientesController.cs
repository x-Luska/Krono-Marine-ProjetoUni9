using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Helpers;
using PulsoCia.Models;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
public class ClientesController : AdminController
{
    private readonly AppDbContext _db;
    public ClientesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? busca)
    {
        var q = _db.Clientes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(c => c.Nome.Contains(busca) || c.Email.Contains(busca));
        ViewBag.Busca = busca;
        return View(await q.OrderBy(c => c.Nome).ToListAsync());
    }

    public IActionResult Criar() => View("Form", new Cliente());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Cliente c, string? senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
            ModelState.AddModelError("", "Informe uma senha com pelo menos 6 caracteres.");
        if (await _db.Clientes.AnyAsync(x => x.Email == c.Email))
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        if (!ModelState.IsValid) return View("Form", c);

        c.SenhaHash = SenhaHelper.Hash(senha!);
        _db.Clientes.Add(c);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Cliente cadastrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var c = await _db.Clientes.FindAsync(id);
        return c == null ? NotFound() : View("Form", c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Cliente form, string? senha)
    {
        var c = await _db.Clientes.FindAsync(id);
        if (c == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(senha) && senha.Length < 6)
            ModelState.AddModelError("", "A nova senha deve ter pelo menos 6 caracteres.");
        if (await _db.Clientes.AnyAsync(x => x.Email == form.Email && x.Id != id))
            ModelState.AddModelError("Email", "Este e-mail já está em uso.");
        if (!ModelState.IsValid) { form.Id = id; return View("Form", form); }

        c.Nome = form.Nome; c.Email = form.Email; c.Telefone = form.Telefone; c.Endereco = form.Endereco;
        if (!string.IsNullOrWhiteSpace(senha)) c.SenhaHash = SenhaHelper.Hash(senha);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Cliente atualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var c = await _db.Clientes.FindAsync(id);
        if (c == null) return NotFound();
        try
        {
            _db.Clientes.Remove(c);
            await _db.SaveChangesAsync();
            TempData["Sucesso"] = "Cliente excluído.";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir: o cliente possui pedidos.";
        }
        return RedirectToAction(nameof(Index));
    }
}
