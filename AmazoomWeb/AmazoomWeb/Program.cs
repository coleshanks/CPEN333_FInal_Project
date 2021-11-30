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
       public static Dictionary<int,int> RobotDictionaryXcoord;
       public static Dictionary<int,int> RobotDictionaryYcoord;
       public static List<Warehouse> warehouseList = new List<Warehouse>();
       public static List<Thread> ThreadList = new List<Thread>();
       public static int truckNum = 10;
       public static int robotNum = 10;
       public static TruckQueue ListOfTrucks = new TruckQueue(truckNum);
       public static void Main(string[] args)
    {
        int obj = DatabaseInterface.InventoryNumber("Apron");
        DatabaseInterface.InventoryChange("Bowl",3);    
        Console.WriteLine("{0}",obj);
       //Initialization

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
          int InventoryNumber = DatabaseInterface.InventoryNumber(ItemName);
          int warehouseNumber = DatabaseInterface.FindWarehouseID(ItemName);
          if (InventoryNumber > 0 )
          {
            Robot holderRobot;
            if(warehouseList[warehouseNumber].robotInWarehouse.TryPop(out holderRobot)==true){
               Task thread = new Task(() => holderRobot.grabItem(ItemName,RobotDictionaryXcoord,RobotDictionaryYcoord));
            }
            else{
               ShowError();
            }
          }
          else
          {
            ShowError();
          }
       }
      
      public static void StockProduct(){
         int restockProduct = DatabaseInterface.WarehouseStock();
         while(restockProduct > 0){
            Truck holderTruck;
            ListOfTrucks.TruckList.TryPeek(out holderTruck);
            while(holderTruck.truckVolumeCapacity < holderTruck.maxVolume && holderTruck.truckWeightCapacity < holderTruck.maxWeight){
               string ItemName = DatabaseInterface.NameFromID(restockProduct);
               int ItemWeight = DatabaseInterface.WeightFromID(restockProduct);
               int ItemVolume = DatabaseInterface.VolumeFromID(restockProduct);
               int ItemX = DatabaseInterface.XFromID(restockProduct);
               int ItemY = DatabaseInterface.YFromID(restockProduct);
               int WarehousNum = DatabaseInterface.WarehouseFromID(restockProduct);
               Item StockItem = new Item(ItemName,0,ItemWeight,ItemVolume);
               for( int i = 0; i<3; i++){
                  holderTruck.TruckItems.Enqueue(StockItem);
               }
               for (int i = 0; i<3; i++){
               Robot holderRobot;
               if(warehouseList[WarehousNum].robotInWarehouse.TryPop(out holderRobot) == true){
                  Task task = new Task(() => holderRobot.stockItem(holderTruck,ItemX,ItemY,RobotDictionaryXcoord,RobotDictionaryYcoord));
                  }
               }
               //go restock
               ListOfTrucks.TruckList.TryDequeue(out holderTruck);
            }
            restockProduct = DatabaseInterface.WarehouseStock();
         }

      }

		public static void ShowError(){

       }


    }
}

