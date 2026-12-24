using Tyuiu.RozumVA.Sprint4.Task6.V4.Lib;

namespace Tyuiu.RozumVA.Sprint4.Task6.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
            Console.WriteLine("***************************************************************************");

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

            Console.WriteLine("Исходный массив: " + string.Join(", ", array));

            DataService ds = new DataService();
            string[] res = ds.Calculate(array);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Элементы длиной меньше 7 символов:");
            foreach (string item in res)
            {
                Console.WriteLine(item);
            }
            Console.ReadKey();
        }
    }
}