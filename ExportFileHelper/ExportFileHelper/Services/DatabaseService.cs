using ExportFileHelper.Logs;
using ExportFileHelper.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace ExportFileHelper.Services
{
    public class DatabaseService
    {
        private readonly ConfigurationData _config;
        public DatabaseService(ConfigurationData config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public string GetConnectionString()
        {
            return $"Server={_config.ServerName},{_config.Port};" +
                $"Database={_config.DatabaseName};" +
                $"User ID={_config.UserName};" +
                $"Password={_config.Password};" +
                $"Trusted_Connection=False;" +
                $"Encrypt=False;" +
                $"Connect Timeout=5;";
        }

        public SqlConnection OpenConnection()
        {
            try
            {
                var conn = new SqlConnection(GetConnectionString());
                conn.Open();

                Logger.LogHelper.Info($"Datenbankverbindung erfolgreich hergestellt, '{_config.ServerName}\\{_config.DatabaseName}'.");
                return conn;
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, "FDatenbankverbindung konnte nicht hergestellt werden.");
                throw;
            }
        }

        public DataTable Search(string search, string tableName = null)
        {
            var result = new DataTable();
            if (string.IsNullOrWhiteSpace(search))
            {
                Logger.LogHelper.Info("DatabaseService.Search: Kein erlaubter Suchbegriff.");
                return result;
            }
            
            if (string.IsNullOrWhiteSpace(tableName))
                tableName = _config.TableName;

            try
            {
                using (var conn = OpenConnection())
                {
                    var columns = GetInfo()
                        .Where(c => c.Split('.')[0].Equals(tableName, StringComparison.OrdinalIgnoreCase))
                        .Select(c => c.Split('.')[1])
                        .ToList();
                    
                    if (columns.Count == 0)
                    {
                        Logger.LogHelper.Info($"Search: Keine Spaten in Tabelle '{tableName}' konnten gefunden werden.");
                        return result;
                    }

                    var conditions = columns.Select(c => $"[{c}] LIKE @search").ToList();
                    string query = $"SELECT * FROM [{tableName}] WHERE {string.Join(" OR ", conditions)}";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", $"%{search}%");
                        using (var adapter = new SqlDataAdapter(cmd))
                            adapter.Fill(result);
                    }
                }
                Logger.LogHelper.Info($"DatabaseService.Search: {result.Rows.Count} found in table '{tableName}' for '{search}'.");    
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, $"Suche für '{search}' fehlgeschlagen in '{tableName}'.");
                throw;
            }
            return result;
        }
        public DataTable Query(string sqlquery)
        {
            var result = new DataTable();

            if (string.IsNullOrWhiteSpace(sqlquery))
                throw new ArgumentException("SQL-Query darf nicht leer sein.", nameof(sqlquery));
            sqlquery = sqlquery.Trim();
            if (!sqlquery.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Auschließlich SELECT-querys dürfen genutzt werden.");
            try
            {
                using (var conn = OpenConnection())
                using (var cmd = new SqlCommand(sqlquery, conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(result);
                }
                Logger.LogHelper.Info($"Query erfolgreich durchgeführt: {sqlquery} ({result.Rows.Count} Spalten).");
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, $"Query konnte nicht gefunden werden: {sqlquery}");
            }
            return result;
        }

        public DataTable GetInfoTable(string tableName)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = OpenConnection())
                using (var cmd = new SqlCommand($"SELECT * FROM [{tableName}]", conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, $"Fehler beim Laden der Daten von Tabelle {tableName}");
                throw;
            }
            return dt;
        }

        public List<string> GetInfo(string columnName = null)
        {
            var result = new List<string>();
            try
            {
                using (var conn = OpenConnection())
                {
                    string query = columnName == null
                        ? @"SELECT TABLE_NAME + '.' + COLUMN_NAME AS FullName
                           FROM INFORMATION_SCHEMA.COLUMNS
                           ORDER BY TABLE_NAME, ORDINAL_POSITION"
                        : @"SELECT TABLE_NAME
                           FROM INFORMATION_SCHEMA.COLUMNS
                           WHERE COLUMN_NAME = @columnName
                           ORDER BY TABLE_NAME";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        if (columnName != null)
                            cmd.Parameters.AddWithValue("@columnName", columnName);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                result.Add(reader.GetString(0));
                        }
                    }
                }
                if (columnName == null)
                    Logger.LogHelper.Info($"GetInfo: {result.Count} Spalten sind geladen.");
                else
                    Logger.LogHelper.Info($"GetInfo: {result.Count} Tabellen mit der Spalte '{columnName}' gefunden.");
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, "Fehler beim Laden der Spalteninformationen.");
                throw;
            }
            return result;
        }

    }
}
