using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportFileHelper.Logs
{
    internal class Logger
    {
        private static string appLogFilePath;
        private static string workerLogFilePath;
        private static string errorLogFilePath;
        private static readonly object lockObj = new object();

        private static void CreateFile(string path)
        {
            if(!File.Exists(path))
            {
                using (var stream = File.Create(path)) { }
            }
        } 
        private static void WriteLog(string filePath, string level, string message)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new InvalidOperationException("Logger is not initialized.");

            lock (lockObj)
            {
                File.AppendAllText(
                    filePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
            }
        }

        private static void ApplicationLog(string message) => WriteLog(appLogFilePath, "Application", message);
        private static void WorkerLog(string message) => WriteLog(workerLogFilePath, "Worker", message);
        private static void ErrorLog(string message, Exception ex = null)
        {
            string exmessage = message;
            if (ex != null) exmessage += Environment.NewLine + ex.ToString();
            WriteLog(errorLogFilePath, "Error", exmessage);
        }
        
        public static void Initialize(string appLogPath, string workerLogPath, string errorLogPath)
        {
            appLogFilePath = appLogPath;
            workerLogFilePath = workerLogPath;
            errorLogFilePath = errorLogPath;

            try
            {
                CreateFile(appLogFilePath);
                CreateFile(workerLogFilePath);
                CreateFile(errorLogFilePath);

                ApplicationLog("Logger Initialized. Application log in: " + appLogFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during Logger Initialize: " + ex.Message);
            }
        }

        public static class LogHelper
        {
            public static void Info(string message) => ApplicationLog(message);
            public static void Worker(string message) => WorkerLog(message);
            public static void Error(Exception ex, string message = null) => ErrorLog(message, ex);
            public static void Error(string message, Exception ex = null) => ErrorLog(message ?? "Error", ex);
        }
    }
}
