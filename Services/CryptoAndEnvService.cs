using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Text.Json;
using ApiTesterApp.Models;

namespace ApiTesterApp.Services
{
    public static class CryptoAndEnvService
    {
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(20);
            byte[] hashBytes = new byte[36];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 20);
            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string password, string savedHash)
        {
            try
            {
                byte[] hashBytes = Convert.FromBase64String(savedHash);
                byte[] salt = new byte[16];
                Array.Copy(hashBytes, 0, salt, 0, 16);
                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
                byte[] hash = pbkdf2.GetBytes(20);
                for (int i = 0; i < 20; i++)
                {
                    if (hashBytes[i + 16] != hash[i]) return false;
                }
                return true;
            }
            catch { return false; }
        }

        public static string ReplaceVariables(string text, string envName, string userId)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var allEnvs = FileService.LoadData<ApiTesterApp.Models.Environment>("environments.json");
            var activeEnv = allEnvs.Find(e => e.Name.Equals(envName, StringComparison.OrdinalIgnoreCase));

            if (activeEnv == null) return text;

            try
            {
                var vars = JsonSerializer.Deserialize<Dictionary<string, string>>(activeEnv.VariablesJson);
                if (vars == null) return text;

                return Regex.Replace(text, @"\{\{(.+?)\}\}", m =>
                {
                    string key = m.Groups[1].Value.Trim();
                    return vars.TryGetValue(key, out var val) ? val : m.Value;
                });
            }
            catch { return text; }
        }
    }
}