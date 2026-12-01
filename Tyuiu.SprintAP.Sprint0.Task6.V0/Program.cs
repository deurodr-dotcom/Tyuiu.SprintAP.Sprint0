using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.SprintAP.Sprint0.Task6.V0.Lib;

namespace Tyuiu.SprintAP.Sprint0.Task6.V0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numsArray = new int[] { 1, 2, 3, 4, 5 };
            Console.WriteLine("Massive elements of addiction = " + DataService.AdditionArray(numsArray));
            Console.WriteLine("Massive elements of subtraction = " + DataService.SubtractionArray(numsArray));
            Console.WriteLine("Massive elements of multiplication = " + DataService.MultiplicationArray(numsArray));
            Console.ReadKey();
        }
    }
}
