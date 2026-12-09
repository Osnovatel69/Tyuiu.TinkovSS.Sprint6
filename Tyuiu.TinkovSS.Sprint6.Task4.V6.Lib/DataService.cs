using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task4.V6.Lib
{
    public class DataService : ISprint6Task4V6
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
            double denominator = 4 * x - 0.5;
            if (denominator == 0)
            {
                return 0;
            }
            double res = 3 * Math.Cos(x) / denominator + Math.Sin(x) - 5 * x - 2;
            return Math.Round(res, 2);
        }
    }
}