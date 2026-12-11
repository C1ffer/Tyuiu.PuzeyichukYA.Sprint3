using Tyuiu.PuzeyichukYA.Sprint3.Task2.V6.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint3.Task2.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();
            double res = ds.GetMultiplySeries(0.25, 1, 10);
            double wait = 0.019;
            Assert.AreEqual(wait, res);
        }
    }
}