namespace GisyWeb.Services;

/// <summary>Résultat d'une sonde : le système répond-il, et sinon pourquoi.</summary>
public sealed record EtatSysteme(bool Joignable, int? Code, string Detail);

/// <summary>
/// Sonde d'un système de la suite (cadre, GPS) avant de l'afficher dans le portail.
/// Un iframe muet oblige à deviner ; ici, le portail dit franchement si l'adresse répond,
/// et pourquoi elle ne répond pas.
/// </summary>
public static class SondeSysteme
{
    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(4)
    };

    public static async Task<EtatSysteme> TesterAsync(string adresse)
    {
        if (!Uri.TryCreate(adresse, UriKind.Absolute, out var uri))
        {
            return new EtatSysteme(false, null, $"Adresse invalide : « {adresse} ».");
        }

        try
        {
            using var reponse = await Client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
            var code = (int)reponse.StatusCode;

            return code < 500
                ? new EtatSysteme(true, code, $"Le système répond (HTTP {code}).")
                : new EtatSysteme(false, code, $"Le système répond mais en erreur (HTTP {code}). Vérifier son journal.");
        }
        catch (TaskCanceledException)
        {
            return new EtatSysteme(false, null, $"Délai dépassé ({Client.Timeout.TotalSeconds:0} s) : rien n'écoute sur {uri.Host}:{uri.Port}.");
        }
        catch (HttpRequestException ex)
        {
            return new EtatSysteme(false, null,
                $"Connexion refusée sur {uri.Host}:{uri.Port} — l'application n'est pas démarrée, " +
                $"ou elle écoute sur un autre port. ({ex.Message})");
        }
        catch (Exception ex)
        {
            return new EtatSysteme(false, null, $"Échec de la sonde : {ex.Message}");
        }
    }
}
