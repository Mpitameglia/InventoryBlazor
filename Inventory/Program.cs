using Inventory.Components;
using Inventory.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Inventory.Data;
using Microsoft.EntityFrameworkCore; 




var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

    // --- Configuración de Entity Framework Core ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<InventoryContext>(options =>
    options.UseSqlServer(connectionString));
// ---------------------------------------------

builder.Services.AddSingleton<AuthService>(); // (Nota: AuthService ya no es necesario si usas CustomAuthProvider)
// --- Registrar los nuevos servicios de datos como Scoped ---
// Scoped es apropiado para servicios que usan DbContexts en Blazor Server
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<MarcaService>();

builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddAuthorizationCore();


var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
