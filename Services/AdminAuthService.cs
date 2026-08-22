namespace ZamZamAcademy.Services;

public class AdminAuthService
{
    private readonly IConfiguration _config;
    private readonly EmailService _email;
    private bool _authenticated;

    public AdminAuthService(IConfiguration config, EmailService email)
    {
        _config = config;
        _email = email;
    }

    public bool IsAuthenticated => _authenticated;

    public bool Login(string password)
    {
        try
        {
            var stored = _config["AdminSettings:Password"];
            if (string.IsNullOrEmpty(stored) || string.IsNullOrWhiteSpace(password))
                return false;
            _authenticated = (password == stored);
            return _authenticated;
        }
        catch { return false; }
    }

    public void Logout() => _authenticated = false;

    public async Task<(bool Ok, string Msg)> SendPasswordResetAsync()
    {
        try
        {
            var password = _config["AdminSettings:Password"];
            var adminEmail = _config["EmailSettings:SenderEmail"];

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(adminEmail))
                return (false, "Email settings not configured.");

            var body = $"Zam Zam Academy Admin Password Recovery\n\n"
                     + $"Your admin password is: {password}\n\n"
                     + $"If you did not request this, please ignore this email.\n\n"
                     + $"— Zam Zam Academy System";

            await _email.SendEmailAsync(adminEmail, "Zam Zam Academy — Admin Password Recovery", body);
            return (true, $"Password sent to {adminEmail}");
        }
        catch (Exception ex)
        {
            return (false, $"Failed to send: {ex.Message}");
        }
    }
}