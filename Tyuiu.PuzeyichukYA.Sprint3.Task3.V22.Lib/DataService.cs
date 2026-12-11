using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.PuzeyichukYA.Sprint3.Task3.V22.Lib
{
    public class DataService : ISprint3Task3V22
    {
        public int GetMaxCharCount(string value, char item)
        {
            int max = 0;
            int current = 0;
            foreach (char c in value)
            {
                if (c == item)
                {
                    current++;
                    if (current > max) max = current;
                }
                else
                {
                    current = 0;
                }
            }
            return max;
        }
    }
}