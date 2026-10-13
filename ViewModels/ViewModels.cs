using System.ComponentModel.DataAnnotations;
using PulsoCia.Models;

namespace PulsoCia.ViewModels;

public class CatalogoViewModel
{
    public List<Produto> Produtos { get; set; } = new();
    public List<Categoria> Categorias { get; set; } = new();
    public List<Marca> Marcas { get; set; } = new();
    public string? Busca { get; set; }
    public int? CategoriaId { get; set; }
    public int? MarcaId { get; set; }
    public string? PrecoMax { get; set; }
    public string? Ordem { get; set; }
}

public class CarrinhoItem
{
    public Produto Produto { get; set; } = null!;
    public int Quantidade { get; set; }
    public decimal Subtotal => Produto.Preco * Quantidade;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public class CadastroViewModel
{
    [Required(ErrorMessage = "Informe seu nome.")][StringLength(100)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail.")][EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = "";

    [StringLength(20)] public string? Telefone { get; set; }

    [Display(Name = "Endereço")][StringLength(250)]
    public string? Endereco { get; set; }

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public string Senha { get; set; } = "";

    [Display(Name = "Confirmar senha")]
    [Compare("Senha", ErrorMessage = "As senhas não conferem.")]
    public string ConfirmarSenha { get; set; } = "";
}

public class DashboardViewModel
{
    public int TotalProdutos { get; set; }
    public int TotalClientes { get; set; }
    public int TotalPedidos { get; set; }
    public decimal TotalVendas { get; set; }
    public List<Produto> EstoqueBaixo { get; set; } = new();
    public List<Pedido> UltimosPedidos { get; set; } = new();
}
