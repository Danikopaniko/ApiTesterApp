using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ApiTesterApp.Services
{
    internal static class FileService
    {
        private static readonly string DataFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        static FileService()
        {
            if (!Directory.Exists(DataFolderPath))
            {
                Directory.CreateDirectory(DataFolderPath);
            }
        }

        public static void SaveData<T>(string fileName, List<T> data)
        {
            string filePath = Path.Combine(DataFolderPath, fileName);
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, jsonString);
        }

        public static List<T> LoadData<T>(string fileName)
        {
            string filePath = Path.Combine(DataFolderPath, fileName);
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            try
            {
                string jsonString = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<T>>(jsonString) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }
    }
}