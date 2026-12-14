using System;
using System.Globalization;
using System.Text;

namespace _1block_2lab_1sem_2year
{
    public class WeatherForecast
    {
        private string[] dates;
        private double[] minTemps;
        private double[] maxTemps;
        private double[] meanTemps;

        public WeatherForecast(string[] dates, double[] minTemps, double[] maxTemps, double[] meanTemps)
        {
            if (dates == null || minTemps == null || maxTemps == null || meanTemps == null)
                throw new ArgumentException("Масиви прогнозу не можуть бути null");
            if (dates.Length == 0)
                throw new ArgumentException("Порожній прогноз");
            if (minTemps.Length != dates.Length || maxTemps.Length != dates.Length || meanTemps.Length != dates.Length)
                throw new ArgumentException("Масиви прогнозу мають різну довжину");

            this.dates = (string[])dates.Clone();
            this.minTemps = (double[])minTemps.Clone();
            this.maxTemps = (double[])maxTemps.Clone();
            this.meanTemps = (double[])meanTemps.Clone();
        }

        public int Days { get { return dates.Length; } }

        private void CheckDay(int i)
        {
            if (i < 0 || i >= Days)
                throw new IndexOutOfRangeException($"Дня {i} немає в прогнозі на {Days} днів");
        }

        public string getDate(int i)
        {
            CheckDay(i);
            return dates[i];
        }

        public double getMin(int i)
        {
            CheckDay(i);
            return minTemps[i];
        }

        public double getMax(int i)
        {
            CheckDay(i);
            return maxTemps[i];
        }

        public double getMean(int i)
        {
            CheckDay(i);
            return meanTemps[i];
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Days; i++)
            {
                sb.Append(dates[i]);
                sb.Append(": мін ").Append(minTemps[i].ToString("F1"));
                sb.Append(", макс ").Append(maxTemps[i].ToString("F1"));
                sb.Append(", середня ").Append(meanTemps[i].ToString("F1"));
                if (i < Days - 1) sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}