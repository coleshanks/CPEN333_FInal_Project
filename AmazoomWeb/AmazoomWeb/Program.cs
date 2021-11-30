using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Newtonsoft.Json;

namespace AmazoomWeb
{
    public class Program
    {
       public static void Main(string[] args)
    {
        int obj = DatabaseInterface.InventoryNumber("Apron");
        DatabaseInterface.InventoryChange("Bowl",3);    
        Console.WriteLine("{0}",obj);
       //Initialization

       List<Warehouse> warehouseList = new List<Warehouse>();

       Console.Write("Insert number of robots = ");
       int robotNum = Convert.ToInt32(Console.ReadLine());

       Console.Write("Insert number of trucks = ");
       int truckNum = Convert.ToInt32(Console.ReadLine());
       TruckQueue ListOfTrucks = new TruckQueue(truckNum);

       Console.Write("Insert number of warehouses = ");
       int warehouseNum = DatabaseInterface.WarehouseLoad();
       for (int i = 0; i <= warehouseNum; i++)
        {
           int warehouseXsize = DatabaseInterface.warehouseXsize(i);
           int warehouseYsize = DatabaseInterface.warehouseYsize(i);

           warehouseList.Add(new Warehouse(warehouseXsize, warehouseYsize, robotNum, i, ref ListOfTrucks));
        }

    //    Console.WriteLine("{0}", warehouseList.Count());
    //    Console.WriteLine("{0}", ListOfTrucks.TruckList.Count());

    //    int totalRobotCount = 0;
    //    for (int i = 0; i < warehouseNum; i++)
    //    {
    //        totalRobotCount += warehouseList[i].robotInWarehouse.Count();
    //        // Console.WriteLine("{0}",totalRobotCount);
    //    }
    //    Console.WriteLine("{0}", totalRobotCount);


       }

       public static void BuyProduct (string ItemName){
          
       }


    }
}

