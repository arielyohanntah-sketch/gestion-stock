-- =====================================================================
--  GESTION DE STOCK - 02 - Fonctions et vues
--  Relançable sans risque (CREATE OR ALTER).
-- =====================================================================

USE gestion_stock;
GO

-- ---------------------------------------------------------------------
--  1. FONCTIONS
-- ---------------------------------------------------------------------

-- Stock disponible d'un article = stock initial + entrées - sorties
CREATE OR ALTER FUNCTION dbo.fn_stock_disponible (@reference_constructeur NVARCHAR(50))
RETURNS INT
AS
BEGIN
    RETURN (
        SELECT a.stock_initial
             + COALESCE((SELECT SUM(e.quantite_recue)  FROM dbo.entree e
                          WHERE e.reference_constructeur = a.reference_constructeur), 0)
             - COALESCE((SELECT SUM(s.quantite_sortie) FROM dbo.sortie s
                          WHERE s.reference_constructeur = a.reference_constructeur), 0)
          FROM dbo.article a
         WHERE a.reference_constructeur = @reference_constructeur
    );
END;
GO

-- Hachage d'un mot de passe : SHA-512 du (sel + mot de passe).
-- Le sel (16 octets aléatoires) empêche deux mots de passe identiques
-- d'avoir la même empreinte et rend inutiles les tables pré-calculées.
CREATE OR ALTER FUNCTION dbo.fn_hacher_mdp (@mot_de_passe NVARCHAR(128), @sel VARBINARY(16))
RETURNS VARBINARY(64)
AS
BEGIN
    RETURN HASHBYTES('SHA2_512', @sel + CAST(@mot_de_passe AS VARBINARY(256)));
END;
GO

-- ---------------------------------------------------------------------
--  2. VUES ARTICLE / STOCK
-- ---------------------------------------------------------------------

-- Saisie : dès qu'on tape la référence constructeur, on obtient
-- la référence suite financière et le casier.
CREATE OR ALTER VIEW dbo.v_article_detail AS
SELECT a.reference_constructeur,
       a.reference_suite_financiere,
       a.code_casier,
       c.description AS description_casier,
       a.designation
  FROM dbo.article a
  JOIN dbo.casier  c ON c.code_casier = a.code_casier;
GO

-- Etat du stock + statut + valeur
--   statut : RUPTURE (stock = 0), A COMMANDER (stock <= mini), OK
CREATE OR ALTER VIEW dbo.v_stock AS
SELECT t.reference_constructeur,
       t.reference_suite_financiere,
       t.designation,
       t.code_casier,
       t.stock_initial,
       t.total_entrees,
       t.total_sorties,
       t.stock_final,
       t.stock_mini,
       t.prix_unitaire,
       CASE WHEN t.stock_final <= 0           THEN N'RUPTURE'
            WHEN t.stock_final <= t.stock_mini THEN N'A COMMANDER'
            ELSE N'OK' END                                     AS alerte_stock,
       CAST(ROUND(t.stock_final * t.prix_unitaire, 2) AS DECIMAL(14,2)) AS valeur_stock
  FROM (
        SELECT a.reference_constructeur,
               a.reference_suite_financiere,
               a.designation,
               a.code_casier,
               a.stock_initial,
               COALESCE(e.total_entrees, 0)                  AS total_entrees,
               COALESCE(s.total_sorties, 0)                  AS total_sorties,
               a.stock_initial
                 + COALESCE(e.total_entrees, 0)
                 - COALESCE(s.total_sorties, 0)              AS stock_final,
               a.stock_mini,
               a.prix_unitaire
          FROM dbo.article a
          LEFT JOIN (SELECT reference_constructeur, SUM(quantite_recue) AS total_entrees
                       FROM dbo.entree GROUP BY reference_constructeur) e
                 ON e.reference_constructeur = a.reference_constructeur
          LEFT JOIN (SELECT reference_constructeur, SUM(quantite_sortie) AS total_sorties
                       FROM dbo.sortie GROUP BY reference_constructeur) s
                 ON s.reference_constructeur = a.reference_constructeur
       ) t;
GO

-- Valeur totale du stock
CREATE OR ALTER VIEW dbo.v_valeur_totale_stock AS
SELECT COALESCE(SUM(valeur_stock), 0) AS valeur_totale_stock
  FROM dbo.v_stock;
GO

-- ---------------------------------------------------------------------
--  3. VUES DE SYNTHESE (taux de livraison)
--     (100.0 et non 100 : sinon SQL Server fait une division entière)
-- ---------------------------------------------------------------------

CREATE OR ALTER VIEW dbo.v_taux_livraison_fournisseur AS
SELECT f.code_fournisseur,
       f.nom_fournisseur,
       COUNT(e.id_entree)                     AS nb_receptions,
       COALESCE(SUM(e.quantite_commandee), 0) AS total_commande,
       COALESCE(SUM(e.quantite_recue), 0)     AS total_recu,
       CAST(ROUND(100.0 * SUM(e.quantite_recue) / NULLIF(SUM(e.quantite_commandee), 0), 1)
            AS DECIMAL(5,1))                  AS taux_livraison_pct
  FROM dbo.fournisseur f
  LEFT JOIN dbo.entree e ON e.code_fournisseur = f.code_fournisseur
 GROUP BY f.code_fournisseur, f.nom_fournisseur;
GO

CREATE OR ALTER VIEW dbo.v_taux_livraison_depot AS
SELECT d.id_depot,
       d.nom_depot                            AS depot_demandeur,
       COUNT(s.id_sortie)                     AS nb_demandes,
       COALESCE(SUM(s.quantite_demandee), 0)  AS total_demande,
       COALESCE(SUM(s.quantite_sortie), 0)    AS total_sorti,
       CAST(ROUND(100.0 * SUM(s.quantite_sortie) / NULLIF(SUM(s.quantite_demandee), 0), 1)
            AS DECIMAL(5,1))                  AS taux_livraison_pct
  FROM dbo.depot d
  LEFT JOIN dbo.sortie s ON s.id_depot = d.id_depot
 GROUP BY d.id_depot, d.nom_depot;
GO

-- ---------------------------------------------------------------------
--  4. JOURNAUX (équivalent des feuilles ENTREES / SORTIES)
-- ---------------------------------------------------------------------

CREATE OR ALTER VIEW dbo.v_journal_entrees AS
SELECT e.id_entree, e.date_entree, e.reference_constructeur,
       a.reference_suite_financiere, a.code_casier, a.designation,
       e.code_fournisseur, f.nom_fournisseur,
       e.quantite_commandee, e.quantite_recue,
       e.dossier, e.saisie_cfm, e.saisie_brm,
       e.saisi_par, e.date_saisie
  FROM dbo.entree e
  JOIN dbo.article a     ON a.reference_constructeur = e.reference_constructeur
  JOIN dbo.fournisseur f ON f.code_fournisseur       = e.code_fournisseur;
GO

CREATE OR ALTER VIEW dbo.v_journal_sorties AS
SELECT s.id_sortie, s.date_sortie, s.reference_constructeur,
       a.reference_suite_financiere, a.code_casier, a.designation,
       s.id_depot, d.nom_depot AS depot_demandeur,
       s.quantite_demandee, s.quantite_sortie,
       s.numero_transfert_log,
       STRING_AGG(sv.numero_vehicule, N' / ')
           WITHIN GROUP (ORDER BY sv.numero_vehicule) AS numeros_vehicules,
       s.saisi_par, s.date_saisie
  FROM dbo.sortie s
  JOIN dbo.article a ON a.reference_constructeur = s.reference_constructeur
  JOIN dbo.depot d   ON d.id_depot               = s.id_depot
  LEFT JOIN dbo.sortie_vehicule sv ON sv.id_sortie = s.id_sortie
 GROUP BY s.id_sortie, s.date_sortie, s.reference_constructeur,
          a.reference_suite_financiere, a.code_casier, a.designation,
          s.id_depot, d.nom_depot, s.quantite_demandee, s.quantite_sortie,
          s.numero_transfert_log, s.saisi_par, s.date_saisie;
GO

-- Historique unifié des mouvements (entrées en +, sorties en -)
CREATE OR ALTER VIEW dbo.v_mouvements AS
SELECT N'ENTREE'                  AS type_mouvement,
       e.id_entree                AS id_mouvement,
       e.date_entree              AS date_mouvement,
       e.reference_constructeur,
       a.designation,
       f.nom_fournisseur          AS tiers,
       e.quantite_recue           AS quantite,
       e.quantite_recue           AS variation_stock,
       COALESCE(e.dossier, e.saisie_brm) AS document,
       e.saisi_par
  FROM dbo.entree e
  JOIN dbo.article a     ON a.reference_constructeur = e.reference_constructeur
  JOIN dbo.fournisseur f ON f.code_fournisseur       = e.code_fournisseur
UNION ALL
SELECT N'SORTIE',
       s.id_sortie,
       s.date_sortie,
       s.reference_constructeur,
       a.designation,
       d.nom_depot,
       s.quantite_sortie,
       -s.quantite_sortie,
       s.numero_transfert_log,
       s.saisi_par
  FROM dbo.sortie s
  JOIN dbo.article a ON a.reference_constructeur = s.reference_constructeur
  JOIN dbo.depot d   ON d.id_depot               = s.id_depot;
GO

-- ---------------------------------------------------------------------
--  5. TABLEAU DE BORD
-- ---------------------------------------------------------------------

-- Quantités entrées / sorties par mois
CREATE OR ALTER VIEW dbo.v_mouvements_mensuels AS
SELECT DATEFROMPARTS(YEAR(date_mouvement), MONTH(date_mouvement), 1) AS mois,
       SUM(CASE WHEN type_mouvement = N'ENTREE' THEN quantite ELSE 0 END) AS total_entrees,
       SUM(CASE WHEN type_mouvement = N'SORTIE' THEN quantite ELSE 0 END) AS total_sorties
  FROM dbo.v_mouvements
 GROUP BY DATEFROMPARTS(YEAR(date_mouvement), MONTH(date_mouvement), 1);
GO

-- Indicateurs clés (une seule ligne)
CREATE OR ALTER VIEW dbo.v_tableau_bord AS
SELECT
    (SELECT COUNT(*) FROM dbo.article)                                     AS nb_articles,
    (SELECT COUNT(*) FROM dbo.v_stock WHERE alerte_stock = N'A COMMANDER') AS nb_a_commander,
    (SELECT COUNT(*) FROM dbo.v_stock WHERE alerte_stock = N'RUPTURE')     AS nb_ruptures,
    (SELECT valeur_totale_stock FROM dbo.v_valeur_totale_stock)            AS valeur_totale_stock,
    (SELECT COALESCE(SUM(stock_final), 0) FROM dbo.v_stock)                AS quantite_totale_stock,
    (SELECT COUNT(*) FROM dbo.fournisseur)                                 AS nb_fournisseurs,
    (SELECT COUNT(*) FROM dbo.depot)                                       AS nb_depots,
    (SELECT CAST(ROUND(100.0 * SUM(quantite_recue) / NULLIF(SUM(quantite_commandee), 0), 1) AS DECIMAL(5,1))
       FROM dbo.entree)                                                    AS taux_livraison_fournisseurs,
    (SELECT CAST(ROUND(100.0 * SUM(quantite_sortie) / NULLIF(SUM(quantite_demandee), 0), 1) AS DECIMAL(5,1))
       FROM dbo.sortie)                                                    AS taux_service_depots,
    (SELECT COUNT(*) FROM dbo.entree
      WHERE date_entree >= DATEADD(DAY, -30, CAST(GETDATE() AS DATE)))     AS nb_entrees_30j,
    (SELECT COUNT(*) FROM dbo.sortie
      WHERE date_sortie >= DATEADD(DAY, -30, CAST(GETDATE() AS DATE)))     AS nb_sorties_30j;
GO

-- Articles les plus demandés (quantités sorties)
CREATE OR ALTER VIEW dbo.v_top_articles_sortis AS
SELECT s.reference_constructeur,
       a.designation,
       SUM(s.quantite_sortie) AS total_sorti,
       COUNT(*)               AS nb_sorties
  FROM dbo.sortie s
  JOIN dbo.article a ON a.reference_constructeur = s.reference_constructeur
 GROUP BY s.reference_constructeur, a.designation;
GO

-- ---------------------------------------------------------------------
--  6. SECURITE (sans jamais exposer le hash ni le sel)
-- ---------------------------------------------------------------------

CREATE OR ALTER VIEW dbo.v_utilisateurs AS
SELECT u.id_utilisateur, u.login, u.nom_complet,
       u.code_role, r.libelle AS role,
       u.actif,
       CASE WHEN u.verrouille_jusqua > SYSDATETIME() THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS verrouille,
       u.verrouille_jusqua,
       u.tentatives_echouees,
       u.doit_changer_mdp,
       u.date_creation,
       u.derniere_connexion
  FROM dbo.utilisateur u
  JOIN dbo.role r ON r.code_role = u.code_role;
GO

CREATE OR ALTER VIEW dbo.v_journal_connexion AS
SELECT j.id_journal, j.date_evenement, j.login_saisi,
       u.nom_complet, j.evenement, j.poste
  FROM dbo.journal_connexion j
  LEFT JOIN dbo.utilisateur u ON u.id_utilisateur = j.id_utilisateur;
GO
