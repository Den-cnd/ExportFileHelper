using ExportFileHelper.Logs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ExportFileHelper.Services
{
    internal class MappingService
    {
        private readonly string MappingFile = "mapping.json";
        private Dictionary<string, string> _mapping;
        public Dictionary<string, string> Mapping => new Dictionary<string, string>(_mapping);

        public void Load(DatabaseService dbService)
        {
            try
            {
                if (File.Exists(MappingFile))
                {
                    string json = File.ReadAllText(MappingFile);
                    _mapping = JsonConvert.DeserializeObject<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
                    Logger.LogHelper.Info($"MappingService: {MappingFile} geladen.");
                }
                else
                {
                    _mapping = new Dictionary<string, string>();
                    Logger.LogHelper.Info($"MappingService: {MappingFile} konntenicht gefunden werden, daher wird eine neue Datei angelegt.");
                    Save();
                }

                var tables = dbService.GetInfo("Customer_ID");
                int added = 0;

                foreach (var table in tables)
                {
                    foreach (var col in dbService.GetInfo(table))
                    {
                        if (! _mapping.ContainsKey(col))
                        {
                            _mapping[col] = col;
                            added++;
                        }
                    }
                    Save();
                }
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, $"Fehler beim Laden des MappingFile: {MappingFile}");
                _mapping = new Dictionary<string, string>();
            }
        }

        public void Save()
        {
            try
            {
                string json = JsonConvert.SerializeObject(_mapping, Formatting.Indented);
                File.WriteAllText(MappingFile, json);
                Logger.LogHelper.Info($"MappingService: {MappingFile} gespeicherte ({_mapping.Count} Einträge).");
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, $"Fehler beim speichern des MappingFile: {MappingFile}");
            }
        }

        public void Update(string dbName, string archiveName)
        {
            if (string.IsNullOrWhiteSpace(dbName) || string.IsNullOrWhiteSpace(archiveName))
            {
                Logger.LogHelper.Error("Update abgebochen: Leere Eingabe");
                return;
            }

            _mapping[dbName] = archiveName;
            Save();
            Logger.LogHelper.Worker($"Mapping upgedated: {dbName} -> {archiveName}");
        }

        public void Show(DatabaseService dbService, DataGridView grid)
        {
            try
            {
                var result = new List<(string dbName, string archiveName, string tableName)>();
                var ColumnID = dbService.GetInfo("Customer_ID");
                var allColumns = dbService.GetInfo();
                
                foreach (var table in ColumnID)
                {
                    var tableColumns = allColumns
                        .Where(c => c.StartsWith(table + "."))
                        .ToList();

                    foreach (var column in tableColumns)
                    {
                        string colName = column.Split('.')[1];
                        string mapped = _mapping.ContainsKey(column) ? _mapping[column] : column;
                        result.Add((column, mapped, table));
                    }
                }

                grid.Columns.Clear();
                grid.Rows.Clear();
                grid.AutoGenerateColumns = false;
                grid.AllowUserToAddRows = false;
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Datenbankname",
                    Name = "dbColumn",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Archivname",
                    Name = "archiveName",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Aus Tabelle",
                    Name = "tablenName",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                });

                foreach (var (dbCol, archive, table) in result)
                    grid.Rows.Add(dbCol, archive, table);

                grid.ClearSelection();
                Logger.LogHelper.Info($"Show: {result.Count} werden angezeigt aus {grid.Name} Tabelle.");
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, "Es konnten keine Einträge in das Grid geaden werden.");
            }
        }
    }
}
