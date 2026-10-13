using Microsoft.EntityFrameworkCore;
using PulsoCia.Models;

namespace PulsoCia.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Produto>().Property(p => p.Preco).HasPrecision(18, 2);
        mb.Entity<Pedido>().Property(p => p.ValorTotal).HasPrecision(18, 2);
        mb.Entity<ItemPedido>().Property(i => i.PrecoUnitario).HasPrecision(18, 2);

        mb.Entity<Cliente>().HasIndex(c => c.Email).IsUnique();
        mb.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();

        mb.Entity<Produto>().HasOne(p => p.Categoria).WithMany(c => c.Produtos)
            .HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Produto>().HasOne(p => p.Marca).WithMany(m => m.Produtos)
            .HasForeignKey(p => p.MarcaId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Pedido>().HasOne(p => p.Cliente).WithMany(c => c.Pedidos)
            .HasForeignKey(p => p.ClienteId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<ItemPedido>().HasOne(i => i.Pedido).WithMany(p => p.Itens)
            .HasForeignKey(i => i.PedidoId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<ItemPedido>().HasOne(i => i.Produto).WithMany()
            .HasForeignKey(i => i.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}
