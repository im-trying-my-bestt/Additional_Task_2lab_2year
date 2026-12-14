using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace _1block_2lab_1sem_2year
{
    public static class CityService
    {
        public static List<City> LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Не знайдено файл міст: " + path);

            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            List<City> list = JsonSerializer.Deserialize<List<City>>(json, options);

            if (list == null || list.Count == 0)
                throw new InvalidDataException("Файл міст порожній");
            return list;
        }

        // Повертає міста, українська назва яких починається на введений текст
        public static List<City> Find(List<City> cities, string input)
        {
            // Нічого не ввели - показуємо всі міста
            if (string.IsNullOrWhiteSpace(input))
                return new List<City>(cities);

            string pattern = "^" + Regex.Escape(input.Trim());
            List<City> res = new List<City>();
            foreach (City c in cities)
            {
                if (Regex.IsMatch(c.Name, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                    res.Add(c);
            }
            return res;
        }
    }
}