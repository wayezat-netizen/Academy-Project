using Microsoft.EntityFrameworkCore;
using ZamZamAcademy.Components;
using ZamZamAcademy.Data;
using ZamZamAcademy.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=academy.db";

builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlite(connectionString));

builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<TrialService>();
builder.Services.AddScoped<TutorService>();
builder.Services.AddScoped<AdminAuthService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ToastService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");

    try
    {
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed during application startup.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
