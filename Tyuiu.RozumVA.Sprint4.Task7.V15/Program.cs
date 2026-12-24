using Tyuiu.RozumVA.Sprint4.Task7.V15.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task7.V15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                  *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #15                                                             *");
            Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
            Console.WriteLine("***************************************************************************");

            int rows = 4;
            int cols = 2;
            int[,] mtrx = new int[rows, cols];
            string str = "10293847";

            Console.WriteLine($"Исходная строка: {str}");

            DataService ds = new DataService();
            int res = ds.Calculate(rows, cols, str);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Количество нечётных чисел = " + res);
            Console.ReadKey();
        }
    }
}