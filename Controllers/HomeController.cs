using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PulsoCia.Data;

namespace PulsoCia.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var destaques = await _db.Produtos.Include(p => p.Marca)
            .Where(p => p.Ativo && p.Destaque && p.Estoque > 0)
            .OrderBy(p => p.Nome).Take(8).ToListAsync();
        return View(destaques);
    }

    public IActionResult Sobre() => View();

    public IActionResult Contato() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Contato(string nome, string email, string mensagem)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mensagem))
        {
            TempData["Erro"] = "Preencha todos os campos.";
            return View();
        }
        // Em um sistema real, aqui seria enviado um e-mail ou salvo no banco.
        TempData["Sucesso"] = "Mensagem enviada! Responderemos em breve.";
        return RedirectToAction(nameof(Contato));
    }
}
