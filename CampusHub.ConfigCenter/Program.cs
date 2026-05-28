using CampusHub.ConfigCenter.Configuration;
using CampusHub.ConfigCenter.Middleware;
using CampusHub.ConfigCenter.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.Sources.Clear();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddXmlFile("portal.xml", optional: false, reloadOnChange: true)
    .AddIniFile("notifications.ini", optional: false, reloadOnChange: true)
    .AddTextFile("customsettings.txt")
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["Notifications:Sender"] = "memory-notify@campushub.local",
        ["FeatureFlags:Diagnostics"] = "true"
    })
    .AddEnvironmentVariables()
    .AddCommandLine(args);

builder.Services.Configure<PortalOptions>(builder.Configuration.GetSection("Portal"));
builder.Services.Configure<NotificationOptions>(builder.Configuration.GetSection("Notifications"));

var app = builder.Build();

app.UseMiddleware<PortalHeaderMiddleware>();

app.MapGet("/", () => Results.Content("""
    <html>
      <head><title>CampusHub.ConfigCenter</title></head>
      <body>
        <h1>CampusHub.ConfigCenter</h1>
        <p>Учебный сервис диагностики конфигурации внутреннего портала колледжа.</p>
        <ul>
          <li><a href="/config/raw">/config/raw</a></li>
          <li><a href="/config/section/portal">/config/section/portal</a></li>
          <li><a href="/config/tree">/config/tree</a></li>
          <li><a href="/config/connection">/config/connection</a></li>
          <li><a href="/config/providers">/config/providers</a></li>
          <li><a href="/config/custom">/config/custom</a></li>
          <li><a href="/config/bind">/config/bind</a></li>
          <li><a href="/config/options">/config/options</a></li>
          <li><a href="/config/effective">/config/effective</a></li>
        </ul>
      </body>
    </html>
    """, "text/html; charset=utf-8"));

app.MapGet("/config/raw", (IConfiguration configuration) => Results.Ok(new
{
    PortalTitle = configuration["Portal:Title"],
    PortalSemester = configuration["Portal:Semester"],
    PortalSupportEmail = configuration["Portal:SupportEmail"],
    NotificationsSender = configuration["Notifications:Sender"],
    CustomOwner = configuration["Custom:Owner"],
    DiagnosticsEnabled = configuration["FeatureFlags:Diagnostics"]
}));

app.MapGet("/config/section/portal", (IConfiguration configuration) =>
{
    var section = configuration.GetSection("Portal");
    return Results.Ok(new
    {
        section.Path,
        section.Key,
        Values = ToTree(section)
    });
});

app.MapGet("/config/tree", (IConfiguration configuration, string? section) =>
{
    var sectionName = string.IsNullOrWhiteSpace(section) ? "Portal" : section;
    var selectedSection = configuration.GetSection(sectionName);

    return Results.Ok(new
    {
        Section = sectionName,
        Tree = ToTree(selectedSection)
    });
});

app.MapGet("/config/connection", (IConfiguration configuration) => Results.Ok(new
{
    DefaultConnection = configuration.GetConnectionString("DefaultConnection")
}));

app.MapGet("/config/providers", (IConfiguration configuration) =>
{
    if (configuration is not IConfigurationRoot root)
    {
        return Results.Problem("Configuration root is unavailable.");
    }

    var providers = root.Providers.Select((provider, index) => new
    {
        Order = index + 1,
        ProviderType = provider.GetType().FullName,
        Description = provider.ToString()
    });

    return Results.Ok(providers);
});

app.MapGet("/config/custom", (IConfiguration configuration) => Results.Ok(new
{
    Owner = configuration["Custom:Owner"],
    LastReviewed = configuration["Custom:LastReviewed"],
    Banner = configuration["Portal:CustomBanner"],
    TextProviderFeatureFlag = configuration["FeatureFlags:TextProvider"]
}));

app.MapGet("/config/bind", (IConfiguration configuration) =>
{
    var portal = new PortalOptions();
    configuration.GetSection("Portal").Bind(portal);
    return Results.Ok(portal);
});

app.MapGet("/config/options", (
    IOptions<PortalOptions> portalOptions,
    IOptions<NotificationOptions> notificationOptions) => Results.Ok(new
    {
        Portal = portalOptions.Value,
        Notifications = notificationOptions.Value
    }));

app.MapGet("/config/effective", (IConfiguration configuration, IWebHostEnvironment environment) => Results.Ok(new
{
    Environment = environment.EnvironmentName,
    Values = new
    {
        PortalTitle = new
        {
            Value = configuration["Portal:Title"],
            Winner = "Command line args override appsettings.json and appsettings.Development.json when the app is started through the launch profile."
        },
        PortalSupportEmail = new
        {
            Value = configuration["Portal:SupportEmail"],
            Winner = "Environment variable Portal__SupportEmail overrides appsettings.json."
        },
        NotificationsSender = new
        {
            Value = configuration["Notifications:Sender"],
            Winner = "In-memory configuration is added after notifications.ini and therefore overrides Notifications:Sender."
        }
    }
}));

app.Run();

static Dictionary<string, object?> ToTree(IConfiguration section)
{
    var result = new Dictionary<string, object?>();

    foreach (var child in section.GetChildren())
    {
        var nestedChildren = child.GetChildren().ToList();
        result[child.Key] = nestedChildren.Count == 0
            ? child.Value
            : ToTree(child);
    }

    return result;
}
