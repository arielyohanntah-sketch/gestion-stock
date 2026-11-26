USE gestion_stock;
GO


-- ---------------------------------------------------------------------
--  7. JEU D'ESSAI (données fictives pour tester)
-- ---------------------------------------------------------------------

INSERT INTO dbo.casier (code_casier, description) VALUES
 (N'A-01', N'Allée A - étagère 1'),
 (N'A-02', N'Allée A - étagère 2'),
 (N'B-07', N'Allée B - étagère 7'),
 (N'C-12', N'Allée C - étagère 12');

INSERT INTO dbo.fournisseur (code_fournisseur, nom_fournisseur) VALUES
 (N'F001', N'Fournisseur Alpha'),
 (N'F002', N'Fournisseur Bravo'),
 (N'F003', N'Fournisseur Charlie');

INSERT INTO dbo.depot (nom_depot) VALUES
 (N'Dépôt Alpha'), (N'Dépôt Bravo'), (N'Dépôt Charlie'), (N'Dépôt Delta');

INSERT INTO dbo.vehicule (numero_vehicule) VALUES
 (N'10764-8'), (N'10743-5'), (N'10507-7'), (N'10835'), (N'10845'), (N'10873');

INSERT INTO dbo.article
 (reference_constructeur, reference_suite_financiere, designation,
  code_casier, prix_unitaire, stock_initial, stock_mini) VALUES
 (N'REF-1001', N'04002', N'Roulement de roue',        N'A-01', 117.00, 20, 10),
 (N'REF-1002', N'04101', N'Filtre à huile',           N'A-02',  21.50, 40, 15),
 (N'REF-1003', N'24001', N'Plaquette de frein (jeu)', N'B-07',  89.90, 12,  6),
 (N'REF-1004', N'03101', N'Joint de culasse',         N'C-12', 145.00,  5,  4),
 (N'REF-1005', N'42000', N'Courroie trapézoïdale',    N'A-01',  12.90, 30, 10);

INSERT INTO dbo.entree
 (date_entree, reference_constructeur, code_fournisseur,
  quantite_commandee, quantite_recue, dossier, saisie_cfm, saisie_brm) VALUES
 ('2026-08-03', N'REF-1001', N'F001', 10, 10, N'DOS-2026-001', N'CFM21260100001', N'BRM2126010001'),
 ('2026-08-03', N'REF-1002', N'F001', 20, 18, N'DOS-2026-001', N'CFM21260100001', N'BRM2126010001'),
 ('2026-08-10', N'REF-1003', N'F002',  6,  6, NULL,            NULL,             NULL),
 ('2026-08-18', N'REF-1004', N'F003', 10,  5, N'DOS-2026-007', N'CFM21260100002', N'BRM2126010002'),
 ('2026-09-02', N'REF-1005', N'F002', 15, 15, NULL,            NULL,             NULL);

INSERT INTO dbo.sortie
 (date_sortie, reference_constructeur, id_depot,
  quantite_demandee, quantite_sortie, numero_transfert_log) VALUES
 ('2026-09-05', N'REF-1001', 1, 20, 19, N'TRMA26000973'),
 ('2026-09-05', N'REF-1002', 2, 30, 30, N'TRMA26000976'),
 ('2026-09-12', N'REF-1003', 3,  8,  8, N'TRMA26001225'),
 ('2026-09-20', N'REF-1004', 4,  6,  6, N'TRMA26001227'),
 ('2026-09-25', N'REF-1005', 1, 12, 12, NULL);

INSERT INTO dbo.sortie_vehicule (id_sortie, numero_vehicule) VALUES
 (1, N'10764-8'),
 (2, N'10743-5'),
 (3, N'10835'), (3, N'10845'), (3, N'10873'),
 (4, N'10507-7');
GO