using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PulsoCia.Models;

public static class StatusPedido
{
    public const string Pendente = "Pendente";
    public static readonly string[] Todos = { "Pendente", "Pago", "Enviado", "Entregue", "Cancelado" };
}

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataPedido { get; set; } = DateTime.Now;
    public string Status { get; set; } = StatusPedido.Pendente;
    public decimal ValorTotal { get; set; }

    [ValidateNever] public Cliente? Cliente { get; set; }
    [ValidateNever] public List<ItemPedido> Itens { get; set; } = new();
}

public class ItemPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }

    public Pedido? Pedido { get; set; }
    public Produto? Produto { get; set; }
}
