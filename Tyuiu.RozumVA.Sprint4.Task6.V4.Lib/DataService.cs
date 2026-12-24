using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.RozumVA.Sprint4.Task6.V4.Lib
{
    public class DataService : ISprint4Task6V4
    {
        public string[] Calculate(string[] array)
        {
            string[] result = Array.FindAll(array, item => item.Length < 7);
            return result;
        }
    }
}