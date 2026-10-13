using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Models;
using PulsoCia.ViewModels;

namespace PulsoCia.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : AdminController
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalProdutos = await _db.Produtos.CountAsync(),
            TotalClientes = await _db.Clientes.CountAsync(),
            TotalPedidos = await _db.Pedidos.CountAsync(),
            TotalVendas = await _db.Pedidos.Where(p => p.Status != "Cancelado").SumAsync(p => (decimal?)p.ValorTotal) ?? 0,
            EstoqueBaixo = await _db.Produtos.Where(p => p.Estoque <= 5).OrderBy(p => p.Estoque).Take(8).ToListAsync(),
            UltimosPedidos = await _db.Pedidos.Include(p => p.Cliente).OrderByDescending(p => p.DataPedido).Take(5).ToListAsync()
        };
        return View(vm);
    }
}
