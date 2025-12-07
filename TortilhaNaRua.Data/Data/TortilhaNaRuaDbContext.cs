using Microsoft.EntityFrameworkCore;
using TortilhaNaRua.Core.Models;

namespace TortilhaNaRua.Data.Data
{
    public class TortilhaNaRuaDbContext : DbContext
    {
        public TortilhaNaRuaDbContext(DbContextOptions<TortilhaNaRuaDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Pagamento)
                .WithOne(p => p.Pedido)
                .HasForeignKey<Pagamento>(p => p.PedidoId);

            // NOTE: If you change seed password hashing, update migrations or recreate database.
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario 
                { 
                    Id = 1, 
                    Nome = "Admin Food Truck", 
                    Email = "admin@tortilha.com", 
                    SenhaHash = "admin123", // TODO: re-seed with hashed password or migrate existing users
                    TipoUsuario = Core.Enums.TipoUsuario.Admin 
                }
            );

            modelBuilder.Entity<Produto>().HasData(
                new Produto 
                { 
                    Id = 1, 
                    Nome = "Taco de Carnitas", 
                    Descricao = "Carne de porco desfiada lentamente marinada.", 
                    Preco = 12.50M, 
                    ImagemUrl = "/images/produtos/tortilha-card.svg" 
                },
                new Produto 
                { 
                    Id = 2, 
                    Nome = "Burrito Supremo", 
                    Descricao = "Recheado com carne, arroz mexicano, queijo e feijão.", 
                    Preco = 32.00M, 
                    ImagemUrl = "/images/produtos/quesadilla-card.svg" 
                },
                new Produto 
                { 
                    Id = 3, 
                    Nome = "Margarita Limão", 
                    Descricao = "A clássica mexicana, refrescante e forte.", 
                    Preco = 18.00M, 
                    ImagemUrl = "/images/produtos/nachos-card.svg" 
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
