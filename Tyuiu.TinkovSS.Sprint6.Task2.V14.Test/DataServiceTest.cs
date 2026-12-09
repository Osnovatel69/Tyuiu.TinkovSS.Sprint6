using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task2.V14.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task2.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, res.Length);

            // x = 0 под индексом 5: 5 - 0 + (1 + 0) / (-0,5) = 3
            Assert.AreEqual(3, res[5]);
        }
    }
}