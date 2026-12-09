using System;
using System.IO;

namespace Tyuiu.ChekaevLA.Sprint6.Task7.V23.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task7V23
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);

            // Убираем лишние символы переноса строки и разбиваем на строки
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            // Заполняем матрицу из файла
            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            // В последнем столбце заменяем значения меньше 2 на 2
            int lastColumn = columns - 1;
            for (int r = 0; r < rows; r++)
            {
                if (arrayValues[r, lastColumn] < 2)
                {
                    arrayValues[r, lastColumn] = 2;
                }
            }

            return arrayValues;
        }
    }
}
