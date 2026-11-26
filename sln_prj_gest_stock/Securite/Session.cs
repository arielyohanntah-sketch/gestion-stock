// =====================================================================
//  Fichier : Securite/Session.cs
//  Rôle    : Utilisateur actuellement connecté (identifiant, nom, rôle)
//            et raccourcis de droits utilisés par l'interface (EstAdmin, PeutSaisir).
// =====================================================================

namespace GestionStock.Securite;

/// <summary>
/// Utilisateur actuellement connecté. Classe statique : une seule session à la fois
/// par application. Remplie par l'écran de connexion (<see cref="Ouvrir"/>) à partir
/// du résultat de la procédure usp_connexion, vidée à la déconnexion (<see cref="Fermer"/>).
/// </summary>
public static class Session
{
    /// <summary>Clé de l'utilisateur dans la table utilisateur.</summary>
    public static int IdUtilisateur { get; private set; }

    /// <summary>Identifiant de connexion (ex. « magasinier ») ; enregistré dans saisi_par.</summary>
    public static string Login { get; private set; } = "";

    /// <summary>Nom affiché dans le menu et dans les messages de bienvenue.</summary>
    public static string NomComplet { get; private set; } = "";

    /// <summary>Code du rôle : ADMIN, MAGASINIER ou CONSULTANT (détermine les écrans visibles).</summary>
    public static string CodeRole { get; private set; } = "";

    /// <summary>Libellé du rôle (« Administrateur »…), pour l'affichage.</summary>
    public static string LibelleRole { get; private set; } = "";

    /// <summary>Date de la connexion précédente (affichée à l'arrivée, aide à repérer un usage suspect).</summary>
    public static DateTime? DerniereConnexionPrecedente { get; private set; }

    /// <summary>Heure d'ouverture de la session actuelle.</summary>
    public static DateTime HeureConnexion { get; private set; }

    /// <summary>Nom de l'ordinateur : inscrit dans le journal des connexions.</summary>
    public static string Poste => Environment.MachineName;

    /// <summary>Administrateur : accès aux comptes et au journal des connexions.</summary>
    public static bool EstAdmin => CodeRole == "ADMIN";

    /// <summary>Administrateur ou magasinier : peut saisir des données.</summary>
    public static bool PeutSaisir => CodeRole is "ADMIN" or "MAGASINIER";

    /// <summary>Premier mot du nom complet (« Bonjour Awa »), à défaut l'identifiant.</summary>
    public static string Prenom => NomComplet.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? Login;

    /// <summary>Initiales affichées dans la pastille ronde du menu (ex. « Magasinier (démo) » → « MD »).</summary>
    public static string Initiales
    {
        get
        {
            var mots = NomComplet.Split(new[] { ' ', '-', '(' }, StringSplitOptions.RemoveEmptyEntries);
            string i = string.Concat(mots.Take(2).Select(m => char.ToUpperInvariant(m[0])));
            return string.IsNullOrEmpty(i) ? Login[..1].ToUpperInvariant() : i;
        }
    }

    /// <summary>Ouvre la session après une connexion réussie.</summary>
    public static void Ouvrir(int id, string login, string nom, string role, string libelleRole, DateTime? derniere)
    {
        IdUtilisateur = id;
        Login = login;
        NomComplet = nom;
        CodeRole = role;
        LibelleRole = libelleRole;
        DerniereConnexionPrecedente = derniere;
        HeureConnexion = DateTime.Now;
    }

    /// <summary>Vide la session (déconnexion ou fermeture de l'application).</summary>
    public static void Fermer()
    {
        IdUtilisateur = 0;
        Login = NomComplet = CodeRole = LibelleRole = "";
        DerniereConnexionPrecedente = null;
    }
}
