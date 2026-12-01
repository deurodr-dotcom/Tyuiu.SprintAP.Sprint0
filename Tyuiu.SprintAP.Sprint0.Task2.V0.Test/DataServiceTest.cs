using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.SprintAP.Sprint0.Task2.V0.Lib;

namespace Tyuiu.SprintAP.Sprint0.Task2.V0.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetMessageValid()
        {
            var name = "Deuro";
            var res = DataService.GetMessage(name);
            Assert.AreEqual("Привет..., Deuro", res);
        }
    }
}

