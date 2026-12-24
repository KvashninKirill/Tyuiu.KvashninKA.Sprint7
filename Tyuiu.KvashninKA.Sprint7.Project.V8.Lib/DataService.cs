using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;

namespace Tyuiu.KvashninKA.Sprint7.Project.V8.Lib
{
    public class DataService
    {
        public List<string[]> LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            List<string[]> trips = new List<string[]>();

            if (lines.Length == 0)
            {
                throw new FormatException("Файл пустой");
            }

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] row = lines[i].Split(';');

                if (row.Length != 10)
                {
                    throw new FormatException("Ошибка в строке " + (i + 1));
                }

                trips.Add(row);
            }

            return trips;
        }
        public void SaveToFile(string path, List<string[]> trips)
        {
            string[] lines = new string[trips.Count + 1];

            lines[0] = "Дата выезда;Дата прибытия;Госномер;Марка автомобиля;Водитель;Откуда;Куда;Пробег;Масса груза;Топливо";

            for (int i = 0; i < trips.Count; i++)
            {
                lines[i + 1] = string.Join(";", trips[i]);
            }

            File.WriteAllLines(path, lines);
        }

        public decimal[] GetStatistics(List<string[]> trips)
        {
            if (trips.Count == 0)
            {
                return new decimal[4];
            }

            decimal sum = 0;
            decimal min = decimal.MaxValue;
            decimal max = decimal.MinValue;

            for (int i = 0; i < trips.Count; i++)
            {
                decimal distance = decimal.Parse(
                    trips[i][7].Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                sum += distance;

                if (distance < min)
                {
                    min = distance;
                }

                if (distance > max)
                {
                    max = distance;
                }
            }

            decimal average = sum / trips.Count;

            return new decimal[] { sum, average, min, max };
        }
        public List<string[]> Search(List<string[]> trips, string search)
        {
            List<string[]> result = new List<string[]>();

            search = search.Trim().ToLower();

            foreach (string[] row in trips)
            {
                string text = string.Join(" ", row).ToLower();

                if (text.Contains(search))
                {
                    result.Add(row);
                }
            }

            return result;
        }
        public List<string> GetDestinations(List<string[]> trips)
        {
            List<string> cities = new List<string>();

            foreach (string[] row in trips)
            {
                string city = row[6].Trim();

                if (!cities.Contains(city, StringComparer.OrdinalIgnoreCase))
                {
                    cities.Add(city);
                }
            }

            cities.Sort();

            return cities;
        }
        public List<string[]> Filter(List<string[]> trips, string city)
        {
            List<string[]> result = new List<string[]>();

            foreach (string[] row in trips)
            {
                if (city == "" || row[6].Trim().Equals(city,
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(row);
                }
            }

            return result;
        }
        private int CompareValues(string first, string second, int column)
        {
            if (column == 0 || column == 1)
            {
                DateTime.TryParseExact(first, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None,
                    out DateTime date1);

                DateTime.TryParseExact(second, "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None,
                    out DateTime date2);

                return date1.CompareTo(date2);
            }

            if (column >= 7 && column <= 9)
            {
                decimal.TryParse(first.Replace(',', '.'),
                    NumberStyles.Number, CultureInfo.InvariantCulture,
                    out decimal number1);

                decimal.TryParse(second.Replace(',', '.'),
                    NumberStyles.Number, CultureInfo.InvariantCulture,
                    out decimal number2);

                return number1.CompareTo(number2);
            }

            return string.Compare(first, second, true);
        }
        public void Sort(List<string[]> trips, int column, bool ascending)
        {
            for (int i = 0; i < trips.Count - 1; i++)
            {
                for (int j = 0; j < trips.Count - 1 - i; j++)
                {
                    int result = CompareValues(
                        trips[j][column],
                        trips[j + 1][column],
                        column);

                    if ((ascending && result > 0) ||
                        (!ascending && result < 0))
                    {
                        string[] temp = trips[j];

                        trips[j] = trips[j + 1];

                        trips[j + 1] = temp;
                    }
                }
            }
        }
        public bool CheckRow(string[] row)
        {
            if (row.Length != 10)
            {
                return false;
            }

            foreach (string field in row)
            {
                if (string.IsNullOrWhiteSpace(field) || field.Contains(';'))
                {
                    return false;
                }
            }

            if (!DateTime.TryParseExact(row[0], "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None,
                out DateTime departure))
            {
                return false;
            }

            if (!DateTime.TryParseExact(row[1], "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None,
                out DateTime arrival))
            {
                return false;
            }

            if (departure > arrival)
            {
                return false;
            }

            for (int i = 7; i < 10; i++)
            {
                if (!decimal.TryParse(row[i].Replace(',', '.'),
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal number))
                {
                    return false;
                }

                if (number < 0 || (i == 7 && number == 0))
                {
                    return false;
                }
            }

            return true;
        }
        public List<KeyValuePair<string, decimal>> GetMileage(List<string[]> trips)
        {
            var totals = new Dictionary<string, decimal>(
                StringComparer.OrdinalIgnoreCase);

            foreach (string[] row in trips)
            {
                string city = row[6].Trim();

                decimal km = decimal.Parse(row[7].Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                if (!totals.ContainsKey(city))
                {
                    totals[city] = 0;
                }

                totals[city] += km;
            }

            return totals.OrderByDescending(pair => pair.Value)
                         .ThenBy(pair => pair.Key)
                         .Take(5)
                         .ToList();
        }
    }

}

   