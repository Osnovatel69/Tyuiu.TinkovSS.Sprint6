using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task5.V7.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "3\n7,1234\n5\n12\n-4\n5,001");

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);

            double[] wait = { 7.123, 12, 5.001 };
            CollectionAssert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}