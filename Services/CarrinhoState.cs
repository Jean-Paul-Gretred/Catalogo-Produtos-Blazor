namespace CatalogoProdutosBlazor.Services;

public class CarrinhoState
{
    private readonly CarrinhoService _cart;

    public CarrinhoState(CarrinhoService cart)
    {
        _cart = cart;
    }

    public event Action? OnChange;
    public int Count { get; private set; }

    public async Task RefreshAsync()
    {
        try
        {
            var vm = await _cart.ObterCarrinhoAsync();
            Count = vm?.Itens?.Count ?? 0; // produtos diferentes
        }
        catch
        {
            Count = 0;
        }

        OnChange?.Invoke();
    }

    public void Clear()
    {
        Count = 0;
        OnChange?.Invoke();
    }
}