using TP5KidsStore.Models;
using TP5KidsStore.Helpers;
using System.Linq;

namespace TP5KidsStore.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // ===== Usuário de teste =====
            if (!context.Usuarios.Any())
            {
                var usuario = new Usuario
                {
                    Nome = "Test User",
                    Email = "teste@teste.com",
                    Senha = PasswordHasher.Hash("123456"),
                    Telefone = "999999999"
                };
                context.Usuarios.Add(usuario);
                context.SaveChanges();
            }

            // ===== Categorias =====
            if (!context.Categorias.Any())
            {
                var categorias = new Categoria[]
                {
                    new Categoria { Nome = "Brinquedos" },
                    new Categoria { Nome = "Acessórios Escola" }
                };
                context.Categorias.AddRange(categorias);
                context.SaveChanges();
            }

            // ===== Produtos =====
            if (!context.Produtos.Any())
            {
                var categorias = context.Categorias.ToArray();

                var produtos = new Produto[]
                {
                    new Produto { Nome = "Pop-It", Codigo="P001", Descricao="Pop-It divertido para crianças", Preco = 25.50M, CategoriaId = categorias[0].CategoriaId },
                    new Produto { Nome = "Bolinha Anti-Stress", Codigo="P002", Descricao="Bolinha para aliviar o estresse", Preco = 15.00M, CategoriaId = categorias[0].CategoriaId },
                    new Produto { Nome = "Massinha de Modelar", Codigo="P003", Descricao="Kit de massinhas atóxica", Preco = 8.00M, CategoriaId = categorias[0].CategoriaId },
                    new Produto { Nome = "Toalha Infantil", Codigo="A001", Descricao="Toalha macia para crianças", Preco = 18.00M, CategoriaId = categorias[1].CategoriaId },
                    new Produto { Nome = "Lancheira", Codigo="A002", Descricao="Lancheira térmica para escola", Preco = 65.00M, CategoriaId = categorias[1].CategoriaId },
                    new Produto { Nome = "Garrafinha", Codigo="A003", Descricao="Garrafinha infantil de água", Preco = 69.50M, CategoriaId = categorias[1].CategoriaId }
                };
                context.Produtos.AddRange(produtos);
                context.SaveChanges();
            }
        }
    }
}
