using System.ComponentModel.DataAnnotations;

namespace CatalogoProdutosBlazor.Data
{
    public class RegisterVm
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string Nome { get; set; } = "";

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = "";

        [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$",
            ErrorMessage = "Formato de telefone inválido. Use DDD + número.")]
        public string? Telefone { get; set; }

        [Required(ErrorMessage = "CNPJ é obrigatório.")]
        [CnpjAlpha]
        public string CNPJ { get; set; } = "";

        [Required, StringLength(100, MinimumLength = 6)]
        public string Senha { get; set; } = "";

        [Required, Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
        public string ConfirmarSenha { get; set; } = "";
    }

    public class LoginVm
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Senha { get; set; } = "";

        public bool Lembrar { get; set; } = true;
    }
}
