using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Data
{
    internal class DataRepository
    {
        public static void SaveToJson<T>(T data, string filePath)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }

        public static T LoadFromJson<T>(string filePath) where T : new()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"⚠️ Файл {filePath} не знайдено. Створено новий файл.");
                Console.ReadKey();

                T newObj = new T();
                SaveToJson(newObj, filePath);

                return newObj;
            }

            string json = File.ReadAllText(filePath);
            try
            {
                return JsonSerializer.Deserialize<T>(json) ?? new T();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при читанні {filePath}: {ex.Message}");
                Console.ReadKey();

                T newObj = new T();
                SaveToJson(newObj, filePath);

                return newObj;
            }
        }

    }
}
