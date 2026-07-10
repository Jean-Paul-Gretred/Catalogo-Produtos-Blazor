using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_PRODUTO_GP")]
    public class ProdutoGp
    {
        [Column("PR_COD")]
        public string PR_COD { get; set; } = string.Empty;

        [Column("PG_ITEM")]
        public int PG_ITEM { get; set; }

        [Column("GP_COD")]
        public string? GP_COD { get; set; }

        [Column("SP_COD")]
        public string? SP_COD { get; set; }

        [Column("PG_DAT_ALTER")]
        public DateTime? PG_DAT_ALTER { get; set; }
    }
}