using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PulsoCia.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(120)]
    public string Email { get; set; } = "";

    [BindNever, ValidateNever] public string SenhaHash { get; set; } = "";

    [StringLength(20)] public string? Telefone { get; set; }

    [Display(Name = "Endereço")]
    [StringLength(250)]
    public string? Endereco { get; set; }

    public DateTime DataCadastro { get; set; } = DateTime.Now;

    [ValidateNever] public List<Pedido> Pedidos { get; set; } = new();
}
