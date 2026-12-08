using System;

namespace Tyuiu.ChekaevLA.Sprint6.Task2.V26.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task2V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int index = 0;
            double[] matrix = new double[11];
            for (int i = startValue; i < stopValue + 1; i++)
            {
                matrix[index] = Math.Round(Math.Sin(i) + Math.Cos(2 * i) / 2 - 1.5 * i, 2);
                index++;
            }
            return matrix;
        }
    }
}
