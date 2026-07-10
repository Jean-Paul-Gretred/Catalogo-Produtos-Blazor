using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    public class HomeDestaqueItem
    {
        [Column("RankCategoria")]
        public long RankCategoria { get; set; }

        [Column("GP_COD")]
        public string GP_COD { get; set; } = "";

        [Column("GP_DESCRICAO")]
        public string GP_DESCRICAO { get; set; } = "";

        [Column("CategoriaQtdVendida")]
        public decimal CategoriaQtdVendida { get; set; }

        [Column("CategoriaTotalPedidos")]
        public int CategoriaTotalPedidos { get; set; }

        [Column("RankProduto")]
        public long RankProduto { get; set; }

        [Column("PR_COD")]
        public string PR_COD { get; set; } = "";

        [Column("UN_COD")]
        public string UN_COD { get; set; } = "";

        [Column("PR_DESCRICAO")]
        public string PR_DESCRICAO { get; set; } = "";

        [Column("VD_COD_BAR")]
        public string? VD_COD_BAR { get; set; }

        [Column("VD_VLR_UNIT")]
        public decimal? VD_VLR_UNIT { get; set; }

        [Column("PR_COD_FOR")]
        public string? PR_COD_FOR { get; set; }

        [Column("PR_MOD_FOR")]
        public string? PR_MOD_FOR { get; set; }

        [Column("EMB_MASTER")]
        public string? EMB_MASTER { get; set; }

        [Column("ProdutoQtdVendida")]
        public decimal ProdutoQtdVendida { get; set; }

        [Column("ProdutoTotalPedidos")]
        public int ProdutoTotalPedidos { get; set; }
    }
}
