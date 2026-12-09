using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task0.V5.Lib
{
    public class DataService : ISprint6Task0V5
    {
        public double Calculate(int x)
        {
            return GetFunction(x);
        }

        public double GetFunction(double x)
        {
            double res = -1.4 * Math.Pow(x, 3) + 2.3 * Math.Pow(x, 2) + 0.6 * x;
            return Math.Round(res, 3);
        }

        public double[] GetMassFunction(int start, int stop)
        {
            throw new NotImplementedException();
        }
    }
}