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
            List <Task> taskList = new List<Task>();

                for (int i = 0; i < 5; i++)
                {
                    taskList.Add(new Task(() => TestCase.TestBuy("Kotatsu")));
                }
                for (int i = 0; i < 5; i++)
                {

                    taskList[i].Start();
                    //taskList[i].Join();
                }

                int obj = DatabaseInterface.InventoryNumber("Kotatsu");
                Console.WriteLine("{0}", obj);
                for (int i = 0; i < 5; i++)
                {
                    taskList[i].Wait();
                }

                taskList.Clear();
                for (int i = 0; i < 5; i++)
                {
                    taskList.Add(new Task(() => TestCase.TestBuy("Kotatsu")));
                }
                for (int i = 0; i < 5; i++)
                    {

                        taskList[i].Start();
                        //taskList[i].Join();
                    }
                for (int i = 0; i < 5; i++)
                {
                    taskList[i].Wait();
                }
        }
    }
}
