using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PulsoCia.Models;

public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(120)]
    public string Nome { get; set; } = "";

    [Display(Name = "Descrição")]
    [StringLength(1000)]
    public string? Descricao { get; set; }

    [Display(Name = "Preço (R$)")]
    [Range(0.01, 100000, ErrorMessage = "Informe um preço válido.")]
    public decimal Preco { get; set; }

    [Range(0, 100000, ErrorMessage = "Estoque inválido.")]
    public int Estoque { get; set; }

    [Display(Name = "Imagem (URL)")]
    [StringLength(500)]
    public string? ImagemUrl { get; set; }

    [Display(Name = "Categoria")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione a categoria.")]
    public int CategoriaId { get; set; }

    [Display(Name = "Marca")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione a marca.")]
    public int MarcaId { get; set; }

    public bool Ativo { get; set; } = true;
    public bool Destaque { get; set; }

    [ValidateNever] public Categoria? Categoria { get; set; }
    [ValidateNever] public Marca? Marca { get; set; }
}
