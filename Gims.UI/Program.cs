using Gims.App.AppState;
using Gims.App.Claims.Handlers;
using Gims.Infrastructure.EF;
using Gims.UI;
using Gims.UI.Components;
using Gims.UI.Registry;
using Gims.UI.Workspace;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// 1. Blazor + Fluent + App Services
// ------------------------------------------------------------
builder.Services.AddScoped(sp =>
{
    var nav = sp.GetRequiredService<NavigationManager>();
    return new HttpClient
    {
        BaseAddress = new Uri(nav.BaseUri)
    };
});
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddFluentUIComponents();

// Unified module registry
builder.Services.AddUiModuleMetadata();

// User + App state
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<AppState>();

// UI session + UI state
builder.Services.AddSingleton<UiSessionState>();
builder.Services.AddScoped<UserInterfaceState>();

// Claims Handlers
builder.Services.AddScoped<AssessClaimHandler>();
builder.Services.AddScoped<AcceptClaimHandler>();
builder.Services.AddScoped<DenyClaimHandler>();
builder.Services.AddScoped<CloseClaimHandler>();

// ------------------------------------------------------------
// 2. WorkspaceController (CONSTRUCTION ONLY — NO LOGIC HERE)
// ------------------------------------------------------------
builder.Services.AddSingleton<WorkspaceController>(sp =>
{
  //  Console.WriteLine(">>> DI: Constructing WorkspaceController");

    var registry = sp.GetRequiredService<UiModuleRegistry>();
    var uiState = sp.GetRequiredService<UiSessionState>();

    var wc = new WorkspaceController(registry, uiState);

  //  Console.WriteLine($">>> DI: WorkspaceController constructed - InstanceId: {wc.InstanceId}");

    return wc;
});

builder.Services.AddControllers();

builder.Services.AddDbContext<GimsDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ------------------------------------------------------------
// 3. Build the app
// ------------------------------------------------------------
var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";

        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        var ex = feature?.Error;

        context.Response.StatusCode = ex switch
        {
            ArgumentException => 400,
            InvalidOperationException => 400,
            _ => 500
        };

        var response = new { error = ex?.Message ?? "An unexpected error occurred" };

        await context.Response.WriteAsJsonAsync(response);
    });
});

// ------------------------------------------------------------
// 4. Initialize WorkspaceController AFTER host is built
// ------------------------------------------------------------
//Console.WriteLine(">>> App Startup: Resolving WorkspaceController for initialization");

var workspace = app.Services.GetRequiredService<WorkspaceController>();

//Console.WriteLine($">>> App Startup: Calling WorkspaceController.Initialize - InstanceId: {workspace.InstanceId}");

workspace.Initialize();

//Console.WriteLine(">>> App Startup: WorkspaceController initialization complete");

// ------------------------------------------------------------
// 5. Standard pipeline
// ------------------------------------------------------------

app.UseHttpsRedirection();

app.UseStaticFiles();   // serve static files

app.UseRouting();       // ✅ MUST come before mapping endpoints

app.UseAuthentication();    // (keep if you use Identity)
app.UseAuthorization();     // (keep if you use Identity)

app.UseAntiforgery();       // ✅ AFTER auth

// ✅ MAP CONTROLLERS FIRST (important)
app.MapControllers();

// ✅ THEN MAP BLAZOR / UI
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();