-- =====================================================================
--  GESTION DE STOCK - 07 - Sécurité pour la mise en production
--
--  À exécuter UNE FOIS sur le serveur de production, après 01 -> 05.
--  NE PAS exécuter 06_jeu_essai.sql en production (comptes de démo).
--
--  Principe du « moindre privilège » : l'application ne se connecte
--  JAMAIS avec un compte administrateur (sa, sysadmin, db_owner).
--  Elle utilise un rôle qui peut seulement :
--    * exécuter les procédures stockées (toutes les écritures passent par elles) ;
--    * lire les tables et vues (affichage des listes et du tableau de bord).
--  Elle ne peut PAS :
--    * écrire directement dans les tables (INSERT/UPDATE/DELETE) ;
--    * lire les empreintes de mot de passe (table utilisateur interdite) ;
--    * modifier la structure (CREATE/ALTER/DROP).
--  Les procédures et vues fonctionnent quand même grâce au « chaînage de
--  propriété » : elles appartiennent à dbo, comme les tables qu'elles lisent.
-- =====================================================================

USE gestion_stock;
GO

-- ---------------------------------------------------------------------
--  1. Rôle applicatif
-- ---------------------------------------------------------------------
IF DATABASE_PRINCIPAL_ID(N'role_gestion_stock') IS NULL
    CREATE ROLE role_gestion_stock;
GO

GRANT EXECUTE ON SCHEMA::dbo TO role_gestion_stock;   -- procédures et fonctions
GRANT SELECT  ON SCHEMA::dbo TO role_gestion_stock;   -- tables et vues (lecture)

-- Les empreintes (hash + sel) et le journal ne sont lisibles que via les vues/procédures
DENY SELECT ON dbo.utilisateur       TO role_gestion_stock;
DENY SELECT ON dbo.journal_connexion TO role_gestion_stock;
GO

-- ---------------------------------------------------------------------
--  2. Qui a le droit d'utiliser l'application ?
--     Choisir UNE des deux options et remplacer les valeurs < >.
-- ---------------------------------------------------------------------

-- OPTION A (recommandée en entreprise) : authentification Windows
-- Un groupe Active Directory regroupe les postes/utilisateurs autorisés.
-- Aucun mot de passe SQL à gérer ni à stocker.
/*
USE master;
CREATE LOGIN [<DOMAINE\GG_GestionStock>] FROM WINDOWS WITH DEFAULT_DATABASE = gestion_stock;
GO
USE gestion_stock;
CREATE USER [<DOMAINE\GG_GestionStock>] FOR LOGIN [<DOMAINE\GG_GestionStock>];
ALTER ROLE role_gestion_stock ADD MEMBER [<DOMAINE\GG_GestionStock>];
GO
*/

-- OPTION B : compte SQL Server dédié (si pas de domaine Windows)
-- Mot de passe long (16 caractères et plus), connu uniquement de l'administrateur.
/*
USE master;
CREATE LOGIN app_gestion_stock
    WITH PASSWORD = N'<MotDePasseLongEtUnique>',
         DEFAULT_DATABASE = gestion_stock,
         CHECK_POLICY = ON,          -- applique la politique de mots de passe Windows
         CHECK_EXPIRATION = OFF;     -- compte de service : pas d'expiration surprise
GO
USE gestion_stock;
CREATE USER app_gestion_stock FOR LOGIN app_gestion_stock;
ALTER ROLE role_gestion_stock ADD MEMBER app_gestion_stock;
GO
*/

-- ---------------------------------------------------------------------
--  3. Vérification : droits effectifs du rôle
-- ---------------------------------------------------------------------
SELECT pr.name AS principal, pe.state_desc AS etat, pe.permission_name AS permission,
       COALESCE(OBJECT_NAME(pe.major_id), SCHEMA_NAME(pe.major_id)) AS objet
  FROM sys.database_permissions pe
  JOIN sys.database_principals pr ON pr.principal_id = pe.grantee_principal_id
 WHERE pr.name = N'role_gestion_stock'
 ORDER BY etat, permission;
GO
