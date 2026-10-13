using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PulsoCia.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(60)]
    public string Nome { get; set; } = "";

    [Display(Name = "Descrição")]
    [StringLength(200)]
    public string? Descricao { get; set; }

    [ValidateNever] public List<Produto> Produtos { get; set; } = new();
}
