using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint4.Task7.V15.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task7.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int rows = 4;
            int cols = 2;
            string str = "10293847";

            int res = ds.Calculate(rows, cols, str);
            int wait = 4;

            Assert.AreEqual(wait, res);
        }
    }
}