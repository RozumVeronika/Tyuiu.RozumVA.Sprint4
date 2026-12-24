using Tyuiu.RozumVA.Sprint4.Task1.V16.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task1.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы. (ввод с клавиатуры)                           *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
            Console.WriteLine("***************************************************************************");

            int len = 13;
            int[] numsArray = new int[len];

            for (int i = 0; i < len; i++)
            {
                Console.Write($"Введите значение {i + 1}-го элемента массива (от 3 до 8): ");
                numsArray[i] = Convert.ToInt32(Console.ReadLine());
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