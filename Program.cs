using GisyWeb.Components;
using Microsoft.EntityFrameworkCore; // Nécessaire pour UseSqlite
using GisyWeb.Services;      // Ajuste si ton namespace est différent
using GisyWeb.Infrastructure.Services; // Pour AdminService et UiOrchestrator
using GisyWeb.Infrastructure.AdminDb; // Pour ton AdminDbContext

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

// --- ENREGISTREMENT DE TES SERVICES ---
// Ces services seront maintenant disponibles dans tes pages @inject
builder.Services.AddSingleton<SessionContext>(); 
builder.Services.AddScoped<SystemContextService>();
builder.Services.AddScoped<AdminUserService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<UiOrchestratorService>();


// 🕵️‍♂️ MOUCHARD : Trouver la DB utilisée
var config = builder.Configuration.GetConnectionString("Carto5FraAdmin");
Console.WriteLine("====================================================================");
Console.WriteLine($"🔍 CHAÎNE DE CONNEXION UTILISÉE : {config}");
Console.WriteLine("====================================================================");

// Obtenir le chemin absolu à partir de la chaîne
var connectionString = config;
var startIndex = connectionString.IndexOf("Data Source=") + 12;
var endIndex = connectionString.IndexOf(";", startIndex);
if (endIndex == -1) endIndex = connectionString.Length;
var dbPath = connectionString.Substring(startIndex, endIndex - startIndex).Trim();

// Si le chemin est relatif, on le combine avec le dossier d'exécution
if (!Path.IsPathRooted(dbPath))
{
    dbPath = Path.Combine(Directory.GetCurrentDirectory(), dbPath);
}

Console.WriteLine($"📂 CHEMIN ABSOLU RÉSOLU : {dbPath}");
Console.WriteLine($"✅ FICHIER EXISTE ? {File.Exists(dbPath)}");
if (File.Exists(dbPath))
{
    // Vérifier si la colonne existe
    using var conn = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath}");
    conn.Open();
    var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM pragma_table_info('CARTO5_LAYER_ORDER') WHERE name='GroupId'";
    var count = Convert.ToInt32(cmd.ExecuteScalar());
    Console.WriteLine($"🔎 COLONNE GroupId EXISTE ? {count > 0}");
}
Console.WriteLine("====================================================================");


var app = builder.Build();

// ---------------------------------------------------------
// 2. CONFIGURATION DU PIPELINE HTTP (Middleware)
// ---------------------------------------------------------

// Autoriser l'affichage dans une iframe (CSP et X-Frame)
app.Use(async (context, next) =>
{
    context.Response.Headers.Remove("X-Frame-Options");
    context.Response.Headers.Append("Content-Security-Policy", "frame-ancestors 'self' https://localhost:7149 https://www.gisywebML.com http://www.gisywebML.com;");
    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Ignorer les erreurs de certificat en développement
if (app.Environment.IsDevelopment())
{
    System.Net.ServicePointManager.ServerCertificateValidationCallback +=
        (sender, cert, chain, sslPolicyErrors) => true;
}

app.Run();