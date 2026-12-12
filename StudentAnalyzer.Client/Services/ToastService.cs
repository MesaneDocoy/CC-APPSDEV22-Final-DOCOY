namespace StudentAnalyzer.Client.Services;

public record Toast(Guid Id, string Message, string Type);

public class ToastService
{
    public List<Toast> Items { get; } = new();
    public event Action? Changed;

    public void Success(string msg) => Show(msg, "success");
    public void Error(string msg) => Show(msg, "error");

    private async void Show(string msg, string type)
    {
        var t = new Toast(Guid.NewGuid(), msg, type);
        Items.Add(t);
        Changed?.Invoke();
        await Task.Delay(4000);
        Items.Remove(t);
        Changed?.Invoke();
    }
}
