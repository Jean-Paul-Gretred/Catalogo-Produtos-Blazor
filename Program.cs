using CatalogoProdutosBlazor.Data;
using CatalogoProdutosBlazor.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System;
using System.Globalization;
using System.Security.Claims;
using System.Security.Principal;

var builder = WebApplication.CreateBuilder(args);

//-----------LOCAL---------------------
//var servidor = builder.Configuration["servidor"];
//var banco = builder.Configuration["banco"];
//var conn = $"Server=db27921.public.databaseasp.net; Database=db27921; User Id=db27921; Password=cA#7Z5e_4@Nm; Encrypt=False; MultipleActiveResultSets=True;";
//builder.Services.AddDbContext<AppDbContext>(
//o => o.UseSqlServer(conn),
//contextLifetime: ServiceLifetime.Transient,
//optionsLifetime: ServiceLifetime.Singleton);
//builder.Services.AddDbContextFactory<AppDbContext>(options =>
//    options.UseSqlServer(conn));
//-----------NUVEM--------------------
// >>> USE a ConnectionStrings:DefaultConnection do appsettings(.Production).json
var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(
o => o.UseSqlServer(cs),
contextLifetime: ServiceLifetime.Transient,
optionsLifetime: ServiceLifetime.Singleton);
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(cs));
//--------------------------------------habilitar ou desabilitar dependendo da conexao


// Blazor Server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();   // << ESSENCIAL (registra SignalR)

// (outros services…)
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/login";
        opt.LogoutPath = "/logout";
        opt.AccessDeniedPath = "/acesso-negado";
        opt.ExpireTimeSpan = TimeSpan.FromDays(14);
        opt.SlidingExpiration = true;
        opt.Cookie.Name = "catalogo.auth";
    });

builder.Services.AddAuthorization();      // políticas no futuro, se quiser
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<IUserContext, UserContext>();
builder.Services.AddScoped<CarrinhoService>();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<CarrinhoState>();

var app = builder.Build();
// ===== Cultura pt-BR =====
var ptBR = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = ptBR;
CultureInfo.DefaultThreadCurrentUICulture = ptBR;

var locOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ptBR),
    SupportedCultures = new[] { ptBR },
    SupportedUICultures = new[] { ptBR }
};
app.UseRequestLocalization(locOptions);
// Arquivos estáticos padrão (wwwroot)
app.UseStaticFiles();

// Mapeamento /imagens (UNC em dev, wwwroot/uploads em prod) — se já tem, mantenha
var env = app.Services.GetRequiredService<IWebHostEnvironment>();
var cfgFolder = builder.Configuration["ImageFolderPath"];
string imagensPhysicalPath;
if (env.IsDevelopment() && !string.IsNullOrWhiteSpace(cfgFolder) && Directory.Exists(cfgFolder))
    imagensPhysicalPath = cfgFolder;
else
{
    imagensPhysicalPath = Path.Combine(env.WebRootPath, "uploads");
    Directory.CreateDirectory(imagensPhysicalPath);
}
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".webp"] = "image/webp";
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagensPhysicalPath),
    RequestPath = "/imagens",
    ContentTypeProvider = provider

});

// Mapeamento /marcas (UNC em dev, wwwroot/Marcas em prod)
var cfgMarcasFolder = builder.Configuration["MarcasFolderPath"];
string marcasPhysicalPath;
if (env.IsDevelopment() && !string.IsNullOrWhiteSpace(cfgMarcasFolder) && Directory.Exists(cfgMarcasFolder))
    marcasPhysicalPath = cfgMarcasFolder;
else
{
    marcasPhysicalPath = Path.Combine(env.WebRootPath, "Marcas");
    Directory.CreateDirectory(marcasPhysicalPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(marcasPhysicalPath),
    RequestPath = "/marcas",
    ContentTypeProvider = provider
});
app.UseRouting();

// (Opcional, se usa Razor Pages além do Blazor)
app.MapRazorPages();
app.UseAuthentication();
app.UseAuthorization();
/* ?? NOVO: endpoint HTTP que finaliza o login e grava o cookie */
app.MapGet("/auth/callback", async (string ticket, UsuarioService usuarioSvc) =>
{
    var ok = await usuarioSvc.CompletarLoginPorTicketAsync(ticket);
    return ok ? Results.Redirect("/") : Results.BadRequest("Ticket inválido/expirado.");
});
// Logout fora do circuito do Blazor
app.MapGet("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/"); // volta pra home
});
// Refresh de cookie/claims (fora do circuito Blazor) para refletir mudanças como Nome no header
app.MapGet("/auth/refresh", async (HttpContext ctx, AppDbContext db, string? returnUrl) =>
{
    var idStr = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(idStr, out var id))
                return Results.Redirect("/login");
    
    var u = await db.Usuarios.FindAsync(id);
    if (u is null || !string.Equals(u.Status, "A", StringComparison.OrdinalIgnoreCase))
        return Results.Redirect("/login");

    var claims = new List<System.Security.Claims.Claim>
        {
        new(System.Security.Claims.ClaimTypes.NameIdentifier, u.Id.ToString()),
        new(System.Security.Claims.ClaimTypes.Name, u.Nome),
        new(System.Security.Claims.ClaimTypes.Email, u.Email)
        };
    
    var identity = new System.Security.Claims.ClaimsIdentity(
    claims,
    CookieAuthenticationDefaults.AuthenticationScheme);
    
    await ctx.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    new System.Security.Claims.ClaimsPrincipal(identity),
    new AuthenticationProperties { IsPersistent = true });
    
    var dest = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl;
        return Results.Redirect(dest);
    }).RequireAuthorization();
// Enviar pedido (troca Status='Carrinho' -> 'Enviado' e redireciona)
app.MapPost("/pedido/enviar",
async (CarrinhoService cart, CarrinhoState cartState, HttpContext ctx) =>
{
    var dataStr = ctx.Request.Form["dataCliente"].ToString();

    var dataCliente = DateTimeOffset.Now;

    if (!string.IsNullOrWhiteSpace(dataStr))
    {
        if (!DateTimeOffset.TryParse(
                dataStr,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out dataCliente))
        {
            dataCliente = DateTimeOffset.Now;
        }
    }

    await cart.EnviarPedidoAsync(dataCliente);
    await cartState.RefreshAsync();

    return Results.Redirect("/conta/pedidos");
}).RequireAuthorization();
app.MapBlazorHub();                 // << OK agora
app.MapFallbackToPage("/_Host");

app.Run();
