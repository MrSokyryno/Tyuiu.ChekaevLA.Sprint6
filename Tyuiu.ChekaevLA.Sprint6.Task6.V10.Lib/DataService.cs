using System;
using System.Linq;
using System.IO;


namespace Tyuiu.ChekaevLA.Sprint6.Task6.V10.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task6V10
    {
        public string CollectTextFromFile(string path)
        {
            string str = File.ReadAllText(path);

            // Разделители слов (пробелы, переносы строк, знаки препинания)
            char[] separators = new char[] { ' ', '\r', '\n', '\t', ',', '.', '!', '?', ';', ':', '-', '(', ')', '"' };

            string[] words = str.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            // Отбираем слова, содержащие букву 'w' (в любом регистре)
            var resultWords = words.Where(word => word.IndexOf("w", StringComparison.OrdinalIgnoreCase) >= 0);

            return string.Join(" ", resultWords);
        }
    }
}
