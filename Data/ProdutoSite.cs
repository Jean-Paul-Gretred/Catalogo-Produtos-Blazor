using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_PRODUTO_SITE")]
    public class ProdutoSite
    {
        [Key]
        [Column("PR_COD"), StringLength(15)]
        public string PR_COD { get; set; } = string.Empty;

        [Column("PR_DESCRICAO"), StringLength(200)]
        public string PR_DESCRICAO { get; set; } = string.Empty;

        [Column("PR_SAI_TAB"), StringLength(1)]
        public string? PR_SAI_TAB { get; set; }

        [Column("PR_COD_FOR"), StringLength(70)]
        public string? PR_COD_FOR { get; set; }

        [Column("PR_MOD_FOR"), StringLength(70)]
        public string? PR_MOD_FOR { get; set; }

        [Column("GP_COD"), StringLength(15)]
        public string? GP_COD { get; set; }

        [Column("SP_COD"), StringLength(3)]
        public string? SP_COD { get; set; }

        // mantive o nome EMB para facilitar compatibilidade no restante do site
        [Column("EMB_MASTER"), StringLength(15)]
        public string? EMB { get; set; }
    }
}