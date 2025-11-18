using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ExportFileHelper.Utils
{
    internal class RegExHelper
    {
        private static readonly char[] Seperators = { '_', ',', '.', '#', '*', '§', '$', '%', '-' };

        private static readonly Regex RERegex = new Regex(
           @"(?:RE-|INV-)?[A-Za-z0-9]{3,}",
           RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string GetInvoiceNumber(string fileName, bool BackToFullName = true)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return string.Empty;
            string name = RemoveExtension(fileName);
            string[] parts = name.Split(Seperators, StringSplitOptions.RemoveEmptyEntries);
            string lastPart = parts.Length > 0 ? parts[parts.Length - 1] : string.Empty;
            
            Match match = Regex.Match(lastPart, RERegex.ToString(), RegexOptions.IgnoreCase);
            if (match.Success)
                return RemovePrefix(match.Value);

            if (BackToFullName)
            {
                Match back = RERegex.Match(name);
                if (back.Success)
                    return RemovePrefix(back.Value);
            }
            return string.Empty;
        }

        public static string RemovePrefix(string RE)
        {
            return Regex.Replace(RE, @"^(RE-|INV-)", string.Empty, RegexOptions.IgnoreCase);
        }

        public static string RemoveExtension(string input)
        {
            int LIo = input.LastIndexOf('.');
            return LIo > 0 ? input.Substring(0, LIo) : input;
        }
    }
}
