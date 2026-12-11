using Tyuiu.PuzeyichukYA.Sprint3.Task7.V4.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint3.Task7.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Пузейчук Я. А. | ПИНб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИНб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вычислить значения функции F(x) на диапазоне от -5 до 5 с шагом 1.      *");
            Console.WriteLine("* При делении на ноль вернуть 0. Округлить до двух знаков.                *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            double[] result = ds.GetMassFunction(startValue, stopValue);

            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("*       X       |       F(X)                                              *");
            Console.WriteLine("***************************************************************************");

            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine("* {0,10}     | {1,10:F2}                                             *",
                    startValue + i, result[i]);
            }

            Console.WriteLine("***************************************************************************");

            Console.ReadLine();
        }
    }
}