-- =====================================================================
--  GESTIONNAIRE DE STOCK - PROCEDURES CRUD  |  SQL Server 2022
--
--  A exécuter APRES gestion_stock_sqlserver.sql (la base doit exister).
--  Le script peut être relancé sans risque : CREATE OR ALTER PROCEDURE
--  remplace les procédures existantes sans toucher aux données.
--
--  Convention de nommage : usp_<table>_<action>
--    _creer      INSERT
--    _lire       SELECT (un enregistrement si la clé est donnée, sinon tous)
--    _modifier   UPDATE (tous les champs sont réécrits : renvoyer les
--                valeurs actuelles pour ceux qui ne changent pas)
--    _supprimer  DELETE
--
--  Erreurs personnalisées :
--    50002  enregistrement introuvable
--    50003  suppression impossible (élément encore utilisé ailleurs)
--    50004  opération refusée (le stock deviendrait négatif)
--    50001  stock insuffisant pour une sortie (levée par le trigger)
-- =====================================================================

USE gestion_stock;
GO

-- =====================================================================
--  1. CASIER
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_casier_creer
    @code_casier NVARCHAR(20),
    @description NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.casier (code_casier, description)
    VALUES (@code_casier, @description);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_casier_lire
    @code_casier NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT code_casier, description
      FROM dbo.casier
     WHERE @code_casier IS NULL OR code_casier = @code_casier
     ORDER BY code_casier;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_casier_modifier
    @code_casier NVARCHAR(20),
    @description NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.casier
       SET description = @description
     WHERE code_casier = @code_casier;
    IF @@ROWCOUNT = 0 THROW 50002, N'Casier introuvable', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_casier_supprimer
    @code_casier NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.casier WHERE code_casier = @code_casier;
        IF @@ROWCOUNT = 0 THROW 50002, N'Casier introuvable', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50003, N'Suppression impossible : ce casier contient encore des articles', 1;
        THROW;
    END CATCH
END;
GO

-- =====================================================================
--  2. FOURNISSEUR
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_creer
    @code_fournisseur NVARCHAR(20),
    @nom_fournisseur  NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.fournisseur (code_fournisseur, nom_fournisseur)
    VALUES (@code_fournisseur, @nom_fournisseur);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_lire
    @code_fournisseur NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT code_fournisseur, nom_fournisseur
      FROM dbo.fournisseur
     WHERE @code_fournisseur IS NULL OR code_fournisseur = @code_fournisseur
     ORDER BY code_fournisseur;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_modifier
    @code_fournisseur NVARCHAR(20),
    @nom_fournisseur  NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.fournisseur
       SET nom_fournisseur = @nom_fournisseur
     WHERE code_fournisseur = @code_fournisseur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Fournisseur introuvable', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_supprimer
    @code_fournisseur NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.fournisseur WHERE code_fournisseur = @code_fournisseur;
        IF @@ROWCOUNT = 0 THROW 50002, N'Fournisseur introuvable', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50003, N'Suppression impossible : ce fournisseur a des entrées enregistrées', 1;
        THROW;
    END CATCH
END;
GO

-- =====================================================================
--  3. DEPOT (dépôt demandeur = client)
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_depot_creer
    @nom_depot NVARCHAR(100),
    @id_depot  INT OUTPUT                 -- renvoie l'identifiant créé
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.depot (nom_depot) VALUES (@nom_depot);
    SET @id_depot = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_depot_lire
    @id_depot INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_depot, nom_depot
      FROM dbo.depot
     WHERE @id_depot IS NULL OR id_depot = @id_depot
     ORDER BY nom_depot;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_depot_modifier
    @id_depot  INT,
    @nom_depot NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.depot
       SET nom_depot = @nom_depot
     WHERE id_depot = @id_depot;
    IF @@ROWCOUNT = 0 THROW 50002, N'Dépôt introuvable', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_depot_supprimer
    @id_depot INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.depot WHERE id_depot = @id_depot;
        IF @@ROWCOUNT = 0 THROW 50002, N'Dépôt introuvable', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50003, N'Suppression impossible : ce dépôt a des sorties enregistrées', 1;
        THROW;
    END CATCH
END;
GO

-- =====================================================================
--  4. VEHICULE
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_vehicule_creer
    @numero_vehicule NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.vehicule (numero_vehicule) VALUES (@numero_vehicule);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_vehicule_lire
    @numero_vehicule NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT numero_vehicule
      FROM dbo.vehicule
     WHERE @numero_vehicule IS NULL OR numero_vehicule = @numero_vehicule
     ORDER BY numero_vehicule;
END;
GO

-- Corrige un numéro de véhicule mal saisi (répercuté sur les sorties liées)
CREATE OR ALTER PROCEDURE dbo.usp_vehicule_modifier
    @ancien_numero  NVARCHAR(30),
    @nouveau_numero NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.vehicule
       SET numero_vehicule = @nouveau_numero
     WHERE numero_vehicule = @ancien_numero;
    IF @@ROWCOUNT = 0 THROW 50002, N'Véhicule introuvable', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_vehicule_supprimer
    @numero_vehicule NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.vehicule WHERE numero_vehicule = @numero_vehicule;
        IF @@ROWCOUNT = 0 THROW 50002, N'Véhicule introuvable', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50003, N'Suppression impossible : ce véhicule est lié à des sorties', 1;
        THROW;
    END CATCH
END;
GO

-- =====================================================================
--  5. ARTICLE
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_article_creer
    @reference_constructeur     NVARCHAR(50),
    @reference_suite_financiere NVARCHAR(50),
    @designation                NVARCHAR(200),
    @code_casier                NVARCHAR(20),
    @prix_unitaire              DECIMAL(12,2) = 0,
    @stock_initial              INT = 0,
    @stock_mini                 INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.article
        (reference_constructeur, reference_suite_financiere, designation,
         code_casier, prix_unitaire, stock_initial, stock_mini)
    VALUES
        (@reference_constructeur, @reference_suite_financiere, @designation,
         @code_casier, @prix_unitaire, @stock_initial, @stock_mini);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_article_lire
    @reference_constructeur NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT reference_constructeur, reference_suite_financiere, designation,
           code_casier, prix_unitaire, stock_initial, stock_mini
      FROM dbo.article
     WHERE @reference_constructeur IS NULL
        OR reference_constructeur = @reference_constructeur
     ORDER BY reference_constructeur;
END;
GO

-- Saisie : à partir de la réf. constructeur, renvoie réf. suite financière + casier
CREATE OR ALTER PROCEDURE dbo.usp_article_rechercher
    @reference_constructeur NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT reference_constructeur, reference_suite_financiere, code_casier, designation
      FROM dbo.v_article_detail
     WHERE reference_constructeur = @reference_constructeur;
END;
GO

-- La référence constructeur (clé) n'est pas modifiable ici.
-- Refuse la modification si elle rend un stock négatif (ex : stock_initial réduit).
CREATE OR ALTER PROCEDURE dbo.usp_article_modifier
    @reference_constructeur     NVARCHAR(50),
    @reference_suite_financiere NVARCHAR(50),
    @designation                NVARCHAR(200),
    @code_casier                NVARCHAR(20),
    @prix_unitaire              DECIMAL(12,2),
    @stock_initial              INT,
    @stock_mini                 INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.article
           SET reference_suite_financiere = @reference_suite_financiere,
               designation                = @designation,
               code_casier                = @code_casier,
               prix_unitaire              = @prix_unitaire,
               stock_initial              = @stock_initial,
               stock_mini                 = @stock_mini
         WHERE reference_constructeur = @reference_constructeur;
        IF @@ROWCOUNT = 0 THROW 50002, N'Article introuvable', 1;

        IF EXISTS (SELECT 1 FROM dbo.v_stock WHERE stock_final < 0)
            THROW 50004, N'Opération refusée : le stock deviendrait négatif', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_article_supprimer
    @reference_constructeur NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM dbo.article WHERE reference_constructeur = @reference_constructeur;
        IF @@ROWCOUNT = 0 THROW 50002, N'Article introuvable', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50003, N'Suppression impossible : cet article a des entrées ou des sorties', 1;
        THROW;
    END CATCH
END;
GO

-- =====================================================================
--  6. ENTREE
--     @date_entree omis = date du jour. dossier / CFM / BRM facultatifs
--     (complétés à la fin, d'où le NULL par défaut).
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_entree_creer
    @reference_constructeur NVARCHAR(50),
    @code_fournisseur       NVARCHAR(20),
    @quantite_commandee     INT,
    @quantite_recue         INT,
    @date_entree            DATE         = NULL,
    @dossier                NVARCHAR(50) = NULL,
    @saisie_cfm             NVARCHAR(30) = NULL,
    @saisie_brm             NVARCHAR(30) = NULL,
    @id_entree              INT OUTPUT                -- renvoie l'identifiant créé
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.entree
        (date_entree, reference_constructeur, code_fournisseur,
         quantite_commandee, quantite_recue, dossier, saisie_cfm, saisie_brm)
    VALUES
        (COALESCE(@date_entree, CAST(GETDATE() AS DATE)), @reference_constructeur,
         @code_fournisseur, @quantite_commandee, @quantite_recue,
         @dossier, @saisie_cfm, @saisie_brm);
    SET @id_entree = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_entree_lire
    @id_entree INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_entree, date_entree, reference_constructeur, code_fournisseur,
           quantite_commandee, quantite_recue, dossier, saisie_cfm, saisie_brm
      FROM dbo.entree
     WHERE @id_entree IS NULL OR id_entree = @id_entree
     ORDER BY date_entree DESC, id_entree DESC;
END;
GO

-- Refuse la modification si elle rend un stock négatif (ex : quantité reçue réduite)
CREATE OR ALTER PROCEDURE dbo.usp_entree_modifier
    @id_entree              INT,
    @date_entree            DATE,
    @reference_constructeur NVARCHAR(50),
    @code_fournisseur       NVARCHAR(20),
    @quantite_commandee     INT,
    @quantite_recue         INT,
    @dossier                NVARCHAR(50) = NULL,
    @saisie_cfm             NVARCHAR(30) = NULL,
    @saisie_brm             NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.entree
           SET date_entree            = @date_entree,
               reference_constructeur = @reference_constructeur,
               code_fournisseur       = @code_fournisseur,
               quantite_commandee     = @quantite_commandee,
               quantite_recue         = @quantite_recue,
               dossier                = @dossier,
               saisie_cfm             = @saisie_cfm,
               saisie_brm             = @saisie_brm
         WHERE id_entree = @id_entree;
        IF @@ROWCOUNT = 0 THROW 50002, N'Entrée introuvable', 1;

        IF EXISTS (SELECT 1 FROM dbo.v_stock WHERE stock_final < 0)
            THROW 50004, N'Opération refusée : le stock deviendrait négatif', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Refuse la suppression si les sorties déjà faites ne sont plus couvertes
CREATE OR ALTER PROCEDURE dbo.usp_entree_supprimer
    @id_entree INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.entree WHERE id_entree = @id_entree;
        IF @@ROWCOUNT = 0 THROW 50002, N'Entrée introuvable', 1;

        IF EXISTS (SELECT 1 FROM dbo.v_stock WHERE stock_final < 0)
            THROW 50004, N'Opération refusée : le stock deviendrait négatif', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- =====================================================================
--  7. SORTIE_VEHICULE (liaison sortie <-> véhicules)
-- =====================================================================

-- Ajoute un véhicule à une sortie (le véhicule est créé s'il n'existe pas)
CREATE OR ALTER PROCEDURE dbo.usp_sortie_vehicule_creer
    @id_sortie       INT,
    @numero_vehicule NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.vehicule WHERE numero_vehicule = @numero_vehicule)
            INSERT INTO dbo.vehicule (numero_vehicule) VALUES (@numero_vehicule);

        INSERT INTO dbo.sortie_vehicule (id_sortie, numero_vehicule)
        VALUES (@id_sortie, @numero_vehicule);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Véhicules d'une sortie (ou toutes les liaisons si @id_sortie est omis)
CREATE OR ALTER PROCEDURE dbo.usp_sortie_vehicule_lire
    @id_sortie INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_sortie, numero_vehicule
      FROM dbo.sortie_vehicule
     WHERE @id_sortie IS NULL OR id_sortie = @id_sortie
     ORDER BY id_sortie, numero_vehicule;
END;
GO

-- Remplace un véhicule par un autre sur une sortie
CREATE OR ALTER PROCEDURE dbo.usp_sortie_vehicule_modifier
    @id_sortie      INT,
    @ancien_numero  NVARCHAR(30),
    @nouveau_numero NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.vehicule WHERE numero_vehicule = @nouveau_numero)
            INSERT INTO dbo.vehicule (numero_vehicule) VALUES (@nouveau_numero);

        UPDATE dbo.sortie_vehicule
           SET numero_vehicule = @nouveau_numero
         WHERE id_sortie = @id_sortie AND numero_vehicule = @ancien_numero;
        IF @@ROWCOUNT = 0 THROW 50002, N'Liaison sortie / véhicule introuvable', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_sortie_vehicule_supprimer
    @id_sortie       INT,
    @numero_vehicule NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.sortie_vehicule
     WHERE id_sortie = @id_sortie AND numero_vehicule = @numero_vehicule;
    IF @@ROWCOUNT = 0 THROW 50002, N'Liaison sortie / véhicule introuvable', 1;
END;
GO

-- Remplace TOUTE la liste des véhicules d'une sortie.
-- @numeros_vehicules : numéros séparés par "/", "," ou ";"  (ex : '10835/10845/10873')
-- Chaîne vide ou NULL = aucun véhicule. Les véhicules inconnus sont créés.
-- Sans transaction propre : à appeler seul ou depuis une transaction existante.
CREATE OR ALTER PROCEDURE dbo.usp_sortie_vehicule_definir
    @id_sortie         INT,
    @numeros_vehicules NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @v TABLE (numero NVARCHAR(30) PRIMARY KEY);

    INSERT INTO @v (numero)
    SELECT DISTINCT LTRIM(RTRIM(value))
      FROM STRING_SPLIT(REPLACE(REPLACE(COALESCE(@numeros_vehicules, N''), N',', N'/'), N';', N'/'), N'/')
     WHERE LTRIM(RTRIM(value)) <> N'';

    INSERT INTO dbo.vehicule (numero_vehicule)
    SELECT v.numero FROM @v v
     WHERE NOT EXISTS (SELECT 1 FROM dbo.vehicule x WHERE x.numero_vehicule = v.numero);

    DELETE FROM dbo.sortie_vehicule WHERE id_sortie = @id_sortie;

    INSERT INTO dbo.sortie_vehicule (id_sortie, numero_vehicule)
    SELECT @id_sortie, numero FROM @v;
END;
GO

-- =====================================================================
--  8. SORTIE
--     Les véhicules se passent en une seule chaîne : '10835/10845/10873'.
--     Le trigger trg_sortie_verif_stock bloque toute sortie supérieure
--     au stock (erreur 50001) ; la sortie et ses véhicules sont alors
--     annulés ensemble.
-- =====================================================================

CREATE OR ALTER PROCEDURE dbo.usp_sortie_creer
    @reference_constructeur NVARCHAR(50),
    @id_depot               INT,
    @quantite_demandee      INT,
    @quantite_sortie        INT,
    @date_sortie            DATE          = NULL,
    @numero_transfert_log   NVARCHAR(30)  = NULL,
    @numeros_vehicules      NVARCHAR(MAX) = NULL,
    @id_sortie              INT OUTPUT                -- renvoie l'identifiant créé
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.sortie
            (date_sortie, reference_constructeur, id_depot,
             quantite_demandee, quantite_sortie, numero_transfert_log)
        VALUES
            (COALESCE(@date_sortie, CAST(GETDATE() AS DATE)), @reference_constructeur,
             @id_depot, @quantite_demandee, @quantite_sortie, @numero_transfert_log);

        SET @id_sortie = SCOPE_IDENTITY();

        EXEC dbo.usp_sortie_vehicule_definir @id_sortie, @numeros_vehicules;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_sortie_lire
    @id_sortie INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_sortie, date_sortie, reference_constructeur, id_depot,
           quantite_demandee, quantite_sortie, numero_transfert_log
      FROM dbo.sortie
     WHERE @id_sortie IS NULL OR id_sortie = @id_sortie
     ORDER BY date_sortie DESC, id_sortie DESC;
END;
GO

-- @numeros_vehicules : NULL = véhicules inchangés ; sinon la liste remplace l'ancienne
--                      (chaîne vide = retirer tous les véhicules).
CREATE OR ALTER PROCEDURE dbo.usp_sortie_modifier
    @id_sortie              INT,
    @date_sortie            DATE,
    @reference_constructeur NVARCHAR(50),
    @id_depot               INT,
    @quantite_demandee      INT,
    @quantite_sortie        INT,
    @numero_transfert_log   NVARCHAR(30)  = NULL,
    @numeros_vehicules      NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.sortie
           SET date_sortie            = @date_sortie,
               reference_constructeur = @reference_constructeur,
               id_depot               = @id_depot,
               quantite_demandee      = @quantite_demandee,
               quantite_sortie        = @quantite_sortie,
               numero_transfert_log   = @numero_transfert_log
         WHERE id_sortie = @id_sortie;
        IF @@ROWCOUNT = 0 THROW 50002, N'Sortie introuvable', 1;

        IF @numeros_vehicules IS NOT NULL
            EXEC dbo.usp_sortie_vehicule_definir @id_sortie, @numeros_vehicules;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Supprime aussi les liaisons véhicules (ON DELETE CASCADE) ; le stock remonte.
CREATE OR ALTER PROCEDURE dbo.usp_sortie_supprimer
    @id_sortie INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.sortie WHERE id_sortie = @id_sortie;
    IF @@ROWCOUNT = 0 THROW 50002, N'Sortie introuvable', 1;
END;
GO

-- =====================================================================
--  9. EXEMPLES D'UTILISATION (sélectionner un bloc puis F5)
-- =====================================================================
-- EXEC dbo.usp_article_rechercher @reference_constructeur = N'REF-1001';
--
-- DECLARE @id INT;
-- EXEC dbo.usp_depot_creer @nom_depot = N'Dépôt Echo', @id_depot = @id OUTPUT;
-- SELECT @id AS nouveau_depot;
--
-- DECLARE @id INT;
-- EXEC dbo.usp_entree_creer
--      @reference_constructeur = N'REF-1002', @code_fournisseur = N'F001',
--      @quantite_commandee = 20, @quantite_recue = 20,
--      @date_entree = '2026-10-20', @id_entree = @id OUTPUT;
--
-- DECLARE @id INT;
-- EXEC dbo.usp_sortie_creer
--      @reference_constructeur = N'REF-1002', @id_depot = 1,
--      @quantite_demandee = 10, @quantite_sortie = 10,
--      @numero_transfert_log = N'TRMA26001300',
--      @numeros_vehicules = N'10835/10845/10873',
--      @id_sortie = @id OUTPUT;
-- EXEC dbo.usp_sortie_vehicule_lire @id_sortie = @id;
--
-- EXEC dbo.usp_article_lire;                         -- tous les articles
-- EXEC dbo.usp_casier_modifier N'A-01', N'Allée A - étagère 1 (rénovée)';
-- EXEC dbo.usp_casier_supprimer N'A-01';             -- doit échouer (50003)