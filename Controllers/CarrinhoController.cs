using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;
using PulsoCia.Helpers;
using PulsoCia.Models;
using PulsoCia.ViewModels;

namespace PulsoCia.Controllers;

public class CarrinhoController : Controller
{
    private const string Chave = "carrinho";
    private readonly AppDbContext _db;
    public CarrinhoController(AppDbContext db) => _db = db;

    private Dictionary<int, int> Obter() => HttpContext.Session.GetObject<Dictionary<int, int>>(Chave) ?? new();
    private void Salvar(Dictionary<int, int> c) => HttpContext.Session.SetObject(Chave, c);

    public async Task<IActionResult> Index()
    {
        var carrinho = Obter();
        var ids = carrinho.Keys.ToList();
        var produtos = await _db.Produtos.Where(p => ids.Contains(p.Id) && p.Ativo).ToListAsync();
        var itens = produtos
            .Select(p => new CarrinhoItem { Produto = p, Quantidade = Math.Min(carrinho[p.Id], p.Estoque) })
            .Where(i => i.Quantidade > 0).ToList();
        return View(itens);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(int id, int quantidade = 1)
    {
        var p = await _db.Produtos.FindAsync(id);
        if (p == null || !p.Ativo) return NotFound();
        if (p.Estoque <= 0)
        {
            TempData["Erro"] = "Produto esgotado.";
            return RedirectToAction("Detalhes", "Catalogo", new { id });
        }
        var c = Obter();
        c.TryGetValue(id, out var atual);
        c[id] = Math.Min(atual + Math.Max(quantidade, 1), p.Estoque);
        Salvar(c);
        TempData["Sucesso"] = $"{p.Nome} adicionado ao carrinho.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Atualizar(int id, int quantidade)
    {
        var c = Obter();
        if (quantidade <= 0) c.Remove(id); else c[id] = quantidade;
        Salvar(c);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remover(int id)
    {
        var c = Obter();
        c.Remove(id);
        Salvar(c);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Finalizar()
    {
        var carrinho = Obter();
        if (carrinho.Count == 0) return RedirectToAction(nameof(Index));

        var clienteId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var ids = carrinho.Keys.ToList();
        var produtos = await _db.Produtos.Where(p => ids.Contains(p.Id) && p.Ativo).ToListAsync();

        var pedido = new Pedido { ClienteId = clienteId, DataPedido = DateTime.Now };
        foreach (var p in produtos)
        {
            var qtd = carrinho[p.Id];
            if (qtd > p.Estoque)
            {
                TempData["Erro"] = $"Estoque insuficiente para {p.Nome} (disponível: {p.Estoque}).";
                return RedirectToAction(nameof(Index));
            }
            pedido.Itens.Add(new ItemPedido { ProdutoId = p.Id, Quantidade = qtd, PrecoUnitario = p.Preco });
            p.Estoque -= qtd; // baixa de estoque
        }
        if (pedido.Itens.Count == 0) return RedirectToAction(nameof(Index));

        pedido.ValorTotal = pedido.Itens.Sum(i => i.PrecoUnitario * i.Quantidade);
        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        Salvar(new Dictionary<int, int>());
        TempData["Sucesso"] = $"Pedido #{pedido.Id} realizado com sucesso!";
        return RedirectToAction("MeusPedidos", "Conta");
    }
}
