-- =====================================================================
--  GisyWeb — schéma officiel, PostgreSQL 17 (GIS-SV)
--  Créé par Franco (bloc 30000) — à exécuter par Data, en superutilisateur.
--  Aucun mot de passe ici : le rôle applicatif est créé par Data.
--  Conventions : identifiants en minuscules sans accent, horodatages en
--  timestamptz, colonnes d'audit (cree_le / maj_le / maj_par) partout.
-- =====================================================================

-- 1. Schémas par domaine -----------------------------------------------
CREATE SCHEMA IF NOT EXISTS panneau;   -- panneau de navigation du site
CREATE SCHEMA IF NOT EXISTS demandes;  -- formulaires du site (contact, démo, accès)

-- 2. Panneau de navigation ---------------------------------------------
CREATE TABLE IF NOT EXISTS panneau.lien (
    id          bigserial PRIMARY KEY,
    rangee      text      NOT NULL,
    libelle     text      NOT NULL,
    sous_titre  text,
    url         text      NOT NULL,
    ordre       integer   NOT NULL DEFAULT 0,
    cree_le     timestamptz NOT NULL DEFAULT now(),
    maj_le      timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS lien_rangee_ordre_idx ON panneau.lien (rangee, ordre);

COMMENT ON TABLE panneau.lien IS 'Liens du panneau /admin/panneau, un enregistrement par bouton.';
COMMENT ON COLUMN panneau.lien.ordre IS 'Position dans la rangée, 0 = premier.';

-- 3. Demandes reçues par le site ---------------------------------------
--    Remplace les fichiers App_Data/demandes/*.jsonl, qui ne sont pas
--    consultables et se perdent à chaque installation.
CREATE TABLE IF NOT EXISTS demandes.demande (
    id           bigserial PRIMARY KEY,
    type         text NOT NULL,          -- contact | demo | acces-portail
    nom          text NOT NULL,
    fonction     text,
    organisation text,
    courriel     text NOT NULL,
    telephone    text,
    interet      text,
    message      text,
    page         text,                   -- page d'où vient la demande
    ip           inet,
    statut       text NOT NULL DEFAULT 'nouvelle',  -- nouvelle | en_cours | acceptee | refusee
    traite_le    timestamptz,
    traite_par   text,
    note         text,
    cree_le      timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS demande_statut_cree_idx ON demandes.demande (statut, cree_le DESC);
CREATE INDEX IF NOT EXISTS demande_courriel_idx    ON demandes.demande (lower(courriel));

COMMENT ON TABLE demandes.demande IS 'Toutes les demandes envoyées par les formulaires du site.';

-- 4. Journal des actions d'administration ------------------------------
CREATE TABLE IF NOT EXISTS panneau.journal (
    id      bigserial PRIMARY KEY,
    quand   timestamptz NOT NULL DEFAULT now(),
    qui     text,
    action  text NOT NULL,
    detail  text,
    ip      inet
);

-- 5. Droits du rôle applicatif -----------------------------------------
--    Remplacer :role_app par le rôle créé par Data (ex. gisyweb_app).
--    Aucun droit sur le schéma public ; pas de CREATEDB ; pas de superutilisateur.
--
--    GRANT USAGE ON SCHEMA panneau, demandes TO :role_app;
--    GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA panneau, demandes TO :role_app;
--    GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA panneau, demandes TO :role_app;
--    ALTER DEFAULT PRIVILEGES IN SCHEMA panneau, demandes
--        GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO :role_app;
--    ALTER DEFAULT PRIVILEGES IN SCHEMA panneau, demandes
--        GRANT USAGE, SELECT ON SEQUENCES TO :role_app;

-- 6. Vérification ------------------------------------------------------
--    \dn                       -> schémas panneau et demandes
--    \dt panneau.* demandes.*  -> les trois tables
--    SELECT count(*) FROM panneau.lien;   -> 0 au départ, 45 après reprise
