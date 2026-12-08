-- GisyWeb — reprise des liens du panneau dans PostgreSQL
-- Genere par Franco (bloc 30000) a partir de la base de dev vivante.
-- 45 liens, ID conserves, sequence repositionnee ensuite.
-- Executer : psql -h localhost -U gisy_panneau -d gisypanneau -f liens-panneau.sql

BEGIN;
TRUNCATE PANNEAU_LIEN RESTART IDENTITY;

INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (1,'🏛️ MTQ — DEV sur ta machine (GIS-DT)','GPS','camions, carte, bus','https://www.gdco_gps.com/',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (2,'🏛️ MTQ — DEV sur ta machine (GIS-DT)','GSR','signalisation routière','https://www.gdco_gsr.com/',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (3,'🏛️ MTQ — DEV sur ta machine (GIS-DT)','Carte SDM','la grande carte + flotte','http://www.gdcoframework.com/',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (4,'🏛️ MTQ — DEV sur ta machine (GIS-DT)','Cadre (gabarit)','référence MTQ','https://www.gdco_cadre.com/',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (5,'🏛️ MTQ — DEV sur ta machine (GIS-DT)','CIR','chaussées (sans Oracle)','https://www.gdco_cir.com/',4);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (6,'🏢 GISYWEB (ma compagnie) — DEV sur ta machine','Site GisYweb','vitrine (copie dev)','https://www.gisywebml.com/',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (7,'🏢 GISYWEB (ma compagnie) — DEV sur ta machine','Carte MapLibre','Carto5 publique (dev)','https://www.app.gisywebml.com/',4);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (8,'🏢 GISYWEB (ma compagnie) — DEV sur ta machine','gisyweb.com','public — A venir','https://www.gisyweb.com/',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (9,'🏛️ MTQ — SERVEUR de production (GIS-SV)','GPS serveur','copie de prod','http://gps.gisyweb.local/',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (10,'🏛️ MTQ — SERVEUR de production (GIS-SV)','GSR serveur','copie de prod','http://gsr.gisyweb.local/',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (11,'🏛️ MTQ — SERVEUR de production (GIS-SV)','Carte SDM serveur','copie de prod','http://sdm.gisyweb.local/',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (12,'🏢 GISYWEB (ma compagnie) — SERVEUR','Site GisYweb serveur','à monter (GisywebData)','http://web.gisyweb.local/',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (13,'🏢 GISYWEB (ma compagnie) — SERVEUR','Carte serveur','à monter (GisywebData)','http://carte.gisyweb.local/',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (14,'🛠️ ADMINISTRATION','Admin SDM','clients, clés, systèmes','http://www.gdcoframework.com/admin',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (15,'🛠️ ADMINISTRATION','Tour de contrôle bus','qui parle à qui','http://www.gdcoframework.com/admin/bus',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (16,'🛠️ ADMINISTRATION','Tailscale','mes machines à distance','https://login.tailscale.com/admin/machines',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (17,'🛠️ ADMINISTRATION','GitHub GeoGilles','mes dépôts','https://github.com/GeoGilles?tab=repositories',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (18,'🛠️ ADMINISTRATION','Cloudflare','domaine gisyweb.com','https://dash.cloudflare.com/',4);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (19,'📬 DOCUMENTS & COURRIER','Boîte aux lettres','directives & rapports','file:///G:/Mon disque/Obsidiant/SDM_Skills/BoiteAuxLettres',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (20,'📬 DOCUMENTS & COURRIER','Dictionnaire des repères','machines, sites, pièges','file:///G:/Mon disque/Obsidiant/Accueil MTQ/DICTIONNAIRE-reperes-SDM.md',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (21,'📬 DOCUMENTS & COURRIER','Dépôt de publications','dossier réseau serveur','file://192.168.2.23/Depot_Publications',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (22,'📬 DOCUMENTS & COURRIER','Sauvegardes config','archives nocturnes','file:///G:/Mon disque/Sauvegardes_GIS-DT',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (23,'📬 DOCUMENTS & COURRIER','Journaux publications','logs des tâches','file:///D:/Scripts/logs',4);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (24,'📚 DOCUMENTATION (ministère)','GID','documents et dossiers (Content Server)','https://gid.mtq.min.intra/otcs/llisapi.dll?func=ll&objId=492916851&objAction=browse',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (25,'📚 DOCUMENTATION (ministère)','IGO','infrastructures, vue cartographique','https://igo.mtq.min.intra/tq/sigo/',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (26,'📚 DOCUMENTATION (ministère)','Géocatalogue','chercher les données (cartes interactives)','http://geocatalogue.mtq.qc/geonetwork/srv/fre/catalog.search#/search?query_string=%7B%22cl_resourceScope.key%22:%20%7B%22interactiveMap%22:%20true%7D%20%7D&from=1&to=120',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (27,'📚 DOCUMENTATION (ministère)','Azure DevOps','dépôts et suivis (Transports)','https://transports.visualstudio.com/',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (28,'📚 DOCUMENTATION (ministère)','SIA','rechercher un système','http://sia.mtq.min.intra/Systeme/RechercherSystm.aspx',4);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (29,'🏢 GISYWEB (ma compagnie) — DEV sur ta machine','GisyCadre','Gisycadre ^pour les Villes','http://gisycadre.gisyweb.local/',5);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (30,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','GPS','dev — camions, carte, bus (Tailscale)','http://100.77.249.6:8097',5);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (31,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','GSR','dev — signalisation routière (Tailscale)','http://100.77.249.6:8098',6);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (32,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','Carte SDM','dev — la grande carte + flotte (Tailscale)','http://100.77.249.6:8096',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (33,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','Cadre (gabarit)','dev — référence MTQ (Tailscale)','http://100.77.249.6:8100',7);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (34,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','CIR','dev — chaussées (Tailscale)','http://100.77.249.6:8101',8);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (35,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','Carte MapLibre','Carto5 publique (Tailscale)','http://100.77.249.6:8102',4);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (36,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','Site local','vitrine — Tailscale','http://100.77.249.6:8095',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (37,'🖥️ MACHINE DE DÉVELOPPEMENT (GIS-DT)','Portail local','GisyPortail — Tailscale','http://100.77.249.6:8091',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (38,'🏢 GISYWEB (ma compagnie) — DEV sur ta machine','État du chantier','base de travail — Tailscale','https://www.gisyweb.com/chantier/',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (39,'📱 TABLETTE — tests par adresse IP','Site','vitrine — Tailscale','http://100.77.249.6:8095',0);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (40,'📱 TABLETTE — tests par adresse IP','Portail','GisyPortail — Tailscale','http://100.77.249.6:8091',1);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (41,'📱 TABLETTE — tests par adresse IP','État du chantier','base de travail — Tailscale','http://100.77.249.6:8099',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (42,'📱 TABLETTE — tests par adresse IP','Carto5 (Tailscale)','la machine vue de l extérieur','https://login.tailscale.com/admin/machines',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (43,'🏢 GISYWEB (ma compagnie) — DEV sur ta machine','Portail','GisyPortail — Tailscale','http://100.77.249.6:8091',3);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (44,'🏢 GISYWEB (ma compagnie) — SERVEUR','Portail serveur','GisyPortail (serveur)','http://192.168.2.23:8091/',2);
INSERT INTO PANNEAU_LIEN (ID,RANGEE,LIBELLE,SOUS_TITRE,URL,ORDRE) VALUES (46,'📱 TABLETTE — tests par adresse IP','Carte SDM','la grande carte — Tailscale','http://100.77.249.6:8096',4);

SELECT setval(pg_get_serial_sequence('panneau_lien','id'), 46);
COMMIT;

-- Verification attendue : SELECT count(*) FROM PANNEAU_LIEN;  ->  45
