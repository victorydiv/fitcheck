using FitCheckApp.Data;
using FitCheckApp.Web;
using FitCheckApp.Web.Components;
using FitCheckApp.Web.Exports;
using Microsoft.EntityFrameworkCore;

// `dotnet run` sets Development through launchSettings.json. Anything else is the packaged FitCheck.exe,
// which may be started from a shortcut in another folder, so it looks for wwwroot and appsettings beside itself.
var packaged = !string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase);
// --no-browser is our own switch. Remove it before ASP.NET reads the arguments, or it would take the next one as its value.
var openBrowser = !args.Contains("--no-browser", StringComparer.OrdinalIgnoreCase);
args = args.Where(a => !a.Equals("--no-browser", StringComparison.OrdinalIgnoreCase)).ToArray();
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = packaged ? AppContext.BaseDirectory : null,
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var dbPath = Path.GetFullPath(Environment.ExpandEnvironmentVariables(
    builder.Configuration["Database:Path"] ?? @"%LOCALAPPDATA%\FitCheck\fitcheck.db"));
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
// First run on this PC: start from the data shipped beside the app, if any (a one-time copy; the two are independent after).
var starter = Path.Combine(AppContext.BaseDirectory, "starter-data.db");
if (!File.Exists(dbPath) && File.Exists(starter)) File.Copy(starter, dbPath);
builder.Services.AddDbContextFactory<FitCheckDbContext>(o => o.UseSqlite($"Data Source={dbPath}")
    .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.MultipleCollectionIncludeWarning)));
builder.Services.AddScoped<FitCheckService>();

// Unless an address was given (--urls or ASPNETCORE_URLS), listen on localhost only.
string? url = null;
if (string.IsNullOrEmpty(builder.Configuration["urls"]))
{
    switch (await Launcher.ChooseAddressAsync())
    {
        case { AlreadyRunning: true } running:
            // A second double-click: show the copy that's already running rather than starting another.
            if (openBrowser) Launcher.OpenBrowser(running.Url);
            Console.WriteLine($"Fit Check is already running at {running.Url}.");
            return;
        case var free:
            url = free.Url;
            builder.WebHost.UseUrls(url);
            break;
    }
}

var app = builder.Build();

await DbInitializer.InitializeAsync(app.Services);
app.Logger.LogInformation("Using database {DbPath}", dbPath);

// The app only serves localhost over plain HTTP, so there's no HTTPS redirect or HSTS.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet(Launcher.ProbePath, () => Launcher.ProbeReply);
app.MapExportEndpoints();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

if (packaged && url is not null)
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        Launcher.ShowBanner(url, dbPath);
        if (openBrowser) Launcher.OpenBrowser(url);
    });
}

app.Run();
