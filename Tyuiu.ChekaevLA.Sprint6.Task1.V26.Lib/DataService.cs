using System;

namespace Tyuiu.ChekaevLA.Sprint6.Task1.V26.Lib
{
    public class DataService : tyuiu.cources.programming.interfaces.Sprint6.ISprint6Task1V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] list = new double[11];
            int index = 0;
            for (int i = startValue; i<stopValue+1; i++) 
            {
                list[index] = Math.Round((2*Math.Cos(i)+2)/(2*i-1) + Math.Cos(i) - 5*i + 3, 2);
                index++;
            }
            return list;
        }
    }
}
