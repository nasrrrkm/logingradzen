using logingrazgen.Components;
using logingrazgen.Services;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add Razor Components (Server only)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ✅ Register your own application services
builder.Services.AddScoped<IAuthService, AuthService>();

// ✅ Radzen component library (يشمل NotificationService و DialogService وغيرها)
builder.Services.AddRadzenComponents();

var app = builder.Build();

// ✅ Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// ✅ Map Blazor components
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
