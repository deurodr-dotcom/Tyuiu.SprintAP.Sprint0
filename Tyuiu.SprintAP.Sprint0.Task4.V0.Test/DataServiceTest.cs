using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.SprintAP.Sprint0.Task4.V0.Lib;
namespace Tyuiu.SprintAP.Sprint0.Task4.V0.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckAdditionValid()
        {
            Assert.AreEqual(10, DataService.Addition(5, 5)); 

        }
        public void CheckSubtractionValid()
        {
            Assert.AreEqual(0, DataService.Subtraction(5, 5));

        }
        public void CheckMultiplicationValid()
        {
            Assert.AreEqual(25, DataService.Multiplication(5, 5));

        }
        public void CheckDivisionValid()
        {
            Assert.AreEqual(1, DataService.Division(5, 5));

        }
    }
}
