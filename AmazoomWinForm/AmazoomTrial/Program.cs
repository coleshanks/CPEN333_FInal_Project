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
        public static TruckQueue deliveryTrucks = new TruckQueue(10);
        public static TruckQueue stockingTrucks = new TruckQueue(10);
        public static WarehouseList warehouseList = new WarehouseList(deliveryTrucks, stockingTrucks);
        public static Actions Functions = new Actions(ref warehouseList.warehouses, ref deliveryTrucks, ref stockingTrucks);
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        //static void Main()
        //{
        //    List<UpdateStockList> obj = DatabaseInterface.UpdateStockList();

        //    //for (int i = 0; i < obj.Count; i++)
        //    //{
        //    //    Console.WriteLine("{0}", obj[i].ItemName);
        //    //}

        //    //Initialization

        //    Application.EnableVisualStyles();
        //    Application.SetCompatibleTextRenderingDefault(false);
        //    Application.Run(new Login());
        //}
        public static void BuyProduct(string stringName)
        {
            Console.WriteLine("going to buy");
            Functions.BuyProduct(stringName);
            Console.WriteLine("bought {0}", stringName);
        }
        public static void StockItems()
        {
            Console.WriteLine("going to stock");
            Functions.StockProduct();
        }
    }

}