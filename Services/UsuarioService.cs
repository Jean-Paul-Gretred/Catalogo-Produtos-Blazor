using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CatalogoProdutosBlazor.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CatalogoProdutosBlazor.Services;

public class UsuarioService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly IHttpContextAccessor _http;
    private readonly IMemoryCache _cache;

    public UsuarioService(
        AppDbContext db,
        IPasswordHasher<Usuario> hasher,
        IHttpContextAccessor http,
        IMemoryCache cache)
    {
        _db = db;
        _hasher = hasher;
        _http = http;
        _cache = cache;
    }

    public async Task<(bool ok, string? msg, string? ticket)> RegistrarCriandoTicketAsync(RegisterVm vm)
    {
        var email = vm.Email.Trim();

        if (await _db.Usuarios.AnyAsync(u => u.Email == email))
            return (false, "Já existe um usuário com este e-mail.", null);

        if (string.IsNullOrWhiteSpace(vm.CNPJ))
            return (false, "CNPJ é obrigatório.", null);

        var cnpj = CnpjValidator.NormalizarCNPJAlpha(vm.CNPJ);
        if (!CnpjValidator.ValidaCNPJAlpha(cnpj))
            return (false, "CNPJ inválido.", null);

        if (await _db.Usuarios.AnyAsync(u => u.CNPJ == cnpj))
            return (false, "Já existe um usuário com este CNPJ.", null);

        var u = new Usuario
        {
            Nome = vm.Nome.Trim(),
            Email = email,
            Telefone = string.IsNullOrWhiteSpace(vm.Telefone) ? null : vm.Telefone.Trim(),
            CNPJ = cnpj,
            Status = "I",
            CreatedAt = DateTime.Now
        };

        u.PasswordHash = _hasher.HashPassword(u, vm.Senha);

        _db.Usuarios.Add(u);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (EhViolacaoUnica(ex))
        {
            return (false, "Já existe um usuário com este CNPJ ou e-mail.", null);
        }

        return (true, "Cadastro recebido. Sua conta ficará disponível após a aprovação da loja.", null);
    }

    public async Task<(bool ok, string? msg, string? ticket)> ValidarLoginCriandoTicketAsync(LoginVm vm)
    {
        var email = vm.Email.Trim();

        var u = await _db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email);

        if (u is null)
            return (false, "Usuário ou senha inválidos.", null);

        var vr = _hasher.VerifyHashedPassword(u, u.PasswordHash, vm.Senha);
        if (vr == PasswordVerificationResult.Failed)
            return (false, "Usuário ou senha inválidos.", null);

        if (!UsuarioEstaAtivo(u))
            return (false, "Cadastro aguardando aprovação da loja.", null);

        await _db.Usuarios
            .Where(x => x.Id == u.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.LastLoginAt, DateTime.Now));

        var ticket = CriarTicket(u.Id);
        return (true, null, ticket);
    }

    public async Task<bool> CompletarLoginPorTicketAsync(string ticket)
    {
        if (!_cache.TryGetValue<int>(Key(ticket), out var userId))
            return false;

        _cache.Remove(Key(ticket));

        var u = await _db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId);
        if (u is null || !UsuarioEstaAtivo(u))
            return false;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.Nome),
            new Claim(ClaimTypes.Email, u.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await _http.HttpContext!.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });

        return true;
    }

    public async Task LogoutAsync()
    {
        await _http.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private string CriarTicket(int userId)
    {
        var t = Guid.NewGuid().ToString("N");
        _cache.Set(Key(t), userId, TimeSpan.FromMinutes(2));
        return t;
    }

    private static bool UsuarioEstaAtivo(Usuario? usuario)
        => string.Equals(usuario?.Status?.Trim(), "A", StringComparison.OrdinalIgnoreCase);

    private static string Key(string t) => "login-ticket:" + t;

    public sealed class UsuarioEditarVm
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string Nome { get; set; } = "";

        [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$",
            ErrorMessage = "Formato de telefone inválido. Use DDD + número.")]
        public string? Telefone { get; set; }

        [Required(ErrorMessage = "CNPJ é obrigatório.")]
        [CnpjAlpha]
        public string CNPJ { get; set; } = "";

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = "";

        [StringLength(100, MinimumLength = 6, ErrorMessage = "A nova senha deve ter no mínimo 6 caracteres.")]
        public string? NovaSenha { get; set; }

        [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não conferem.")]
        public string? ConfirmarSenha { get; set; }
    }

    public async Task<UsuarioEditarVm> GetMeusDadosAsync()
    {
        var idStr = _http.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(idStr, out var id))
            throw new InvalidOperationException("Não autenticado.");

        var u = await _db.Usuarios.FindAsync(id)
            ?? throw new InvalidOperationException("Usuário não encontrado.");

        return new UsuarioEditarVm
        {
            Nome = u.Nome,
            Telefone = u.Telefone,
            CNPJ = u.CNPJ ?? "",
            Email = u.Email
        };
    }

    public async Task<(bool ok, string? msg)> SalvarMeusDadosAsync(UsuarioEditarVm vm)
    {
        var idStr = _http.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(idStr, out var id))
            return (false, "Não autenticado.");

        var u = await _db.Usuarios.FindAsync(id);
        if (u is null)
            return (false, "Usuário não encontrado.");

        if (string.IsNullOrWhiteSpace(vm.CNPJ))
            return (false, "CNPJ é obrigatório.");

        var cnpj = CnpjValidator.NormalizarCNPJAlpha(vm.CNPJ);
        if (!CnpjValidator.ValidaCNPJAlpha(cnpj))
            return (false, "CNPJ inválido.");

        if (await _db.Usuarios.AnyAsync(x => x.Id != id && x.CNPJ == cnpj))
            return (false, "Já existe um usuário com este CNPJ.");

        u.Nome = vm.Nome.Trim();
        u.Telefone = string.IsNullOrWhiteSpace(vm.Telefone) ? null : vm.Telefone.Trim();
        u.CNPJ = cnpj;

        if (!string.IsNullOrWhiteSpace(vm.NovaSenha) || !string.IsNullOrWhiteSpace(vm.ConfirmarSenha))
        {
            if (vm.NovaSenha != vm.ConfirmarSenha)
                return (false, "As senhas não conferem.");

            u.PasswordHash = _hasher.HashPassword(u, vm.NovaSenha!);
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (EhViolacaoUnica(ex))
        {
            return (false, "Já existe um usuário com este CNPJ ou e-mail.");
        }

        return (true, null);
    }

    private static bool EhViolacaoUnica(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql &&
               sql.Errors.Cast<Microsoft.Data.SqlClient.SqlError>().Any(e => e.Number is 2601 or 2627);
    }
}
