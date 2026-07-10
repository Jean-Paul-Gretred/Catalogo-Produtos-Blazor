using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    // Esta classe representa a VIEW V_VENDIDO_SITE,
    // para manter compatibilidade com o restante do site.
    public class Product
    {
        [Column("PR_COD"), StringLength(15)]
        public string PR_COD { get; set; } = string.Empty;

        [Column("UN_COD"), StringLength(6)]
        public string UN_COD { get; set; } = string.Empty;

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

        // No banco novo o nome físico é EMB_MASTER
        [Column("EMB_MASTER"), StringLength(15)]
        public string? EMB { get; set; }

        [Column("VD_VLR_UNIT", TypeName = "money")]
        public decimal? VD_VLR_UNIT { get; set; }

        [Column("VD_COD_BAR"), StringLength(14)]
        public string? VD_COD_BAR { get; set; }

        [Column("VD_VENDIDO"), StringLength(1)]
        public string? VD_VENDIDO { get; set; }

        [Column("PM_DAT_INICIO")]
        public DateTime? PM_DAT_INICIO { get; set; }

        [Column("PM_DAT_FIM")]
        public DateTime? PM_DAT_FIM { get; set; }

        [Column("IM_VLR_UNIT", TypeName = "money")]
        public decimal? IM_VLR_UNIT { get; set; }

        [Column("VD_WEB_EXIBIR"), StringLength(1)]
        public string? VD_WEB_EXIBIR { get; set; }

        [Column("VD_WEB_DESTAQUE"), StringLength(1)]
        public string? VD_WEB_DESTAQUE { get; set; }

        [Column("VD_WEB_LANÇAMENTO"), StringLength(1)]
        public string? VD_WEB_LANCAMENTO { get; set; }

        [Column("VD_WEB_PROMOÇÃO"), StringLength(1)]
        public string? VD_WEB_PROMOCAO { get; set; }

        [Column("VD_WEB_MAIS_VENDIDO"), StringLength(1)]
        public string? VD_WEB_MAIS_VENDIDO { get; set; }

        // compatibilidade com código antigo que ainda possa usar essas props
        [NotMapped]
        public DateTime? PR_DAT_ALTER { get; set; }

        [NotMapped]
        public DateTime? VD_DAT_ALTER { get; set; }
    }
}