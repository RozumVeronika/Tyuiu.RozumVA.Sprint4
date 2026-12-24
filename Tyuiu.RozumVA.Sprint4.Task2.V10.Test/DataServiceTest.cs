using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint4.Task2.V10.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task2.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] numsArray = { 1, 2, 3, 4, 5, 6, 1, 3, 5, 2, 4, 6, 3 };
            int res = ds.Calculate(numsArray);
            int wait = 1 * 3 * 5 * 1 * 3 * 5 * 3;

            Assert.AreEqual(wait, res);
        }
    }
}