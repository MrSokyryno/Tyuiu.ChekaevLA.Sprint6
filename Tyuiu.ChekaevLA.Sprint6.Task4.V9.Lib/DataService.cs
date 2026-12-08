using System;

namespace Tyuiu.ChekaevLA.Sprint6.Task4.V9.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task4V9
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2 * x;
                if (denominator == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = ((2 * x - 3) / denominator) + 5 * x - Math.Sin(x);
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
