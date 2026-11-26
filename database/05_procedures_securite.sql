-- =====================================================================
--  GESTION DE STOCK - 05 - Sécurité : connexion, comptes, journal
--  Relançable sans risque.
--
--  Principe : le mot de passe n'est JAMAIS stocké ni relu en clair.
--  On stocke HASHBYTES('SHA2_512', sel + mot de passe) avec un sel
--  aléatoire de 16 octets propre à chaque compte (CRYPT_GEN_RANDOM).
--  À la connexion, on recalcule l'empreinte et on la compare.
--
--  Protection contre les attaques par essais successifs :
--  5 échecs consécutifs => compte verrouillé 15 minutes.
--  Chaque tentative (réussie ou non) est inscrite dans journal_connexion.
--
--  Erreurs :
--    50002  utilisateur introuvable
--    50005  il doit rester au moins un administrateur actif (trigger)
--    50006  mot de passe trop faible
--    50007  ancien mot de passe incorrect
-- =====================================================================

USE gestion_stock;
GO

-- ---------------------------------------------------------------------
--  1. DONNEES DE REFERENCE : rôles
-- ---------------------------------------------------------------------

MERGE dbo.role AS cible
USING (VALUES
    (N'ADMIN',      N'Administrateur', N'Accès complet, gestion des comptes et du journal de connexion'),
    (N'MAGASINIER', N'Magasinier',     N'Saisie des articles, entrées, sorties et référentiels'),
    (N'CONSULTANT', N'Consultant',     N'Consultation du tableau de bord, du stock et de l''historique')
) AS source (code_role, libelle, description)
ON cible.code_role = source.code_role
WHEN MATCHED THEN UPDATE SET libelle = source.libelle, description = source.description
WHEN NOT MATCHED THEN INSERT (code_role, libelle, description)
                      VALUES (source.code_role, source.libelle, source.description);
GO

-- ---------------------------------------------------------------------
--  2. POLITIQUE DE MOT DE PASSE
--     8 caractères minimum, au moins une lettre et un chiffre.
-- ---------------------------------------------------------------------

CREATE OR ALTER FUNCTION dbo.fn_mdp_valide (@mot_de_passe NVARCHAR(128))
RETURNS BIT
AS
BEGIN
    RETURN CASE WHEN LEN(@mot_de_passe) >= 8
                 AND @mot_de_passe LIKE N'%[0-9]%'
                 AND @mot_de_passe LIKE N'%[a-zA-Z]%'
                THEN 1 ELSE 0 END;
END;
GO

-- ---------------------------------------------------------------------
--  3. CONNEXION / DECONNEXION
-- ---------------------------------------------------------------------

-- Renvoie TOUJOURS une ligne :
--   resultat = OK | ECHEC | VERROUILLE | DESACTIVE
--   message  = texte à afficher à l'utilisateur
--   + les informations du compte si resultat = OK
CREATE OR ALTER PROCEDURE dbo.usp_connexion
    @login        NVARCHAR(50),
    @mot_de_passe NVARCHAR(128),
    @poste        NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @max_tentatives   INT = 5,
            @duree_verrou_min INT = 15;

    DECLARE @id       INT,
            @hash     VARBINARY(64),
            @sel      VARBINARY(16),
            @actif    BIT,
            @verrou   DATETIME2(0),
            @tent     INT,
            @derniere DATETIME2(0),
            @resultat NVARCHAR(20),
            @message  NVARCHAR(250);

    SET @login = LTRIM(RTRIM(COALESCE(@login, N'')));

    SELECT @id       = id_utilisateur,
           @hash     = mot_de_passe_hash,
           @sel      = sel,
           @actif    = actif,
           @verrou   = verrouille_jusqua,
           @tent     = tentatives_echouees,
           @derniere = derniere_connexion
      FROM dbo.utilisateur
     WHERE login = @login;

    IF @id IS NULL
    BEGIN
        SET @resultat = N'ECHEC';
        SET @message  = N'Identifiant ou mot de passe incorrect.';
        INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
        VALUES (LEFT(@login, 50), NULL, N'COMPTE_INCONNU', @poste);
    END
    ELSE IF @actif = 0
    BEGIN
        SET @resultat = N'DESACTIVE';
        SET @message  = N'Ce compte est désactivé. Contactez un administrateur.';
        INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
        VALUES (@login, @id, N'COMPTE_DESACTIVE', @poste);
    END
    ELSE IF @verrou IS NOT NULL AND @verrou > SYSDATETIME()
    BEGIN
        SET @resultat = N'VERROUILLE';
        SET @message  = CONCAT(N'Compte temporairement verrouillé. Réessayez dans ',
                               CAST(CEILING(DATEDIFF(SECOND, SYSDATETIME(), @verrou) / 60.0) AS INT), N' minute(s).');
        INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
        VALUES (@login, @id, N'COMPTE_VERROUILLE', @poste);
    END
    ELSE IF dbo.fn_hacher_mdp(COALESCE(@mot_de_passe, N''), @sel) <> @hash
    BEGIN
        SET @tent = @tent + 1;
        IF @tent >= @max_tentatives
        BEGIN
            UPDATE dbo.utilisateur
               SET tentatives_echouees = 0,
                   verrouille_jusqua   = DATEADD(MINUTE, @duree_verrou_min, SYSDATETIME())
             WHERE id_utilisateur = @id;
            SET @resultat = N'VERROUILLE';
            SET @message  = CONCAT(N'Trop de tentatives échouées : compte verrouillé pendant ',
                                   @duree_verrou_min, N' minutes.');
        END
        ELSE
        BEGIN
            UPDATE dbo.utilisateur
               SET tentatives_echouees = @tent,
                   verrouille_jusqua   = NULL
             WHERE id_utilisateur = @id;
            SET @resultat = N'ECHEC';
            SET @message  = CONCAT(N'Identifiant ou mot de passe incorrect. ',
                                   @max_tentatives - @tent, N' tentative(s) restante(s).');
        END
        INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
        VALUES (@login, @id, N'ECHEC_MOT_DE_PASSE', @poste);
    END
    ELSE
    BEGIN
        UPDATE dbo.utilisateur
           SET tentatives_echouees = 0,
               verrouille_jusqua   = NULL,
               derniere_connexion  = SYSDATETIME()
         WHERE id_utilisateur = @id;
        SET @resultat = N'OK';
        SET @message  = N'Connexion réussie.';
        INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
        VALUES (@login, @id, N'CONNEXION_REUSSIE', @poste);
    END

    SELECT @resultat          AS resultat,
           @message           AS message,
           u.id_utilisateur,
           u.login,
           u.nom_complet,
           u.code_role,
           r.libelle          AS libelle_role,
           u.doit_changer_mdp,
           @derniere          AS derniere_connexion_precedente
      FROM (SELECT 1 AS ligne) x
      LEFT JOIN dbo.utilisateur u ON u.id_utilisateur = @id AND @resultat = N'OK'
      LEFT JOIN dbo.role r        ON r.code_role      = u.code_role;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_deconnexion
    @id_utilisateur INT,
    @poste          NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
    SELECT login, id_utilisateur, N'DECONNEXION', @poste
      FROM dbo.utilisateur
     WHERE id_utilisateur = @id_utilisateur;
END;
GO

-- L'utilisateur change lui-même son mot de passe (ancien mot de passe exigé)
CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_changer_mdp
    @id_utilisateur INT,
    @ancien_mdp     NVARCHAR(128),
    @nouveau_mdp    NVARCHAR(128),
    @poste          NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @hash VARBINARY(64), @sel VARBINARY(16), @login NVARCHAR(50);

    SELECT @hash = mot_de_passe_hash, @sel = sel, @login = login
      FROM dbo.utilisateur WHERE id_utilisateur = @id_utilisateur;

    IF @login IS NULL
        THROW 50002, N'Utilisateur introuvable', 1;
    IF dbo.fn_hacher_mdp(@ancien_mdp, @sel) <> @hash
        THROW 50007, N'L''ancien mot de passe est incorrect', 1;
    IF dbo.fn_mdp_valide(@nouveau_mdp) = 0
        THROW 50006, N'Le mot de passe doit contenir au moins 8 caractères, dont une lettre et un chiffre', 1;
    IF @nouveau_mdp = @ancien_mdp
        THROW 50006, N'Le nouveau mot de passe doit être différent de l''ancien', 1;

    SET @sel = CAST(CRYPT_GEN_RANDOM(16) AS VARBINARY(16));
    UPDATE dbo.utilisateur
       SET sel               = @sel,
           mot_de_passe_hash = dbo.fn_hacher_mdp(@nouveau_mdp, @sel),
           doit_changer_mdp  = 0
     WHERE id_utilisateur = @id_utilisateur;

    INSERT INTO dbo.journal_connexion (login_saisi, id_utilisateur, evenement, poste)
    VALUES (@login, @id_utilisateur, N'CHANGEMENT_MDP', @poste);
END;
GO

-- ---------------------------------------------------------------------
--  4. GESTION DES COMPTES (administrateur)
-- ---------------------------------------------------------------------

-- Liste des rôles (pour la liste déroulante de l'écran Utilisateurs).
CREATE OR ALTER PROCEDURE dbo.usp_role_lire
AS
BEGIN
    SET NOCOUNT ON;
    SELECT code_role, libelle, description FROM dbo.role ORDER BY libelle;
END;
GO

-- Crée un compte utilisateur.
CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_creer
    @login            NVARCHAR(50),
    @nom_complet      NVARCHAR(100),
    @code_role        NVARCHAR(20),
    @mot_de_passe     NVARCHAR(128),
    @doit_changer_mdp BIT = 1,            -- forcer le changement à la 1re connexion
    @id_utilisateur   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.fn_mdp_valide(@mot_de_passe) = 0
        THROW 50006, N'Le mot de passe doit contenir au moins 8 caractères, dont une lettre et un chiffre', 1;

    DECLARE @sel VARBINARY(16) = CAST(CRYPT_GEN_RANDOM(16) AS VARBINARY(16));

    INSERT INTO dbo.utilisateur (login, nom_complet, code_role, mot_de_passe_hash, sel, doit_changer_mdp)
    VALUES (LTRIM(RTRIM(@login)), @nom_complet, @code_role,
            dbo.fn_hacher_mdp(@mot_de_passe, @sel), @sel, @doit_changer_mdp);

    SET @id_utilisateur = SCOPE_IDENTITY();
END;
GO

-- Lit les comptes (un seul si la clé est fournie, sinon tous).
CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_lire
    @id_utilisateur INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.v_utilisateurs
     WHERE @id_utilisateur IS NULL OR id_utilisateur = @id_utilisateur
     ORDER BY login;
END;
GO

-- Modifie le nom, le rôle et l'activation d'un compte (le trigger protège le dernier admin).
CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_modifier
    @id_utilisateur INT,
    @nom_complet    NVARCHAR(100),
    @code_role      NVARCHAR(20),
    @actif          BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.utilisateur
       SET nom_complet = @nom_complet,
           code_role   = @code_role,
           actif       = @actif
     WHERE id_utilisateur = @id_utilisateur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Utilisateur introuvable', 1;
END;
GO

-- L'administrateur attribue un mot de passe provisoire (et déverrouille le compte)
CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_reinitialiser_mdp
    @id_utilisateur INT,
    @nouveau_mdp    NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF dbo.fn_mdp_valide(@nouveau_mdp) = 0
        THROW 50006, N'Le mot de passe doit contenir au moins 8 caractères, dont une lettre et un chiffre', 1;

    DECLARE @sel VARBINARY(16) = CAST(CRYPT_GEN_RANDOM(16) AS VARBINARY(16));
    UPDATE dbo.utilisateur
       SET sel                 = @sel,
           mot_de_passe_hash   = dbo.fn_hacher_mdp(@nouveau_mdp, @sel),
           doit_changer_mdp    = 1,
           tentatives_echouees = 0,
           verrouille_jusqua   = NULL
     WHERE id_utilisateur = @id_utilisateur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Utilisateur introuvable', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_deverrouiller
    @id_utilisateur INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.utilisateur
       SET tentatives_echouees = 0,
           verrouille_jusqua   = NULL
     WHERE id_utilisateur = @id_utilisateur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Utilisateur introuvable', 1;
END;
GO

-- L'historique de connexion est conservé (id_utilisateur passe à NULL)
CREATE OR ALTER PROCEDURE dbo.usp_utilisateur_supprimer
    @id_utilisateur INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.utilisateur WHERE id_utilisateur = @id_utilisateur;
    IF @@ROWCOUNT = 0 THROW 50002, N'Utilisateur introuvable', 1;
END;
GO

-- ---------------------------------------------------------------------
--  5. JOURNAL DES CONNEXIONS
-- ---------------------------------------------------------------------

-- Lit les dernières lignes du journal des connexions (filtre facultatif par événement).
CREATE OR ALTER PROCEDURE dbo.usp_journal_connexion_lire
    @nb_lignes INT          = 500,
    @evenement NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@nb_lignes) *
      FROM dbo.v_journal_connexion
     WHERE @evenement IS NULL OR evenement = @evenement
     ORDER BY date_evenement DESC, id_journal DESC;
END;
GO

-- ---------------------------------------------------------------------
--  6. COMPTE ADMINISTRATEUR INITIAL
--     Aucun mot de passe n'est écrit dans ce script : un mot de passe
--     provisoire ALÉATOIRE est généré à l'installation et affiché UNE fois
--     (onglet « Messages » de SSMS, ou à la fin de installer_base.ps1).
--     Il doit être changé à la première connexion.
-- ---------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM dbo.utilisateur WHERE code_role = N'ADMIN')
BEGIN
    DECLARE @id INT;
    -- « Gs » + 8 caractères aléatoires + 2 chiffres : respecte toujours la politique (lettre + chiffre, 8+ caractères)
    DECLARE @mdp NVARCHAR(20) = CONCAT(N'Gs', LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 8),
                                       ABS(CHECKSUM(NEWID())) % 90 + 10);
    EXEC dbo.usp_utilisateur_creer
         @login            = N'admin',
         @nom_complet      = N'Administrateur',
         @code_role        = N'ADMIN',
         @mot_de_passe     = @mdp,
         @doit_changer_mdp = 1,
         @id_utilisateur   = @id OUTPUT;
    PRINT N'>> Compte admin créé. Mot de passe provisoire : ' + @mdp + N'  (à changer à la première connexion)';
END;
GO
