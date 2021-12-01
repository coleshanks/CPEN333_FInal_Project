using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomWeb;
using System.Threading;

namespace AmazoomTrial
{
    static class Program_Test
    {
        static void Main()
        {
            RobotTest TestCase = new RobotTest();
            TestCase.TestRestock();
            int obj = DatabaseInterface.InventoryNumber("Halo");
            Console.WriteLine("{0}", obj);
        }
    }
}
