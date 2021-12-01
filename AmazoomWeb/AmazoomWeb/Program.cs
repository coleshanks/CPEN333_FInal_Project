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
using System.Threading;

namespace AmazoomWeb
{
    public class Program
    {
      //  public static List<Warehouse> warehouseList = new List<Warehouse>();
      //  public static List<Thread> ThreadList = new List<Thread>();
      //  public static int truckNum = 10;
      //  public static int robotNum = 10;
      //  public static TruckQueue ListOfTrucks = new TruckQueue(truckNum);
       public static void Main(string[] args)
      {

      //   DatabaseInterface.InventoryChange("Bowl",3);    

      //  //Initialization

      //  int warehouseNum = DatabaseInterface.WarehouseLoad();
      //  for (int i = 0; i <= warehouseNum; i++)
      //   {
      //      int warehouseXsize = DatabaseInterface.warehouseXsize(i);
      //      int warehouseYsize = DatabaseInterface.warehouseYsize(i);

      //      warehouseList.Add(new Warehouse(warehouseXsize, warehouseYsize, robotNum, i, ref ListOfTrucks));
      //   }
         RobotTest TestCase = new RobotTest();
         TestCase.TestBuy();
         int obj = DatabaseInterface.InventoryNumber("Halo");
         Console.WriteLine("{0}",obj);


       }

    }
}

