using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Models;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
public class PedidosController : AdminController
{
    private readonly AppDbContext _db;
    public PedidosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? status)
    {
        var q = _db.Pedidos.Include(p => p.Cliente).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(p => p.Status == status);
        ViewBag.Status = status;
        return View(await q.OrderByDescending(p => p.DataPedido).ToListAsync());
    }

    public async Task<IActionResult> Detalhes(int id)
    {
        var p = await _db.Pedidos.Include(x => x.Cliente).Include(x => x.Itens).ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(x => x.Id == id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarStatus(int id, string status)
    {
        var p = await _db.Pedidos.Include(x => x.Itens).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();
        if (!StatusPedido.Todos.Contains(status)) return BadRequest();

        // Se cancelar, devolve os itens ao estoque
        if (status == "Cancelado" && p.Status != "Cancelado")
        {
            foreach (var item in p.Itens)
            {
                var prod = await _db.Produtos.FindAsync(item.ProdutoId);
                if (prod != null) prod.Estoque += item.Quantidade;
            }
        }
        p.Status = status;
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Status atualizado.";
        return RedirectToAction(nameof(Detalhes), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var p = await _db.Pedidos.FindAsync(id);
        if (p == null) return NotFound();
        _db.Pedidos.Remove(p);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Pedido excluído.";
        return RedirectToAction(nameof(Index));
    }
}
