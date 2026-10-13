using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.ViewModels;

namespace PulsoCia.Controllers;

public class CatalogoController : Controller
{
    private readonly AppDbContext _db;
    public CatalogoController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? busca, int? categoriaId, int? marcaId, string? precoMax, string? ordem)
    {
        var q = _db.Produtos.Include(p => p.Marca).Include(p => p.Categoria).Where(p => p.Ativo);

        if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(p => p.Nome.Contains(busca));
        if (categoriaId.HasValue) q = q.Where(p => p.CategoriaId == categoriaId);
        if (marcaId.HasValue) q = q.Where(p => p.MarcaId == marcaId);
        if (decimal.TryParse(precoMax, NumberStyles.Number, CultureInfo.CurrentCulture, out var max) && max > 0)
            q = q.Where(p => p.Preco <= max);

        q = ordem switch
        {
            "menor" => q.OrderBy(p => p.Preco),
            "maior" => q.OrderByDescending(p => p.Preco),
            _ => q.OrderBy(p => p.Nome)
        };

        var vm = new CatalogoViewModel
        {
            Produtos = await q.ToListAsync(),
            Categorias = await _db.Categorias.OrderBy(c => c.Nome).ToListAsync(),
            Marcas = await _db.Marcas.OrderBy(m => m.Nome).ToListAsync(),
            Busca = busca, CategoriaId = categoriaId, MarcaId = marcaId, PrecoMax = precoMax, Ordem = ordem
        };
        return View(vm);
    }

    public async Task<IActionResult> Detalhes(int id)
    {
        var produto = await _db.Produtos.Include(p => p.Marca).Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);
        if (produto == null) return NotFound();
        return View(produto);
    }
}
