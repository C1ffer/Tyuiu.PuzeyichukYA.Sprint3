using Tyuiu.PuzeyichukYA.Sprint3.Task0.V5.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint3.Task0.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService ds = new DataService();
            double res = ds.GetSumSeries(1, 10);
            double wait = 81.0826;
            Assert.AreEqual(wait, res, 0.0001);
        }
    }
}