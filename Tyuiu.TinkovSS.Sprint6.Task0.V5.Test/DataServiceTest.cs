using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task0.V5.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task0.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetFunction()
        {
            DataService ds = new DataService();
            double x = 5;
            double res = ds.GetFunction(x);
            double wait = -114.5;
            Assert.AreEqual(wait, res);
        }
    }
}