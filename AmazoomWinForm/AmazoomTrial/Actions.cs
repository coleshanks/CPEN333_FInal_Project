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
        public static TruckQueue QueueofDeliveryTrucks;
        public static TruckQueue QueueofStockingTrucks;

        public Actions(ref List<Warehouse> warehouses, ref TruckQueue deliveryTruck, ref TruckQueue stockingTruck)
        {
            warehouseList = warehouses;
            QueueofDeliveryTrucks = deliveryTruck;
            QueueofStockingTrucks = stockingTruck;

        }
        public void BuyProduct (string ItemName){
            
            int InventoryNumber = DatabaseInterface.InventoryNumber(ItemName) + 1;
            int warehouseNumber = DatabaseInterface.FindWarehouseID(ItemName);
            if (InventoryNumber > 0 )
            {
                Console.WriteLine("there is stock");
                Console.WriteLine("it is in warehouse {0} ",warehouseNumber);
                Console.WriteLine("There are {0}", InventoryNumber);

                mutex.WaitOne();
                Robot holderRobot;
                bool check = false;
                check = warehouseList[warehouseNumber].robotInWarehouse.TryPop(out holderRobot);
                mutex.ReleaseMutex();

                if (check == true){
                    Console.WriteLine("sending a robot");
                    Console.WriteLine("Robot number = {0}", warehouseList[warehouseNumber].robotInWarehouse.Count);
                    holderRobot.grabItem(ItemName,warehouseList[warehouseNumber].RobotDictionary);
                }
                else{
                Console.WriteLine("no stock");
                ShowError();
                }
                if (check == true)
                {
                    warehouseList[warehouseNumber].robotInWarehouse.Push(holderRobot);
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
                QueueofStockingTrucks.TruckList.TryPeek(out holderTruck);

                string ItemName = DatabaseInterface.NameFromID(restockProduct);
                int ItemWeight = DatabaseInterface.WeightFromID(restockProduct);
                int ItemVolume = DatabaseInterface.VolumeFromID(restockProduct);
                int ItemX = DatabaseInterface.XFromID(restockProduct);
                int ItemY = DatabaseInterface.YFromID(restockProduct);
                int WarehousNum = DatabaseInterface.WarehouseFromID(restockProduct);

                Item StockItem = new Item(ItemName,0,ItemWeight,ItemVolume);
                List <Task> taskList = new List<Task>();
                List<Robot> poppedRobots = new List<Robot>();

                Console.WriteLine("Item: {0} being restocked", ItemName);

                for ( int i = 0; i<3; i++){
                    holderTruck.TruckItems.Enqueue(StockItem);
                    Robot holderRobot;

                    if (warehouseList[WarehousNum].robotInWarehouse.TryPop(out holderRobot) == true)
                    {
                        taskList.Add(new Task(() => holderRobot.stockItem(holderTruck, ItemX, ItemY, warehouseList[WarehousNum].RobotDictionary)));
                        poppedRobots.Add(holderRobot);
                    }
                }

                for (int i = 0; i<3; i++){
                    taskList[i].Start();
                }
                for (int i = 0; i < 3; i++)
                {
                    taskList[i].Wait();
                }

                if(QueueofStockingTrucks.TruckList.TryDequeue(out holderTruck))
                {
                    QueueofStockingTrucks.TruckList.Enqueue(holderTruck);
                }

                for (int i = 0; i < poppedRobots.Count; i++)
                {
                    warehouseList[WarehousNum].robotInWarehouse.Push(poppedRobots[i]);
                }
                poppedRobots.Clear();
                restockProduct = DatabaseInterface.WarehouseStock();
            }
            Console.WriteLine("All items now stocked");
        }

        public static void ShowError()
        {
            MessageBox.Show("Item out of stock");
        }
    }
}
