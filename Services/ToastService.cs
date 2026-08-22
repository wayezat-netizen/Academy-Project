using System.Collections.ObjectModel;

namespace ZamZamAcademy.Services;

public enum ToastSeverity
{
    Success,
    Info,
    Warning,
    Error
}

public sealed record ToastMessage(
    Guid Id,
    ToastSeverity Severity,
    string Title,
    string Message,
    DateTimeOffset CreatedAt,
    int DurationMs);

public class ToastService
{
    private readonly List<ToastMessage> _messages = [];

    public event Action? OnChange;

    public IReadOnlyList<ToastMessage> Messages => new ReadOnlyCollection<ToastMessage>(_messages);

    public void Success(string message, string title = "Success", int durationMs = 4000) =>
        Add(ToastSeverity.Success, title, message, durationMs);

    public void Info(string message, string title = "Info", int durationMs = 4000) =>
        Add(ToastSeverity.Info, title, message, durationMs);

    public void Warning(string message, string title = "Warning", int durationMs = 4500) =>
        Add(ToastSeverity.Warning, title, message, durationMs);

    public void Error(string message, string title = "Error", int durationMs = 5000) =>
        Add(ToastSeverity.Error, title, message, durationMs);

    public void Dismiss(Guid id)
    {
        var item = _messages.FirstOrDefault(m => m.Id == id);
        if (item is null)
        {
            return;
        }

        _messages.Remove(item);
        NotifyChanged();
    }

    private void Add(ToastSeverity severity, string title, string message, int durationMs)
    {
        var toast = new ToastMessage(Guid.NewGuid(), severity, title, message, DateTimeOffset.Now, durationMs);
        _messages.Add(toast);
        NotifyChanged();
        _ = AutoDismissAsync(toast.Id, durationMs);
    }

    private async Task AutoDismissAsync(Guid id, int durationMs)
    {
        try
        {
            await Task.Delay(durationMs);
            Dismiss(id);
        }
        catch
        {
        }
    }

    private void NotifyChanged() => OnChange?.Invoke();
}
