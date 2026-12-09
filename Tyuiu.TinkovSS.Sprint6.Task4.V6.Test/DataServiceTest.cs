using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task4.V6.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task4.V6.Test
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

            // x = 0 под индексом 5: 3 * 1 / (-0,5) + 0 - 0 - 2 = -8
            Assert.AreEqual(-8.0, res[5]);
        }
    }
}