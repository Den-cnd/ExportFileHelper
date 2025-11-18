using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using ExportFileHelper.Logs;
using System.Data;

namespace ExportFileHelper.Services
{
    public static class ExportService
    {
        internal static void Export( DatabaseService dbService, MappingService mappingService,
            string sourceFolder, string exportFolder, string nameTemplate, string backupFolder,
            bool includeSubFolder, bool exportJson, bool exportXml, bool exportSid2, bool exportSid3)
        {
            try
            {
                Logger.LogHelper.Info($"Starte den Tabellen Export aus: '{sourceFolder}'");

                if (dbService == null) throw new ArgumentNullException(nameof(dbService));
                if (mappingService == null) throw new ArgumentNullException(nameof(mappingService));
                if (string.IsNullOrWhiteSpace(sourceFolder) || !Directory.Exists(sourceFolder)) throw new Exception("Starverzeichnis existiert nicht.");
                if (string.IsNullOrWhiteSpace(exportFolder) || !Directory.Exists(exportFolder)) throw new Exception("Exportverzeichnis existiert nicht.");

                mappingService.Load(dbService);
                var mergedData = new Dictionary<string, Dictionary<string, object>>();
                var tables = dbService.GetInfo("Customer_ID");
                
                foreach ( var table in tables )
                {
                    DataTable dt = dbService.GetInfoTable(table);
                    var columns = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

                    foreach (DataRow row in dt.Rows)
                    {
                        string customerID = row["Customer_ID"].ToString();
                        if (string.IsNullOrWhiteSpace(customerID)) continue;

                        if (!mergedData.ContainsKey(customerID))
                            mergedData[customerID] = new Dictionary<string, object>();

                        foreach (var col in columns)
                        {
                            string fullColumnName = $"{table}.{col}";
                            string mappedName = mappingService.Mapping.ContainsKey(fullColumnName) ? mappingService.Mapping[fullColumnName] : col;
                            mergedData[customerID][mappedName] = row[col];
                        }
                    }
                }
                Logger.LogHelper.Info($"MergedData: {mergedData.Count} Customer_IDs.");
                var searchOption = includeSubFolder ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                var allFiles = Directory.GetFiles(sourceFolder, "*.*", searchOption).Select(f => new FileInfo(f)).ToList();
                Logger.LogHelper.Info($"Gefundene Dateien: {allFiles.Count}");

                var allColumns = mergedData.Values.SelectMany(d => d.Keys).Distinct().ToList();
                DataTable exportTable = new DataTable("Export");
                exportTable.Columns.Add("File Name");
                exportTable.Columns.Add("File Path");
                exportTable.Columns.Add("Creation Date");

                foreach (var col in allColumns)
                {
                    if (!exportTable.Columns.Contains(col))
                        exportTable.Columns.Add(col);
                }

                foreach (var file in allFiles)
                {
                    string customerID = getIDFromFile(file, mergedData);
                    if (string.IsNullOrWhiteSpace(customerID)) continue;

                    var rowData = mergedData[customerID];
                    DataRow newRow = exportTable.NewRow();

                    foreach (var kvp in rowData)
                    {
                        newRow[kvp.Key] = kvp.Value ?? DBNull.Value;
                    }

                    newRow["File Name"] = file.Name;
                    newRow["File Path"] = file.FullName;
                    newRow["Creation Date"] = file.CreationTime.ToString("dd.MM.yyyy");

                    exportTable.Rows.Add(newRow);

                    if (!string.IsNullOrWhiteSpace(backupFolder))
                    {
                        if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);
                        string destFile = Path.Combine(backupFolder, file.Name);
                        int counter = 1;
                        while (File.Exists(destFile))
                        {
                            destFile = Path.Combine(backupFolder, $"{Path.GetFileNameWithoutExtension(file.Name)}_{counter}{file.Extension}");
                            counter++;
                        }
                        file.MoveTo(destFile);
                    }
                }
                Logger.LogHelper.Info($"Export Erfolgreich: {exportTable.Rows.Count} Reihen wurden verarbeitet.");
                if (exportTable.Rows.Count == 0) return;

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string baseFileName = Path.Combine(exportFolder, nameTemplate.Equals("Datum", StringComparison.OrdinalIgnoreCase) ? timestamp : nameTemplate.Replace(" ", "_"));
                
                if (exportJson)
                {
                    string jsonFile = baseFileName + ".json";

                    var rows = exportTable.AsEnumerable()
                        .Select(r => exportTable.Columns.Cast<DataColumn>()
                            .ToDictionary(
                                c => c.ColumnName,
                                c => r.IsNull(c) ? null : r[c]
                            ))
                        .ToList();
                    string json = JsonConvert.SerializeObject(exportTable, Formatting.Indented);
                    File.WriteAllText(jsonFile, json);
                    Logger.LogHelper.Info($"JSON exportiert: {jsonFile}");
                }
                if (exportXml)
                {
                    string xmlFile = baseFileName + ".xml";
                    exportTable.WriteXml(xmlFile, System.Data.XmlWriteMode.WriteSchema);
                    Logger.LogHelper.Info($"XML exportiert: {xmlFile}");
                }
                if (exportSid2)
                {
                    string sid2File = baseFileName + ".sid2";
                    string sid2Content = ConverttoSid(exportTable, 2);
                    File.WriteAllText(sid2File, sid2Content);
                    Logger.LogHelper.Info($"Sid2 exportiert: {sid2File}");
                }
                if (exportSid3)
                {
                    string sid3File = baseFileName + ".sid3";
                    string sid3Content = ConverttoSid(exportTable, 3);
                    File.WriteAllText(sid3File, sid3Content);
                    Logger.LogHelper.Info($"Sid3 exportiert: {sid3File}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, "Export konnte nicht abgeschlossen werden!");
                throw;
            }
        }
        private static string getIDFromFile(FileInfo file, Dictionary<string, Dictionary<string, object>> mergedData)
        {
            string fileName = Path.GetFileNameWithoutExtension(file.Name);
            var match = mergedData.Keys.FirstOrDefault(cid => fileName.Contains(cid));
            if (!string.IsNullOrEmpty(match)) return match;
            
            if (file.Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using (var pdfReader = new PdfReader(file.FullName))
                    using (var pdfDoc = new PdfDocument(pdfReader))
                    {
                        var text = string.Join("\n",
                            Enumerable.Range(1, pdfDoc.GetNumberOfPages())
                            .Select(p => PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(p))));
                        match = mergedData.Keys.FirstOrDefault(cid => text.IndexOf(cid, StringComparison.OrdinalIgnoreCase) >= 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Error(ex, $"Fehler, PDF konnte nicht gelesen werden: {file.FullName}");
                    return null;
                }
                if (!string.IsNullOrEmpty (match)) return match;
            }
            Logger.LogHelper.Info($"Datei '{file.Name}' hatte keine übereinstimmung mit einer Customer_ID.");
            return null;
        }
        private static string ConverttoSid(DataTable dt, int version)
        {
            var sidLines = new List<string> { $"#SID_VERSION:{version}" };
            string pathColumnName = version == 3 ? "Bi:2001" : "2001";
            string EscapeValue(string value) => $"^{(value?.Replace("^", "^^") ?? "")}^";

            bool firstEntry = true;

            foreach (DataRow row in dt.Rows)
            {
                var values = new List<string>();
                if (firstEntry)
                {
                    var mappedColumns = dt.Columns.Cast<DataColumn>()
                        .Where(c => c.ColumnName != "File Name" && c.ColumnName != "File Path" && c.ColumnName != "Creation Date")
                        .Select(c => c.ColumnName)
                        .ToList();

                    sidLines.Add(string.Join(",", new[] { pathColumnName }.Concat(mappedColumns)));
                    firstEntry = false;
                }

                values.AddRange(dt.Columns.Cast<DataColumn>()
                    .Where(c => c.ColumnName != "File Name" && c.ColumnName != "File Path" && c.ColumnName != "Creation Date")
                    .Select(c => EscapeValue(row[c.ColumnName]?.ToString().Trim())));

                string line = EscapeValue(row["File Path"].ToString()) + "," + string.Join(",", values);
                sidLines.Add(line);
            }

            return string.Join("\n", sidLines);
        }
    }
}
