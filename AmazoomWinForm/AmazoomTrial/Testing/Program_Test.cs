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
        public static RobotTest TestCase = new RobotTest();
        public static List<Task> taskList = new List<Task>();
        //static void Main()
        //{
        //    //stockTest();
        //    //    buyTest();
        //    //addItem();

        //}
        public static void stockTest()
        {
            for (int i = 0; i < 1; i++)
            {
                taskList.Add(new Task(() => TestCase.TestRestock()));
            }
            for (int i = 0; i < 1; i++)
            {

                taskList[i].Start();
            }

            for (int i = 0; i < 1; i++)
            {
                taskList[i].Wait();
            }
        }
        public static void buyTest()
        {
            for (int i = 0; i < 10; i++)
            {
                taskList.Add(new Task(() => TestCase.TestBuy("Kotatsu")));
            }
            for (int i = 0; i < 10; i++)
            {

        //        taskList[i].Start();
        //    }

                int obj = DatabaseInterface.InventoryNumber("Kotatsu");
                Console.WriteLine("{0}", obj);
                for (int j = 0; j < 10; j++)
                {
                    taskList[i].Wait();
                }
            }
        }

        public static void addItem()
        {
            string item = "Left eyebrow";
            Warehouse.addProduct(2, item);
        }
    }
}
