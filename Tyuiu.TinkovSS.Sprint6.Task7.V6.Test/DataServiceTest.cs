using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task7.V6.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task7.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path,
                "1;2;3\n" +
                "4;5;6\n" +
                "7;8;9\n" +
                "1;1;1\n" +
                "2;2;2\n" +
                "3;3;3\n" +
                "6;5;6\n" +
                "9;9;9");

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            int[,] wait = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 },
                { 1, 1, 1 },
                { 2, 2, 2 },
                { 3, 3, 3 },
                { 6, 0, 6 },
                { 9, 9, 9 }
            };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}