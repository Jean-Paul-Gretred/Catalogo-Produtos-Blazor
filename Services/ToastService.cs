namespace CatalogoProdutosBlazor.Services;

public sealed class ToastService
{
    public event Action<ToastMessage>? OnShow;
    public event Action? OnHide;

    public void Show(string message, int seconds = 2)
        => OnShow?.Invoke(new ToastMessage(message, seconds));

    public void Hide()
        => OnHide?.Invoke();
}

public sealed record ToastMessage(string Message, int Seconds);