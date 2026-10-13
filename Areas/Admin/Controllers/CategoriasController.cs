using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Models;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoriasController : AdminController
{
    private readonly AppDbContext _db;
    public CategoriasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Categorias.OrderBy(c => c.Nome).ToListAsync());

    [Authorize(Roles = "Admin")]
    public IActionResult Criar() => View("Form", new Categoria());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(Categoria c)
    {
        if (!ModelState.IsValid) return View("Form", c);
        _db.Categorias.Add(c);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Categoria cadastrada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Editar(int id)
    {
        var c = await _db.Categorias.FindAsync(id);
        return c == null ? NotFound() : View("Form", c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Editar(int id, Categoria c)
    {
        if (id != c.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", c);
        _db.Update(c);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Categoria atualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id)
    {
        var c = await _db.Categorias.FindAsync(id);
        if (c == null) return NotFound();
        try
        {
            _db.Categorias.Remove(c);
            await _db.SaveChangesAsync();
            TempData["Sucesso"] = "Categoria excluída.";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir: existem produtos nesta categoria.";
        }
        return RedirectToAction(nameof(Index));
    }
}
    