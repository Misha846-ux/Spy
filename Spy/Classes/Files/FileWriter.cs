using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Spy.Classes.Files
{
    internal static class FileWriter
    {
        
        private static readonly object _fileLock = new object();

        /// <summary>
        /// Lol test
        /// </summary>
        public static void SaveListToJson<T>(List<T> list, string filePath)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(list, options);

            lock (_fileLock)
            {
                File.WriteAllText(filePath, json);
            }
        }

        
        public static async Task SaveListToJsonAsync<T>(List<T> list, string filePath)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(list, options);

            lock (_fileLock)
            {
                File.WriteAllText(filePath, json);
            }

            await Task.CompletedTask;
        }

        
        public static void AddItemToJson<T>(T item, string filePath)
        {
            lock (_fileLock)
            {
                List<T> list = LoadListFromFile<T>(filePath);
                list.Add(item);
                SaveListToJson(list, filePath);
            }
        }

        
        public static async Task AddItemToJsonAsync<T>(T item, string filePath)
        {
            List<T> list;
            lock (_fileLock)
            {
                list = LoadListFromFile<T>(filePath);
                list.Add(item);
                SaveListToJson(list, filePath);
            }

            await Task.CompletedTask;
        }

        
        public static void RemoveItemFromJson<T>(T item, string filePath)
        {
            lock (_fileLock)
            {
                if (!File.Exists(filePath)) return;

                List<T> list = LoadListFromFile<T>(filePath);

                if (list.Remove(item))
                {
                    SaveListToJson(list, filePath);
                }
            }
        }

        
        public static void ClearJsonFile(string filePath)
        {
            lock (_fileLock)
            {
                SaveListToJson(new List<object>(), filePath);
            }
        }

       
        private static List<T> LoadListFromFile<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                
                File.WriteAllText(filePath, "[]");
                return new List<T>();
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<T>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch
            {
                
                return new List<T>();
            }
        }
    }
}
