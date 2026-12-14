using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;


namespace _1block_2lab_1sem_2year
{
    internal class Program
    {
        static List<City> cities;
        static WeatherForecast[] forecasts;
        static MyMatrix temps; // рядки - міста, стовпчики - дні (середні температури)

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string choice;

            do
            {
                Console.WriteLine("1 - завантажити міста з cities.json");
                Console.WriteLine("2 - завантажити прогноз для всіх міст");
                Console.WriteLine("3 - знайти міста (регулярний вираз)");
                Console.WriteLine("4 - детальний прогноз міста");
                Console.WriteLine("5 - матриця середніх температур");
                Console.WriteLine("6 - середня температура за тиждень");
                Console.WriteLine("7 - порівняти два міста");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");
                choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            string path = Path.Combine(AppContext.BaseDirectory, "cities.json");
                            cities = CityService.LoadFromFile(path);
                            forecasts = null;
                            temps = null;
                            Console.WriteLine("Завантажено міст: " + cities.Count);
                            break;
                        case "2":
                            await LoadForecasts();
                            break;
                        case "3":
                            CheckForecasts();
                            Console.Write("Початок назви (порожньо - усі міста): ");
                            string input = Console.ReadLine();
                            List<City> found = CityService.Find(cities, input);
                            if (found.Count == 0)
                                Console.WriteLine("Нічого не знайдено.");
                            MyMatrix weeklyFound = GetWeeklyMeans();
                            foreach (City c in found)
                            {
                                int idx = cities.IndexOf(c);
                                Console.WriteLine((idx + 1) + " - " + c.Name + " (середня за тиждень: " + weeklyFound[idx, 0].ToString("F1") + " °C)");
                                Console.WriteLine(forecasts[idx]);
                                Console.WriteLine();
                            }
                            break;
                        case "4":
                            CheckForecasts();
                            int k = ReadCityIndex("Номер міста");
                            Console.WriteLine(cities[k].Name + ":");
                            Console.WriteLine(forecasts[k]);
                            break;
                        case "5":
                            CheckForecasts();
                            PrintMatrix();
                            break;
                        case "6":
                            CheckForecasts();
                            MyMatrix weekly = GetWeeklyMeans();
                            for (int i = 0; i < weekly.Height; i++)
                                Console.WriteLine(cities[i].Name.PadRight(15) + weekly[i, 0].ToString("F1") + " °C");
                            break;
                        case "7":
                            CheckForecasts();
                            int a = ReadCityIndex("Номер першого міста");
                            int b = ReadCityIndex("Номер другого міста");
                            Compare(a, b);
                            break;
                        case "0":
                            Console.WriteLine("Вихід.");
                            break;
                        default:
                            Console.WriteLine("Невідомий пункт.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка (" + ex.GetType().Name + "): " + ex.Message);
                }

                Console.WriteLine();
            } while (choice != "0");
        }

        static void CheckCities()
        {
            if (cities == null)
                throw new InvalidOperationException("Спочатку завантажте міста (пункт 1)");
        }

        static void CheckForecasts()
        {
            CheckCities();
            if (forecasts == null || temps == null)
                throw new InvalidOperationException("Спочатку завантажте прогноз (пункт 2)");
        }

        static async Task LoadForecasts()
        {
            CheckCities();
            WeatherForecast[] result = new WeatherForecast[cities.Count];
            double[,] means = new double[cities.Count, WeatherService.Days];

            for (int i = 0; i < cities.Count; i++)
            {
                Console.WriteLine("Завантаження: " + cities[i].Name + "...");
                result[i] = await WeatherService.GetForecastAsync(cities[i]);
                for (int j = 0; j < WeatherService.Days; j++)
                    means[i, j] = result[i].getMean(j);
            }

            // Зберігаємо лише коли всі міста завантажились успішно
            forecasts = result;
            temps = new MyMatrix(means);
            Console.WriteLine("Готово. Матриця " + temps.Height + "x" + temps.Width);
        }

        static void PrintMatrix()
        {
            for (int i = 0; i < temps.Height; i++)
            {
                Console.Write(cities[i].Name.PadRight(15));
                for (int j = 0; j < temps.Width; j++)
                    Console.Write(temps[i, j].ToString("F1").PadLeft(7));
                Console.WriteLine();
            }
        }

        // Матриця (n x 7) * вектор (7 x 1), заповнений 1/7 = стовпчик середніх за тиждень (n x 1)
        static MyMatrix GetWeeklyMeans()
        {
            double[,] weights = new double[temps.Width, 1];
            for (int j = 0; j < temps.Width; j++)
                weights[j, 0] = 1.0 / temps.Width;
            return temps * new MyMatrix(weights);
        }

        static void Compare(int a, int b)
        {
            MyMatrix weekly = GetWeeklyMeans();
            double ta = weekly[a, 0];
            double tb = weekly[b, 0];
            double diff = ta - tb;

            Console.WriteLine(cities[a].Name + ": " + ta.ToString("F1") + " °C");
            Console.WriteLine(cities[b].Name + ": " + tb.ToString("F1") + " °C");

            if (Math.Abs(diff) < 0.05)
                Console.WriteLine("Середня температура за тиждень однакова.");
            else if (diff > 0)
                Console.WriteLine("У " + cities[a].Name + " в середньому тепліше на " + diff.ToString("F1") + " °C");
            else
                Console.WriteLine("У " + cities[b].Name + " в середньому тепліше на " + (-diff).ToString("F1") + " °C");
        }

        static int ReadCityIndex(string text)
        {
            Console.Write(text + " (1-" + cities.Count + "): ");
            int n = int.Parse(Console.ReadLine());
            if (n < 1 || n > cities.Count)
                throw new IndexOutOfRangeException("Міста з номером " + n + " немає");
            return n - 1;
        }
    }
}