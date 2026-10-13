using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PulsoCia.Models;

public class Usuario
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

    [Required(ErrorMessage = "Selecione o perfil.")]
    public string Perfil { get; set; } = "Vendedor"; // Admin ou Vendedor
}
