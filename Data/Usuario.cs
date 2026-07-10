using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CatalogoProdutosBlazor.Data
{
    [Table("T_USUARIO_SITE")]
    public class Usuario
    {
        [Key]
        [Column("US_ID")]
        public int Id { get; set; }

        [Column("US_NOME"), StringLength(150)]
        public string Nome { get; set; } = default!;

        [Column("US_EMAIL"), StringLength(256)]
        public string Email { get; set; } = default!;

        [Column("US_TEL"), StringLength(20)]
        public string? Telefone { get; set; }

        [Column("US_CNPJ"), StringLength(20)]
        public string? CNPJ { get; set; }

        [NotMapped, StringLength(60)]
        public string? RazaoSocial { get; set; }

        [Column("US_SENHA_HASH"), StringLength(200)]
        public string PasswordHash { get; set; } = default!;

        // no banco novo é varchar(1): 'A' ativo
        [NotMapped]
        public bool IsActive
        {
            get => string.Equals(Status, "A", StringComparison.OrdinalIgnoreCase);
            set => Status = value ? "A" : "I";
        }

        [Column("US_STATUS"), StringLength(1)]
        public string Status { get; set; } = "A";

        [Column("US_DAT_CAD")]
        public DateTime CreatedAt { get; set; }

        [Column("US_DAT_ULT_ACESSO")]
        public DateTime? LastLoginAt { get; set; }
    }
}
