using Gims.App.AppState;
using Gims.App.Claims.Handlers;
using Gims.App.Policy;
using Gims.Core.Policy.Interfaces;
using Gims.Infrastructure.EF;
using Gims.Infrastructure.Repositories;
using Gims.SysMan;
using Gims.UI;
using Gims.UI.Policy.Services;
using Gims.UI.Workspace;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseStaticWebAssets();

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

// SysMan
builder.Services.AddSysMan();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IModuleVisibilityService, ModuleVisibilityService>();

// User + App state
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<AppState>();

// UI session + UI state
builder.Services.AddScoped<UiSessionState>();   // <-- changed from Singleton
builder.Services.AddScoped<UserInterfaceState>();
builder.Services.AddScoped<ActivityState>();

// Policy / Claims / API services
//builder.Services.AddScoped<PolicyService>();
builder.Services.AddScoped<Gims.Api.Policy.PolicyService>();
builder.Services.AddScoped<GetPoliciesHandler>();
builder.Services.AddScoped<GetPolicySummaryHandler>();
builder.Services.AddScoped<CreatePolicyHandler>();
builder.Services.AddScoped<PolicyApiClient>();
builder.Services.AddScoped<PolicyQueryService>();
builder.Services.AddScoped<PolicyCommandService>();
builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();
builder.Services.AddScoped<CreateEndorsementHandler>();
builder.Services.AddScoped<ApproveEndorsementHandler>();
builder.Services.AddScoped<ApplyEndorsementHandler>();
builder.Services.AddScoped<GetPolicyEndorsementsHandler>();
builder.Services.AddScoped<GetPolicyRisksHandler>();
builder.Services.AddControllers();

// WorkspaceController
builder.Services.AddScoped<WorkspaceController>(sp =>
{
    var visibility = sp.GetRequiredService<IModuleVisibilityService>();
    var uiState = sp.GetRequiredService<UiSessionState>();

    return new WorkspaceController(visibility, uiState);
});

builder.Services.AddDbContext<GimsDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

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

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program { }
