using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.PuzeyichukYA.Sprint3.Task7.V4.Lib
{
    public class DataService : ISprint3Task7V4
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] res = new double[len];

            for (int i = 0; i < len; i++)
            {
                double x = startValue + i;
                double znam = Math.Cos(x) + x;

                if (znam == 0)
                {
                    res[i] = 0;
                }
                else
                {
                    res[i] = Math.Round((2 * x + 6) / znam - 3, 2);
                }
            }

            return res;
        }
    }
}
