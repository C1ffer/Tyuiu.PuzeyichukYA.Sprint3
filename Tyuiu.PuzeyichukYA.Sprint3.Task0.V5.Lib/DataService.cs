using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.PuzeyichukYA.Sprint3.Task0.V5.Lib
{
    public class DataService : ISprint3Task0V5
    {
        public double GetSumSeries(int startValue, int stopValue)
        {
            double s = 0;
            for (int k = startValue; k <= stopValue; k++)
            {
                s += Math.Pow(1 / Math.Sin(k), 2);
            }
            return Math.Round(s, 3);
        }
    }
}