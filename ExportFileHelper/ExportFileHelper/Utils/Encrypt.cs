using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;

namespace ExportFileHelper.Utils
{
    public static class Encrypt
    {
        private static readonly byte[] key = Encoding.UTF8.GetBytes("16ByteKey1234567");
        private static readonly byte[] iv = Encoding.UTF8.GetBytes("16ByteIV12345678");

        public static string EncryptText(string Etext)
        {
            if (string.IsNullOrEmpty(Etext)) return string.Empty;

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform encrypt = aes.CreateEncryptor(aes.Key, aes.IV);

                byte[] encryptedBytes;

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, encrypt, CryptoStreamMode.Write))
                using (StreamWriter sw = new StreamWriter(cs))
                {
                    sw.Write(Etext);
                    sw.Flush();
                    cs.FlushFinalBlock();
                    encryptedBytes = ms.ToArray();
                }

                return Convert.ToBase64String(encryptedBytes);
            }
        }
        public static string DecryptText(string Dtext)
        {
            if (string.IsNullOrEmpty (Dtext)) return string.Empty;

            byte[] buffer = Convert.FromBase64String(Dtext);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform decrypt = aes.CreateDecryptor(aes.Key,aes.IV);

                using (MemoryStream ms = new MemoryStream(buffer))
                using (CryptoStream cs = new CryptoStream(ms, decrypt, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}
