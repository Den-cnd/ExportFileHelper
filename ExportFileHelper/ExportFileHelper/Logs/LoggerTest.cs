using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Xunit;

namespace ExportFileHelper.Logs
{
    public class LoggerTests :IDisposable
    {
        private readonly string testAppLog = "testapp.log";
        private readonly string testWorkerLog = "testworker.log";
        private readonly string testErrorLog = "testerror.log";

        public LoggerTests()
        {
            if (File.Exists(testAppLog)) File.Delete(testAppLog);
            if (File.Exists(testWorkerLog)) File.Delete(testWorkerLog);
            if (File.Exists(testErrorLog)) File.Delete(testErrorLog);
            

            Logger.Initialize(testAppLog, testWorkerLog, testErrorLog);
        }

        [Fact]
        public void AppLog_test()
        {
            Logger.LogHelper.Info("ExportFileHelper Application Test");
            string content = File.ReadAllText(testAppLog);
            Assert.Contains("ExportFileHelper Application Test", content);
        }

        [Fact]
        public void WorkerLog_test()
        {
            Logger.LogHelper.Worker("ExportFileHelper Worker Test");
            string content = File.ReadAllText(testWorkerLog);
            Assert.Contains("ExportFileHelper Worker Test", content);
        }
        [Fact]
        public void ErrorLog_test()
        {
            Logger.LogHelper.Error("ExportFileHelper Error Test");
            string content = File.ReadAllText(testErrorLog);
            Assert.Contains("ExportFileHelper Error Test", content);

        }

        public void Dispose()
        {
            if (File.Exists(testAppLog)) File.Delete(testAppLog);
            if (File.Exists(testWorkerLog)) File.Delete(testWorkerLog);
            if (File.Exists(testErrorLog)) File.Delete(testErrorLog);
        }
    }
}
