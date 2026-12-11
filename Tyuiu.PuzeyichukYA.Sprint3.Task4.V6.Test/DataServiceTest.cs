using Tyuiu.PuzeyichukYA.Sprint3.Task4.V6.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint3.Task4.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(-5, 5);
            double wait = 8.995;
            Assert.AreEqual(wait, res);
        }
    }
}