using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {
        }

        //MAPEAMENTO DOS CONJUNTOS DE DADOS (Tabelas/ntidades)
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Carrinho> Carrinhos { get; set; }
        public DbSet<CarrinhoItem> CarrinhoItens { get; set; }

        //public DbSet<ProdutoVitrineDto> ProdutosVitrine { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProdutoVitrineDto>().HasNoKey();

            //MAPEAMENTO EXPLÍCITO DA ENTIDADE CATEGORIA
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categorias");
                entity.HasKey(c => c.IdCategoria);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            });

            //MAPAEMENTO EXPLÍCITO DE ENTIDADE PRODUTO
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("Produtos");
                entity.HasKey(p => p.IdProduto);
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                entity.Property(P => P.Preco).HasColumnType("decimal(10,2)");

                //CONFIGURAÇÃO DO RELACIONAMENTO (CHAVE ESTRANGEIRA)
                entity.HasOne(p => p.Categoria)
                      .WithMany()
                      .HasForeignKey(p => p.IdCategoria);
            });

        }
    }
}
