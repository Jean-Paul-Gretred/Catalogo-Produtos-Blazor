using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_SUBGRUPO_PRODUTO")]
    public class SubGrupoProduto
    {
        [Column("GP_COD"), StringLength(15)]
        public string GP_COD { get; set; } = string.Empty;

        [Column("SP_COD"), StringLength(3)]
        public string SP_COD { get; set; } = string.Empty;

        [Column("SP_DESCRIÇÃO"), StringLength(50)]
        public string SP_DESCRICAO { get; set; } = string.Empty;

        [Column("SP_DAT_ALTER")]
        public DateTime? SP_DAT_ALTER { get; set; }
    }
}