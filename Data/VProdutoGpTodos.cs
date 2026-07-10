using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Keyless]
    public class VProdutoGpTodos
    {
        [Column("PR_COD")]
        public string PR_COD { get; set; } = string.Empty;

        [Column("GP_COD")]
        public string? GP_COD { get; set; }

        [Column("SP_COD")]
        public string? SP_COD { get; set; }
    }
}