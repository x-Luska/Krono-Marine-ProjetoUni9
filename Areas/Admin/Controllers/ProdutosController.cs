using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Models;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ProdutosController : AdminController
{
    private readonly AppDbContext _db;
    public ProdutosController(AppDbContext db) => _db = db;

    private async Task CarregarListas(int? cat = null, int? marca = null)
    {
        ViewBag.Categorias = new SelectList(await _db.Categorias.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", cat);
        ViewBag.Marcas = new SelectList(await _db.Marcas.OrderBy(m => m.Nome).ToListAsync(), "Id", "Nome", marca);
    }

    // CONSULTAR
    public async Task<IActionResult> Index(string? busca)
    {
        var q = _db.Produtos.Include(p => p.Categoria).Include(p => p.Marca).AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(p => p.Nome.Contains(busca));
        ViewBag.Busca = busca;
        return View(await q.OrderBy(p => p.Nome).ToListAsync());
    }

    // SALVAR
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar()
    {
        await CarregarListas();
        return View("Form", new Produto());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Produto p)
    {
        if (!ModelState.IsValid) { await CarregarListas(p.CategoriaId, p.MarcaId); return View("Form", p); }
        _db.Produtos.Add(p);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Produto cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // ALTERAR
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Editar(int id)
    {
        var p = await _db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        await CarregarListas(p.CategoriaId, p.MarcaId);
        return View("Form", p);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Produto p)
    {
        if (id != p.Id) return BadRequest();
        if (!ModelState.IsValid) { await CarregarListas(p.CategoriaId, p.MarcaId); return View("Form", p); }
        _db.Update(p);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Produto atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // EXCLUIR
    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var p = await _db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        try
        {
            _db.Produtos.Remove(p);
            await _db.SaveChangesAsync();
            TempData["Sucesso"] = "Produto excluído.";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] = "Não é possível excluir: este produto já foi vendido. Desative-o desmarcando \"Ativo\".";
        }
        return RedirectToAction(nameof(Index));
    }
}
