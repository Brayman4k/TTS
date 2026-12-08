using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json.Linq;

namespace TTS
{
    // Only the current Windows user can decrypt the saved credential.
    internal static class CredentialStore
    {
        internal static readonly string DirectoryPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TTS4K");
        internal static readonly string FilePath = Path.Combine(DirectoryPath, "google-credential.dat");
        internal static bool Exists { get { return File.Exists(FilePath); } }

        internal static GoogleCredential Parse(string json)
        {
            var data = JObject.Parse(json);
            if ((string)data["type"] != "service_account" ||
                String.IsNullOrWhiteSpace((string)data["project_id"]) ||
                String.IsNullOrWhiteSpace((string)data["client_email"]) ||
                String.IsNullOrWhiteSpace((string)data["private_key"]) ||
                (string)data["token_uri"] != "https://oauth2.googleapis.com/token")
                throw new InvalidDataException(L.T("Selecione uma chave JSON de conta de serviço do Google Cloud."));

            // Construct a typed credential; never accept external-account configurations
            // or a token endpoint supplied by an arbitrary JSON document.
            var serviceAccount = new ServiceAccountCredential(
                new ServiceAccountCredential.Initializer((string)data["client_email"])
                { Scopes = new[] { "https://www.googleapis.com/auth/cloud-platform" } }
                .FromPrivateKey((string)data["private_key"]));
            return GoogleCredential.FromServiceAccountCredential(serviceAccount);
        }

        internal static void Import(string path)
        {
            if (new FileInfo(path).Length > 65536) throw new InvalidDataException();
            string json = File.ReadAllText(path);
            Parse(json); // Reject invalid input before replacing a working configuration.
            byte[] clear = Encoding.UTF8.GetBytes(json);
            byte[] encrypted;
            try { encrypted = ProtectedData.Protect(clear, null, DataProtectionScope.CurrentUser); }
            finally { Array.Clear(clear, 0, clear.Length); }
            Directory.CreateDirectory(DirectoryPath);
            string temp = Path.Combine(DirectoryPath, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllBytes(temp, encrypted);
                if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
                else File.Move(temp, FilePath);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        internal static GoogleCredential Load()
        {
            byte[] clear = ProtectedData.Unprotect(File.ReadAllBytes(FilePath), null, DataProtectionScope.CurrentUser);
            try { return Parse(Encoding.UTF8.GetString(clear)); }
            finally { Array.Clear(clear, 0, clear.Length); }
        }

        internal static void Remove() { if (Exists) File.Delete(FilePath); }
    }
}
