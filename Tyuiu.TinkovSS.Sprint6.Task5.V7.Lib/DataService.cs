using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        private static readonly char[] separator = new char[] { ' ', '\n', '\r', '\t', ';' };

        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] parts = text.Split(separator,
                StringSplitOptions.RemoveEmptyEntries);

            List<double> list = new List<double>();
            foreach (string part in parts)
            {
                double value = double.Parse(part.Replace(',', '.'), CultureInfo.InvariantCulture);
                if (value > 5)
                {
                    list.Add(Math.Round(value, 3));
                }
            }
            return list.ToArray();
        }
    }
}