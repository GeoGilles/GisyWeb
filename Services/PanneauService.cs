using Microsoft.Data.Sqlite;
using Npgsql;

namespace GisyWeb.Services
{
    /// <summary>Gisybot 2026-11-21 — Panneau de navigation de Gilles : liens en DONNÉES (SQLite).</summary>
    public sealed class PanneauService
    {
        public sealed class Lien
        {
            public long Id { get; set; }
            public string Rangee { get; set; } = "";
            public string Libelle { get; set; } = "";
            public string SousTitre { get; set; } = "";
            public string Url { get; set; } = "";
            public int Ordre { get; set; }
        }

        public static readonly string[] Rangees =
        {
            "🏛️ MTQ — DEV sur ta machine (GIS-DT)",
            "🏢 GISYWEB (ma compagnie) — DEV sur ta machine",
            "🏛️ MTQ — SERVEUR de production (GIS-SV)",
            "🏢 GISYWEB (ma compagnie) — SERVEUR",
            "🛠️ ADMINISTRATION",
            "📬 DOCUMENTS & COURRIER",
            "📚 DOCUMENTATION (ministère)",
            "🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)",
            "📱 TABLETTE — tests par adresse IP"
        };

        private readonly string _dbPath;
        private readonly object _lock = new();

        /// <summary>PostgreSQL quand la connexion est établie ; sinon SQLite (repli).</summary>
        private PanneauPostgres? _pg;

        /// <summary>Chaîne de connexion conservée : elle permet de RETENTER, et non de rester en repli.</summary>
        private readonly string? _cnx;

        /// <summary>Dernière tentative infructueuse : évite de bloquer l'écran à chaque rendu.</summary>
        private DateTime _dernierEchec = DateTime.MinValue;

        /// <summary>Message de la dernière erreur de connexion à PostgreSQL, affiché dans le panneau.</summary>
        public string? ErreurPostgres { get; private set; }

        /// <summary>Vrai quand les liens sont réellement lus et écrits dans PostgreSQL.</summary>
        public bool SurPostgres => TenterPostgres() is not null;

        public PanneauService(IWebHostEnvironment env, IConfiguration config)
        {
            var dir = Path.Combine(env.ContentRootPath, "Data");
            Directory.CreateDirectory(dir);
            _dbPath = Path.Combine(dir, "panneau.db");

            // Deux formes acceptées : une chaîne complète (Gisy:Panneau:ChaineConnexion),
            // ou des champs séparés (Hote, Port, Base, Utilisateur, MotDePasse) — cette seconde
            // forme est préférée : un mot de passe contenant ';' ou '=' casse une chaîne assemblée.
            _cnx = ConstruireChaine(config);

            if (TenterPostgres() is null)
            {
                Init();
            }
        }

        /// <summary>
        /// Tente (ou retente) la connexion à PostgreSQL. Une base momentanément absente au démarrage
        /// ne condamne plus le site au repli : la tentative est refaite à la première opération.
        /// </summary>
        /// <returns>La connexion, ou null si elle échoue.</returns>
        private PanneauPostgres? TenterPostgres()
        {
            if (_pg is not null) return _pg;
            if (string.IsNullOrWhiteSpace(_cnx)) return null;

            // Une base absente ne doit pas coûter 10 s à chaque rendu : on retente au plus
            // toutes les 30 secondes, le reste du temps on répond immédiatement.
            if (DateTime.UtcNow - _dernierEchec < TimeSpan.FromSeconds(30)) return null;

            try
            {
                var pg = new PanneauPostgres(_cnx!);
                pg.Init(_dbPath);
                _pg = pg;
                ErreurPostgres = null;
                return pg;
            }
            catch (Exception ex)
            {
                ErreurPostgres = ex.Message;
                _dernierEchec = DateTime.UtcNow;
                return null;
            }
        }

        /// <summary>
        /// Assemble la chaîne de connexion. La forme « champs séparés » évite qu'un mot de passe
        /// contenant des caractères réservés (';' '=' ' ') soit mal interprété.
        /// </summary>
        private static string? ConstruireChaine(IConfiguration config)
        {
            var motDePasse = config["Gisy:Panneau:MotDePasse"];
            var baseDonnee = config["Gisy:Panneau:Base"];

            if (!string.IsNullOrWhiteSpace(motDePasse) && !string.IsNullOrWhiteSpace(baseDonnee))
            {
                var b = new NpgsqlConnectionStringBuilder
                {
                    Host = config["Gisy:Panneau:Hote"] ?? "192.168.2.23",
                    Port = int.TryParse(config["Gisy:Panneau:Port"], out var p) ? p : 5432,
                    Database = baseDonnee,
                    Username = config["Gisy:Panneau:Utilisateur"] ?? "gisy_panneau",
                    Password = motDePasse,
                    Timeout = 10,
                    CommandTimeout = 20,
                    Pooling = true
                };
                return b.ConnectionString;
            }

            return config["Gisy:Panneau:ChaineConnexion"];
        }

        private SqliteConnection Open()
        {
            var c = new SqliteConnection($"Data Source={_dbPath}");
            c.Open();
            return c;
        }

        private void Init()
        {
            lock (_lock)
            {
                using var c = Open();
                using (var cmd = c.CreateCommand())
                {
                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS PANNEAU_LIEN(
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        RANGEE TEXT NOT NULL, LIBELLE TEXT NOT NULL,
                        SOUS_TITRE TEXT NOT NULL DEFAULT '',
                        URL TEXT NOT NULL, ORDRE INTEGER NOT NULL DEFAULT 0)";
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = c.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM PANNEAU_LIEN";
                    if (Convert.ToInt64(cmd.ExecuteScalar()) == 0) Seed(c);
                }
            }
        }

        private static void Seed(SqliteConnection c)
        {
            // Germe : contenu du Panneau-Gilles.html (2026-11-21)
            var seed = new (int r, string lib, string st, string url)[]
            {
                (0,"GPS","camions, carte, bus","https://www.gdco_gps.com/"),
                (0,"GSR","signalisation routière","https://www.gdco_gsr.com/"),
                (0,"Carte SDM","la grande carte + flotte","http://www.gdcoframework.com/"),
                (0,"Cadre (gabarit)","référence MTQ","https://www.gdco_cadre.com/"),
                (0,"CIR","chaussées (sans Oracle)","https://www.gdco_cir.com/"),
                (1,"Site GisYweb","vitrine (copie dev)","https://www.gisywebml.com/"),
                (1,"Carte MapLibre","Carto5 publique (dev)","https://www.app.gisywebml.com/"),
                (1,"gisyweb.com (Wix)","public — meurt le 1er déc.","https://www.gisyweb.com/"),
                (2,"GPS serveur","copie de prod","http://gps.gisyweb.local/"),
                (2,"GSR serveur","copie de prod","http://gsr.gisyweb.local/"),
                (2,"Carte SDM serveur","copie de prod","http://sdm.gisyweb.local/"),
                (3,"Site GisYweb serveur","à monter (GisywebData)","http://web.gisyweb.local/"),
                (3,"Carte serveur","à monter (GisywebData)","http://carte.gisyweb.local/"),
                (4,"Admin SDM","clients, clés, systèmes","http://www.gdcoframework.com/admin"),
                (4,"Tour de contrôle bus","qui parle à qui","http://www.gdcoframework.com/admin/bus"),
                (4,"Tailscale","mes machines à distance","https://login.tailscale.com/admin/machines"),
                (4,"GitHub GeoGilles","mes dépôts","https://github.com/GeoGilles?tab=repositories"),
                (4,"Cloudflare","domaine gisyweb.com","https://dash.cloudflare.com/"),
                (5,"Boîte aux lettres","directives & rapports","file:///G:/Mon disque/Obsidiant/SDM_Skills/BoiteAuxLettres"),
                (5,"Dictionnaire des repères","machines, sites, pièges","file:///G:/Mon disque/Obsidiant/Accueil MTQ/DICTIONNAIRE-reperes-SDM.md"),
                (5,"Dépôt de publications","dossier réseau serveur","file://192.168.2.23/Depot_Publications"),
                (5,"Sauvegardes config","archives nocturnes","file:///G:/Mon disque/Sauvegardes_GIS-DT"),
                (5,"Journaux publications","logs des tâches","file:///D:/Scripts/logs"),
                (6,"GID","documents et dossiers (Content Server)","https://gid.mtq.min.intra/otcs/llisapi.dll?func=ll&objId=492916851&objAction=browse"),
                (6,"IGO","infrastructures, vue cartographique","https://igo.mtq.min.intra/tq/sigo/"),
                (6,"Géocatalogue","chercher les données (cartes interactives)","http://geocatalogue.mtq.qc/geonetwork/srv/fre/catalog.search#/search?query_string=%7B%22cl_resourceScope.key%22:%20%7B%22interactiveMap%22:%20true%7D%20%7D&from=1&to=120"),
                (6,"Azure DevOps","dépôts et suivis (Transports)","https://transports.visualstudio.com/"),
                (6,"SIA","rechercher un système","http://sia.mtq.min.intra/Systeme/RechercherSystm.aspx"),
                (7,"GPS","dev — camions, carte, bus","https://www.gdco_gps.com/"),
                (7,"GSR","dev — signalisation routière","https://www.gdco_gsr.com/"),
                (7,"Carte SDM","dev — la grande carte + flotte","http://www.gdcoframework.com/"),
                (7,"Cadre (gabarit)","dev — référence MTQ","https://www.gdco_cadre.com/"),
                (7,"CIR","dev — chaussées","https://www.gdco_cir.com/"),
                (7,"Carte MapLibre","Carto5 publique (dev)","https://www.app.gisywebml.com/"),
                (7,"Site local","vitrine servie sur 8081","http://localhost:8081/"),
                (7,"Portail local","GisyPortail (Kestrel 8091)","http://localhost:8091/"),
                (7,"État du chantier","base de travail (8099)","http://localhost:8099/"),
                (8,"Site","192.168.2.38:8081","http://192.168.2.38:8081/"),
                (8,"Portail","192.168.2.38:8091","http://192.168.2.38:8091/"),
                (8,"État du chantier","192.168.2.38:8099","http://192.168.2.38:8099/"),
                (8,"Carto5 (Tailscale)","la machine vue de l'extérieur","https://login.tailscale.com/admin/machines"),
            };
            int ordre = 0; int last = -1;
            foreach (var (r, lib, st, url) in seed)
            {
                if (r != last) { ordre = 0; last = r; }
                using var cmd = c.CreateCommand();
                cmd.CommandText = "INSERT INTO PANNEAU_LIEN(RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES(@r,@l,@s,@u,@o)";
                cmd.Parameters.AddWithValue("@r", Rangees[r]);
                cmd.Parameters.AddWithValue("@l", lib);
                cmd.Parameters.AddWithValue("@s", st);
                cmd.Parameters.AddWithValue("@u", url);
                cmd.Parameters.AddWithValue("@o", ordre++);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Lien> GetAll()
        {
            var pg = TenterPostgres();
            if (pg is not null) return pg.GetAll();

            lock (_lock)
            {
                var list = new List<Lien>();
                using var c = Open();
                using var cmd = c.CreateCommand();
                cmd.CommandText = "SELECT ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE FROM PANNEAU_LIEN ORDER BY RANGEE, ORDRE";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                    list.Add(new Lien { Id = rd.GetInt64(0), Rangee = rd.GetString(1), Libelle = rd.GetString(2),
                                        SousTitre = rd.GetString(3), Url = rd.GetString(4), Ordre = rd.GetInt32(5) });
                return list;
            }
        }

        public void Save(Lien l, int position)
        {
            var pg = TenterPostgres();
            if (pg is not null) { pg.Save(l, position); return; }

            lock (_lock)
            {
                using var c = Open();
                using var tx = c.BeginTransaction();

                long id = l.Id;
                if (id == 0)
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO PANNEAU_LIEN(RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE)
                        VALUES(@r,@l,@s,@u,0)";
                    cmd.Parameters.AddWithValue("@r", l.Rangee);
                    cmd.Parameters.AddWithValue("@l", l.Libelle);
                    cmd.Parameters.AddWithValue("@s", l.SousTitre);
                    cmd.Parameters.AddWithValue("@u", l.Url);
                    cmd.ExecuteNonQuery();
                    using var idCmd = c.CreateCommand();
                    idCmd.Transaction = tx;
                    idCmd.CommandText = "SELECT last_insert_rowid()";
                    id = Convert.ToInt64(idCmd.ExecuteScalar());
                }
                else
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE PANNEAU_LIEN SET RANGEE=@r,LIBELLE=@l,SOUS_TITRE=@s,URL=@u WHERE ID=@id";
                    cmd.Parameters.AddWithValue("@r", l.Rangee);
                    cmd.Parameters.AddWithValue("@l", l.Libelle);
                    cmd.Parameters.AddWithValue("@s", l.SousTitre);
                    cmd.Parameters.AddWithValue("@u", l.Url);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                // Réordonner la rangée cible : ce lien à la position demandée (0-based), les autres se décalent.
                var ids = new List<long>();
                using (var cmd = c.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "SELECT ID FROM PANNEAU_LIEN WHERE RANGEE=@r AND ID<>@id ORDER BY ORDRE";
                    cmd.Parameters.AddWithValue("@r", l.Rangee);
                    cmd.Parameters.AddWithValue("@id", id);
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read()) ids.Add(rd.GetInt64(0));
                }
                position = Math.Clamp(position, 0, ids.Count);
                ids.Insert(position, id);
                int o = 0;
                foreach (var i in ids)
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE PANNEAU_LIEN SET ORDRE=@o WHERE ID=@i";
                    cmd.Parameters.AddWithValue("@o", o++);
                    cmd.Parameters.AddWithValue("@i", i);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        public void Delete(long id)
        {
            var pg = TenterPostgres();
            if (pg is not null) { pg.Delete(id); return; }

            lock (_lock)
            {
                using var c = Open();
                using var cmd = c.CreateCommand();
                cmd.CommandText = "DELETE FROM PANNEAU_LIEN WHERE ID=@id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Ordre serveur : suit Gilles sur toutes ses machines (pas de localStorage).</summary>
        public void SaveOrder(string rangee, IEnumerable<long> idsDansOrdre)
        {
            var pg = TenterPostgres();
            if (pg is not null) { pg.SaveOrder(rangee, idsDansOrdre); return; }

            lock (_lock)
            {
                using var c = Open();
                using var tx = c.BeginTransaction();
                int o = 0;
                foreach (var id in idsDansOrdre)
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE PANNEAU_LIEN SET ORDRE=@o, RANGEE=@r WHERE ID=@id";
                    cmd.Parameters.AddWithValue("@o", o++);
                    cmd.Parameters.AddWithValue("@r", rangee);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }
    }
}
