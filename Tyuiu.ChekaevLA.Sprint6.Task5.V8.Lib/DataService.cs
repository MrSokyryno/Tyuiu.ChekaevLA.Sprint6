using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Tyuiu.ChekaevLA.Sprint6.Task5.V8.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task5V8
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> numsList = new List<double>();

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Универсальный парсинг, чтобы не упасть ни на запятой, ни на точке
                    string normalized = line.Trim().Replace(',', '.');
                    double val = Convert.ToDouble(normalized, CultureInfo.InvariantCulture);

                    if (val < 0)
                    {
                        numsList.Add(Math.Round(val, 3));
                    }
                }
            }

            return numsList.ToArray();
        }
    }
}
