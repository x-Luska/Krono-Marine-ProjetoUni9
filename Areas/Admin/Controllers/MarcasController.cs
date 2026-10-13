using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Models;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
public class MarcasController : AdminController
{
    private readonly AppDbContext _db;
    public MarcasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Marcas.OrderBy(m => m.Nome).ToListAsync());

    [Authorize(Roles = "Admin")]
    public IActionResult Criar() => View("Form", new Marca());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(Marca m)
    {
        if (!ModelState.IsValid) return View("Form", m);
        _db.Marcas.Add(m);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Marca cadastrada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Editar(int id)
    {
        var m = await _db.Marcas.FindAsync(id);
        return m == null ? NotFound() : View("Form", m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Editar(int id, Marca m)
    {
        if (id != m.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", m);
        _db.Update(m);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Marca atualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id)
    {
        var m = await _db.Marcas.FindAsync(id);
        if (m == null) return NotFound();
        try
        {
            _db.Marcas.Remove(m);
            await _db.SaveChangesAsync();
            TempData["Sucesso"] = "Marca excluída.";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir: existem produtos desta marca.";
        }
        return RedirectToAction(nameof(Index));
    }
}
