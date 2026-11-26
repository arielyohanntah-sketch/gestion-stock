-- =====================================================================
--  GESTIONNAIRE DE STOCK - PIECES DE RECHANGE (SCANIA)
--  Script T-SQL  |  SQL Server 2022 (compatible 2017+)
--
--  A exécuter dans SQL Server Management Studio (SSMS) :
--  ouvrir ce fichier, puis F5 (Exécuter). Les "GO" séparent les lots.
--
--  ATTENTION : le script SUPPRIME puis recrée la base "gestion_stock".
--  Ne le relancez pas tel quel une fois la base en production.
--
--  MCD (cardinalités Merise)
--  -------------------------
--  CASIER (0,n) ---- RANGER ----- (1,1) ARTICLE
--  ARTICLE (0,n) --- RECEVOIR --- (1,1) ENTREE
--  FOURNISSEUR (0,n) LIVRER ----- (1,1) ENTREE
--  ARTICLE (0,n) --- CONCERNER -- (1,1) SORTIE
--  DEPOT (0,n) ----- DEMANDER ---- (1,1) SORTIE      (depot = client)
--  SORTIE (0,n) ---- UTILISER ---- (0,n) VEHICULE
--
--  Règles métier retenues :
--   * Pas de "code article" : l'identifiant = REFERENCE CONSTRUCTEUR.
--   * Base article = réf. constructeur + réf. suite financière + casier
--     (aucun calcul dans la base article).
--   * SORTIE : pas de "motif" ; "quantité demandée" AVANT "quantité sortie" ;
--     "client" et "service demandeur" fusionnés en DEPOT DEMANDEUR ;
--     ajout du N° transfert log S/F et du numéro de véhicule.
--   * ENTREE : "dossier" renseigné après coup (NULL autorisé) ; ajout des
--     saisies CFM et BRM (Sage 1000 FRP) en fin de ligne.
--   * Stock final = stock initial + entrées - sorties.
--   * Taux de livraison fournisseur = reçu / commandé (entrées).
--   * Taux de livraison dépôt/client = sorti / demandé (sorties).
-- =====================================================================


CREATE DATABASE gestion_stock;
GO

USE gestion_stock;
GO

-- ---------------------------------------------------------------------
--  1. TABLES DE REFERENCE
-- ---------------------------------------------------------------------

CREATE TABLE dbo.casier (
    code_casier   NVARCHAR(20)  NOT NULL,
    description   NVARCHAR(100) NULL,
    CONSTRAINT pk_casier PRIMARY KEY (code_casier)
);
GO

CREATE TABLE dbo.fournisseur (
    code_fournisseur NVARCHAR(20)  NOT NULL,        -- feuille "Code Fseur2026"
    nom_fournisseur  NVARCHAR(150) NOT NULL,
    CONSTRAINT pk_fournisseur PRIMARY KEY (code_fournisseur),
    CONSTRAINT uq_fournisseur_nom UNIQUE (nom_fournisseur)
);
GO

CREATE TABLE dbo.depot (                             -- le dépôt demandeur = notre client
    id_depot   INT IDENTITY(1,1) NOT NULL,
    nom_depot  NVARCHAR(100)     NOT NULL,
    CONSTRAINT pk_depot PRIMARY KEY (id_depot),
    CONSTRAINT uq_depot_nom UNIQUE (nom_depot)
);
GO

CREATE TABLE dbo.vehicule (
    numero_vehicule NVARCHAR(30) NOT NULL,           -- ex : 10764-8
    CONSTRAINT pk_vehicule PRIMARY KEY (numero_vehicule)
);
GO

-- ---------------------------------------------------------------------
--  2. BASE ARTICLE
-- ---------------------------------------------------------------------

CREATE TABLE dbo.article (
    reference_constructeur     NVARCHAR(50)  NOT NULL,   -- = code article
    reference_suite_financiere NVARCHAR(50)  NOT NULL,   -- référence Sage
    designation                NVARCHAR(200) NOT NULL,
    code_casier                NVARCHAR(20)  NOT NULL,
    prix_unitaire              DECIMAL(12,2) NOT NULL CONSTRAINT df_article_prix DEFAULT 0,
    stock_initial              INT           NOT NULL CONSTRAINT df_article_stock_init DEFAULT 0,
    stock_mini                 INT           NOT NULL CONSTRAINT df_article_stock_mini DEFAULT 0,
    CONSTRAINT pk_article PRIMARY KEY (reference_constructeur),
    CONSTRAINT uq_article_ref_sf UNIQUE (reference_suite_financiere),
    CONSTRAINT fk_article_casier FOREIGN KEY (code_casier)
        REFERENCES dbo.casier (code_casier)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT ck_article_prix       CHECK (prix_unitaire >= 0),
    CONSTRAINT ck_article_stock_init CHECK (stock_initial >= 0),
    CONSTRAINT ck_article_stock_mini CHECK (stock_mini >= 0)
);
GO

-- ---------------------------------------------------------------------
--  3. ENTREES (réceptions fournisseurs)
-- ---------------------------------------------------------------------

CREATE TABLE dbo.entree (
    id_entree              INT IDENTITY(1,1) NOT NULL,
    date_entree            DATE              NOT NULL,
    reference_constructeur NVARCHAR(50)      NOT NULL,
    code_fournisseur       NVARCHAR(20)      NOT NULL,
    quantite_commandee     INT               NOT NULL,   -- sert au taux de livraison
    quantite_recue         INT               NOT NULL,   -- = "Entrée" du tableur
    dossier                NVARCHAR(50)      NULL,       -- complété à la fin
    saisie_cfm             NVARCHAR(30)      NULL,       -- ex : CFM21260100001
    saisie_brm             NVARCHAR(30)      NULL,       -- ex : BRM2126010001
    CONSTRAINT pk_entree PRIMARY KEY (id_entree),
    CONSTRAINT fk_entree_article FOREIGN KEY (reference_constructeur)
        REFERENCES dbo.article (reference_constructeur)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT fk_entree_fournisseur FOREIGN KEY (code_fournisseur)
        REFERENCES dbo.fournisseur (code_fournisseur)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT ck_entree_cmd CHECK (quantite_commandee >= 0),
    CONSTRAINT ck_entree_rec CHECK (quantite_recue >= 0)
);
GO

CREATE INDEX idx_entree_date    ON dbo.entree (date_entree);
CREATE INDEX idx_entree_article ON dbo.entree (reference_constructeur);
GO

-- ---------------------------------------------------------------------
--  4. SORTIES (livraisons aux dépôts)
-- ---------------------------------------------------------------------

CREATE TABLE dbo.sortie (
    id_sortie              INT IDENTITY(1,1) NOT NULL,
    date_sortie            DATE              NOT NULL,
    reference_constructeur NVARCHAR(50)      NOT NULL,
    id_depot               INT               NOT NULL,   -- dépôt demandeur (client)
    quantite_demandee      INT               NOT NULL,   -- AVANT quantité sortie
    quantite_sortie        INT               NOT NULL,
    numero_transfert_log   NVARCHAR(30)      NULL,       -- ex : TRMA26000973
    CONSTRAINT pk_sortie PRIMARY KEY (id_sortie),
    CONSTRAINT fk_sortie_article FOREIGN KEY (reference_constructeur)
        REFERENCES dbo.article (reference_constructeur)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT fk_sortie_depot FOREIGN KEY (id_depot)
        REFERENCES dbo.depot (id_depot)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT ck_sortie_pos CHECK (quantite_demandee >= 0 AND quantite_sortie >= 0),
    CONSTRAINT ck_sortie_qte CHECK (quantite_sortie <= quantite_demandee)
);
GO

CREATE INDEX idx_sortie_date      ON dbo.sortie (date_sortie);
CREATE INDEX idx_sortie_article   ON dbo.sortie (reference_constructeur);
CREATE INDEX idx_sortie_transfert ON dbo.sortie (numero_transfert_log);
GO

-- Une ligne de sortie peut concerner plusieurs véhicules (ex : 10835/10845/10873)
CREATE TABLE dbo.sortie_vehicule (
    id_sortie       INT          NOT NULL,
    numero_vehicule NVARCHAR(30) NOT NULL,
    CONSTRAINT pk_sortie_vehicule PRIMARY KEY (id_sortie, numero_vehicule),
    CONSTRAINT fk_sv_sortie FOREIGN KEY (id_sortie)
        REFERENCES dbo.sortie (id_sortie)
        ON UPDATE NO ACTION ON DELETE CASCADE,
    CONSTRAINT fk_sv_vehicule FOREIGN KEY (numero_vehicule)
        REFERENCES dbo.vehicule (numero_vehicule)
        ON UPDATE CASCADE ON DELETE NO ACTION
);
GO






-- ---------------------------------------------------------------------
--  8. REQUETES DE VERIFICATION (sélectionner une ligne puis F5)
-- ---------------------------------------------------------------------
-- SELECT * FROM dbo.v_article_detail WHERE reference_constructeur = N'REF-1001';
-- SELECT * FROM dbo.v_stock ORDER BY alerte_stock DESC, reference_constructeur;
-- SELECT * FROM dbo.v_valeur_totale_stock;
-- SELECT * FROM dbo.v_taux_livraison_fournisseur;
-- SELECT * FROM dbo.v_taux_livraison_depot;
-- SELECT * FROM dbo.v_journal_entrees;
-- SELECT * FROM dbo.v_journal_sorties;
--
-- Test du trigger (doit échouer avec "Stock insuffisant pour cette sortie") :
-- INSERT INTO dbo.sortie (date_sortie, reference_constructeur, id_depot,
--                         quantite_demandee, quantite_sortie)
-- VALUES ('2026-10-01', N'REF-1004', 1, 50, 50);
--
-- Test de la contrainte quantité sortie <= quantité demandée (doit échouer) :
-- INSERT INTO dbo.sortie (date_sortie, reference_constructeur, id_depot,
--                         quantite_demandee, quantite_sortie)
-- VALUES ('2026-10-01', N'REF-1001', 1, 2, 5);