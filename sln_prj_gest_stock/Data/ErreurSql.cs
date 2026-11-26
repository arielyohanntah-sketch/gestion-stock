// =====================================================================
//  Fichier : Data/ErreurSql.cs
//  Rôle    : Traduction des erreurs SQL Server en messages compréhensibles
//            pour l'utilisateur (doublons, contraintes, serveur injoignable…).
// =====================================================================

using Microsoft.Data.SqlClient;

namespace GestionStock.Data;

/// <summary>Traduit les erreurs SQL Server en messages compréhensibles.</summary>
public static class ErreurSql
{
    // Renvoie un message clair à partir d'une exception (SQL ou autre).
    public static string Message(Exception ex)
    {
        if (ex is AggregateException ag && ag.InnerException != null) ex = ag.InnerException;
        if (ex is not SqlException se) return ex.Message;

        // Erreurs métier levées par nos procédures et triggers (THROW 5000x)
        if (se.Number >= 50000) return se.Message;

        // LocalDB qui n'arrive pas à démarrer (processus sqlservr resté bloqué, démarrage en cours…)
        if (EstErreurLocalDb(se))
            return "Le serveur LocalDB n'a pas pu démarrer. Fermez l'application, puis dans PowerShell tapez " +
                   "« sqllocaldb stop MSSQLLocalDB -k » et « sqllocaldb start MSSQLLocalDB » (ou redémarrez le PC).";

        return se.Number switch
        {
            2627 or 2601 => "Cet enregistrement existe déjà : une valeur qui doit être unique est déjà utilisée.",
            547 when se.Message.Contains("CHECK", StringComparison.OrdinalIgnoreCase) =>
                "Une valeur saisie ne respecte pas les règles de la base (quantité négative, format d'e-mail, quantité sortie supérieure à la demande…).",
            547 => "Opération impossible : cet élément est lié à d'autres données.",
            8152 or 2628 => "Un texte saisi est trop long.",
            4060 => "La base de données est introuvable sur ce serveur. Vérifiez son nom ou installez-la (dossier database).",
            18456 => "Connexion refusée par SQL Server : identifiant ou mot de passe SQL incorrect.",
            -2 => "Le serveur met trop de temps à répondre (délai dépassé).",
            2 or 53 or -1 or 26 or 40 or -1983577832 =>
                "Impossible de joindre le serveur SQL Server. Vérifiez qu'il est démarré et que son nom est correct.",
            _ => se.Message
        };
    }

    /// <summary>Vrai si l'erreur vient du démarrage de l'instance LocalDB (erreur réseau 50).</summary>
    public static bool EstErreurLocalDb(Exception ex) =>
        ex is SqlException se &&
        (se.Message.Contains("Local Database Runtime", StringComparison.OrdinalIgnoreCase) ||
         se.Message.Contains("LocalDB instance", StringComparison.OrdinalIgnoreCase));
}
