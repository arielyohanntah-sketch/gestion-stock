-- =====================================================================
--  GESTION DE STOCK - 04 - Procédures CRUD (métier)
--  Relançable sans risque : CREATE OR ALTER ne touche pas aux données.
--
--  Convention de nommage : usp_<table>_<action>
--    _creer      INSERT
--    _lire       SELECT (un enregistrement si la clé est donnée, sinon tous)
--    _modifier   UPDATE (tous les champs sont réécrits)
--    _supprimer  DELETE
--
--  Erreurs personnalisées :
--    50001  stock insuffisant pour une sortie          (trigger)
--    50002  enregistrement introuvable
--    50003  suppression impossible (élément encore utilisé ailleurs)
--    50004  opération refusée (le stock deviendrait négatif) (trigger)
-- =====================================================================

USE gestion_stock;
GO

-- =====================================================================
--  1. CASIER
-- =====================================================================

-- Crée un casier.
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

-- Lit les casiers (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_casier_lire
    @code_casier NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.code_casier, c.description,
           (SELECT COUNT(*) FROM dbo.article a WHERE a.code_casier = c.code_casier) AS nb_articles
      FROM dbo.casier c
     WHERE @code_casier IS NULL OR c.code_casier = @code_casier
     ORDER BY c.code_casier;
END;
GO

-- Modifie un casier (erreur 50002 s'il n'existe pas).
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

-- Supprime un casier (erreur 50003 s'il est encore utilisé ailleurs).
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

-- Crée un fournisseur.
CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_creer
    @code_fournisseur NVARCHAR(20),
    @nom_fournisseur  NVARCHAR(150),
    @telephone        NVARCHAR(30)  = NULL,
    @email            NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.fournisseur (code_fournisseur, nom_fournisseur, telephone, email)
    VALUES (@code_fournisseur, @nom_fournisseur, @telephone, @email);
END;
GO

-- Lit les fournisseurs (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_lire
    @code_fournisseur NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT f.code_fournisseur, f.nom_fournisseur, f.telephone, f.email,
           t.nb_receptions, t.taux_livraison_pct
      FROM dbo.fournisseur f
      JOIN dbo.v_taux_livraison_fournisseur t ON t.code_fournisseur = f.code_fournisseur
     WHERE @code_fournisseur IS NULL OR f.code_fournisseur = @code_fournisseur
     ORDER BY f.code_fournisseur;
END;
GO

-- Modifie un fournisseur (erreur 50002 s'il n'existe pas).
CREATE OR ALTER PROCEDURE dbo.usp_fournisseur_modifier
    @code_fournisseur NVARCHAR(20),
    @nom_fournisseur  NVARCHAR(150),
    @telephone        NVARCHAR(30)  = NULL,
    @email            NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.fournisseur
       SET nom_fournisseur = @nom_fournisseur,
           telephone       = @telephone,
           email           = @email
     WHERE code_fournisseur = @code_fournisseur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Fournisseur introuvable', 1;
END;
GO

-- Supprime un fournisseur (erreur 50003 s'il est encore utilisé ailleurs).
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

-- Crée un dépôt.
CREATE OR ALTER PROCEDURE dbo.usp_depot_creer
    @nom_depot    NVARCHAR(100),
    @localisation NVARCHAR(150) = NULL,
    @id_depot     INT OUTPUT                 -- renvoie l'identifiant créé
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.depot (nom_depot, localisation) VALUES (@nom_depot, @localisation);
    SET @id_depot = SCOPE_IDENTITY();
END;
GO

-- Lit les dépôts (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_depot_lire
    @id_depot INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.id_depot, d.nom_depot, d.localisation,
           t.nb_demandes, t.taux_livraison_pct
      FROM dbo.depot d
      JOIN dbo.v_taux_livraison_depot t ON t.id_depot = d.id_depot
     WHERE @id_depot IS NULL OR d.id_depot = @id_depot
     ORDER BY d.nom_depot;
END;
GO

-- Modifie un dépôt (erreur 50002 s'il n'existe pas).
CREATE OR ALTER PROCEDURE dbo.usp_depot_modifier
    @id_depot     INT,
    @nom_depot    NVARCHAR(100),
    @localisation NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.depot
       SET nom_depot    = @nom_depot,
           localisation = @localisation
     WHERE id_depot = @id_depot;
    IF @@ROWCOUNT = 0 THROW 50002, N'Dépôt introuvable', 1;
END;
GO

-- Supprime un dépôt (erreur 50003 s'il est encore utilisé ailleurs).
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

-- Crée un véhicule.
CREATE OR ALTER PROCEDURE dbo.usp_vehicule_creer
    @numero_vehicule NVARCHAR(30),
    @description     NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.vehicule (numero_vehicule, description) VALUES (@numero_vehicule, @description);
END;
GO

-- Lit les véhicules (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_vehicule_lire
    @numero_vehicule NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT v.numero_vehicule, v.description,
           (SELECT COUNT(*) FROM dbo.sortie_vehicule sv WHERE sv.numero_vehicule = v.numero_vehicule) AS nb_sorties
      FROM dbo.vehicule v
     WHERE @numero_vehicule IS NULL OR v.numero_vehicule = @numero_vehicule
     ORDER BY v.numero_vehicule;
END;
GO

-- Corrige la description et/ou un numéro mal saisi (répercuté sur les sorties liées)
CREATE OR ALTER PROCEDURE dbo.usp_vehicule_modifier
    @ancien_numero  NVARCHAR(30),
    @nouveau_numero NVARCHAR(30),
    @description    NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.vehicule
       SET numero_vehicule = @nouveau_numero,
           description     = @description
     WHERE numero_vehicule = @ancien_numero;
    IF @@ROWCOUNT = 0 THROW 50002, N'Véhicule introuvable', 1;
END;
GO

-- Supprime un véhicule (erreur 50003 s'il est encore utilisé ailleurs).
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

-- Crée un article.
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

-- Lit les articles (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_article_lire
    @reference_constructeur NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.reference_constructeur, a.reference_suite_financiere, a.designation,
           a.code_casier, a.prix_unitaire, a.stock_initial, a.stock_mini,
           v.stock_final, v.alerte_stock
      FROM dbo.article a
      JOIN dbo.v_stock v ON v.reference_constructeur = a.reference_constructeur
     WHERE @reference_constructeur IS NULL
        OR a.reference_constructeur = @reference_constructeur
     ORDER BY a.reference_constructeur;
END;
GO

-- Saisie : à partir de la réf. constructeur, renvoie réf. suite financière,
-- casier et stock disponible (utilisé par les écrans Entrées / Sorties).
CREATE OR ALTER PROCEDURE dbo.usp_article_rechercher
    @reference_constructeur NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.reference_constructeur, d.reference_suite_financiere,
           d.code_casier, d.description_casier, d.designation,
           v.stock_final AS stock_disponible, v.stock_mini, v.alerte_stock
      FROM dbo.v_article_detail d
      JOIN dbo.v_stock v ON v.reference_constructeur = d.reference_constructeur
     WHERE d.reference_constructeur = @reference_constructeur;
END;
GO

-- La référence constructeur (clé) n'est pas modifiable ici.
-- Le trigger trg_article_verif_stock refuse un stock initial trop bas.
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
    UPDATE dbo.article
       SET reference_suite_financiere = @reference_suite_financiere,
           designation                = @designation,
           code_casier                = @code_casier,
           prix_unitaire              = @prix_unitaire,
           stock_initial              = @stock_initial,
           stock_mini                 = @stock_mini
     WHERE reference_constructeur = @reference_constructeur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Article introuvable', 1;
END;
GO

-- Supprime un article (erreur 50003 s'il est encore utilisé ailleurs).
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
--     @date_entree omis = date du jour. dossier / CFM / BRM facultatifs.
-- =====================================================================

-- Crée une entrée de stock.
CREATE OR ALTER PROCEDURE dbo.usp_entree_creer
    @reference_constructeur NVARCHAR(50),
    @code_fournisseur       NVARCHAR(20),
    @quantite_commandee     INT,
    @quantite_recue         INT,
    @date_entree            DATE         = NULL,
    @dossier                NVARCHAR(50) = NULL,
    @saisie_cfm             NVARCHAR(30) = NULL,
    @saisie_brm             NVARCHAR(30) = NULL,
    @saisi_par              NVARCHAR(50) = NULL,
    @id_entree              INT OUTPUT                -- renvoie l'identifiant créé
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.entree
        (date_entree, reference_constructeur, code_fournisseur,
         quantite_commandee, quantite_recue, dossier, saisie_cfm, saisie_brm, saisi_par)
    VALUES
        (COALESCE(@date_entree, CAST(GETDATE() AS DATE)), @reference_constructeur,
         @code_fournisseur, @quantite_commandee, @quantite_recue,
         @dossier, @saisie_cfm, @saisie_brm, @saisi_par);
    SET @id_entree = SCOPE_IDENTITY();
END;
GO

-- Lit les entrées (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_entree_lire
    @id_entree INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT *
      FROM dbo.v_journal_entrees
     WHERE @id_entree IS NULL OR id_entree = @id_entree
     ORDER BY date_entree DESC, id_entree DESC;
END;
GO

-- Le trigger trg_entree_verif_stock refuse une modification qui rendrait un stock négatif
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
END;
GO

-- Supprime une entrée (le trigger refuse si des sorties utilisent déjà ces pièces).
CREATE OR ALTER PROCEDURE dbo.usp_entree_supprimer
    @id_entree INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.entree WHERE id_entree = @id_entree;
    IF @@ROWCOUNT = 0 THROW 50002, N'Entrée introuvable', 1;
END;
GO

-- =====================================================================
--  7. SORTIE_VEHICULE (liaison sortie <-> véhicules)
-- =====================================================================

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

-- Lit les liaisons sortie / véhicule (un seul si la clé est fournie, sinon tous).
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

-- Retire un véhicule d'une sortie (erreur 50002 si la liaison n'existe pas).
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

-- =====================================================================
--  8. SORTIE
--     Les véhicules se passent en une seule chaîne : '10835/10845/10873'.
--     Le trigger trg_sortie_verif_stock bloque toute sortie supérieure
--     au stock (erreur 50001) ; la sortie et ses véhicules sont alors
--     annulés ensemble.
-- =====================================================================

-- Crée une sortie de stock.
CREATE OR ALTER PROCEDURE dbo.usp_sortie_creer
    @reference_constructeur NVARCHAR(50),
    @id_depot               INT,
    @quantite_demandee      INT,
    @quantite_sortie        INT,
    @date_sortie            DATE          = NULL,
    @numero_transfert_log   NVARCHAR(30)  = NULL,
    @numeros_vehicules      NVARCHAR(MAX) = NULL,
    @saisi_par              NVARCHAR(50)  = NULL,
    @id_sortie              INT OUTPUT                -- renvoie l'identifiant créé
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.sortie
            (date_sortie, reference_constructeur, id_depot,
             quantite_demandee, quantite_sortie, numero_transfert_log, saisi_par)
        VALUES
            (COALESCE(@date_sortie, CAST(GETDATE() AS DATE)), @reference_constructeur,
             @id_depot, @quantite_demandee, @quantite_sortie, @numero_transfert_log, @saisi_par);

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

-- Lit les sorties (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_sortie_lire
    @id_sortie INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT *
      FROM dbo.v_journal_sorties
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
--  9. HISTORIQUE ET TABLEAU DE BORD
-- =====================================================================

-- Mouvements filtrés (toutes les bornes sont facultatives)
--   @type : 'ENTREE', 'SORTIE' ou NULL (les deux)
CREATE OR ALTER PROCEDURE dbo.usp_mouvements_lire
    @date_debut DATE         = NULL,
    @date_fin   DATE         = NULL,
    @type       NVARCHAR(10) = NULL,
    @recherche  NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT type_mouvement, id_mouvement, date_mouvement, reference_constructeur,
           designation, tiers, quantite, variation_stock, document, saisi_par
      FROM dbo.v_mouvements
     WHERE (@date_debut IS NULL OR date_mouvement >= @date_debut)
       AND (@date_fin   IS NULL OR date_mouvement <= @date_fin)
       AND (@type       IS NULL OR type_mouvement  = @type)
       AND (@recherche  IS NULL
            OR reference_constructeur LIKE N'%' + @recherche + N'%'
            OR designation            LIKE N'%' + @recherche + N'%'
            OR tiers                  LIKE N'%' + @recherche + N'%'
            OR document               LIKE N'%' + @recherche + N'%')
     ORDER BY date_mouvement DESC, type_mouvement, id_mouvement DESC;
END;
GO

-- Mouvements des @nb_mois derniers mois (mois sans mouvement inclus, à 0)
CREATE OR ALTER PROCEDURE dbo.usp_mouvements_mensuels
    @nb_mois INT = 6
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @debut DATE = DATEADD(MONTH, -(@nb_mois - 1),
                                  DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));

    WITH mois AS (
        SELECT @debut AS mois
        UNION ALL
        SELECT DATEADD(MONTH, 1, mois) FROM mois WHERE mois < DATEADD(MONTH, @nb_mois - 1, @debut)
    )
    SELECT m.mois,
           COALESCE(v.total_entrees, 0) AS total_entrees,
           COALESCE(v.total_sorties, 0) AS total_sorties
      FROM mois m
      LEFT JOIN dbo.v_mouvements_mensuels v ON v.mois = m.mois
     ORDER BY m.mois
    OPTION (MAXRECURSION 120);
END;
GO
