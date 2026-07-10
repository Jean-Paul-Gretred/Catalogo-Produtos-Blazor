using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_PEDIDO_VENDA_SITE")]
    public class Pedido
    {
        [Key]
        [Column("PV_ID")]
        public int Id { get; set; }

        [Column("US_ID")]
        public int UsuarioId { get; set; }

        [Column("PV_DATA")]
        public DateTime DataCriacao { get; set; }

        [Column("PV_STATUS")]
        public string? Status { get; set; } = "Carrinho";

        [Column("PV_OBS")]
        public string? Obs { get; set; }

        [Column("TV_COD_SERV")]
        public string? TV_COD_SERV { get; set; }

        [Column("PV_COD_SERV")]
        public string? PV_COD_SERV { get; set; }

        // No banco novo não existe coluna física de valor total.
        // O valor pode ser calculado pela soma dos itens ou por função SQL.
        [NotMapped]
        public decimal ValorTotal { get; set; }

        public List<ItemPedido> Itens { get; set; } = new();
    }

    [Table("T_ITEM_PEDIDO_VENDA_SITE")]
    public class ItemPedido
    {
        [Column("PV_ID")]
        public int PedidoId { get; set; }

        [Column("IP_ITEM")]
        public int Id { get; set; }

        [Column("PR_COD")]
        public string PR_COD { get; set; } = "";

        [Column("UN_COD")]
        public string UN_COD { get; set; } = "";

        [Column("IP_QTD_PEDIDA")]
        public decimal Qtde { get; set; }

        [Column("IP_QTD_ATENDIDA")]
        public decimal? QtdeAtendida { get; set; }

        [Column("IP_VLR_UNIT", TypeName = "money")]
        public decimal PrecoUnit { get; set; }

        [NotMapped]
        public decimal Subtotal =>
            (QtdeAtendida ?? Qtde) * PrecoUnit;
    }
}