using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint4.Task6.V4.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task6.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            string[] array =
            [
                "Москва",
                "Санкт Петербург",
                "Новосибирск",
                "Екатеринбург",
                "Нижний Новгород",
                "Казахстан",
                "Самара"
            ];

            string[] res = ds.Calculate(array);
            string[] wait = ["Москва", "Самара"];

            CollectionAssert.AreEqual(wait, res);
        }
    }
}