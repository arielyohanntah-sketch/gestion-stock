-- =====================================================================
--  GESTION DE STOCK - PIECES DE RECHANGE
--  01 - Base de données et tables            |  SQL Server 2022 (2017+)
--
--  Ordre d'exécution (SSMS : ouvrir chaque fichier puis F5) :
--    01_base_et_tables.sql      <-- ce fichier
--    02_fonctions_et_vues.sql
--    03_triggers.sql
--    04_procedures_metier.sql
--    05_procedures_securite.sql
--    06_jeu_essai.sql
--  ou, en une seule commande :  .\installer_base.ps1
--
--  ATTENTION : ce script SUPPRIME puis recrée la base "gestion_stock".
--
--  MCD (cardinalités Merise)
--  -------------------------
--  CASIER      (0,n) ---- RANGER ------ (1,1) ARTICLE
--  ARTICLE     (0,n) ---- RECEVOIR ---- (1,1) ENTREE
--  FOURNISSEUR (0,n) ---- LIVRER ------ (1,1) ENTREE
--  ARTICLE     (0,n) ---- CONCERNER --- (1,1) SORTIE
--  DEPOT       (0,n) ---- DEMANDER ---- (1,1) SORTIE     (dépôt = client)
--  SORTIE      (0,n) ---- UTILISER ---- (0,n) VEHICULE
--  ROLE        (0,n) ---- AVOIR ------- (1,1) UTILISATEUR
--  UTILISATEUR (0,n) ---- GENERER ----- (0,1) JOURNAL_CONNEXION
--
--  Règles métier :
--   * L'identifiant d'un article = sa REFERENCE CONSTRUCTEUR.
--   * Stock final = stock initial + entrées - sorties (jamais négatif,
--     garanti par les triggers du fichier 03).
--   * Taux de livraison fournisseur = reçu / commandé (entrées).
--   * Taux de service dépôt        = sorti / demandé (sorties).
--   * Les mots de passe sont stockés HACHÉS (SHA-512 + sel aléatoire).
-- =====================================================================

USE master;
GO

IF DB_ID(N'gestion_stock') IS NOT NULL
BEGIN
    ALTER DATABASE gestion_stock SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE gestion_stock;
END
GO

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
    code_fournisseur NVARCHAR(20)  NOT NULL,          -- ex : F001
    nom_fournisseur  NVARCHAR(150) NOT NULL,
    telephone        NVARCHAR(30)  NULL,
    email            NVARCHAR(150) NULL,
    CONSTRAINT pk_fournisseur PRIMARY KEY (code_fournisseur),
    CONSTRAINT uq_fournisseur_nom UNIQUE (nom_fournisseur),
    CONSTRAINT ck_fournisseur_email CHECK (email IS NULL OR email LIKE N'%_@_%._%')
);
GO

CREATE TABLE dbo.depot (                                -- le dépôt demandeur = client
    id_depot     INT IDENTITY(1,1) NOT NULL,
    nom_depot    NVARCHAR(100)     NOT NULL,
    localisation NVARCHAR(150)     NULL,
    CONSTRAINT pk_depot PRIMARY KEY (id_depot),
    CONSTRAINT uq_depot_nom UNIQUE (nom_depot)
);
GO

CREATE TABLE dbo.vehicule (
    numero_vehicule NVARCHAR(30)  NOT NULL,            -- ex : 10764-8
    description     NVARCHAR(100) NULL,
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
    prix_unitaire              DECIMAL(12,2) NOT NULL CONSTRAINT df_article_prix       DEFAULT 0,
    stock_initial              INT           NOT NULL CONSTRAINT df_article_stock_init DEFAULT 0,
    stock_mini                 INT           NOT NULL CONSTRAINT df_article_stock_mini DEFAULT 0,
    date_creation              DATETIME2(0)  NOT NULL CONSTRAINT df_article_creation   DEFAULT SYSDATETIME(),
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

CREATE INDEX idx_article_casier ON dbo.article (code_casier);
GO

-- ---------------------------------------------------------------------
--  3. SECURITE : rôles, utilisateurs, journal des connexions
-- ---------------------------------------------------------------------

CREATE TABLE dbo.role (
    code_role   NVARCHAR(20)  NOT NULL,                 -- ADMIN / MAGASINIER / CONSULTANT
    libelle     NVARCHAR(50)  NOT NULL,
    description NVARCHAR(200) NULL,
    CONSTRAINT pk_role PRIMARY KEY (code_role)
);
GO

CREATE TABLE dbo.utilisateur (
    id_utilisateur      INT IDENTITY(1,1) NOT NULL,
    login               NVARCHAR(50)      NOT NULL,
    nom_complet         NVARCHAR(100)     NOT NULL,
    code_role           NVARCHAR(20)      NOT NULL,
    mot_de_passe_hash   VARBINARY(64)     NOT NULL,     -- SHA2_512(sel + mot de passe)
    sel                 VARBINARY(16)     NOT NULL,     -- aléatoire, propre à chaque compte
    actif               BIT               NOT NULL CONSTRAINT df_utilisateur_actif   DEFAULT 1,
    tentatives_echouees INT               NOT NULL CONSTRAINT df_utilisateur_tent    DEFAULT 0,
    verrouille_jusqua   DATETIME2(0)      NULL,
    doit_changer_mdp    BIT               NOT NULL CONSTRAINT df_utilisateur_chg     DEFAULT 0,
    date_creation       DATETIME2(0)      NOT NULL CONSTRAINT df_utilisateur_creat   DEFAULT SYSDATETIME(),
    derniere_connexion  DATETIME2(0)      NULL,
    CONSTRAINT pk_utilisateur PRIMARY KEY (id_utilisateur),
    CONSTRAINT uq_utilisateur_login UNIQUE (login),
    CONSTRAINT fk_utilisateur_role FOREIGN KEY (code_role)
        REFERENCES dbo.role (code_role)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT ck_utilisateur_tent CHECK (tentatives_echouees >= 0)
);
GO

CREATE TABLE dbo.journal_connexion (
    id_journal     BIGINT IDENTITY(1,1) NOT NULL,
    date_evenement DATETIME2(0)         NOT NULL CONSTRAINT df_journal_date DEFAULT SYSDATETIME(),
    login_saisi    NVARCHAR(50)         NOT NULL,
    id_utilisateur INT                  NULL,           -- NULL si le compte n'existe pas
    evenement      NVARCHAR(30)         NOT NULL,
    poste          NVARCHAR(100)        NULL,           -- nom de l'ordinateur
    CONSTRAINT pk_journal_connexion PRIMARY KEY (id_journal),
    CONSTRAINT fk_journal_utilisateur FOREIGN KEY (id_utilisateur)
        REFERENCES dbo.utilisateur (id_utilisateur)
        ON UPDATE NO ACTION ON DELETE SET NULL,
    CONSTRAINT ck_journal_evenement CHECK (evenement IN (
        N'CONNEXION_REUSSIE', N'ECHEC_MOT_DE_PASSE', N'COMPTE_INCONNU',
        N'COMPTE_VERROUILLE', N'COMPTE_DESACTIVE', N'DECONNEXION', N'CHANGEMENT_MDP'))
);
GO

CREATE INDEX idx_journal_date ON dbo.journal_connexion (date_evenement DESC);
GO

-- ---------------------------------------------------------------------
--  4. ENTREES (réceptions fournisseurs)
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
    saisi_par              NVARCHAR(50)      NULL,       -- login de l'utilisateur (traçabilité)
    date_saisie            DATETIME2(0)      NOT NULL CONSTRAINT df_entree_saisie DEFAULT SYSDATETIME(),
    CONSTRAINT pk_entree PRIMARY KEY (id_entree),
    CONSTRAINT fk_entree_article FOREIGN KEY (reference_constructeur)
        REFERENCES dbo.article (reference_constructeur)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT fk_entree_fournisseur FOREIGN KEY (code_fournisseur)
        REFERENCES dbo.fournisseur (code_fournisseur)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT ck_entree_cmd CHECK (quantite_commandee > 0),
    CONSTRAINT ck_entree_rec CHECK (quantite_recue >= 0)
);
GO

CREATE INDEX idx_entree_date        ON dbo.entree (date_entree);
CREATE INDEX idx_entree_article     ON dbo.entree (reference_constructeur);
CREATE INDEX idx_entree_fournisseur ON dbo.entree (code_fournisseur);
GO

-- ---------------------------------------------------------------------
--  5. SORTIES (livraisons aux dépôts)
-- ---------------------------------------------------------------------

CREATE TABLE dbo.sortie (
    id_sortie              INT IDENTITY(1,1) NOT NULL,
    date_sortie            DATE              NOT NULL,
    reference_constructeur NVARCHAR(50)      NOT NULL,
    id_depot               INT               NOT NULL,   -- dépôt demandeur (client)
    quantite_demandee      INT               NOT NULL,   -- AVANT quantité sortie
    quantite_sortie        INT               NOT NULL,
    numero_transfert_log   NVARCHAR(30)      NULL,       -- ex : TRMA26000973
    saisi_par              NVARCHAR(50)      NULL,
    date_saisie            DATETIME2(0)      NOT NULL CONSTRAINT df_sortie_saisie DEFAULT SYSDATETIME(),
    CONSTRAINT pk_sortie PRIMARY KEY (id_sortie),
    CONSTRAINT fk_sortie_article FOREIGN KEY (reference_constructeur)
        REFERENCES dbo.article (reference_constructeur)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT fk_sortie_depot FOREIGN KEY (id_depot)
        REFERENCES dbo.depot (id_depot)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT ck_sortie_pos CHECK (quantite_demandee > 0 AND quantite_sortie >= 0),
    CONSTRAINT ck_sortie_qte CHECK (quantite_sortie <= quantite_demandee)
);
GO

CREATE INDEX idx_sortie_date      ON dbo.sortie (date_sortie);
CREATE INDEX idx_sortie_article   ON dbo.sortie (reference_constructeur);
CREATE INDEX idx_sortie_depot     ON dbo.sortie (id_depot);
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

CREATE INDEX idx_sv_vehicule ON dbo.sortie_vehicule (numero_vehicule);
GO
