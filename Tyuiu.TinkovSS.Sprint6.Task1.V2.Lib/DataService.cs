using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task1.V2.Lib
{
    public class DataService : ISprint6Task1V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y = GetFunction(x);
                valueArray[count] = y;
                count++;
            }
            return valueArray;
        }

        public double GetFunction(double x)
        {
            double denominator = Math.Sin(x) + 2;
            if (denominator == 0)
            {
                return 0;
            }
            double res = (5 * x + 2.5) / denominator + 2 * x + 2;
            return Math.Round(res, 2);
        }
    }
}