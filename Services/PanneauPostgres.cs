using Npgsql;
using NpgsqlTypes;

namespace GisyWeb.Services
{
    /// <summary>
    /// Lecture et écriture du panneau de navigation dans PostgreSQL (base officielle, GIS-SV).
    /// Même contrat que la version SQLite : GetAll, Save, Delete, SaveOrder.
    /// La table est celle créée par Data : PANNEAU_LIEN (ID, RANGEE, LIBELLE, SOUS_TITRE, URL, ORDRE).
    /// </summary>
    public sealed class PanneauPostgres
    {
        private readonly string _cnx;
        private readonly object _lock = new();

        public PanneauPostgres(string chaineConnexion) => _cnx = chaineConnexion;

        private NpgsqlConnection Ouvrir()
        {
            var c = new NpgsqlConnection(_cnx);
            c.Open();
            return c;
        }

        /// <summary>Crée la table si elle manque et reprend les liens de l'ancienne base SQLite quand elle est vide.</summary>
        public void Init(string? cheminSqlite)
        {
            lock (_lock)
            {
                using var c = Ouvrir();

                using (var cmd = c.CreateCommand())
                {
                    cmd.CommandText = @"CREATE TABLE IF NOT EXISTS PANNEAU_LIEN (
                        ID         bigserial PRIMARY KEY,
                        RANGEE     text NOT NULL,
                        LIBELLE    text NOT NULL,
                        SOUS_TITRE text NOT NULL DEFAULT '',
                        URL        text NOT NULL,
                        ORDRE      integer NOT NULL DEFAULT 0)";
                    cmd.ExecuteNonQuery();
                }

                long nb;
                using (var cmd = c.CreateCommand())
                {
                    cmd.CommandText = "SELECT count(*) FROM PANNEAU_LIEN";
                    nb = Convert.ToInt64(cmd.ExecuteScalar());
                }

                if (nb == 0 && cheminSqlite is not null && File.Exists(cheminSqlite))
                {
                    ReprendreDepuisSqlite(c, cheminSqlite);
                }
            }
        }

        /// <summary>Reprise à l'identique des liens de Data\panneau.db (SQLite), puis l'ancien fichier est mis de côté.</summary>
        private static void ReprendreDepuisSqlite(NpgsqlConnection pg, string cheminSqlite)
        {
            var lignes = new List<(string r, string l, string s, string u, int o)>();

            using (var sq = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={cheminSqlite};Mode=ReadOnly"))
            {
                sq.Open();
                using var cmd = sq.CreateCommand();
                cmd.CommandText = "SELECT RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE FROM PANNEAU_LIEN ORDER BY RANGEE, ORDRE";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    lignes.Add((rd.GetString(0), rd.GetString(1), rd.GetString(2), rd.GetString(3), rd.GetInt32(4)));
                }
            }

            if (lignes.Count == 0) return;

            using var tx = pg.BeginTransaction();
            foreach (var (r, l, s, u, o) in lignes)
            {
                using var cmd = pg.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "INSERT INTO PANNEAU_LIEN(RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES(@r,@l,@s,@u,@o)";
                cmd.Parameters.AddWithValue("r", r);
                cmd.Parameters.AddWithValue("l", l);
                cmd.Parameters.AddWithValue("s", s);
                cmd.Parameters.AddWithValue("u", u);
                cmd.Parameters.AddWithValue("o", o);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();

            try
            {
                File.Move(cheminSqlite, cheminSqlite + ".repris", overwrite: true);
            }
            catch
            {
                // Le fichier peut rester en place : il n'est plus lu une fois la table garnie.
            }
        }

        public List<PanneauService.Lien> GetAll()
        {
            lock (_lock)
            {
                var list = new List<PanneauService.Lien>();
                using var c = Ouvrir();
                using var cmd = c.CreateCommand();
                cmd.CommandText = "SELECT ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE FROM PANNEAU_LIEN ORDER BY RANGEE, ORDRE";
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(new PanneauService.Lien
                    {
                        Id = rd.GetInt64(0),
                        Rangee = rd.GetString(1),
                        Libelle = rd.GetString(2),
                        SousTitre = rd.GetString(3),
                        Url = rd.GetString(4),
                        Ordre = rd.GetInt32(5)
                    });
                }
                return list;
            }
        }

        public void Save(PanneauService.Lien l, int position)
        {
            lock (_lock)
            {
                using var c = Ouvrir();
                using var tx = c.BeginTransaction();

                long id = l.Id;

                if (id == 0)
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO PANNEAU_LIEN(RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE)
                                        VALUES(@r,@l,@s,@u,0) RETURNING ID";
                    cmd.Parameters.AddWithValue("r", l.Rangee);
                    cmd.Parameters.AddWithValue("l", l.Libelle);
                    cmd.Parameters.AddWithValue("s", l.SousTitre);
                    cmd.Parameters.AddWithValue("u", l.Url);
                    id = Convert.ToInt64(cmd.ExecuteScalar());
                }
                else
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE PANNEAU_LIEN SET RANGEE=@r,LIBELLE=@l,SOUS_TITRE=@s,URL=@u WHERE ID=@id";
                    cmd.Parameters.AddWithValue("r", l.Rangee);
                    cmd.Parameters.AddWithValue("l", l.Libelle);
                    cmd.Parameters.AddWithValue("s", l.SousTitre);
                    cmd.Parameters.AddWithValue("u", l.Url);
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }

                // Réordonner la rangée cible : ce lien à la position demandée, les autres se décalent.
                var ids = new List<long>();
                using (var cmd = c.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "SELECT ID FROM PANNEAU_LIEN WHERE RANGEE=@r AND ID<>@id ORDER BY ORDRE, ID";
                    cmd.Parameters.AddWithValue("r", l.Rangee);
                    cmd.Parameters.AddWithValue("id", id);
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
                    cmd.Parameters.AddWithValue("o", o++);
                    cmd.Parameters.AddWithValue("i", i);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
        }

        public void Delete(long id)
        {
            lock (_lock)
            {
                using var c = Ouvrir();
                using var cmd = c.CreateCommand();
                cmd.CommandText = "DELETE FROM PANNEAU_LIEN WHERE ID=@id";
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveOrder(string rangee, IEnumerable<long> idsDansOrdre)
        {
            lock (_lock)
            {
                using var c = Ouvrir();
                using var tx = c.BeginTransaction();
                int o = 0;
                foreach (var id in idsDansOrdre)
                {
                    using var cmd = c.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE PANNEAU_LIEN SET ORDRE=@o, RANGEE=@r WHERE ID=@id";
                    cmd.Parameters.AddWithValue("o", o++);
                    cmd.Parameters.AddWithValue("r", rangee);
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        /// <summary>Vérification de santé : true si la base répond.</summary>
        public bool Repond()
        {
            try
            {
                using var c = Ouvrir();
                using var cmd = c.CreateCommand();
                cmd.CommandText = "SELECT 1";
                cmd.ExecuteScalar();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
