// =====================================================================
//  Fichier : Config/ParametresConnexion.cs
//  Rôle    : paramètres de connexion à SQL Server (serveur, base, mode
//            d'authentification) et construction de la chaîne de connexion.
//            Ils sont enregistrés dans %APPDATA%\GestionStock\parametres.json
//            (un fichier par utilisateur Windows). Le mot de passe SQL n'est
//            JAMAIS écrit sur le disque.
// =====================================================================

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.SqlClient;

namespace GestionStock.Config;

/// <summary>
/// Paramètres de connexion au serveur SQL Server, enregistrés dans
/// %APPDATA%\GestionStock\parametres.json (le mot de passe SQL n'est jamais enregistré).
/// </summary>
public sealed class ParametresConnexion
{
    /// <summary>Paramètres utilisés par toute l'application (chargés au démarrage).</summary>
    public static ParametresConnexion Courant { get; private set; } = new();

    // Dossier propre à l'utilisateur Windows connecté (ex. C:\Users\Nom\AppData\Roaming\GestionStock)
    private static string Dossier =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GestionStock");

    private static string Fichier => Path.Combine(Dossier, "parametres.json");

    // ---- Valeurs enregistrées dans le fichier JSON ------------------------

    /// <summary>Instance SQL Server (par défaut : LocalDB installé avec Visual Studio).</summary>
    public string Serveur { get; set; } = @"(localdb)\MSSQLLocalDB";

    /// <summary>Nom de la base de données.</summary>
    public string Base { get; set; } = "gestion_stock";

    /// <summary>Vrai : authentification Windows (recommandé). Faux : compte SQL Server.</summary>
    public bool AuthentificationWindows { get; set; } = true;

    /// <summary>Identifiant du compte SQL Server (si AuthentificationWindows = faux).</summary>
    public string UtilisateurSql { get; set; } = "";

    /// <summary>
    /// Production : vrai = le certificat TLS du serveur DOIT être valide et reconnu
    /// (protection contre l'interception). Faux = certificat accepté sans vérification,
    /// pratique en local (LocalDB) mais à proscrire sur un réseau.
    /// Se règle uniquement dans parametres.json (voir le guide de déploiement).
    /// </summary>
    public bool ChiffrementStrict { get; set; } = false;

    /// <summary>Dernier identifiant saisi à l'écran de connexion (si « Se souvenir » est coché).</summary>
    public string DernierIdentifiant { get; set; } = "";
    public bool SeSouvenirIdentifiant { get; set; } = true;

    // ---- Valeurs gardées en mémoire uniquement ---------------------------

    /// <summary>Mot de passe SQL : conservé en mémoire le temps de la session, jamais enregistré.</summary>
    [JsonIgnore] public string MotDePasseSql { get; set; } = "";

    /// <summary>Vrai si le serveur/la base ont été imposés en ligne de commande (rien n'est enregistré).</summary>
    [JsonIgnore] public bool Temporaire { get; private set; }

    /// <summary>Charge le fichier puis applique les options --serveur et --base éventuelles.</summary>
    public static void Charger(string[] args)
    {
        try
        {
            if (File.Exists(Fichier))
                Courant = JsonSerializer.Deserialize<ParametresConnexion>(File.ReadAllText(Fichier)) ?? new();
        }
        catch
        {
            Courant = new ParametresConnexion(); // fichier illisible : valeurs par défaut
        }

        // Options de la ligne de commande (ex. --base gestion_stock_verif) : valables
        // pour ce lancement seulement, elles ne remplacent pas le fichier.
        for (int i = 0; i < args.Length - 1; i++)
        {
            switch (args[i].ToLowerInvariant())
            {
                case "--serveur": Courant.Serveur = args[i + 1]; Courant.Temporaire = true; break;
                case "--base": Courant.Base = args[i + 1]; Courant.Temporaire = true; break;
            }
        }
    }

    /// <summary>Enregistre les paramètres dans le fichier JSON (sauf mode temporaire).</summary>
    public void Enregistrer()
    {
        if (Temporaire) return;
        try
        {
            Directory.CreateDirectory(Dossier);
            File.WriteAllText(Fichier, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // Pas bloquant : les paramètres resteront valables pour cette session.
        }
    }

    /// <summary>Copie indépendante (utilisée par l'écran Paramètres pour tester sans appliquer).</summary>
    public ParametresConnexion Copie() => (ParametresConnexion)MemberwiseClone();

    /// <summary>Recopie les réglages de connexion validés dans l'écran Paramètres.</summary>
    public void Appliquer(ParametresConnexion p)
    {
        Serveur = p.Serveur;
        Base = p.Base;
        AuthentificationWindows = p.AuthentificationWindows;
        UtilisateurSql = p.UtilisateurSql;
        MotDePasseSql = p.MotDePasseSql;
        Temporaire = false;
    }

    /// <summary>Construit la chaîne de connexion SQL Server à partir des réglages.</summary>
    public string ChaineConnexion()
    {
        var b = new SqlConnectionStringBuilder
        {
            DataSource = Serveur,
            InitialCatalog = Base,
            Encrypt = SqlConnectionEncryptOption.Mandatory,  // échanges chiffrés (TLS)
            TrustServerCertificate = !ChiffrementStrict,     // en production : certificat vérifié
            ConnectTimeout = 30,   // LocalDB peut mettre 10 à 20 s à redémarrer après une mise en veille
            ApplicationName = "GestionStock"                 // visible côté serveur (sys.dm_exec_sessions)
        };
        if (AuthentificationWindows)
        {
            b.IntegratedSecurity = true;   // l'identité Windows de l'utilisateur est transmise
        }
        else
        {
            b.UserID = UtilisateurSql;
            b.Password = MotDePasseSql;
        }
        return b.ConnectionString;
    }

    /// <summary>Texte court affiché dans l'interface : « serveur · base ».</summary>
    public string Description => $"{Serveur} · {Base}";
}
