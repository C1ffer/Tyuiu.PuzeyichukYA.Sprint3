using Tyuiu.PuzeyichukYA.Sprint3.Task1.V16.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint3.Task1.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSeries()
        {
            DataService ds = new DataService();
            double res = ds.GetSumSeries(0.7, 1, 15);
            double wait = 15.948;
            Assert.AreEqual(wait, res);
        }
    }
}