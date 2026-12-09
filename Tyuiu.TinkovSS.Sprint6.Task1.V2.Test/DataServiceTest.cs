using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task1.V2.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task1.V2.Test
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

            // x = 0 находится под индексом 5: (0 + 2.5) / (0 + 2) + 0 + 2 = 3.25
            Assert.AreEqual(3.25, res[5]);
        }
    }
}