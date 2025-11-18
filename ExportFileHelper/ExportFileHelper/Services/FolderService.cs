using ExportFileHelper.Logs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ExportFileHelper.Services
{
    internal class FolderService
    {
        public string SelectFolder()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Bitte ein Verzeichnis auswählen:";
                dialog.ShowNewFolderButton = true;

                if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    Logger.LogHelper.Info($"Verzeichnis ausgewählt: {dialog.SelectedPath}");
                    return dialog.SelectedPath;
                }
            }
            Logger.LogHelper.Info("FolderService.SelectFolder: Benutzer hat die auswahl abgebrochen.");
            return null;
        }

        public List<string> GetSubFolder(string rootFolder) 
        {
            List<string> allFolders = new List<string>();
            
            void Include(string currentFolder)
            {
                allFolders.Add(currentFolder);
                try
                {
                    foreach (var folder in Directory.GetDirectories(currentFolder))
                        Include(folder);
                }
                catch (Exception)
                {
                    Logger.LogHelper.Error($"Auf das folgende Verzeichnis konnte nicht zugegriffen werden: {currentFolder}");
                }       
            }

            Include(rootFolder);
                Logger.LogHelper.Worker($"GetSubFolders: {allFolders.Count} Vereichnisse konnte als Unterverzeichnis von {rootFolder} gefunden werden.");
                return allFolders;
        }

        public List<FileInfo> SearchFiles(string path, string search, bool includeSubFolder)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Logger.LogHelper.Info("GetFiles: Der angegebene Pfad konnte nicht genutzt werden.");
                return new List<FileInfo> ();
            }

            if (string.IsNullOrWhiteSpace(search))
            {
                Logger.LogHelper.Info("GetFiles: Suchbegriff muss eingegeben werden.");
                return new List<FileInfo> ();
            }

            List<string> folderSearch = includeSubFolder ? GetSubFolder(path) : new List<string> { path };

            List<FileInfo> files = new List<FileInfo>();
            foreach (var folder in folderSearch)
            {
                try
                {
                    DirectoryInfo dir = new DirectoryInfo(folder);
                    var found = dir.GetFiles($"*{search}*", SearchOption.TopDirectoryOnly);
                    files.AddRange(found);
                }
                catch (Exception)
                {
                    Logger.LogHelper.Error($"Fehler bei der Suche im Ordner: {folder}");
                }
            }

            Logger.LogHelper.Worker($"SearchFiles: {files.Count} Dateien konnte gefunden werden für '{search}'");
            return files;
        }
    }
}
