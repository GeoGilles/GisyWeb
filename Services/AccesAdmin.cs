namespace GisyWeb.Services
{
    /// <summary>
    /// Gisybot 2026-11-22 — état du cadenas d'administration.
    /// Scoped = une valeur par circuit Blazor (l'usager), partagée entre layout et pages.
    /// NOTE : ceci protège l'INTERFACE, pas encore le serveur. L'authentification serveur réelle
    /// (cookies + rôles, les pages /admin refusées par le serveur) reste un chantier séparé.
    /// </summary>
    public sealed class AccesAdmin
    {
        private const string MotDePasse1 = "11";
        private const string MotDePasse2 = "admin";

        public bool EstDeverrouille { get; private set; }

        public bool Verifier(string? motDePasse)
        {
            if (string.IsNullOrWhiteSpace(motDePasse)) return false;
            if (motDePasse == MotDePasse1 || motDePasse == MotDePasse2)
            {
                EstDeverrouille = true;
                return true;
            }
            return false;
        }

        /// <summary>Restaure l'état après rechargement (sessionStorage), sans redemander le mot de passe.</summary>
        public void Restaurer(bool deverrouille) => EstDeverrouille = deverrouille;

        public void Verrouiller() => EstDeverrouille = false;
    }
}
