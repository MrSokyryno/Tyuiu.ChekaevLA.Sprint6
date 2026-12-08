using System.Collections.Generic;
using System;

namespace Tyuiu.ChekaevLA.Sprint6.Task3.V17.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task3V17
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int targetCol = 3; // Четвёртый столбец (нумерация с 0)

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = i + 1; j < rows; j++)
                {
                    if (matrix[i, targetCol] > matrix[j, targetCol])
                    {
                        int temp = matrix[i, targetCol];
                        matrix[i, targetCol] = matrix[j, targetCol];
                        matrix[j, targetCol] = temp;
                    }
                }
            }

            return matrix;
        }
    }
}
