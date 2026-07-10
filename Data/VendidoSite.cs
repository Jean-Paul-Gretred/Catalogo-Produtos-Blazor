using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_VENDIDO_SITE")]
    public class VendidoSite
    {
        [Column("PR_COD")]
        public string PR_COD { get; set; } = string.Empty;

        [Column("UN_COD")]
        public string UN_COD { get; set; } = string.Empty;

        [Column("VD_VLR_UNIT", TypeName = "money")]
        public decimal? VD_VLR_UNIT { get; set; }

        [Column("VD_COD_BAR")]
        public string? VD_COD_BAR { get; set; }

        [Column("VD_VENDIDO")]
        public string? VD_VENDIDO { get; set; }

        [Column("PM_DAT_INICIO")]
        public DateTime? PM_DAT_INICIO { get; set; }

        [Column("PM_DAT_FIM")]
        public DateTime? PM_DAT_FIM { get; set; }

        [Column("IM_VLR_UNIT", TypeName = "money")]
        public decimal? IM_VLR_UNIT { get; set; }

        [Column("VD_WEB_EXIBIR")]
        public string? VD_WEB_EXIBIR { get; set; }

        [Column("VD_WEB_DESTAQUE")]
        public string? VD_WEB_DESTAQUE { get; set; }

        [Column("VD_WEB_LANÇAMENTO")]
        public string? VD_WEB_LANCAMENTO { get; set; }

        [Column("VD_WEB_PROMOÇÃO")]
        public string? VD_WEB_PROMOCAO { get; set; }

        [Column("VD_WEB_MAIS_VENDIDO")]
        public string? VD_WEB_MAIS_VENDIDO { get; set; }
    }
}