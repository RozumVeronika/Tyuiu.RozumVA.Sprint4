using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint4.Task5.V25.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task5.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -4,  3,  0, -2,  1 },
                {  2, -1,  3, -4,  0 },
                {  1,  1, -3,  2, -1 },
                {  0, -2,  3,  3, -4 },
                { -1,  2,  0, -3,  1 }
            };

            int res = ds.Calculate(matrix);
            int wait = 22;

            Assert.AreEqual(wait, res);
        }
    }
}