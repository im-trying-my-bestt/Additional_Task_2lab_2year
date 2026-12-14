using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace _1block_2lab_1sem_2year
{
    public static class WeatherService
    {
        public const int Days = 7;
        private static readonly HttpClient client = new HttpClient();

        public static async Task<WeatherForecast> GetForecastAsync(City city)
        {
            if (city == null)
                throw new ArgumentException("Місто не задано");

            // InvariantCulture - щоб координати були з крапкою (49.44), а не з комою (49,44)
            string url = "https://api.open-meteo.com/v1/forecast"
                + "?latitude=" + city.Latitude.ToString(CultureInfo.InvariantCulture)
                + "&longitude=" + city.Longitude.ToString(CultureInfo.InvariantCulture)
                + "&daily=temperature_2m_min,temperature_2m_max,temperature_2m_mean"
                + "&timezone=auto&forecast_days=" + Days;

            string json = await client.GetStringAsync(url);

            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                if (!doc.RootElement.TryGetProperty("daily", out JsonElement daily))
                    throw new InvalidDataException("У відповіді API немає блоку daily");

                string[] dates = ReadStrings(daily, "time");
                double[] mins = ReadDoubles(daily, "temperature_2m_min");
                double[] maxs = ReadDoubles(daily, "temperature_2m_max");
                double[] means = ReadDoubles(daily, "temperature_2m_mean");

                if (dates.Length != Days)
                    throw new InvalidDataException($"API повернуло {dates.Length} днів замість {Days}");

                return new WeatherForecast(dates, mins, maxs, means);
            }
        }

        private static JsonElement GetArray(JsonElement daily, string name)
        {
            if (!daily.TryGetProperty(name, out JsonElement arr) || arr.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("У відповіді API немає масиву " + name);
            return arr;
        }

        private static string[] ReadStrings(JsonElement daily, string name)
        {
            JsonElement arr = GetArray(daily, name);
            string[] res = new string[arr.GetArrayLength()];
            int i = 0;
            foreach (JsonElement item in arr.EnumerateArray())
            {
                res[i] = item.GetString();
                i++;
            }
            return res;
        }

        private static double[] ReadDoubles(JsonElement daily, string name)
        {
            JsonElement arr = GetArray(daily, name);
            double[] res = new double[arr.GetArrayLength()];
            int i = 0;
            foreach (JsonElement item in arr.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Number)
                    throw new InvalidDataException("У масиві " + name + " є порожнє значення");
                res[i] = item.GetDouble();
                i++;
            }
            return res;
        }
    }
}