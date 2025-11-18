using ExportFileHelper.Services;
using ExportFileHelper.Utils;
using ExportFileHelper.Logs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace ExportFileHelper
{
    public partial class ExportFileHelper : Form
    {
        private readonly FolderService _folderService;
        private DatabaseService _databaseService;
        private MappingService _mappingService;
        private ConfigurationData _config;


        public ExportFileHelper()
        {
            InitializeComponent();

            _folderService = new FolderService();
            _config = ConfigurationData.Load();
            _databaseService = new DatabaseService(_config);
            _mappingService = new MappingService();

            LoadConfig();
            gridMappingSetup();

            cboxSubFolder.CheckedChanged += (s, e) => SaveCheckboxSetting(cboxSubFolder.Checked, v => _config.IncludeSubFolder = v, "IncludeSubfolders");
            cboxInvoice.CheckedChanged += (s, e) => SaveCheckboxSetting(cboxInvoice.Checked, v => _config.FilterInvoiceNumber = v, "FilterInvoiceNumber");

            txbPath.Text = _config.Path;
            txbEFolderPath.Text = _config.ExportFolder;
            txbEBackupFolderPath.Text = _config.BackupFolder;
        }

        private void wLogging(Action action, string errorMessage)
        {
            try { action(); }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, errorMessage);
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveCheckboxSetting(bool value, Action<bool> setter, string name)
        {
            try
            {
                setter(value);
                _config.Save();
                Logger.LogHelper.Info($"{name} gesetzt auf {value}");
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, $"Fehler beim speichern von {name}");
            }
        }

        private string SelectFolderDialog(string description)
        {
            try
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                {
                    dialog.Description = description;
                    dialog.ShowNewFolderButton = true;

                    if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                    {
                        Logger.LogHelper.Info($"Ordner: {dialog.SelectedPath}");
                        return dialog.SelectedPath;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Error(ex, "Fehler beim öffnen des Folderdialog");
            }
            Logger.LogHelper.Info("Folderdialog abgebrochen oder kein gültiger Pfad.");
            return null;
        }

        private void SelectFolder(string description, Action<string> saveAction, string logName, TextBox textBox = null)
        {
            string folder = SelectFolderDialog(description);
            if (!string.IsNullOrEmpty(folder))
            {
                saveAction(folder);
                _config.Save();

                if (textBox != null)
                    textBox.Text = folder;
                Logger.LogHelper.Info($"{logName} gesetzt: {folder}");
                MessageBox.Show($"{logName} gesetzt:\n{folder}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Logger.LogHelper.Info($"{logName}-abgebrochen.");
            }
        }

        private void LoadConfig()
        {
                txbServer.Text = _config.ServerName;
                txbUser.Text = _config.UserName;
                txbPassword.Text = _config.Password;
                txbPort.Text = _config.Port.ToString();
                txbDBName.Text = _config.DatabaseName;
                txbTable.Text = _config.TableName;
                txbEName.Text = _config.ExportFileName;

                cboxSubFolder.Checked = _config.IncludeSubFolder;
                cboxInvoice.Checked = _config.FilterInvoiceNumber;
                cboxJSON.Checked = _config.ExportJSON;
                cboxXML.Checked = _config.ExportXML;
                cboxSID2.Checked = _config.ExportSID2;
                cboxSID3.Checked = _config.ExportSID3;
        }

        private void gridFolderSearchSetup(IEnumerable<FileInfo> files)
        {
            var dataSource = files.Select(f  => new
            {
                Dateiname = f.Name,
                Rechnungsnummer = RegExHelper.GetInvoiceNumber(f.Name),
                Dateipfad = f.FullName,
                Erstellungsdatum = f.CreationTime
            })
            .OrderBy(x => x.Rechnungsnummer)
            .ToList();

            gridFolderSearch.DataSource = dataSource;
            Logger.LogHelper.Info("gridFolderSearchSetup erfolgreich.");
        }

        private void gridMappingSetup()
        {
            gridMapping.ColumnCount = 2;
            gridMapping.Columns[0].Name = "Database";
            gridMapping.Columns[1].Name = "Archivename";
            gridMapping.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridMapping.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        
        private void UpdateDatabaseConfig()
        {
            wLogging(() =>
            {
                _config.ServerName = txbServer.Text.Trim();
                _config.UserName = txbUser.Text.Trim();
                _config.Password = txbPassword.Text;
                _config.Port = int.TryParse(txbPort.Text.Trim(), out int port) ? port : 1433;
                _config.DatabaseName = txbDBName.Text.Trim();
                _config.TableName = txbTable.Text.Trim();
                _config.Save();
                Logger.LogHelper.Info("Datenbank Konfiguration erfolgreich aktualisiert.");
            }, "Fehler beim aktualisieren der Datenbank Konfiguration.");
        }

        private List<FileInfo> GetFilesFromFolder()
        {
            SearchOption searchOption = _config.IncludeSubFolder ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            if (_config.FilterInvoiceNumber)
            {
                return Directory.GetFiles(_config.Path, "*.*", searchOption).Select(f => new FileInfo(f)).ToList();
            }
            else
            {
                string searchTerm = txbFolderSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    MessageBox.Show("Bitte einen Suchbegriff eingeben.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Logger.LogHelper.Info("FolderSearch: Bitte einen Suchbegriff eingeben.");
                    return new List<FileInfo>();
                }
                return Directory.GetFiles(_config.Path, "*" + searchTerm + "*", searchOption).Select(f => new FileInfo(f)).ToList();
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            wLogging(() =>
            {
                string selectedFolder = _folderService.SelectFolder();
                if (string.IsNullOrEmpty(selectedFolder))
                {
                    Logger.LogHelper.Info("Verzeichnisauswahl abgebrochen.");
                    return;
                }
                _config.Path = selectedFolder;
                _config.Save();
                txbPath.Text = selectedFolder;

                var folders = _config.IncludeSubFolder
                    ? _folderService.GetSubFolder(_config.Path)
                    : new List<string> { _config.Path };

                Logger.LogHelper.Worker($"Verzeichnis: {folders.Count}");
                MessageBox.Show($"Gefundenes Verzeichnis: \n{string.Join("\n", folders)}", "Folder information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, "Fehler bei der Auswahl oder dem Speichern des Verzeichnisses.");
        }

        private void btnFolderSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_config.Path) || !Directory.Exists(_config.Path))
            {
                MessageBox.Show("Bitte einen gültigen Verzeichnispfad eingeben.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Logger.LogHelper.Info("FolderSearch: Kein gültiger Verzeichnispfad ausgewählt.");
                return;
            }
            wLogging(() =>
            {
                _config.IncludeSubFolder = cboxSubFolder.Checked;
                _config.FilterInvoiceNumber = cboxInvoice.Checked;
                _config.Save();
                Logger.LogHelper.Info($"FolderSearch: Saved Checkbox (IncludeSubFolder={_config.IncludeSubFolder}, FilterInvoiceNumber={_config.FilterInvoiceNumber}).");

                var foundFiles = GetFilesFromFolder();
                Logger.LogHelper.Worker($"FolderSearch: {foundFiles.Count} Data found.");

                gridFolderSearchSetup(foundFiles);
            }, "Error with Foldersearch.");
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            wLogging(() =>
            {
                UpdateDatabaseConfig();
                try
                {
                    using (var conn = _databaseService.OpenConnection())
                    {
                        string message = "Verbindung mit der Datenbank erfolgreich hergestellt.";
                        Logger.LogHelper.Info($"Verbindung mit der Datenbank erfolgreich hergestellt.{message}");
                        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _mappingService.Load(_databaseService);
                        _mappingService.Show(_databaseService, gridMapping);
                    }
                }
               catch (Exception ex)
                {
                    string message = ex.Message;
                    Logger.LogHelper.Error($"Keine Verbindung zur Datenbank: {message}");
                    MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, "Fehler beim Laden des Mappings oder der Verbindungsherstellung.");
        }

        private void btnDBSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txbSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                Logger.LogHelper.Info("Suche abgebrochen: Kein gültiger Suchbegriff eingegeben.");
                MessageBox.Show("Bitte geben Sie einen Suchbegriff ein.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            wLogging(() =>
            {
                UpdateDatabaseConfig();
                var result = _databaseService.Search(searchTerm);
                gridDBSearch.DataSource = result;
                Logger.LogHelper.Info($"Suche: '{searchTerm}', {result.Rows.Count}");
            }, $"Fehler bei der Suche nach '{searchTerm}'.");
        }

        private void btnSQLSearch_Click(object sender, EventArgs e)
        {
            string sql = txbSQLSearch.Text.Trim();
            if (string.IsNullOrEmpty(sql))
            {
                MessageBox.Show("Bitte einen SQL-Befehl eingeben.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Logger.LogHelper.Info($"Kein gültiger SQL Befehl eingegeben.");
                return;
            }

            wLogging(() =>
            {
                var result = _databaseService.Query(sql);
                gridDBSearch.DataSource = result;
                Logger.LogHelper.Info($"CustomQuery Erfolgreich: {sql}");
                Logger.LogHelper.Worker($"CustomQuery: {result.Rows.Count} gefunden.");
            }, $"Fehler: {sql}");
        }

        private void btnMapping_Click (object sender, EventArgs e)
        {
            wLogging(() =>
            {
                if (gridMapping.SelectedRows.Count == 0) throw new Exception("Keine Reihe ausgewählt.");
                string archiveName = txbMapping.Text.Trim();
                if (string.IsNullOrEmpty(archiveName)) throw new Exception("Kein gültiger Archivname eingegeben.");

                foreach (DataGridViewRow row in gridMapping.SelectedRows)
                {
                    string databaseColumn = row.Cells[0].Value.ToString();
                    row.Cells[1].Value = archiveName;
                    _mappingService.Update(databaseColumn, archiveName);
                    Logger.LogHelper.Worker($"Mapping aktualisiert: {databaseColumn} -> {archiveName}");
                }

                Logger.LogHelper.Info($"Mapping...");
            }, "Fehler beim speichern.");
        }

        private void btnEName_Click(object sender, EventArgs e)
        {
            wLogging(() =>
            {
                string prefix = txbEName.Text.Trim();
                if (string.IsNullOrEmpty(prefix)) throw new Exception("Namen der Exportdatei gesetzt.");

                _config.ExportFileName = prefix;
                _config.Save();
                Logger.LogHelper.Info($"Namen der Exportdatei gesetzt {prefix}");
                MessageBox.Show($"Exportname erfolgreich geändert: {prefix}","Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, "Error");
        }

        private void btnEFormat_Click(object sender, EventArgs e)
        {
            wLogging(() =>
            {
                _config.ExportJSON = cboxJSON.Checked;
                _config.ExportXML = cboxXML.Checked;
                _config.ExportSID2 = cboxSID2.Checked;
                _config.ExportSID3 = cboxSID3.Checked;
                _config.Save();

                Logger.LogHelper.Info($"Exportformat gesetzt: JSON={_config.ExportJSON}, XML={_config.ExportXML}, SID2={_config.ExportSID2}, SID3={_config.ExportSID3}");
                MessageBox.Show($"Exportformat erfolgreich gesetzt.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }, "Fehler beim setzen des Exportformates.");
        }

        private void btnEFolder_Click(object sender, EventArgs e)
        {
            SelectFolder("Select Exportfolder",
                f => _config.ExportFolder = f,
                "ExportFolder", txbEFolderPath);
        }
        
        private void btnEBackupFolder_Click(object sender, EventArgs e)
        {
            SelectFolder("Select Backupfolder",
                f => _config.BackupFolder = f,
                "BackupFolder", txbEBackupFolderPath);
            
        }
        
        private void btnConfiguration_Click(object sender, EventArgs e)
        {
            string summary =
                $"Path: {_config.Path}\n" +
                $"IncludeSubfolder: {_config.IncludeSubFolder}\n" +
                $"Extract InvoiceNumber: {_config.FilterInvoiceNumber}\n" +
                $"ExportFileName: {_config.ExportFileName}\n" +
                $"Exportformat:\nJSON: {_config.ExportJSON}\nXML: {_config.ExportXML}\nSID2: {_config.ExportSID2}\nSID3: {_config.ExportSID3}\n\n" +
                $"ExportFolder: {_config.ExportFolder}\nBackupFolder: {_config.BackupFolder}\n\n" +
                $"Database: {_config.DatabaseName}\nTable: {_config.TableName}\nServer: {_config.ServerName}\nUser: {_config.UserName}";
            MessageBox.Show(summary, "Configuration", MessageBoxButtons.OK);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            wLogging(() =>
            {
                if (string.IsNullOrEmpty(_config.Path) || !Directory.Exists(_config.Path)) throw new Exception("Bitte einen gültigen Pfad auswählen.");
                if (string.IsNullOrEmpty(_config.ExportFolder)) throw new Exception("Bitte ein Exportverzeichnis auswählen.");

                ExportService.Export(
                    dbService: _databaseService,
                    mappingService: _mappingService,
                    sourceFolder: _config.Path,
                    exportFolder: _config.ExportFolder,
                    backupFolder: _config.BackupFolder,
                    nameTemplate: _config.ExportFileName,
                    includeSubFolder: _config.IncludeSubFolder,
                    exportJson: _config.ExportJSON,
                    exportXml: _config.ExportXML,
                    exportSid2: _config.ExportSID2,
                    exportSid3: _config.ExportSID3
                );

                MessageBox.Show("Export Erfolgreich", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Logger.LogHelper.Info($"Export Erfolgreich: Table={_config.TableName}, Path= {_config.Path}, Exportfolder= {_config.ExportFolder}");
            }, "Fehler bim erstellen der Exportdatei.");
        }
    }
}
