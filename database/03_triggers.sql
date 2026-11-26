-- =====================================================================
--  GESTION DE STOCK - 03 - Triggers
--  Garantissent qu'AUCUNE opération ne peut rendre un stock négatif,
--  même une requête SQL tapée directement (pas seulement via l'appli).
--
--  Dans un trigger, XACT_ABORT est actif : un THROW annule toute la
--  transaction (l'instruction qui a déclenché le trigger comprise).
--  Ils gèrent les insertions/modifications de plusieurs lignes à la fois.
--
--  Erreurs :
--    50001  stock insuffisant pour une sortie
--    50004  opération refusée : le stock deviendrait négatif
-- =====================================================================

USE gestion_stock;
GO

-- 1. SORTIE : interdit une sortie supérieure au stock disponible
CREATE OR ALTER TRIGGER dbo.trg_sortie_verif_stock
ON dbo.sortie
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
          FROM dbo.v_stock v
         WHERE v.reference_constructeur IN (SELECT reference_constructeur FROM inserted)
           AND v.stock_final < 0
    )
        THROW 50001, N'Stock insuffisant pour cette sortie', 1;
END;
GO

-- 2. ENTREE : interdit de diminuer / supprimer une entrée déjà consommée
--    (les sorties effectuées ne seraient plus couvertes)
CREATE OR ALTER TRIGGER dbo.trg_entree_verif_stock
ON dbo.entree
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
          FROM dbo.v_stock v
         WHERE v.reference_constructeur IN (SELECT reference_constructeur FROM deleted)
           AND v.stock_final < 0
    )
        THROW 50004, N'Opération refusée : le stock deviendrait négatif (des sorties utilisent déjà cette entrée)', 1;
END;
GO

-- 3. ARTICLE : interdit de baisser le stock initial sous ce qui est déjà sorti
CREATE OR ALTER TRIGGER dbo.trg_article_verif_stock
ON dbo.article
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(stock_initial) AND EXISTS (
        SELECT 1
          FROM dbo.v_stock v
         WHERE v.reference_constructeur IN (SELECT reference_constructeur FROM inserted)
           AND v.stock_final < 0
    )
        THROW 50004, N'Opération refusée : le stock initial est inférieur aux quantités déjà sorties', 1;
END;
GO

-- 4. UTILISATEUR : il doit toujours rester au moins un administrateur actif
CREATE OR ALTER TRIGGER dbo.trg_utilisateur_dernier_admin
ON dbo.utilisateur
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted WHERE code_role = N'ADMIN' AND actif = 1)
       AND NOT EXISTS (SELECT 1 FROM dbo.utilisateur WHERE code_role = N'ADMIN' AND actif = 1)
        THROW 50005, N'Opération refusée : il doit rester au moins un administrateur actif', 1;
END;
GO
