using Sniffeux.Core.Tracing;
using Sniffeux.Core.Events;
using GisyWeb.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using GisyWeb.Services;
using GisyWeb.Infrastructure.Services;
using GisyWeb.Infrastructure.AdminDb;

using GisyWeb.Data;                    // Pour DocumentDbContext
using GisyWeb.Models;                   // Pour le modèle Document
// ❌ SUPPRIME cette ligne : using GisyWeb.Services.Documents;
// ✅ Les services sont déjà dans GisyWeb.Infrastructure.Services


var builder = WebApplication.CreateBuilder(args);

// Franco 2026-12-07 — réglages locaux hors dépôt : la chaîne de connexion du panneau
// (PostgreSQL) s'y trouve et ne doit jamais être versionnée.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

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
builder.Services.AddSingleton<PanneauService>(); // Gisybot : panneau de navigation
builder.Services.AddScoped<AccesAdmin>(); // Gisybot : état du cadenas d'admin
builder.Services.AddScoped<AdresseCarte>(); // Franco : adresse de la carte selon l'environnement (dev/post)

// --- AUTHENTIFICATION SERVEUR (le cadenas client n'est qu'un confort) ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "gisyweb.admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.LoginPath = "/Admin/connexion";
        options.AccessDeniedPath = "/Admin/connexion";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// --- AJOUT DES CONTRÔLEURS API ---
builder.Services.AddControllers();

var app = builder.Build();

// --- Télémétrie Sniffeux (Gisybot 2026-11-21) : silencieuse si le serveur 52100 est absent ---
try { Sniffeux.Core.SniffeuxBoot.DemarrerSession("GisyWeb", "GISYWEB", "Site vitrine GisYweb"); Trap.Send("WEB_START", new { env = app.Environment.EnvironmentName }); } catch { }
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Exception ex)
    {
        try { Trap.Send("WEB_ERREUR", new { chemin = ctx.Request.Path.Value, erreur = ex.Message }, TrapLevel.Error); } catch { }
        throw;
    }
});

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

app.UseAuthentication();
app.UseAuthorization();

// Porte de l'administration : le mot de passe est vérifié par le serveur, puis un cookie
// est émis. Les pages /Admin exigent ce cookie ([Authorize] posé sur le dossier).
app.MapPost("/Admin/connexion/valider", async (HttpContext ctx, IConfiguration cfg) =>
{
    var formulaire = await ctx.Request.ReadFormAsync();
    var motDePasse = formulaire["motdepasse"].ToString();
    var retour = formulaire["retour"].ToString();
    var cible = string.IsNullOrWhiteSpace(retour) || !retour.StartsWith('/') ? "/Admin" : retour;

    var condensat = cfg["Admin:MotDePasseHache"];

    if (!GisyWeb.Services.MotDePasseAdmin.Verifier(motDePasse, condensat))
    {
        return Results.Redirect($"/Admin/connexion?erreur=1&retour={Uri.EscapeDataString(cible)}");
    }

    var identite = new System.Security.Claims.ClaimsIdentity(
        new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, "administration") },
        CookieAuthenticationDefaults.AuthenticationScheme);

    await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new System.Security.Claims.ClaimsPrincipal(identite));
    return Results.Redirect(cible);
}).DisableAntiforgery();

app.MapGet("/Admin/deconnexion", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});


// Gisybot 2026-11-26 — carnet des demandes du site vitrine (démo et contact).
// Sans ce point d'entrée, les boutons « Envoyer » ne faisaient rien du tout.
app.MapPost("/api/demande", (HttpContext ctx, IWebHostEnvironment env,
        ILoggerFactory lf, GisyWeb.Services.DemandeVitrine d) =>
{
    var (ok, message) = GisyWeb.Services.CarnetDemandes.Enregistrer(
        d, env.ContentRootPath, lf.CreateLogger("Demande"), ctx.Connection.RemoteIpAddress?.ToString());
    return ok ? Results.Ok(new { ok = true, message }) : Results.BadRequest(new { ok = false, erreur = message });
}).DisableAntiforgery();

// Franco 2026-12-03 — demande d'accès à la carte de travail (section réservée aux membres).
// Formulaire HTML classique, sans JavaScript : le POST arrive ici, la demande est consignée
// dans le carnet (App_Data/demandes) puis le visiteur revient sur /carte avec un avis.
app.MapPost("/api/demande-acces", async (HttpContext ctx, IWebHostEnvironment env, ILoggerFactory lf) =>
{
    var f = await ctx.Request.ReadFormAsync();
    var demande = new GisyWeb.Services.DemandeVitrine(
        "acces-portail",
        f["Nom"].ToString(),
        f["Fonction"].ToString(),
        f["Organisation"].ToString(),
        f["Courriel"].ToString(),
        f["Telephone"].ToString(),
        "Carte de travail",
        f["Message"].ToString(),
        f["Page"].ToString() is { Length: > 0 } page ? page : "/carte");

    var (ok, _) = GisyWeb.Services.CarnetDemandes.Enregistrer(
        demande, env.ContentRootPath, lf.CreateLogger("DemandeAcces"), ctx.Connection.RemoteIpAddress?.ToString());

    return Results.Redirect(ok ? "/carte?demande=ok" : "/carte?demande=erreur");
}).DisableAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// --- AJOUTER CECI AVANT app.Run() ---
app.MapControllers();

// Franco 2026-12-07 — initialise le panneau dès le démarrage : la reprise des liens
// (SQLite -> PostgreSQL) ne doit pas attendre qu'une page protégée soit ouverte.
try
{
    var panneau = app.Services.GetRequiredService<GisyWeb.Services.PanneauService>();
    app.Logger.LogInformation("[Panneau] source = {Source}{Detail}",
        panneau.SurPostgres ? "PostgreSQL" : "SQLite (repli)",
        panneau.ErreurPostgres is null ? "" : " | erreur PostgreSQL : " + panneau.ErreurPostgres);
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "[Panneau] initialisation impossible au démarrage");
}

app.Run();