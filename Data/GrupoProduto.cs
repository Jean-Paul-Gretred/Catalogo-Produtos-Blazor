using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_GRUPO_PRODUTO")]
    public class GrupoProduto
    {
        [Key]
        [Column("GP_COD"), StringLength(15)]
        public string GP_COD { get; set; } = string.Empty;

        [Column("GP_DESCRIÇÃO"), StringLength(50)]
        public string GP_DESCRICAO { get; set; } = string.Empty;

        [Column("GP_DAT_ALTER")]
        public DateTime? GP_DAT_ALTER { get; set; }
    }
}