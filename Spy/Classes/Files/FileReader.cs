using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Spy.Classes.Files
{
    internal class FileReader
    {
        public static List<T> LoadListFromJson<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Error: файл не найден");
                return new List<T>();
            }

            string json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }
    }
}
