using System.Text.Json;

namespace GisyWeb.Services
{
    /// <summary>
    /// Gisybot 2026-11-26 — Les formulaires du site (démo, contact) n'avaient aucun destinataire :
    /// le bouton « Envoyer » ne faisait rien. Chaque demande est écrite sur disque, en JSON Lines,
    /// dans App_Data/demandes : Gilles les lit sans dépendre d'un serveur de courriel configuré.
    /// </summary>
    public record DemandeVitrine(
        string? Type, string? Nom, string? Fonction, string? Organisation,
        string? Courriel, string? Telephone, string? Interet, string? Message, string? Page);

    public static class CarnetDemandes
    {
        public static (bool ok, string message) Enregistrer(DemandeVitrine d, string racine, ILogger log, string? ip)
        {
            if (d is null || string.IsNullOrWhiteSpace(d.Nom) || string.IsNullOrWhiteSpace(d.Courriel))
                return (false, "Nom et courriel sont obligatoires.");

            if (!d.Courriel.Contains('@') || !d.Courriel.Contains('.'))
                return (false, "Le courriel ne semble pas valide.");

            try
            {
                var dossier = Path.Combine(racine, "App_Data", "demandes");
                Directory.CreateDirectory(dossier);
                var fichier = Path.Combine(dossier, $"demandes-{DateTime.Now:yyyyMM}.jsonl");

                var ligne = JsonSerializer.Serialize(new
                {
                    horodatage = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    type = string.IsNullOrWhiteSpace(d.Type) ? "contact" : d.Type,
                    nom = d.Nom,
                    fonction = d.Fonction,
                    organisation = d.Organisation,
                    courriel = d.Courriel,
                    telephone = d.Telephone,
                    interet = d.Interet,
                    message = d.Message,
                    page = d.Page,
                    ip
                });

                File.AppendAllText(fichier, ligne + Environment.NewLine);
                log.LogInformation("[Demande] {Type} de {Nom} ({Org}) -> {Fichier}", d.Type, d.Nom, d.Organisation, fichier);
                return (true, "Demande enregistrée. Une réponse vous parviendra sous un jour ouvrable.");
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[Demande] échec d'enregistrement");
                return (false, "L'enregistrement a échoué. Écrivez-nous à gisyweb@gmail.com.");
            }
        }
    }
}
