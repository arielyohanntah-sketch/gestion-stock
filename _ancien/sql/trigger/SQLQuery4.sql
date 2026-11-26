USE gestion_stock;
GO


-- ---------------------------------------------------------------------
--  5. TRIGGER : interdit une sortie supérieure au stock disponible
--     Se déclenche après INSERT ou UPDATE sur sortie. Fonctionne aussi
--     pour les insertions de plusieurs lignes à la fois : si le stock
--     d'un article devient négatif, tout est annulé (ROLLBACK).
-- ---------------------------------------------------------------------

CREATE TRIGGER dbo.trg_sortie_verif_stock
ON dbo.sortie
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
          FROM dbo.article a
         WHERE a.reference_constructeur IN (SELECT i.reference_constructeur FROM inserted i)
           AND a.stock_initial
               + COALESCE((SELECT SUM(e.quantite_recue)
                             FROM dbo.entree e
                            WHERE e.reference_constructeur = a.reference_constructeur), 0)
               - COALESCE((SELECT SUM(s.quantite_sortie)
                             FROM dbo.sortie s
                            WHERE s.reference_constructeur = a.reference_constructeur), 0) < 0
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Stock insuffisant pour cette sortie', 1;
    END
END;
GO