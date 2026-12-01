using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.SprintAP.Sprint0.Task5.V0.Lib;
namespace Tyuiu.SprintAP.Sprint0.Task5.V0.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
                public void CheckAdditionValid()
                {
                    Assert.AreEqual(10, DataService.Addition(5, 5));

                }
        [TestMethod]
        public void CheckSubtractionValid()
        {
            Assert.AreEqual(0, DataService.Subtraction(5, 5));

        }
        [TestMethod]
        public void CheckMultiplicationValid()
        {
            Assert.AreEqual(25, DataService.Multiplication(5, 5));

        }
        [TestMethod]
        public void CheckDivisionValid()
        {
            Assert.AreEqual(1, DataService.Division(5, 5));

        }
    }
}
