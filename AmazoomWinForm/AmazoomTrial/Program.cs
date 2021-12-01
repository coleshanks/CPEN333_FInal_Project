using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomWeb;
using AmazoomTrial.Models;
using System.Threading;

namespace AmazoomTrial
{
    static class Program
    {
        //    public static Dictionary<int, int> RobotDictionaryXcoord;
        //    public static Dictionary<int, int> RobotDictionaryYcoord;
        //    public static List<Warehouse> warehouseList = new List<Warehouse>();
        //    public static List<Thread> ThreadList = new List<Thread>();

        //    /// <summary>
        //    /// The main entry point for the application.
        //    /// </summary>
        //    [STAThread]
        //        static void Main()
        //    {
        //        List<UpdateStockList> obj = DatabaseInterface.UpdateStockList();

        //        for (int i = 0; i < obj.Count; i++)
        //        {
        //            Console.WriteLine("{0}", obj[i].ItemName);
        //        }


        //        //Initialization

        //        Console.Write("Insert number of robots = ");
        //        //int robotNum = Convert.ToInt32(Console.ReadLine());

        //        //Console.Write("Insert number of trucks = ");
        //        //int truckNum = Convert.ToInt32(Console.ReadLine());
        //        //TruckQueue ListOfTrucks = new TruckQueue(truckNum);

        //        //Console.Write("Insert number of warehouses = ");
        //        //int warehouseNum = DatabaseInterface.WarehouseLoad();
        //        //for (int i = 0; i <= warehouseNum; i++)
        //        //{
        //        //    int warehouseXsize = DatabaseInterface.warehouseXsize(i);
        //        //    int warehouseYsize = DatabaseInterface.warehouseYsize(i);

        //        //    warehouseList.Add(new Warehouse(warehouseXsize, warehouseYsize, robotNum, i, ref ListOfTrucks));
        //        //}

        //        Application.EnableVisualStyles();
        //        Application.SetCompatibleTextRenderingDefault(false);
        //        Application.Run(new Login());
        //    }

        //    public static void BuyProduct(string ItemName)
        //    {
        //        int InventoryNumber = DatabaseInterface.InventoryNumber(ItemName);
        //        int warehouseNumber = DatabaseInterface.FindWarehouseID(ItemName);
        //        if (InventoryNumber > 0)
        //        {
        //            Robot holderRobot;
        //            if (warehouseList[warehouseNumber].robotInWarehouse.TryPop(out holderRobot) == true)
        //            {
        //                Task thread = new Task(() => holderRobot.grabItem(ItemName, RobotDictionaryXcoord, RobotDictionaryYcoord));
        //            }
        //            else
        //            {
        //                ShowError();
        //            }
        //        }
        //        else
        //        {
        //            ShowError();
        //        }
        //    }

        //    public static void ShowError()
        //    {
        //        MessageBox.Show("Item out of stock");
        //    }
    }

}