using Microsoft.EntityFrameworkCore;
using TP5KidsStore.Models;


namespace TP5KidsStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItens { get; set; }
        public DbSet<EnderecoDeEntrega> Enderecos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Endereco)
                .WithOne(e => e.Pedido)
                .HasForeignKey<EnderecoDeEntrega>(e => e.PedidoId);
        }
    }
}
