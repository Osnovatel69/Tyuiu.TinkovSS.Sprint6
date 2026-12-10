using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint6.Task6.V21.Lib;

namespace Tyuiu.TinkovSS.Sprint6.Task6.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "hello big world, green tree and Gold");

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);

            string wait = "big green Gold";
            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}