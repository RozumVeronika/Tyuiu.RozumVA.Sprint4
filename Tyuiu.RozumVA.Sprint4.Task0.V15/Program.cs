using Tyuiu.RozumVA.Sprint4.Task0.V15.Lib;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Одномерные массивы (статический ввод)                             *");
Console.WriteLine("* Задание #0                                                              *");
Console.WriteLine("* Вариант #15                                                             *");
Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
Console.WriteLine("***************************************************************************");

int[] numsArray = { 9, 8, 7, 6, 5, 7, 3, 2, 7, 3 };

Console.WriteLine("Исходный массив: " + string.Join(", ", numsArray));

DataService ds = new DataService();
int res = ds.GetMultOddArrEl(numsArray);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("Произведение нечётных элементов = " + res);