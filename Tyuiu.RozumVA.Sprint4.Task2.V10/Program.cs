using Tyuiu.RozumVA.Sprint4.Task2.V10.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task2.V10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы. (генератор случайных чисел)                   *");
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #10                                                             *");
            Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
            Console.WriteLine("***************************************************************************");

            Random rnd = new Random();
            int len = 13;
            int[] numsArray = new int[len];

            for (int i = 0; i < len; i++)
            {
                numsArray[i] = rnd.Next(1, 7);
            }

            Console.WriteLine("Исходный массив: " + string.Join(", ", numsArray));

            DataService ds = new DataService();
            int res = ds.Calculate(numsArray);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Произведение нечётных элементов = " + res);
            Console.ReadKey();
        }
    }
}