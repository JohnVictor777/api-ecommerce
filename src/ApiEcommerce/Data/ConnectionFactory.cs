using ApiEcommerce.Models;
using ApiEcommerce.Shared;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Data
{
    public class ConnectionFactory : DbContext
    {
        public ConnectionFactory(DbContextOptions<ConnectionFactory> options) : base(options)
        {
        }

        // Define os DbSet para cada entidade do seu modelo
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<Carrinho> Carrinhos { get; set; }
        public DbSet<ItemCarrinho> ItensCarrinho { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(usuario =>
            {
                usuario.Property(u => u.Email).HasMaxLength(256);
                usuario.HasIndex(u => u.Email).IsUnique();
                usuario.Property(u => u.Role).HasMaxLength(20).HasDefaultValue(Roles.User);
            });

            modelBuilder.Entity<Produto>()
                .Property(p => p.Preco)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Pedido>(pedido =>
            {
                pedido.Property(p => p.Total).HasPrecision(18, 2);
                pedido.HasOne(p => p.Usuario)
                    .WithMany()
                    .HasForeignKey(p => p.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ItemPedido>()
                .Property(i => i.PrecoUnitario)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Pagamento>()
                .Property(p => p.Valor)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ItemCarrinho>()
                .Property(i => i.PrecoUnitario)
                .HasPrecision(18, 2);
        }
    }
}
