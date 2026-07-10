using Microsoft.EntityFrameworkCore;

namespace CatalogoProdutosBlazor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        // Mantido para compatibilidade com o código atual do site.
        // Agora Product representa a VIEW V_VENDIDO_SITE.
        public DbSet<Product> Products => Set<Product>();

        // Novas entidades diretas
        public DbSet<ProdutoSite> ProdutosSite => Set<ProdutoSite>();
        public DbSet<VendidoSite> VendidosSite => Set<VendidoSite>();
        public DbSet<ProdutoGp> ProdutoGps => Set<ProdutoGp>();

        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

        public DbSet<GrupoProduto> GruposProduto => Set<GrupoProduto>();
        public DbSet<SubGrupoProduto> SubGruposProduto => Set<SubGrupoProduto>();
        public DbSet<VProdutoGpTodos> VProdutoGpTodos => Set<VProdutoGpTodos>();
        public DbSet<HomeDestaqueItem> HomeDestaques => Set<HomeDestaqueItem>();

        [DbFunction("fn_ValorUnitSite", "dbo")]
        public static decimal? ValorUnitSite(string prCod, string unCod)
            => throw new NotSupportedException();

        [DbFunction("fn_SeProdutoTemPromoçãoSite", "dbo")]
        public static string? SeProdutoTemPromocaoSite(string prCod, string unCod)
            => throw new NotSupportedException();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // Product -> VIEW V_VENDIDO_SITE
            // =========================
            modelBuilder.Entity<Product>(e =>
            {
                e.ToView("V_VENDIDO_SITE");
                e.HasKey(p => new { p.PR_COD, p.UN_COD });
            });

            // =========================
            // T_PRODUTO_SITE
            // =========================
            modelBuilder.Entity<ProdutoSite>(e =>
            {
                e.ToTable("T_PRODUTO_SITE");
                e.HasKey(x => x.PR_COD);
            });

            // =========================
            // T_VENDIDO_SITE
            // =========================
            modelBuilder.Entity<VendidoSite>(e =>
            {
                e.ToTable("T_VENDIDO_SITE");
                e.HasKey(x => new { x.PR_COD, x.UN_COD });
            });

            // =========================
            // T_PRODUTO_GP
            // =========================
            modelBuilder.Entity<ProdutoGp>(e =>
            {
                e.ToTable("T_PRODUTO_GP");
                e.HasKey(x => new { x.PR_COD, x.PG_ITEM });
            });

            // =========================
            // Usuário
            // =========================
            modelBuilder.Entity<Usuario>(e =>
            {
                e.ToTable("T_USUARIO_SITE");
                e.HasKey(x => x.Id);

                e.HasIndex(x => x.Email).IsUnique();
                e.HasIndex(x => x.CNPJ).IsUnique();
                e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
                e.Property(x => x.Email).HasMaxLength(256).IsRequired();
                e.Property(x => x.Telefone).HasMaxLength(20);
                e.Property(x => x.CNPJ).HasMaxLength(20).IsRequired();
                e.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
                e.Property(x => x.Status).HasMaxLength(1).IsRequired();
            });

            // =========================
            // Pedido
            // =========================
            modelBuilder.Entity<Pedido>(e =>
            {
                e.ToTable("T_PEDIDO_VENDA_SITE");
                e.HasKey(x => x.Id);

                e.HasMany(p => p.Itens)
                 .WithOne()
                 .HasForeignKey(i => i.PedidoId)
                 .HasPrincipalKey(p => p.Id);
            });

            modelBuilder.Entity<ItemPedido>(e =>
            {
                e.ToTable("T_ITEM_PEDIDO_VENDA_SITE");
                e.HasKey(x => new { x.PedidoId, x.Id });
            });

            // =========================
            // Grupo/Subgrupo
            // =========================
            modelBuilder.Entity<GrupoProduto>(e =>
            {
                e.ToTable("T_GRUPO_PRODUTO");
                e.HasKey(x => x.GP_COD);
            });

            modelBuilder.Entity<SubGrupoProduto>(e =>
            {
                e.ToTable("T_SUBGRUPO_PRODUTO");
                e.HasKey(x => new { x.GP_COD, x.SP_COD });
            });

            // =========================
            // View de todos os grupos do produto
            // =========================
            modelBuilder.Entity<VProdutoGpTodos>(e =>
            {
                e.HasNoKey();
                e.ToView("V_PRODUTO_GP_TODOS_SITE");
            });

            modelBuilder.Entity<HomeDestaqueItem>(e =>
            {
                e.HasNoKey();
            });
        }
    }
}
