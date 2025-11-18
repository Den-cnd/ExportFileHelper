using ExportFileHelper.Logs;
using ExportFileHelper.Utils;
using ExportFileHelper.Services;
using System;
using System.IO;
using System.Windows.Forms;

namespace ExportFileHelper
{
    internal static class Program
    {
        /// <summary>
        /// Der Haupteinstiegspunkt für die Anwendung.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            string logDir = Path.Combine(AppContext.BaseDirectory, "LogFiles");
            Directory.CreateDirectory(logDir);

            Logger.Initialize(
                Path.Combine(logDir, "app.log"),
                Path.Combine(logDir, "worker.log"),
                Path.Combine(logDir, "error.log")
                );

            Logger.LogHelper.Info($"Logs werden am folgenden Ort gespeichert: {logDir}");

            if (args.Length > 0 && args[0].Equals("automate", StringComparison.OrdinalIgnoreCase))
            {
                RunAutomatedExport();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ExportFileHelper());
        }

        private static void RunAutomatedExport()
        {
            try
            {
                Logger.LogHelper.Info("Starte automatischen Export.");

                var config = ConfigurationData.Load();
                var databaseService = new DatabaseService(config);
                var mappingService = new MappingService();

                ExportService.Export(databaseService, mappingService, config.Path, config.ExportFolder, config.ExportFileName,
                    config.BackupFolder, config.IncludeSubFolder, config.ExportJSON, config.ExportXML,
                    config.ExportSID2, config.ExportSID3);

                Logger.LogHelper.Info("Automatischer Export abgeschlossen.");
                Console.WriteLine("Automatischer Export abgeschlossen.");
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, "Fehler beim automatischen Export.");
                Console.WriteLine("Error: " + ex.Message);
                Environment.Exit(1);
            }
        }
    }
}
