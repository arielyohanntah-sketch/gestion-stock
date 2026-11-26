// =====================================================================
//  Fichier : Data/Db.cs
//  Rôle    : Accès centralisé à SQL Server.
//            Toutes les écritures passent par des procédures stockées ; les lectures
//            se font sur des vues. Les paramètres sont toujours typés (pas d'injection SQL).
// =====================================================================

using System.Data;
using GestionStock.Config;
using Microsoft.Data.SqlClient;

namespace GestionStock.Data;

/// <summary>
/// Accès centralisé à SQL Server. Toutes les écritures passent par des
/// procédures stockées ; les paramètres vides sont envoyés en NULL.
/// </summary>
public static class Db
{
    // Chaîne relue à chaque appel : un changement dans « Paramètres de connexion » s'applique tout de suite.
    private static string Chaine => ParametresConnexion.Courant.ChaineConnexion();

    /// <summary>
    /// Crée un paramètre ; une chaîne vide ou null devient DBNull (NULL en base),
    /// les autres chaînes sont débarrassées de leurs espaces en début/fin.
    /// Attention : ne pas l'utiliser pour un mot de passe (les espaces y comptent).
    /// </summary>
    public static SqlParameter P(string nom, object? valeur)
    {
        object v = valeur switch
        {
            null => DBNull.Value,
            string s when string.IsNullOrWhiteSpace(s) => DBNull.Value,
            string s => s.Trim(),
            _ => valeur
        };
        return new SqlParameter(nom, v);
    }

    /// <summary>Paramètre de sortie (OUTPUT) : récupère par ex. l'identifiant créé par usp_entree_creer.</summary>
    public static SqlParameter Sortie(string nom, SqlDbType type) =>
        new(nom, type) { Direction = ParameterDirection.Output };

    // Prépare une commande avec ses paramètres (délai max d'exécution : 30 s)
    private static SqlCommand Commande(SqlConnection cn, string texte, CommandType type, SqlParameter[] p)
    {
        var cmd = new SqlCommand(texte, cn) { CommandType = type, CommandTimeout = 30 };
        cmd.Parameters.AddRange(p);
        return cmd;
    }

    // Chaque méthode ouvre puis referme sa connexion (« using ») : SqlClient garde les
    // connexions physiques dans un pool, donc c'est rapide et il n'y a jamais de fuite.

    /// <summary>Exécute une procédure qui renvoie des lignes.</summary>
    public static DataTable Procedure(string nom, params SqlParameter[] p)
    {
        using var cn = new SqlConnection(Chaine);
        cn.Open();
        using var cmd = Commande(cn, nom, CommandType.StoredProcedure, p);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>Exécute une procédure d'action (INSERT / UPDATE / DELETE).</summary>
    public static void Action(string nom, params SqlParameter[] p)
    {
        using var cn = new SqlConnection(Chaine);
        cn.Open();
        using var cmd = Commande(cn, nom, CommandType.StoredProcedure, p);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Lecture d'une vue (SELECT uniquement).</summary>
    public static DataTable Requete(string sql, params SqlParameter[] p)
    {
        using var cn = new SqlConnection(Chaine);
        cn.Open();
        using var cmd = Commande(cn, sql, CommandType.Text, p);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>Exécute un traitement en arrière-plan (l'interface reste fluide).</summary>
    public static Task<T> EnFond<T>(Func<T> traitement) => Task.Run(traitement);

    /// <summary>Teste une chaîne de connexion et renvoie le nom/version du serveur.</summary>
    public static async Task<(bool Ok, string Message)> TesterAsync(string chaine, int tentative = 1)
    {
        bool ouverte = false;   // distingue « serveur injoignable » de « base incomplète »
        try
        {
            var b = new SqlConnectionStringBuilder(chaine) { ConnectTimeout = 20 };
            await using var cn = new SqlConnection(b.ConnectionString);
            await cn.OpenAsync();
            ouverte = true;
            await using var cmd = new SqlCommand(
                "SELECT CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(50)), " +
                "OBJECT_ID('dbo.usp_connexion')", cn);
            await using var r = await cmd.ExecuteReaderAsync();
            await r.ReadAsync();
            string version = r.GetString(0);
            if (r.IsDBNull(1))
                return (false, "Base trouvée, mais les scripts n'ont pas été installés (procédure usp_connexion absente).");
            return (true, $"SQL Server {version}");
        }
        catch (SqlException) when (!ouverte && tentative < 3 && ParametresConnexion.Courant.Serveur.Contains("localdb", StringComparison.OrdinalIgnoreCase))
        {
            // LocalDB s'arrête tout seul après quelques minutes d'inactivité et met
            // parfois plus de 10 s à redémarrer : on patiente puis on réessaie
            await Task.Delay(2500);
            return await TesterAsync(chaine, tentative + 1);
        }
        catch (Exception ex)
        {
            return (false, ErreurSql.Message(ex));
        }
    }
}
