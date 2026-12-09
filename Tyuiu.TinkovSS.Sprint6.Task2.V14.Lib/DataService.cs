using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task2.V14.Lib
{
    public class DataService : ISprint6Task2V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                valueArray[count] = GetFunction(x);
                count++;
            }
            return valueArray;
        }

        public double GetFunction(double x)
        {
            double denominator = 2 * x - 0.5;
            if (denominator == 0)
            {
                return 0;
            }
            double res = 5 - 3 * x + (1 + Math.Sin(x)) / denominator;
            return Math.Round(res, 2);
        }
    }
}