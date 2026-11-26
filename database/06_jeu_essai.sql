-- =====================================================================
--  GESTION DE STOCK - 06 - Jeu d'essai (données fictives pour tester)
--  A exécuter une seule fois, juste après 01 -> 05.
-- =====================================================================

USE gestion_stock;
GO

INSERT INTO dbo.casier (code_casier, description) VALUES
 (N'A-01', N'Allée A - Étagère 1'),
 (N'A-02', N'Allée A - Étagère 2'),
 (N'B-07', N'Allée B - Étagère 7'),
 (N'C-12', N'Allée C - Étagère 12'),
 (N'D-03', N'Allée D - Rack lourd 3');

INSERT INTO dbo.fournisseur (code_fournisseur, nom_fournisseur, telephone, email) VALUES
 (N'F001', N'Fournisseur Alpha',   N'01 23 45 67 01', N'contact@alpha.example.com'),
 (N'F002', N'Fournisseur Bravo',   N'01 23 45 67 02', N'ventes@bravo.example.com'),
 (N'F003', N'Fournisseur Charlie', N'01 23 45 67 03', NULL);

INSERT INTO dbo.depot (nom_depot, localisation) VALUES
 (N'Dépôt Alpha',   N'Zone industrielle Nord'),
 (N'Dépôt Bravo',   N'Port - Quai 4'),
 (N'Dépôt Charlie', N'Atelier central'),
 (N'Dépôt Delta',   N'Agence Sud');

INSERT INTO dbo.vehicule (numero_vehicule, description) VALUES
 (N'10764-8', N'Tracteur routier'),
 (N'10743-5', N'Porteur 6x4'),
 (N'10507-7', N'Bus urbain'),
 (N'10835',   NULL), (N'10845', NULL), (N'10873', NULL);

INSERT INTO dbo.article
 (reference_constructeur, reference_suite_financiere, designation,
  code_casier, prix_unitaire, stock_initial, stock_mini) VALUES
 (N'REF-1001', N'04002', N'Roulement de roue',         N'A-01', 117.00,  20, 10),
 (N'REF-1002', N'04101', N'Filtre à huile',            N'A-02',  21.50,  40, 15),
 (N'REF-1003', N'24001', N'Plaquette de frein (jeu)',  N'B-07',  89.90,  12,  6),
 (N'REF-1004', N'03101', N'Joint de culasse',          N'C-12', 145.00,   5,  4),
 (N'REF-1005', N'42000', N'Courroie trapézoïdale',     N'A-01',  12.90,  30, 10),
 (N'REF-1006', N'04210', N'Filtre à air',              N'B-07',  34.00,  25,  8),
 (N'REF-1007', N'24050', N'Disque de frein',           N'C-12', 156.00,   8,  4),
 (N'REF-1008', N'61007', N'Ampoule phare H7 24V',      N'A-02',   6.50, 100, 30),
 (N'REF-1009', N'33012', N'Amortisseur avant',         N'D-03', 210.00,   6,  2),
 (N'REF-1010', N'12500', N'Kit embrayage',             N'D-03', 890.00,   3,  1);

INSERT INTO dbo.entree
 (date_entree, reference_constructeur, code_fournisseur,
  quantite_commandee, quantite_recue, dossier, saisie_cfm, saisie_brm, saisi_par) VALUES
 ('2026-06-12', N'REF-1006', N'F003', 20, 20, N'DOS-2026-001', N'CFM21260100001', N'BRM2126010001', N'magasinier'),
 ('2026-06-25', N'REF-1008', N'F001', 50, 50, N'DOS-2026-002', N'CFM21260100002', N'BRM2126010002', N'magasinier'),
 ('2026-07-08', N'REF-1009', N'F002',  4,  4, NULL,            NULL,             NULL,            N'magasinier'),
 ('2026-07-21', N'REF-1002', N'F001', 30, 25, N'DOS-2026-004', N'CFM21260100003', N'BRM2126010003', N'magasinier'),
 ('2026-08-03', N'REF-1001', N'F001', 10, 10, N'DOS-2026-005', N'CFM21260100004', N'BRM2126010004', N'magasinier'),
 ('2026-08-03', N'REF-1002', N'F001', 20, 18, N'DOS-2026-005', N'CFM21260100004', N'BRM2126010004', N'magasinier'),
 ('2026-08-10', N'REF-1003', N'F002',  6,  6, NULL,            NULL,             NULL,            N'magasinier'),
 ('2026-08-18', N'REF-1004', N'F003', 10,  5, N'DOS-2026-007', N'CFM21260100005', N'BRM2126010005', N'magasinier'),
 ('2026-09-02', N'REF-1005', N'F002', 15, 15, NULL,            NULL,             NULL,            N'magasinier'),
 ('2026-10-06', N'REF-1007', N'F003',  6,  6, N'DOS-2026-009', N'CFM21260100006', N'BRM2126010006', N'magasinier'),
 ('2026-10-15', N'REF-1001', N'F001', 15, 15, N'DOS-2026-010', N'CFM21260100007', N'BRM2126010007', N'magasinier'),
 ('2026-11-04', N'REF-1005', N'F002', 20, 18, NULL,            NULL,             NULL,            N'magasinier'),
 ('2026-11-18', N'REF-1008', N'F001', 40, 40, N'DOS-2026-012', N'CFM21260100008', N'BRM2126010008', N'magasinier');

INSERT INTO dbo.sortie
 (date_sortie, reference_constructeur, id_depot,
  quantite_demandee, quantite_sortie, numero_transfert_log, saisi_par) VALUES
 ('2026-06-20', N'REF-1006', 2, 15, 15, N'TRMA26000801', N'magasinier'),   -- 1
 ('2026-07-02', N'REF-1008', 1, 60, 60, N'TRMA26000855', N'magasinier'),   -- 2
 ('2026-07-15', N'REF-1009', 3,  5,  5, N'TRMA26000902', N'magasinier'),   -- 3
 ('2026-08-14', N'REF-1002', 4, 25, 25, N'TRMA26000950', N'magasinier'),   -- 4
 ('2026-09-05', N'REF-1001', 1, 20, 19, N'TRMA26000973', N'magasinier'),   -- 5
 ('2026-09-05', N'REF-1002', 2, 30, 30, N'TRMA26000976', N'magasinier'),   -- 6
 ('2026-09-12', N'REF-1003', 3,  8,  8, N'TRMA26001225', N'magasinier'),   -- 7
 ('2026-09-20', N'REF-1004', 4,  6,  6, N'TRMA26001227', N'magasinier'),   -- 8
 ('2026-09-25', N'REF-1005', 1, 12, 12, NULL,            N'magasinier'),   -- 9
 ('2026-10-09', N'REF-1007', 2, 10, 10, N'TRMA26001310', N'magasinier'),   -- 10
 ('2026-10-22', N'REF-1003', 1,  6,  5, N'TRMA26001388', N'magasinier'),   -- 11
 ('2026-11-03', N'REF-1010', 3,  3,  3, N'TRMA26001420', N'magasinier'),   -- 12
 ('2026-11-12', N'REF-1001', 2, 12, 12, N'TRMA26001467', N'magasinier'),   -- 13
 ('2026-11-20', N'REF-1008', 4, 70, 70, N'TRMA26001502', N'magasinier'),   -- 14
 ('2026-11-24', N'REF-1006', 3, 10,  8, N'TRMA26001530', N'magasinier');   -- 15

INSERT INTO dbo.sortie_vehicule (id_sortie, numero_vehicule) VALUES
 (2,  N'10764-8'),
 (5,  N'10764-8'),
 (6,  N'10743-5'),
 (7,  N'10835'), (7, N'10845'), (7, N'10873'),
 (8,  N'10507-7'),
 (12, N'10835'),
 (13, N'10743-5'),
 (14, N'10507-7'), (14, N'10845');
GO

-- Comptes de démonstration. Aucun mot de passe n'est écrit dans ce script :
-- ils sont générés aléatoirement et affichés UNE fois à l'installation
-- (onglet « Messages » de SSMS, ou à la fin de installer_base.ps1).
DECLARE @id INT, @mdp NVARCHAR(20);

SET @mdp = CONCAT(N'Gs', LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 8), ABS(CHECKSUM(NEWID())) % 90 + 10);
EXEC dbo.usp_utilisateur_creer @login = N'magasinier', @nom_complet = N'Magasinier (démo)',
     @code_role = N'MAGASINIER', @mot_de_passe = @mdp, @doit_changer_mdp = 0,
     @id_utilisateur = @id OUTPUT;
PRINT N'>> Compte magasinier : mot de passe ' + @mdp;

SET @mdp = CONCAT(N'Gs', LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 8), ABS(CHECKSUM(NEWID())) % 90 + 10);
EXEC dbo.usp_utilisateur_creer @login = N'consultant', @nom_complet = N'Consultant (démo)',
     @code_role = N'CONSULTANT', @mot_de_passe = @mdp, @doit_changer_mdp = 0,
     @id_utilisateur = @id OUTPUT;
PRINT N'>> Compte consultant : mot de passe ' + @mdp;

-- Compte volontairement désactivé (pour montrer le refus de connexion)
SET @mdp = CONCAT(N'Gs', LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 8), ABS(CHECKSUM(NEWID())) % 90 + 10);
EXEC dbo.usp_utilisateur_creer @login = N'stagiaire', @nom_complet = N'Compte désactivé (démo)',
     @code_role = N'CONSULTANT', @mot_de_passe = @mdp, @doit_changer_mdp = 1,
     @id_utilisateur = @id OUTPUT;
UPDATE dbo.utilisateur SET actif = 0 WHERE login = N'stagiaire';
PRINT N'>> Compte stagiaire (désactivé) : mot de passe ' + @mdp;
GO

-- ---------------------------------------------------------------------
--  REQUETES DE VERIFICATION (sélectionner une ligne puis F5)
-- ---------------------------------------------------------------------
-- SELECT * FROM dbo.v_tableau_bord;
-- SELECT * FROM dbo.v_stock ORDER BY alerte_stock, reference_constructeur;
-- EXEC dbo.usp_mouvements_mensuels @nb_mois = 6;
-- EXEC dbo.usp_connexion @login = N'magasinier', @mot_de_passe = N'mauvais';
-- SELECT * FROM dbo.v_journal_connexion;
--
-- Test du trigger (doit échouer : 50001 "Stock insuffisant pour cette sortie") :
-- INSERT INTO dbo.sortie (date_sortie, reference_constructeur, id_depot,
--                         quantite_demandee, quantite_sortie)
-- VALUES ('2026-11-25', N'REF-1004', 1, 50, 50);
--
-- Test du trigger sur les entrées (doit échouer : 50004) :
-- DELETE FROM dbo.entree WHERE reference_constructeur = N'REF-1007';
