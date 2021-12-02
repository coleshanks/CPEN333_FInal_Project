using System;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace AmazoomWeb
{
    public class Actions
    {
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
                if(warehouseList[warehouseNumber].robotInWarehouse.TryPop(out holderRobot)==true){
                    Console.WriteLine("sending a robot");
                    Action<object> action = (object obj) => { holderRobot.grabItem(ItemName, warehouseList[warehouseNumber].RobotDictionaryXcoord, warehouseList[warehouseNumber].RobotDictionaryYcoord); };
                    Task thread = new Task(action, "alpha");
                    thread.Start();
                    //thread.Wait();
                    //holderRobot.grabItem(ItemName,warehouseList[warehouseNumber].RobotDictionaryXcoord,warehouseList[warehouseNumber].RobotDictionaryYcoord);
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
                string ItemName = DatabaseInterface.NameFromID(restockProduct);
                int ItemWeight = DatabaseInterface.WeightFromID(restockProduct);
                int ItemVolume = DatabaseInterface.VolumeFromID(restockProduct);
                int ItemX = DatabaseInterface.XFromID(restockProduct);
                int ItemY = DatabaseInterface.YFromID(restockProduct);
                int WarehousNum = DatabaseInterface.WarehouseFromID(restockProduct);
                Item StockItem = new Item(ItemName,0,ItemWeight,ItemVolume);

                Console.WriteLine("Item: {0} being restocked", ItemName);

                for ( int i = 0; i<3; i++){
                    holderTruck.TruckItems.Enqueue(StockItem);
                }

                for (int i = 0; i<3; i++){
                    Robot holderRobot;
                    if(warehouseList[WarehousNum].robotInWarehouse.TryPop(out holderRobot) == true){
                        //Task task = new Task(() => holderRobot.stockItem(holderTruck,ItemX,ItemY,warehouseList[WarehousNum].RobotDictionaryXcoord,warehouseList[WarehousNum].RobotDictionaryYcoord));
                        //task.Start();
                        holderRobot.stockItem(holderTruck, ItemX, ItemY, warehouseList[WarehousNum].RobotDictionaryXcoord, warehouseList[WarehousNum].RobotDictionaryYcoord);
                    }
                }
                restockProduct = DatabaseInterface.WarehouseStock();
            }
            Console.WriteLine("All items now stocked");
        }

        public static void ShowError()
        {

        }
    }
}
