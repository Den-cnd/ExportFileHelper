using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace ExportFileHelper.Utils
{
    public class ConfigurationData
    {
        public string Path { get; set; } = string.Empty;
        public bool IncludeSubFolder { get; set; } = true;
        public bool FilterInvoiceNumber { get; set; } = true;
        public string ServerName { get; set; }
        public string UserName { get; set; }
        public string EncryptedPassword { get; set; }
        public int Port { get; set; } = 1433;
        public string DatabaseName { get; set; }
        public string TableName { get; set; }
        public string ExportFileName { get; set; } = "Exportname";
        public bool ExportJSON { get; set; } = true;
        public bool ExportXML { get; set; } = false;
        public bool ExportSID2 { get; set; } = false;
        public bool ExportSID3 { get; set; } = false;
        public string ExportFolder { get; set; } = string.Empty;
        public string BackupFolder {  get; set; } = string.Empty;
        [Newtonsoft.Json.JsonIgnore]

        public string Password
        {
            get => string.IsNullOrEmpty(EncryptedPassword) ? string.Empty : Encrypt.DecryptText(EncryptedPassword);
            set => EncryptedPassword = string.IsNullOrEmpty(value) ? string.Empty : Encrypt.EncryptText(value);
        }
        private static readonly string ConfigFilePath = "appconfig.json";

        public ConfigurationData() { }
        public static ConfigurationData Load()
        {
            if (!File.Exists(ConfigFilePath))
                return new ConfigurationData();

            string json = File.ReadAllText(ConfigFilePath);
            return JsonConvert.DeserializeObject<ConfigurationData>(json) ?? new ConfigurationData();
        }
        public void Save()
        {
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(ConfigFilePath, json);
        }
    }
}
