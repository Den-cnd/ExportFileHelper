using System.Windows.Forms;

namespace ExportFileHelper
{
    partial class ExportFileHelper
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txbPath = new System.Windows.Forms.TextBox();
            this.gridFolderSearch = new System.Windows.Forms.DataGridView();
            this.btnFolderSearch = new System.Windows.Forms.Button();
            this.txbFolderSearch = new System.Windows.Forms.TextBox();
            this.cboxInvoice = new System.Windows.Forms.CheckBox();
            this.cboxSubFolder = new System.Windows.Forms.CheckBox();
            this.btnSelect = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnSQLSearch = new System.Windows.Forms.Button();
            this.txbSQLSearch = new System.Windows.Forms.TextBox();
            this.btnDBSearch = new System.Windows.Forms.Button();
            this.gridDBSearch = new System.Windows.Forms.DataGridView();
            this.btnDBConnect = new System.Windows.Forms.Button();
            this.txbSearch = new System.Windows.Forms.TextBox();
            this.txbTable = new System.Windows.Forms.TextBox();
            this.txbDBName = new System.Windows.Forms.TextBox();
            this.txbPort = new System.Windows.Forms.TextBox();
            this.txbPassword = new System.Windows.Forms.TextBox();
            this.txbUser = new System.Windows.Forms.TextBox();
            this.txbServer = new System.Windows.Forms.TextBox();
            this.lblTable = new System.Windows.Forms.Label();
            this.lblDBName = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblMapping = new System.Windows.Forms.Label();
            this.btnMapping = new System.Windows.Forms.Button();
            this.txbMapping = new System.Windows.Forms.TextBox();
            this.gridMapping = new System.Windows.Forms.DataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnConfiguration = new System.Windows.Forms.Button();
            this.btnEBackupFolder = new System.Windows.Forms.Button();
            this.btnEFolder = new System.Windows.Forms.Button();
            this.btnEFormat = new System.Windows.Forms.Button();
            this.btnEName = new System.Windows.Forms.Button();
            this.lblEFormat = new System.Windows.Forms.Label();
            this.txbEName = new System.Windows.Forms.TextBox();
            this.cboxSID3 = new System.Windows.Forms.CheckBox();
            this.cboxSID2 = new System.Windows.Forms.CheckBox();
            this.cboxXML = new System.Windows.Forms.CheckBox();
            this.cboxJSON = new System.Windows.Forms.CheckBox();
            this.lblEName = new System.Windows.Forms.Label();
            this.txbEFolderPath = new System.Windows.Forms.TextBox();
            this.txbEBackupFolderPath = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFolderSearch)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDBSearch)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMapping)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(-2, -2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(804, 452);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txbPath);
            this.tabPage1.Controls.Add(this.gridFolderSearch);
            this.tabPage1.Controls.Add(this.btnFolderSearch);
            this.tabPage1.Controls.Add(this.txbFolderSearch);
            this.tabPage1.Controls.Add(this.cboxInvoice);
            this.tabPage1.Controls.Add(this.cboxSubFolder);
            this.tabPage1.Controls.Add(this.btnSelect);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(796, 426);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Verzeichnissuche";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // txbPath
            // 
            this.txbPath.Location = new System.Drawing.Point(478, 25);
            this.txbPath.Name = "txbPath";
            this.txbPath.ReadOnly = true;
            this.txbPath.Size = new System.Drawing.Size(293, 20);
            this.txbPath.TabIndex = 7;
            // 
            // gridFolderSearch
            // 
            this.gridFolderSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridFolderSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridFolderSearch.Location = new System.Drawing.Point(26, 173);
            this.gridFolderSearch.Name = "gridFolderSearch";
            this.gridFolderSearch.Size = new System.Drawing.Size(745, 224);
            this.gridFolderSearch.TabIndex = 6;
            // 
            // btnFolderSearch
            // 
            this.btnFolderSearch.Location = new System.Drawing.Point(478, 115);
            this.btnFolderSearch.Name = "btnFolderSearch";
            this.btnFolderSearch.Size = new System.Drawing.Size(75, 23);
            this.btnFolderSearch.TabIndex = 5;
            this.btnFolderSearch.Text = "Suchen";
            this.btnFolderSearch.UseVisualStyleBackColor = true;
            this.btnFolderSearch.Click += new System.EventHandler(this.btnFolderSearch_Click);
            // 
            // txbFolderSearch
            // 
            this.txbFolderSearch.Location = new System.Drawing.Point(26, 118);
            this.txbFolderSearch.Name = "txbFolderSearch";
            this.txbFolderSearch.Size = new System.Drawing.Size(408, 20);
            this.txbFolderSearch.TabIndex = 4;
            // 
            // cboxInvoice
            // 
            this.cboxInvoice.AutoSize = true;
            this.cboxInvoice.Location = new System.Drawing.Point(598, 121);
            this.cboxInvoice.Name = "cboxInvoice";
            this.cboxInvoice.Size = new System.Drawing.Size(173, 17);
            this.cboxInvoice.TabIndex = 2;
            this.cboxInvoice.Text = "Rechnungsnummer extrahieren";
            this.cboxInvoice.UseVisualStyleBackColor = true;
            // 
            // cboxSubFolder
            // 
            this.cboxSubFolder.AutoSize = true;
            this.cboxSubFolder.Location = new System.Drawing.Point(26, 74);
            this.cboxSubFolder.Name = "cboxSubFolder";
            this.cboxSubFolder.Size = new System.Drawing.Size(142, 17);
            this.cboxSubFolder.TabIndex = 2;
            this.cboxSubFolder.Text = "Unterordner einbeziehen";
            this.cboxSubFolder.UseVisualStyleBackColor = true;
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(26, 22);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(207, 23);
            this.btnSelect.TabIndex = 1;
            this.btnSelect.Text = "Verzeichnis auswählen";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnSQLSearch);
            this.tabPage2.Controls.Add(this.txbSQLSearch);
            this.tabPage2.Controls.Add(this.btnDBSearch);
            this.tabPage2.Controls.Add(this.gridDBSearch);
            this.tabPage2.Controls.Add(this.btnDBConnect);
            this.tabPage2.Controls.Add(this.txbSearch);
            this.tabPage2.Controls.Add(this.txbTable);
            this.tabPage2.Controls.Add(this.txbDBName);
            this.tabPage2.Controls.Add(this.txbPort);
            this.tabPage2.Controls.Add(this.txbPassword);
            this.tabPage2.Controls.Add(this.txbUser);
            this.tabPage2.Controls.Add(this.txbServer);
            this.tabPage2.Controls.Add(this.lblTable);
            this.tabPage2.Controls.Add(this.lblDBName);
            this.tabPage2.Controls.Add(this.lblPort);
            this.tabPage2.Controls.Add(this.lblPassword);
            this.tabPage2.Controls.Add(this.lblUser);
            this.tabPage2.Controls.Add(this.lblServer);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(796, 426);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Datenbanksuche";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSQLSearch
            // 
            this.btnSQLSearch.Location = new System.Drawing.Point(676, 132);
            this.btnSQLSearch.Name = "btnSQLSearch";
            this.btnSQLSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSQLSearch.TabIndex = 18;
            this.btnSQLSearch.Text = "SQL Suche";
            this.btnSQLSearch.UseVisualStyleBackColor = true;
            this.btnSQLSearch.Click += new System.EventHandler(this.btnSQLSearch_Click);
            // 
            // txbSQLSearch
            // 
            this.txbSQLSearch.Location = new System.Drawing.Point(22, 132);
            this.txbSQLSearch.Name = "txbSQLSearch";
            this.txbSQLSearch.Size = new System.Drawing.Size(591, 20);
            this.txbSQLSearch.TabIndex = 17;
            // 
            // btnDBSearch
            // 
            this.btnDBSearch.Location = new System.Drawing.Point(676, 178);
            this.btnDBSearch.Name = "btnDBSearch";
            this.btnDBSearch.Size = new System.Drawing.Size(75, 23);
            this.btnDBSearch.TabIndex = 16;
            this.btnDBSearch.Text = "Suche";
            this.btnDBSearch.UseVisualStyleBackColor = true;
            this.btnDBSearch.Click += new System.EventHandler(this.btnDBSearch_Click);
            // 
            // gridDBSearch
            // 
            this.gridDBSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDBSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDBSearch.Location = new System.Drawing.Point(22, 222);
            this.gridDBSearch.Name = "gridDBSearch";
            this.gridDBSearch.Size = new System.Drawing.Size(729, 168);
            this.gridDBSearch.TabIndex = 15;
            // 
            // btnDBConnect
            // 
            this.btnDBConnect.Location = new System.Drawing.Point(676, 54);
            this.btnDBConnect.Name = "btnDBConnect";
            this.btnDBConnect.Size = new System.Drawing.Size(75, 23);
            this.btnDBConnect.TabIndex = 14;
            this.btnDBConnect.Text = "Verbinden";
            this.btnDBConnect.UseVisualStyleBackColor = true;
            this.btnDBConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // txbSearch
            // 
            this.txbSearch.Location = new System.Drawing.Point(22, 181);
            this.txbSearch.Name = "txbSearch";
            this.txbSearch.Size = new System.Drawing.Size(591, 20);
            this.txbSearch.TabIndex = 13;
            // 
            // txbTable
            // 
            this.txbTable.Location = new System.Drawing.Point(442, 86);
            this.txbTable.Name = "txbTable";
            this.txbTable.Size = new System.Drawing.Size(171, 20);
            this.txbTable.TabIndex = 12;
            // 
            // txbDBName
            // 
            this.txbDBName.Location = new System.Drawing.Point(442, 52);
            this.txbDBName.Name = "txbDBName";
            this.txbDBName.Size = new System.Drawing.Size(171, 20);
            this.txbDBName.TabIndex = 11;
            // 
            // txbPort
            // 
            this.txbPort.Location = new System.Drawing.Point(442, 20);
            this.txbPort.Name = "txbPort";
            this.txbPort.Size = new System.Drawing.Size(171, 20);
            this.txbPort.TabIndex = 10;
            // 
            // txbPassword
            // 
            this.txbPassword.Location = new System.Drawing.Point(110, 86);
            this.txbPassword.Name = "txbPassword";
            this.txbPassword.PasswordChar = '•';
            this.txbPassword.Size = new System.Drawing.Size(171, 20);
            this.txbPassword.TabIndex = 9;
            // 
            // txbUser
            // 
            this.txbUser.Location = new System.Drawing.Point(110, 52);
            this.txbUser.Name = "txbUser";
            this.txbUser.Size = new System.Drawing.Size(171, 20);
            this.txbUser.TabIndex = 8;
            // 
            // txbServer
            // 
            this.txbServer.Location = new System.Drawing.Point(110, 20);
            this.txbServer.Name = "txbServer";
            this.txbServer.Size = new System.Drawing.Size(171, 20);
            this.txbServer.TabIndex = 7;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Location = new System.Drawing.Point(329, 89);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(74, 13);
            this.lblTable.TabIndex = 6;
            this.lblTable.Text = "Tabellenname";
            // 
            // lblDBName
            // 
            this.lblDBName.AutoSize = true;
            this.lblDBName.Location = new System.Drawing.Point(317, 59);
            this.lblDBName.Name = "lblDBName";
            this.lblDBName.Size = new System.Drawing.Size(86, 13);
            this.lblDBName.TabIndex = 5;
            this.lblDBName.Text = "Datenbankname";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(377, 27);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(26, 13);
            this.lblPort.TabIndex = 4;
            this.lblPort.Text = "Port";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 89);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(50, 13);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Passwort";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(20, 59);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(49, 13);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Benutzer";
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(19, 27);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(64, 13);
            this.lblServer.TabIndex = 1;
            this.lblServer.Text = "Servername";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblMapping);
            this.tabPage3.Controls.Add(this.btnMapping);
            this.tabPage3.Controls.Add(this.txbMapping);
            this.tabPage3.Controls.Add(this.gridMapping);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(796, 426);
            this.tabPage3.TabIndex = 1;
            this.tabPage3.Text = "Mapping";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblMapping
            // 
            this.lblMapping.AutoSize = true;
            this.lblMapping.Location = new System.Drawing.Point(26, 332);
            this.lblMapping.Name = "lblMapping";
            this.lblMapping.Size = new System.Drawing.Size(270, 13);
            this.lblMapping.TabIndex = 4;
            this.lblMapping.Text = "Die Namen in der Datenbank auf Archivnamen Mappen";
            // 
            // btnMapping
            // 
            this.btnMapping.Location = new System.Drawing.Point(29, 383);
            this.btnMapping.Name = "btnMapping";
            this.btnMapping.Size = new System.Drawing.Size(75, 23);
            this.btnMapping.TabIndex = 3;
            this.btnMapping.Text = "Mapping";
            this.btnMapping.UseVisualStyleBackColor = true;
            this.btnMapping.Click += new System.EventHandler(this.btnMapping_Click);
            // 
            // txbMapping
            // 
            this.txbMapping.Location = new System.Drawing.Point(29, 357);
            this.txbMapping.Name = "txbMapping";
            this.txbMapping.Size = new System.Drawing.Size(735, 20);
            this.txbMapping.TabIndex = 2;
            // 
            // gridMapping
            // 
            this.gridMapping.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMapping.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMapping.Location = new System.Drawing.Point(29, 16);
            this.gridMapping.Name = "gridMapping";
            this.gridMapping.Size = new System.Drawing.Size(735, 295);
            this.gridMapping.TabIndex = 1;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.txbEBackupFolderPath);
            this.tabPage4.Controls.Add(this.txbEFolderPath);
            this.tabPage4.Controls.Add(this.btnExport);
            this.tabPage4.Controls.Add(this.btnConfiguration);
            this.tabPage4.Controls.Add(this.btnEBackupFolder);
            this.tabPage4.Controls.Add(this.btnEFolder);
            this.tabPage4.Controls.Add(this.btnEFormat);
            this.tabPage4.Controls.Add(this.btnEName);
            this.tabPage4.Controls.Add(this.lblEFormat);
            this.tabPage4.Controls.Add(this.txbEName);
            this.tabPage4.Controls.Add(this.cboxSID3);
            this.tabPage4.Controls.Add(this.cboxSID2);
            this.tabPage4.Controls.Add(this.cboxXML);
            this.tabPage4.Controls.Add(this.cboxJSON);
            this.tabPage4.Controls.Add(this.lblEName);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(796, 426);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "Exportfunktion";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(70, 350);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(152, 23);
            this.btnExport.TabIndex = 13;
            this.btnExport.Text = "Exportdatei erstellen";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnConfiguration
            // 
            this.btnConfiguration.Location = new System.Drawing.Point(70, 298);
            this.btnConfiguration.Name = "btnConfiguration";
            this.btnConfiguration.Size = new System.Drawing.Size(149, 23);
            this.btnConfiguration.TabIndex = 12;
            this.btnConfiguration.Text = "Gesamtkonfiguration";
            this.btnConfiguration.UseVisualStyleBackColor = true;
            this.btnConfiguration.Click += new System.EventHandler(this.btnConfiguration_Click);
            // 
            // btnEBackupFolder
            // 
            this.btnEBackupFolder.Location = new System.Drawing.Point(70, 245);
            this.btnEBackupFolder.Name = "btnEBackupFolder";
            this.btnEBackupFolder.Size = new System.Drawing.Size(152, 23);
            this.btnEBackupFolder.TabIndex = 11;
            this.btnEBackupFolder.Text = "Backupordner setzen";
            this.btnEBackupFolder.UseVisualStyleBackColor = true;
            this.btnEBackupFolder.Click += new System.EventHandler(this.btnEBackupFolder_Click);
            // 
            // btnEFolder
            // 
            this.btnEFolder.Location = new System.Drawing.Point(70, 192);
            this.btnEFolder.Name = "btnEFolder";
            this.btnEFolder.Size = new System.Drawing.Size(152, 23);
            this.btnEFolder.TabIndex = 10;
            this.btnEFolder.Text = "Exportordner setzen";
            this.btnEFolder.UseVisualStyleBackColor = true;
            this.btnEFolder.Click += new System.EventHandler(this.btnEFolder_Click);
            // 
            // btnEFormat
            // 
            this.btnEFormat.Location = new System.Drawing.Point(555, 134);
            this.btnEFormat.Name = "btnEFormat";
            this.btnEFormat.Size = new System.Drawing.Size(149, 23);
            this.btnEFormat.TabIndex = 9;
            this.btnEFormat.Text = "Exportformat setzen";
            this.btnEFormat.UseVisualStyleBackColor = true;
            this.btnEFormat.Click += new System.EventHandler(this.btnEFormat_Click);
            // 
            // btnEName
            // 
            this.btnEName.Location = new System.Drawing.Point(555, 33);
            this.btnEName.Name = "btnEName";
            this.btnEName.Size = new System.Drawing.Size(152, 23);
            this.btnEName.TabIndex = 8;
            this.btnEName.Text = "Namen setzen";
            this.btnEName.UseVisualStyleBackColor = true;
            this.btnEName.Click += new System.EventHandler(this.btnEName_Click);
            // 
            // lblEFormat
            // 
            this.lblEFormat.AutoSize = true;
            this.lblEFormat.Location = new System.Drawing.Point(67, 97);
            this.lblEFormat.Name = "lblEFormat";
            this.lblEFormat.Size = new System.Drawing.Size(66, 13);
            this.lblEFormat.TabIndex = 7;
            this.lblEFormat.Text = "Exportformat";
            // 
            // txbEName
            // 
            this.txbEName.Location = new System.Drawing.Point(253, 36);
            this.txbEName.Name = "txbEName";
            this.txbEName.Size = new System.Drawing.Size(226, 20);
            this.txbEName.TabIndex = 6;
            // 
            // cboxSID3
            // 
            this.cboxSID3.AutoSize = true;
            this.cboxSID3.Location = new System.Drawing.Point(439, 134);
            this.cboxSID3.Name = "cboxSID3";
            this.cboxSID3.Size = new System.Drawing.Size(50, 17);
            this.cboxSID3.TabIndex = 5;
            this.cboxSID3.Text = "SID3";
            this.cboxSID3.UseVisualStyleBackColor = true;
            // 
            // cboxSID2
            // 
            this.cboxSID2.AutoSize = true;
            this.cboxSID2.Location = new System.Drawing.Point(313, 134);
            this.cboxSID2.Name = "cboxSID2";
            this.cboxSID2.Size = new System.Drawing.Size(50, 17);
            this.cboxSID2.TabIndex = 4;
            this.cboxSID2.Text = "SID2";
            this.cboxSID2.UseVisualStyleBackColor = true;
            // 
            // cboxXML
            // 
            this.cboxXML.AutoSize = true;
            this.cboxXML.Location = new System.Drawing.Point(194, 134);
            this.cboxXML.Name = "cboxXML";
            this.cboxXML.Size = new System.Drawing.Size(48, 17);
            this.cboxXML.TabIndex = 3;
            this.cboxXML.Text = "XML";
            this.cboxXML.UseVisualStyleBackColor = true;
            // 
            // cboxJSON
            // 
            this.cboxJSON.AutoSize = true;
            this.cboxJSON.Location = new System.Drawing.Point(70, 134);
            this.cboxJSON.Name = "cboxJSON";
            this.cboxJSON.Size = new System.Drawing.Size(54, 17);
            this.cboxJSON.TabIndex = 2;
            this.cboxJSON.Text = "JSON";
            this.cboxJSON.UseVisualStyleBackColor = true;
            // 
            // lblEName
            // 
            this.lblEName.AutoSize = true;
            this.lblEName.Location = new System.Drawing.Point(67, 43);
            this.lblEName.Name = "lblEName";
            this.lblEName.Size = new System.Drawing.Size(63, 13);
            this.lblEName.TabIndex = 1;
            this.lblEName.Text = "Exportname";
            // 
            // txbEFolderPath
            // 
            this.txbEFolderPath.Location = new System.Drawing.Point(253, 195);
            this.txbEFolderPath.Name = "txbEFolderPath";
            this.txbEFolderPath.ReadOnly = true;
            this.txbEFolderPath.Size = new System.Drawing.Size(226, 20);
            this.txbEFolderPath.TabIndex = 14;
            // 
            // txbEBackupFolderPath
            // 
            this.txbEBackupFolderPath.Location = new System.Drawing.Point(253, 248);
            this.txbEBackupFolderPath.Name = "txbEBackupFolderPath";
            this.txbEBackupFolderPath.ReadOnly = true;
            this.txbEBackupFolderPath.Size = new System.Drawing.Size(226, 20);
            this.txbEBackupFolderPath.TabIndex = 15;
            // 
            // ExportFileHelper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "ExportFileHelper";
            this.Text = "ExportFileHelper";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFolderSearch)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDBSearch)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMapping)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView gridFolderSearch;
        private System.Windows.Forms.Button btnFolderSearch;
        private System.Windows.Forms.TextBox txbFolderSearch;
        private System.Windows.Forms.CheckBox cboxInvoice;
        private System.Windows.Forms.CheckBox cboxSubFolder;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.TextBox txbPath;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.Button btnDBSearch;
        private System.Windows.Forms.DataGridView gridDBSearch;
        private System.Windows.Forms.Button btnDBConnect;
        private System.Windows.Forms.TextBox txbSearch;
        private System.Windows.Forms.TextBox txbTable;
        private System.Windows.Forms.TextBox txbDBName;
        private System.Windows.Forms.TextBox txbPort;
        private System.Windows.Forms.TextBox txbPassword;
        private System.Windows.Forms.TextBox txbUser;
        private System.Windows.Forms.TextBox txbServer;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.Label lblDBName;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnMapping;
        private System.Windows.Forms.TextBox txbMapping;
        private System.Windows.Forms.DataGridView gridMapping;
        private System.Windows.Forms.Label lblMapping;
        private System.Windows.Forms.Label lblEName;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnConfiguration;
        private System.Windows.Forms.Button btnEBackupFolder;
        private System.Windows.Forms.Button btnEFolder;
        private System.Windows.Forms.Button btnEFormat;
        private System.Windows.Forms.Button btnEName;
        private System.Windows.Forms.Label lblEFormat;
        private System.Windows.Forms.TextBox txbEName;
        private System.Windows.Forms.CheckBox cboxSID3;
        private System.Windows.Forms.CheckBox cboxSID2;
        private System.Windows.Forms.CheckBox cboxXML;
        private System.Windows.Forms.CheckBox cboxJSON;
        private System.Windows.Forms.Button btnSQLSearch;
        private System.Windows.Forms.TextBox txbSQLSearch;
        private TextBox txbEFolderPath;
        private TextBox txbEBackupFolderPath;
    }
}