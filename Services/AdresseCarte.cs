using Microsoft.AspNetCore.Components;

namespace GisyWeb.Services
{
    /// <summary>
    /// Adresse de la carte (portail GisyPortail), choisie selon l'endroit d'où le site est servi.
    /// DEV = poste de Gilles (www.gisywebml.com ou localhost) ; tout le reste = serveur (prod).
    /// Jamais d'adresse en dur dans une page : deux clés de configuration suffisent.
    /// </summary>
    public sealed class AdresseCarte
    {
        private readonly IConfiguration _config;
        private readonly NavigationManager _nav;

        public AdresseCarte(IConfiguration config, NavigationManager nav)
        {
            _config = config;
            _nav = nav;
        }

        public string Url
        {
            get
            {
                var dev = _config["Gisy:Carte:UrlDev"] ?? "http://localhost:8091/carte";
                var prod = _config["Gisy:Carte:UrlProd"] ?? "http://gisyportail.gisyweb.local/";

                var hote = "localhost";
                try
                {
                    hote = new Uri(_nav.Uri).Host.ToLowerInvariant();
                }
                catch
                {
                    // pas d'URI exploitable : on reste sur DEV
                }

                // Hôtes qui désignent le poste de développement (38). Toute autre adresse = serveur (23).
                var hotesDev = (_config["Gisy:Carte:HotesDev"] ?? "localhost;127.0.0.1;192.168.2.38")
                    .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                var estDev = hotesDev.Any(h => string.Equals(h, hote, StringComparison.OrdinalIgnoreCase))
                             || hote.Contains("gisywebml");

                return estDev ? dev : prod;
            }
        }

        /// <summary>Vrai quand la carte est ouverte dans un autre domaine : lien direct, pas d'iframe.</summary>
        public bool DansUnAutreDomaine
        {
            get
            {
                try
                {
                    var cible = new Uri(Url);
                    var ici = new Uri(_nav.Uri);
                    return !string.Equals(cible.Host, ici.Host, StringComparison.OrdinalIgnoreCase);
                }
                catch
                {
                    return true;
                }
            }
        }
    }
}
