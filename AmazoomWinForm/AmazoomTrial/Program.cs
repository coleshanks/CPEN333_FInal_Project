using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomWeb;
using AmazoomTrial.Models;
using System.Threading;
using System.IO;
using AmazoomTrial.Properties;

namespace AmazoomTrial
{
    static class Program
    {
        public static TruckQueue listOfTrucks = new TruckQueue(10);
        public static List<Warehouse> testWarehouse = new List<Warehouse>();
        public static Actions Functions = new Actions(testWarehouse,listOfTrucks);

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            List<UpdateStockList> obj = DatabaseInterface.UpdateStockList();

            for (int i = 0; i < obj.Count; i++)
            {
                Console.WriteLine("{0}", obj[i].ItemName);
            }

            DatabaseInterface.InventoryChange("Dimetrodon skull", 2);
            //Initialization

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }

        public static void BuyProduct(string ItemName)
        {
            //int InventoryNumber = DatabaseInterface.InventoryNumber(ItemName);
            int warehouseNumber = DatabaseInterface.FindWarehouseID(ItemName);
            //if (InventoryNumber > 0)
            //{
            Robot holderRobot;
            if (warehouseList[warehouseNumber].robotInWarehouse.TryPop(out holderRobot) == true)
            {
                Task thread = new Task(() => holderRobot.grabItem(ItemName, RobotDictionaryXcoord, RobotDictionaryYcoord));
            }
            else
            {
                ShowError();
            }
        }

        public static void ShowError()
        {
            MessageBox.Show("Item out of stock");
        }
    }
}