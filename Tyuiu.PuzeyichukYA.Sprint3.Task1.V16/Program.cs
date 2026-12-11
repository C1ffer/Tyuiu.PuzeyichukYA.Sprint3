using Tyuiu.PuzeyichukYA.Sprint3.Task1.V16.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint3.Task1.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Пузейчук Я. А. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Оператор цикла while                                              *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИНб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, используя цикл while, которая вычисляет сумму       *");
            Console.WriteLine("* ряда по формуле S = сумма по i от 1 до 15 от (x^2 * sin i) + 1,         *");
            Console.WriteLine("* при x = 0,7.                                                            *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ВХОДНЫЕ ДАННЫЕ:                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* x = 0,7                                                                 *");
            Console.WriteLine("* i = от 1 до 15                                                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int startValue = 1;
            int stopValue = 15;
            double x = 0.7;

            Console.WriteLine(ds.GetSumSeries(x, startValue, stopValue));

            Console.ReadLine();
        }
    }
}