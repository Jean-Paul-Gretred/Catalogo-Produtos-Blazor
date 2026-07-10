using System.Data;
using Microsoft.Data.SqlClient;
using CatalogoProdutosBlazor.Data;
using Microsoft.EntityFrameworkCore;

namespace CatalogoProdutosBlazor.Services;

public class CarrinhoService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IUserContext _user;
    private static readonly TimeZoneInfo BrasiliaTimeZone = ResolverFusoBrasilia();

    public CarrinhoService(IDbContextFactory<AppDbContext> dbFactory, IUserContext user)
    {
        _dbFactory = dbFactory;
        _user = user;
    }

    private async Task<Pedido?> GetCarrinhoAsync(AppDbContext db)
    {
        var uid = _user.Id();
        if (uid <= 0)
            throw new InvalidOperationException("Ação requer autenticação.");

        return await db.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.UsuarioId == uid && p.Status == "Carrinho");
    }

    private async Task<Pedido> GetOrCreateCarrinhoAsync(AppDbContext db)
    {
        var ped = await GetCarrinhoAsync(db);
        if (ped is not null)
            return ped;

        var uid = _user.Id();
        ped = new Pedido
        {
            UsuarioId = uid,
            Status = "Carrinho",
            DataCriacao = AgoraBrasil()
        };

        db.Pedidos.Add(ped);
        await db.SaveChangesAsync();

        return ped;
    }

    public async Task<CarrinhoVM> ObterCarrinhoAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var ped = await GetCarrinhoAsync(db);
        if (ped is null)
            return CarrinhoVM.Vazio;

        var itens = await (
            from i in db.ItensPedido.Where(x => x.PedidoId == ped.Id)
            join pr in db.Products
                on new { i.PR_COD, i.UN_COD } equals new { pr.PR_COD, pr.UN_COD }
            orderby i.Id
            select new CarrinhoItemVM
            {
                Id = i.Id,
                PR_COD = i.PR_COD,
                UN_COD = i.UN_COD,
                Descricao = pr.PR_DESCRICAO,
                CodigoBarras = pr.VD_COD_BAR,
                Qtde = i.Qtde,
                QtdeAtendida = i.QtdeAtendida,
                PrecoUnit = i.PrecoUnit
            }
        ).ToListAsync();

        foreach (var item in itens)
        {
            item.Subtotal = await ObterValorItemPedidoAsync(db, ped.Id, item.Id);
        }

        var total = await ObterValorPedidoAsync(db, ped.Id);

        return new CarrinhoVM
        {
            PedidoId = ped.Id,
            Itens = itens,
            Total = total
        };
    }

    public async Task AdicionarItemAsync(string pr_cod, string un_cod, int qtde, decimal precoUnit)
    {
        if (qtde <= 0)
            return;

        await using var db = await _dbFactory.CreateDbContextAsync();

        var ped = await GetOrCreateCarrinhoAsync(db);

        var item = await db.ItensPedido
            .FirstOrDefaultAsync(i =>
                i.PedidoId == ped.Id &&
                i.PR_COD == pr_cod &&
                i.UN_COD == un_cod);

        if (item is null)
        {
            var proximoItem = await ObterProximoItemAsync(db, ped.Id);

            item = new ItemPedido
            {
                PedidoId = ped.Id,
                Id = proximoItem,
                PR_COD = pr_cod,
                UN_COD = un_cod,
                Qtde = qtde,
                PrecoUnit = precoUnit
            };

            db.ItensPedido.Add(item);
        }
        else
        {
            item.Qtde += qtde;
        }

        await db.SaveChangesAsync();
    }

    public async Task AlterarQuantidadeAsync(int itemId, int novaQtde)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var ped = await GetCarrinhoAsync(db);
        if (ped is null)
            return;

        var it = await db.ItensPedido
            .FirstOrDefaultAsync(i => i.PedidoId == ped.Id && i.Id == itemId);

        if (it is null)
            return;

        if (novaQtde <= 0)
        {
            db.ItensPedido.Remove(it);
            await db.SaveChangesAsync();
            await RenumerarItensAsync(db, ped.Id);
            return;
        }

        it.Qtde = novaQtde;
        await db.SaveChangesAsync();
    }

    public async Task RemoverItemAsync(int itemId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var ped = await GetCarrinhoAsync(db);
        if (ped is null)
            return;

        var it = await db.ItensPedido
            .FirstOrDefaultAsync(i => i.PedidoId == ped.Id && i.Id == itemId);

        if (it is null)
            return;

        db.ItensPedido.Remove(it);
        await db.SaveChangesAsync();

        await RenumerarItensAsync(db, ped.Id);
    }

    public async Task<bool> EnviarPedidoAsync(DateTimeOffset dataCliente)
    {
        var uid = _user.Id();
        if (uid <= 0)
            throw new InvalidOperationException("Ação requer autenticação.");

        await using var db = await _dbFactory.CreateDbContextAsync();

        var ped = await GetCarrinhoAsync(db);
        if (ped is null)
            return false;

        var possuiItens = await db.ItensPedido.AnyAsync(i => i.PedidoId == ped.Id);
        if (!possuiItens)
            return false;

        ped.Status = "Enviado";
        ped.DataCriacao = dataCliente.DateTime;

        await db.SaveChangesAsync();
        return true;
    }

    private static DateTime AgoraBrasil()
    {
        return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, BrasiliaTimeZone).DateTime;
    }

    private static TimeZoneInfo ResolverFusoBrasilia()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        }
    }

    private async Task<int> ObterProximoItemAsync(AppDbContext db, int pedidoId)
    {
        var atual = await db.ItensPedido
            .Where(i => i.PedidoId == pedidoId)
            .MaxAsync(i => (int?)i.Id);

        return (atual ?? 0) + 1;
    }

    private async Task RenumerarItensAsync(AppDbContext db, int pedidoId)
    {
        var cs = db.Database.GetConnectionString()
                 ?? throw new InvalidOperationException("Connection string não encontrada.");

        await using var conn = new SqlConnection(cs);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("dbo.pa_Renumerar_IP_ITEM", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@PV_ID", pedidoId);

        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<decimal> ObterValorPedidoAsync(AppDbContext db, int pedidoId)
    {
        var cs = db.Database.GetConnectionString()
                 ?? throw new InvalidOperationException("Connection string não encontrada.");

        await using var conn = new SqlConnection(cs);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(
            "SELECT ISNULL(dbo.fn_ValorPedidoVenda(@PV_ID), 0)", conn);

        cmd.Parameters.AddWithValue("@PV_ID", pedidoId);

        var result = await cmd.ExecuteScalarAsync();
        return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
    }

    private async Task<decimal> ObterValorItemPedidoAsync(AppDbContext db, int pedidoId, int itemId)
    {
        var cs = db.Database.GetConnectionString()
                 ?? throw new InvalidOperationException("Connection string não encontrada.");

        await using var conn = new SqlConnection(cs);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(
            "SELECT ISNULL(dbo.fn_ValorItemPedidoVenda(@PV_ID, @IP_ITEM), 0)", conn);

        cmd.Parameters.AddWithValue("@PV_ID", pedidoId);
        cmd.Parameters.AddWithValue("@IP_ITEM", itemId);

        var result = await cmd.ExecuteScalarAsync();
        return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
    }
}

public class CarrinhoVM
{
    public static CarrinhoVM Vazio { get; } = new();

    public int PedidoId { get; set; }
    public List<CarrinhoItemVM> Itens { get; set; } = new();
    public decimal Total { get; set; }
}

public class CarrinhoItemVM
{
    public int Id { get; set; }
    public string PR_COD { get; set; } = "";
    public string UN_COD { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string? CodigoBarras { get; set; }
    public decimal Qtde { get; set; }
    public decimal? QtdeAtendida { get; set; }
    public decimal PrecoUnit { get; set; }
    public decimal Subtotal { get; set; }
}
