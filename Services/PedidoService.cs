using System.Data;
using CatalogoProdutosBlazor.Data;
using Microsoft.EntityFrameworkCore;

namespace CatalogoProdutosBlazor.Services;

public class PedidoService
{
    private readonly AppDbContext _db;
    private readonly IUserContext _user;

    public PedidoService(AppDbContext db, IUserContext user)
    {
        _db = db;
        _user = user;
    }

    public async Task<List<PedidoResumoVM>> ListarMeusPedidosAsync()
    {
        var uid = _user.Id();

        var pedidos = await _db.Pedidos
            .Where(p => p.UsuarioId == uid && p.Status != "Carrinho")
            .OrderByDescending(p => p.Id)
            .Select(p => new PedidoResumoVM
            {
                Id = p.Id,
                DataCriacao = p.DataCriacao,
                Status = p.Status ?? ""
            })
            .ToListAsync();

        foreach (var pedido in pedidos)
        {
            pedido.ValorTotal = await ObterValorPedidoAsync(pedido.Id);
        }

        return pedidos;
    }

    public async Task<PedidoDetalheVM?> ObterDetalhesAsync(int id)
    {
        var uid = _user.Id();

        var ped = await _db.Pedidos
            .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == uid);

        if (ped is null)
            return null;

        var itens = await (
            from i in _db.ItensPedido.Where(x => x.PedidoId == id)
            join pr in _db.Products
                on new { i.PR_COD, i.UN_COD } equals new { pr.PR_COD, pr.UN_COD }
            orderby i.Id
            select new PedidoItemVM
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
            item.Subtotal = await ObterValorItemPedidoAsync(id, item.Id);
        }

        return new PedidoDetalheVM
        {
            Id = ped.Id,
            DataCriacao = ped.DataCriacao,
            Status = ped.Status ?? "",
            ValorTotal = await ObterValorPedidoAsync(ped.Id),
            Itens = itens
        };
    }

    private async Task<decimal> ObterValorPedidoAsync(int pedidoId)
    {
        return await ExecuteScalarDecimalAsync(
            "SELECT ISNULL(dbo.fn_ValorPedidoVenda(@PV_ID), 0)",
            new Dictionary<string, object?>
            {
                ["@PV_ID"] = pedidoId
            });
    }

    private async Task<decimal> ObterValorItemPedidoAsync(int pedidoId, int itemId)
    {
        return await ExecuteScalarDecimalAsync(
            "SELECT ISNULL(dbo.fn_ValorItemPedidoVenda(@PV_ID, @IP_ITEM), 0)",
            new Dictionary<string, object?>
            {
                ["@PV_ID"] = pedidoId,
                ["@IP_ITEM"] = itemId
            });
    }

    private async Task<decimal> ExecuteScalarDecimalAsync(
        string sql,
        IDictionary<string, object?> parameters)
    {
        var conn = _db.Database.GetDbConnection();
        var wasClosed = conn.State != ConnectionState.Open;

        if (wasClosed)
            await conn.OpenAsync();

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;

            foreach (var p in parameters)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = p.Key;
                param.Value = p.Value ?? DBNull.Value;
                cmd.Parameters.Add(param);
            }

            var result = await cmd.ExecuteScalarAsync();
            if (result == null || result == DBNull.Value)
                return 0m;

            return Convert.ToDecimal(result);
        }
        finally
        {
            if (wasClosed)
                await conn.CloseAsync();
        }
    }
}

public class PedidoResumoVM
{
    public int Id { get; set; }
    public DateTime DataCriacao { get; set; }
    public string Status { get; set; } = "";
    public decimal ValorTotal { get; set; }
}

public class PedidoDetalheVM : PedidoResumoVM
{
    public List<PedidoItemVM> Itens { get; set; } = new();
}

public class PedidoItemVM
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
