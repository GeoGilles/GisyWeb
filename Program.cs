using GisyWeb.Components;
using Microsoft.EntityFrameworkCore;
using GisyWeb.Services;
using GisyWeb.Infrastructure.Services;
using GisyWeb.Infrastructure.AdminDb;

using GisyWeb.Data;                    // Pour DocumentDbContext
using GisyWeb.Models;                   // Pour le modèle Document
// ❌ SUPPRIME cette ligne : using GisyWeb.Services.Documents;
// ✅ Les services sont déjà dans GisyWeb.Infrastructure.Services


var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// 1. CONFIGURATION DES SERVICES (D.I.)
// ---------------------------------------------------------

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// --- CONFIGURATION SQLITE (Base Globale GLO) ---
var connectionString = "Data Source=Admin/Carto5Data/Carto5_GLO_Admin.db";
builder.Services.AddDbContextFactory<Carto5AdminContext>(options =>
    options.UseSqlite(connectionString));

// ⬇️ AJOUTER CE BLOC : Configuration base documentaire
// --- CONFIGURATION SQLITE (Base Documentaire) ---
var documentsDbPath = Path.Combine(builder.Environment.ContentRootPath, "Admin", "Carto5Data", "Carto5Documents.db");
builder.Services.AddDbContextFactory<DocumentDbContext>(options =>
    options.UseSqlite($"Data Source={documentsDbPath}"));

// --- ENREGISTREMENT DE TES SERVICES ---
builder.Services.AddSingleton<SessionContext>();
builder.Services.AddScoped<SystemContextService>();
builder.Services.AddScoped<AdminUserService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<UiOrchestratorService>();

// ⬇️ AJOUTER CES 2 LIGNES : Services documentaires
builder.Services.AddScoped<DocumentConversionService>();
builder.Services.AddScoped<DocumentStorageService>();

builder.Services.AddScoped<Carto5_MapLibre.Services.MapLibreStyleService>(provider =>
    new Carto5_MapLibre.Services.MapLibreStyleService(
        builder.Configuration.GetConnectionString("Carto5FraAdmin")
    ));
// --- AJOUT DES CONTRÔLEURS API ---
builder.Services.AddControllers();

var app = builder.Build();

// ---------------------------------------------------------
// 2. CONFIGURATION DU PIPELINE HTTP (Middleware)
// ---------------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// ⬇️ AJOUTER CE BLOC : Initialisation base documentaire
// --- INITIALISATION BASE DOCUMENTAIRE ---
using (var scope = app.Services.CreateScope())
{
    var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<DocumentDbContext>>();
    using var dbContext = dbContextFactory.CreateDbContext();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseAntiforgery();
app.UseStaticFiles();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// --- AJOUTER CECI AVANT app.Run() ---
app.MapControllers();

app.Run();