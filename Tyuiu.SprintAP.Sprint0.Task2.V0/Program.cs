using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Tyuiu.SprintAP.Sprint0.Task2.V0.Lib;
namespace Tyuiu.SprintAP.Sprint0.Task2.V0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(DataService.GetMessage("Deuro"));
            Console.ReadKey();            
        }
    }
}
