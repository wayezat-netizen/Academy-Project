using Microsoft.AspNetCore.Components;
using ZamZamAcademy.Services;

namespace ZamZamAcademy.Components;

public abstract class AdminPageBase : ComponentBase, IDisposable
{
    [Inject] protected AdminAuthService Auth { get; set; } = default!;
    [Inject] protected NavigationManager Nav { get; set; } = default!;

    private readonly CancellationTokenSource _pageCts = new();

    protected CancellationToken PageCancellationToken => _pageCts.Token;

    protected bool EnsureAuthenticated(string redirectTo = "/admin/login")
    {
        if (Auth.IsAuthenticated)
        {
            return true;
        }

        Nav.NavigateTo(redirectTo);
        return false;
    }

    protected async Task RunAuthorizedLoadAsync(
        Func<CancellationToken, Task> loadAsync,
        Action setLoading,
        Action clearLoading,
        Action<Exception>? onError = null)
    {
        if (!EnsureAuthenticated())
        {
            return;
        }

        setLoading();

        try
        {
            await loadAsync(PageCancellationToken);
        }
        catch (OperationCanceledException) when (PageCancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            onError?.Invoke(ex);
        }
        finally
        {
            clearLoading();
        }
    }

    public void Dispose()
    {
        _pageCts.Cancel();
        _pageCts.Dispose();
    }
}
