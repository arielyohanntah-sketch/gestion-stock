// =====================================================================
//  Fichier : Data/LocalDb.cs
//  Rôle    : Fiabilise SQL Server LocalDB (serveur de développement).
//            LocalDB s'arrête tout seul après quelques minutes sans connexion,
//            et son redémarrage automatique échoue parfois (erreur 575) quand
//            plusieurs programmes le relancent en même temps (Visual Studio,
//            le Concepteur, l'application…). Cette classe :
//              1. démarre l'instance explicitement avec sqllocaldb.exe ;
//              2. la répare si besoin (arrêt forcé puis redémarrage) ;
//              3. la garde active tant que l'application est ouverte.
//            Elle ne fait rien si l'application utilise un vrai SQL Server.
// =====================================================================

using System.Diagnostics;
using GestionStock.Config;

namespace GestionStock.Data;

/// <summary>Démarrage fiable et maintien en vie de l'instance LocalDB.</summary>
public static class LocalDb
{
    // Minuterie qui « touche » la base régulièrement pour empêcher l'arrêt automatique
    private static System.Threading.Timer? _maintien;

    /// <summary>Vrai si le serveur configuré est une instance LocalDB, ex. « (localdb)\MSSQLLocalDB ».</summary>
    public static bool EstLocalDb(string serveur) =>
        serveur.TrimStart().StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase);

    /// <summary>Nom de l'instance : « (localdb)\MSSQLLocalDB » → « MSSQLLocalDB ».</summary>
    private static string Instance(string serveur)
    {
        int i = serveur.IndexOf('\\');
        return i >= 0 ? serveur[(i + 1)..].Trim() : "MSSQLLocalDB";
    }

    /// <summary>
    /// Démarre l'instance LocalDB (sans effet si elle tourne déjà). En cas d'échec,
    /// tente une réparation : arrêt forcé puis nouveau démarrage.
    /// Renvoie un message d'erreur, ou null si tout va bien.
    /// </summary>
    public static async Task<string?> DemarrerAsync(string serveur)
    {
        if (!EstLocalDb(serveur)) return null;
        string instance = Instance(serveur);
        string? outil = TrouverSqlLocalDb();
        if (outil == null) return null;   // outil introuvable : on laisse SqlClient démarrer l'instance

        var (ok, sortie) = await ExecuterAsync(outil, $"start \"{instance}\"");
        if (ok) return null;

        // Réparation : un ancien processus est peut-être resté bloqué
        await ExecuterAsync(outil, $"stop \"{instance}\" -k");
        await Task.Delay(1500);
        (ok, sortie) = await ExecuterAsync(outil, $"start \"{instance}\"");
        return ok ? null : $"LocalDB n'a pas pu démarrer : {sortie.Trim()}";
    }

    /// <summary>
    /// Garde l'instance active pendant toute la session : une requête légère
    /// toutes les 2 minutes (LocalDB s'arrête après ~5 minutes sans activité).
    /// </summary>
    public static void MaintenirActif()
    {
        if (!EstLocalDb(ParametresConnexion.Courant.Serveur) || _maintien != null) return;
        _maintien = new System.Threading.Timer(_ =>
        {
            try { Db.Requete("SELECT 1"); }
            catch { /* sans importance : la prochaine action de l'utilisateur réessaiera */ }
        }, null, TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(2));
    }

    /// <summary>Arrête le maintien en vie (déconnexion).</summary>
    public static void ArreterMaintien()
    {
        _maintien?.Dispose();
        _maintien = null;
    }

    // Cherche SqlLocalDB.exe : d'abord dans le PATH, puis dans les dossiers d'installation de SQL Server
    private static string? TrouverSqlLocalDb()
    {
        foreach (string dossier in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                string chemin = Path.Combine(dossier.Trim(), "SqlLocalDB.exe");
                if (File.Exists(chemin)) return chemin;
            }
            catch { /* entrée du PATH invalide : on l'ignore */ }
        }
        string racine = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft SQL Server");
        if (!Directory.Exists(racine)) return null;
        return Directory.GetDirectories(racine)
            .OrderByDescending(d => d)   // version la plus récente d'abord (170, 160, 150…)
            .Select(d => Path.Combine(d, "Tools", "Binn", "SqlLocalDB.exe"))
            .FirstOrDefault(File.Exists);
    }

    // Lance sqllocaldb.exe sans fenêtre et attend la fin (45 s maximum).
    // IMPORTANT : pas de redirection de la sortie. « sqllocaldb start » lance sqlservr.exe,
    // qui hériterait des canaux redirigés : on attendrait alors la fin du serveur… pour toujours.
    private static async Task<(bool Ok, string Sortie)> ExecuterAsync(string outil, string arguments)
    {
        try
        {
            var psi = new ProcessStartInfo(outil, arguments)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            using var p = Process.Start(psi)!;
            using var delai = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            await p.WaitForExitAsync(delai.Token);
            return (p.ExitCode == 0, p.ExitCode == 0 ? "" : $"sqllocaldb {arguments} a échoué (code {p.ExitCode})");
        }
        catch (OperationCanceledException)
        {
            return (false, $"sqllocaldb {arguments} ne répond pas");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}
