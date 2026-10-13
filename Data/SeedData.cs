using PulsoCia.Helpers;
using PulsoCia.Models;

namespace PulsoCia.Data;

public static class SeedData
{
    public static void Popular(AppDbContext db)
    {
        if (!db.Usuarios.Any())
        {
            db.Usuarios.AddRange(
                new Usuario { Nome = "Administrador", Email = "admin@pulsocia.com", SenhaHash = SenhaHelper.Hash("Admin@123"), Perfil = "Admin" },
                new Usuario { Nome = "Vendedor", Email = "vendedor@pulsocia.com", SenhaHash = SenhaHelper.Hash("Vendedor@123"), Perfil = "Vendedor" });
        }

        if (!db.Categorias.Any())
        {
            db.Categorias.AddRange(
                new Categoria { Nome = "Analógico", Descricao = "Clássicos de ponteiro" },
                new Categoria { Nome = "Digital", Descricao = "Visor digital, prático e resistente" },
                new Categoria { Nome = "Esportivo", Descricao = "Resistentes à água e ao dia a dia" },
                new Categoria { Nome = "Smartwatch", Descricao = "Relógios inteligentes" });
            db.Marcas.AddRange(
                new Marca { Nome = "Casio" }, new Marca { Nome = "Technos" }, new Marca { Nome = "Orient" },
                new Marca { Nome = "Champion" }, new Marca { Nome = "Mormaii" }, new Marca { Nome = "Condor" });
            db.SaveChanges();
        }

        if (!db.Produtos.Any())
        {
            int Cat(string n) => db.Categorias.First(c => c.Nome == n).Id;
            int Mar(string n) => db.Marcas.First(m => m.Nome == n).Id;
            string Img(string t) => "https://placehold.co/400x400/14213d/fca311?text=" + Uri.EscapeDataString(t);

            db.Produtos.AddRange(
                new Produto { Nome = "Casio Vintage Digital", Descricao = "Clássico digital com cronômetro e alarme. Resistente a respingos.", Preco = 229.90m, Estoque = 20, Categoria = db.Categorias.First(c => c.Nome == "Digital"), Marca = db.Marcas.First(m => m.Nome == "Casio"), ImagemUrl = Img("Casio Vintage"), Destaque = true },
                new Produto { Nome = "Technos Classic Slim", Descricao = "Analógico fino e elegante para o dia a dia e para o trabalho.", Preco = 349.90m, Estoque = 15, CategoriaId = Cat("Analógico"), MarcaId = Mar("Technos"), ImagemUrl = Img("Technos Slim"), Destaque = true },
                new Produto { Nome = "Orient Automático", Descricao = "Movimento automático, pulseira de aço inox.", Preco = 499.90m, Estoque = 8, CategoriaId = Cat("Analógico"), MarcaId = Mar("Orient"), ImagemUrl = Img("Orient Auto"), Destaque = true },
                new Produto { Nome = "Champion Dourado Feminino", Descricao = "Relógio feminino dourado com pulseira de aço.", Preco = 189.90m, Estoque = 25, CategoriaId = Cat("Analógico"), MarcaId = Mar("Champion"), ImagemUrl = Img("Champion Dourado"), Destaque = true },
                new Produto { Nome = "Mormaii Aventura 100m", Descricao = "Esportivo à prova d'água até 100 metros.", Preco = 279.90m, Estoque = 12, CategoriaId = Cat("Esportivo"), MarcaId = Mar("Mormaii"), ImagemUrl = Img("Mormaii Aventura"), Destaque = true },
                new Produto { Nome = "Condor Digital Sport", Descricao = "Digital esportivo com luz de fundo e cronômetro.", Preco = 149.90m, Estoque = 30, CategoriaId = Cat("Esportivo"), MarcaId = Mar("Condor"), ImagemUrl = Img("Condor Sport") },
                new Produto { Nome = "Casio G-Style Resistente", Descricao = "Robusto, resistente a impactos e à água.", Preco = 459.90m, Estoque = 6, CategoriaId = Cat("Esportivo"), MarcaId = Mar("Casio"), ImagemUrl = Img("Casio G-Style") },
                new Produto { Nome = "Technos Smart Fit", Descricao = "Smartwatch com notificações, batimentos e passos.", Preco = 399.90m, Estoque = 10, CategoriaId = Cat("Smartwatch"), MarcaId = Mar("Technos"), ImagemUrl = Img("Technos Smart"), Destaque = true },
                new Produto { Nome = "Condor Casual Couro", Descricao = "Analógico com pulseira de couro, visual casual.", Preco = 129.90m, Estoque = 3, CategoriaId = Cat("Analógico"), MarcaId = Mar("Condor"), ImagemUrl = Img("Condor Couro") },
                new Produto { Nome = "Champion Digital Unissex", Descricao = "Digital leve e colorido para todos os estilos.", Preco = 99.90m, Estoque = 40, CategoriaId = Cat("Digital"), MarcaId = Mar("Champion"), ImagemUrl = Img("Champion Digital") });
        }

        db.SaveChanges();
    }
}
