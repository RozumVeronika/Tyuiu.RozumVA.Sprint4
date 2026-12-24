using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.RozumVA.Sprint4.Task0.V15.Lib
{
    public class DataService : ISprint4Task0V15
    {
        public int GetMultOddArrEl(int[] array)
        {
            int mult = 1;
            bool hasOdd = false;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 2 != 0)
                {
                    mult *= array[i];
                    hasOdd = true;
                }
            }

            return hasOdd ? mult : 0;
        }
    }
}