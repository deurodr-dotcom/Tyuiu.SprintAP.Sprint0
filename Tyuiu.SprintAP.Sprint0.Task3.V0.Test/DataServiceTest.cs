using Microsoft.VisualStudio.TestTools.UnitTesting;

using Tyuiu.SprintAP.Sprint0.Task3.V0.Lib;
namespace Tyuiu.SprintAP.Sprint0.Task3.V0.Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(10, DataService.Sum(5, 5));
        }
    }
}
