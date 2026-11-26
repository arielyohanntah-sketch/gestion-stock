USE gestion_stock;
GO


-- ---------------------------------------------------------------------
--  6. VUES (calculs, alertes et synthèses)
-- ---------------------------------------------------------------------

-- 6.1  Saisie : dès qu'on tape la référence constructeur, on obtient
--      la référence suite financière et le casier.
--      Usage : SELECT * FROM v_article_detail WHERE reference_constructeur = '...';
CREATE VIEW dbo.v_article_detail AS
SELECT reference_constructeur,
       reference_suite_financiere,
       code_casier,
       designation
  FROM dbo.article;
GO

-- 6.2  Etat du stock + alerte + valeur
CREATE VIEW dbo.v_stock AS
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
       CASE WHEN t.stock_final <= t.stock_mini
            THEN N'ALERTE - A COMMANDER' ELSE N'OK' END      AS alerte_stock,
       ROUND(t.stock_final * t.prix_unitaire, 2)             AS valeur_stock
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

-- 6.3  Valeur totale du stock (cartouche en haut du tableau)
CREATE VIEW dbo.v_valeur_totale_stock AS
SELECT COALESCE(SUM(valeur_stock), 0) AS valeur_totale_stock
  FROM dbo.v_stock;
GO

-- 6.4  Synthèse fournisseurs : taux de livraison (entrées)
--      (100.0 et non 100 : sinon SQL Server fait une division entière)
CREATE VIEW dbo.v_taux_livraison_fournisseur AS
SELECT f.code_fournisseur,
       f.nom_fournisseur,
       COALESCE(SUM(e.quantite_commandee), 0) AS total_commande,
       COALESCE(SUM(e.quantite_recue), 0)     AS total_recu,
       ROUND(100.0 * SUM(e.quantite_recue) / NULLIF(SUM(e.quantite_commandee), 0), 1)
                                              AS taux_livraison_pct
  FROM dbo.fournisseur f
  LEFT JOIN dbo.entree e ON e.code_fournisseur = f.code_fournisseur
 GROUP BY f.code_fournisseur, f.nom_fournisseur;
GO

-- 6.5  Synthèse dépôts/clients : taux de livraison (sorties)
CREATE VIEW dbo.v_taux_livraison_depot AS
SELECT d.id_depot,
       d.nom_depot                            AS depot_demandeur,
       COALESCE(SUM(s.quantite_demandee), 0)  AS total_demande,
       COALESCE(SUM(s.quantite_sortie), 0)    AS total_sorti,
       ROUND(100.0 * SUM(s.quantite_sortie) / NULLIF(SUM(s.quantite_demandee), 0), 1)
                                              AS taux_livraison_pct
  FROM dbo.depot d
  LEFT JOIN dbo.sortie s ON s.id_depot = d.id_depot
 GROUP BY d.id_depot, d.nom_depot;
GO

-- 6.6  Journaux d'affichage (équivalent des feuilles ENTREES / SORTIES)
CREATE VIEW dbo.v_journal_entrees AS
SELECT e.id_entree, e.date_entree, e.reference_constructeur,
       a.reference_suite_financiere, a.code_casier, a.designation,
       f.nom_fournisseur, e.quantite_commandee, e.quantite_recue,
       e.dossier, e.saisie_cfm, e.saisie_brm
  FROM dbo.entree e
  JOIN dbo.article a     ON a.reference_constructeur = e.reference_constructeur
  JOIN dbo.fournisseur f ON f.code_fournisseur       = e.code_fournisseur;
GO

CREATE VIEW dbo.v_journal_sorties AS
SELECT s.id_sortie, s.date_sortie, s.reference_constructeur,
       a.reference_suite_financiere, a.code_casier, a.designation,
       d.nom_depot AS depot_demandeur,
       s.quantite_demandee, s.quantite_sortie,
       s.numero_transfert_log,
       STRING_AGG(sv.numero_vehicule, N' / ')
           WITHIN GROUP (ORDER BY sv.numero_vehicule) AS numeros_vehicules
  FROM dbo.sortie s
  JOIN dbo.article a ON a.reference_constructeur = s.reference_constructeur
  JOIN dbo.depot d   ON d.id_depot               = s.id_depot
  LEFT JOIN dbo.sortie_vehicule sv ON sv.id_sortie = s.id_sortie
 GROUP BY s.id_sortie, s.date_sortie, s.reference_constructeur,
          a.reference_suite_financiere, a.code_casier, a.designation,
          d.nom_depot, s.quantite_demandee, s.quantite_sortie,
          s.numero_transfert_log;
GO
