using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
namespace AmazoomWeb
{
    public class Actions
    {
        Mutex mutex = new Mutex();
        public static List<Warehouse> warehouseList;
        public static TruckQueue ListOfTrucks;
        public Actions(List<Warehouse> warehouses,TruckQueue truckList)
        {
            warehouseList = warehouses;
            ListOfTrucks = truckList;

        }
        public void BuyProduct (string ItemName){
          int InventoryNumber = DatabaseInterface.InventoryNumber(ItemName);
          int warehouseNumber = DatabaseInterface.FindWarehouseID(ItemName);
          if (InventoryNumber > 0 )
          {
              Console.WriteLine("there is stock");
              Console.WriteLine("it is in warehouse {0} ",warehouseNumber);
              Console.WriteLine("There are {0}", InventoryNumber);
                
                Robot holderRobot;
                bool check = false;
                check = warehouseList[warehouseNumber].robotInWarehouse.TryPop(out holderRobot);
                

                if (check == true){
                    //mutex.WaitOne();
                    Console.WriteLine("sending a robot");
                    Console.WriteLine("Robot number = {0}", warehouseList[warehouseNumber].robotInWarehouse.Count);
                    holderRobot.grabItem(ItemName,warehouseList[warehouseNumber].RobotDictionaryXcoord,warehouseList[warehouseNumber].RobotDictionaryYcoord);
                    //mutex.ReleaseMutex();
                }
            else{
                Console.WriteLine("no stock");
               ShowError();
            }
                
            }
          else
          {
            ShowError();
          }
       }
      
      public void StockProduct(){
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
                  Task task = new Task(() => holderRobot.stockItem(holderTruck,ItemX,ItemY,warehouseList[WarehousNum].RobotDictionaryXcoord,warehouseList[WarehousNum].RobotDictionaryYcoord));
                  }
               }
               //go restock
               ListOfTrucks.TruckList.TryDequeue(out holderTruck);
            }
            restockProduct = DatabaseInterface.WarehouseStock();
         }
         

      }
        public static void ShowError(){
            MessageBox.Show("Item out of stock");
        }
    }
}
