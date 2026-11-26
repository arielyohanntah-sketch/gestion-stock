using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace sln_prj_gest_stock
{
    /// <summary>
    /// Gestionnaire centralisé des accès à la base de données SQL Server LocalDB.
    /// </summary>
    public static class DatabaseHelper
    {
        // Chaîne de connexion par défaut à l'instance MSSQLLocalDB
        public static string ConnectionString { get; set; } =
            @"Server=(localdb)\MSSQLLocalDB;Database=gestion_stock;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Obtient une nouvelle connexion ouverte à la base de données.
        /// </summary>
        public static SqlConnection GetOpenConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Teste la connexion et retourne true si elle fonctionne, avec message d'erreur si échec.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                conn.Open();
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Exécute une requête SELECT ou vue et retourne un DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetOpenConnection();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        /// <summary>
        /// Exécute une commande INSERT, UPDATE ou DELETE en SQL direct.
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetOpenConnection();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Exécute une requête scalaire (COUNT, SUM, etc.).
        /// </summary>
        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetOpenConnection();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteScalar();
        }

        /// <summary>
        /// Exécute une procédure stockée retournant des données (SELECT).
        /// </summary>
        public static DataTable ExecuteStoredProcedure(string procedureName, SqlParameter[]? parameters = null)
        {
            using var conn = GetOpenConnection();
            using var cmd = new SqlCommand(procedureName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        /// <summary>
        /// Exécute une procédure stockée effectuant une action (INSERT, UPDATE, DELETE).
        /// </summary>
        public static int ExecuteStoredProcedureNonQuery(string procedureName, SqlParameter[]? parameters = null)
        {
            using var conn = GetOpenConnection();
            using var cmd = new SqlCommand(procedureName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            return cmd.ExecuteNonQuery();
        }
    }
}
