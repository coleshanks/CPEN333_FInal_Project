using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Collections.Concurrent;
using AmazoomTrial;

namespace AmazoomWeb
{
	public class Robot
	{
		static Mutex mutex = new Mutex();
		public int robotID = 0;
		private int currentRow = 0;//start at origin 0,0
		private int currentColumn = 0; //start at origin 0,0
		static List<Item> ItemsPicked = new List<Item>();
		static int maxRow = 0; // Warehouse max size
		static int maxColumn = 0; // Warehouse max size
		static Battery robotBattery;
		static int numberOfTrucks = 10;
		public static TruckQueue QueueofDeliveryTrucks;
		public static int truckIndex = 0;
		Truck RobotTruck;
		public Robot(int IDValue, int warehouseColumns, int warehouseRows, ref TruckQueue truckQueue)
		{
			
			robotID = IDValue;
			maxColumn = warehouseColumns;
			maxRow = warehouseRows;
			robotBattery = new Battery(warehouseRows, warehouseColumns);
			QueueofDeliveryTrucks = truckQueue;
		}

		/*
		 * Method that matches current location to target location
		 * @param targetRow row to be reached
		 * @param targetColumn column to be reached
		 */
		public bool movement(int targetRow, int targetColumn, Dictionary<int, int[,]> RobotDictionary) { 
			if (2*targetColumn + 2*targetRow > robotBattery.BatteryCapacity) // not enough battery
			{
				returnAfterLoading(RobotDictionary);
				return false;
			}
			else
			{
				goToItem(targetRow, targetColumn, RobotDictionary);
				//robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
				return true;
			}

        }

		public void goToItem(int targetRow, int targetColumn, Dictionary<int, int[,]> RobotDictionary)
        {
			while (currentColumn < targetColumn)
            {
				mutex.WaitOne();
				int copyOfCurrentColumn = currentColumn;
				int[,] holderArray1 = new int[currentRow, copyOfCurrentColumn];
				mutex.ReleaseMutex();
				if (RobotDictionary.ContainsValue(holderArray1))
				{
					Thread.Sleep(100);
				}
                else
                {
					mutex.WaitOne();
					Thread.Sleep(10);
					RobotDictionary[robotID] = new int[currentRow, ++currentColumn];
					Console.WriteLine("row = {0}, column = {1}, id = {2}", currentRow, currentColumn, robotID);
					mutex.ReleaseMutex();
				}
			}
			while (currentRow < targetRow)
            {
				mutex.WaitOne();
				int[,] holderArray2 = new int[currentRow+1, currentColumn];
				mutex.ReleaseMutex();
				if (RobotDictionary.ContainsValue(holderArray2))
				{
					Thread.Sleep(100);
				}
				else
				{
					mutex.WaitOne();
					Thread.Sleep(10);
					RobotDictionary[robotID] = new int[++currentRow,currentColumn];
					Console.WriteLine("row = {0}, column = {1}, id = {2}", currentRow, currentColumn, robotID);

					mutex.ReleaseMutex();
				}
			}

		}

		public void loadItemInTruck(Dictionary<int, int[,]> RobotDictionary)
		{
			Console.WriteLine("About to load into truck");
			mutex.WaitOne();
			while (currentRow < maxRow)
			{
				
				int[,] holderArray3 = new int[currentRow + 1, currentColumn];
				
				if (RobotDictionary.ContainsValue(holderArray3))
				{

					Thread.Sleep(100);
				}
				else
				{
					mutex.WaitOne();
					Thread.Sleep(10);
					RobotDictionary[robotID] = new int[++currentRow, currentColumn];
					Console.WriteLine("row = {0}, column = {1}, id = {2}", currentRow, currentColumn, robotID);
					mutex.ReleaseMutex();
				}
			}
			mutex.ReleaseMutex();
			mutex.WaitOne();
			while (currentColumn > 0)
			{
				
				int[,] holderArray4 = new int[currentRow, currentColumn - 1];
				if (RobotDictionary.ContainsValue(holderArray4) && holderArray4 != new int[0, 0])
				{
					Thread.Sleep(100);
				}
				else
				{
					mutex.WaitOne();
					Thread.Sleep(10);
					RobotDictionary[robotID] = new int[currentRow, --currentColumn];
					Console.WriteLine("row = {0}, column = {1}, id = {2}", currentRow, currentColumn, robotID);
					mutex.ReleaseMutex();
				}
			}
			mutex.ReleaseMutex();
			putIntoTruck();

		}

		public void putIntoTruck()
		{
			Console.WriteLine("Putting into truck");
			for (truckIndex = 0; truckIndex < numberOfTrucks; truckIndex++)
			{//waits for truck
				Truck holderTruck;
				QueueofDeliveryTrucks.TruckList.TryPeek(out holderTruck);
				
				if (loadItem(holderTruck) == false) //if you can't add items to truck anymore
				{
					mutex.WaitOne();
					Thread.Sleep(10);
					QueueofDeliveryTrucks.TruckList.TryDequeue(out holderTruck); //get the item of top of queue and pops it
					holderTruck.SendForDelivery(holderTruck, QueueofDeliveryTrucks.TruckList); //sends the truck out for delivery
					mutex.ReleaseMutex();
				}
				else
				{
					mutex.WaitOne();
					QueueofDeliveryTrucks.TruckList.TryPeek(out holderTruck);
					holderTruck.truckWeightCapacity += ItemsPicked[0].weight; //looks at top of queue and adds the weight
					QueueofDeliveryTrucks.TruckList.TryPeek(out holderTruck);
					holderTruck.truckVolumeCapacity += ItemsPicked[0].volume;//looks at top of queue and adds the volume
					ItemsPicked.RemoveAt(0);
					Console.WriteLine("Item put into truck");
					mutex.ReleaseMutex();
					break;
				}
				
			}
		}

		public void returnAfterLoading(Dictionary<int, int[,]> RobotDictionary)
		{
			Console.WriteLine("loading");
			mutex.WaitOne();
			while (0 < currentRow)
			{
				
				int[,] holderArray5 = new int[currentRow - 1, currentColumn];
				
				if (RobotDictionary.ContainsValue(holderArray5) && holderArray5 != new int[0, 0])
				{

					Thread.Sleep(100);
				}
				else
				{
					mutex.WaitOne();
					Thread.Sleep(10);
					RobotDictionary[robotID] = new int[--currentRow, currentColumn];
					Console.WriteLine("row = {0}, column = {1}, id = {2}", currentRow, currentColumn, robotID);
					mutex.ReleaseMutex();
				}
			}
			mutex.ReleaseMutex();
			robotBattery.BatteryCharge();
		}

		/*
		 * Method that moves the robot to grab an item
		 * @param ItemTaken item to be taken by the robot
		 * @param Dictioanry that hold x coordinates of all the robots
		 * @param Dictionary that holds y coordinates of all the robots
		 * @returns false if the item would exceed weight limit of robot, true if the item was grabbed
		 */
		public void grabItem(string ItemName, Dictionary<int, int[,]> RobotDictionary)
		{

			int targetcolumn = DatabaseInterface.ItemXLocation(ItemName);
			int targetrow = DatabaseInterface.ItemYLocation(ItemName);
			int ItemVolume = DatabaseInterface.ItemVolume(ItemName);
			int ItemWeight = DatabaseInterface.ItemWeight(ItemName);

			//mutex.WaitOne();
			if (movement(targetrow, targetcolumn, RobotDictionary)) //if you can move to that location
			{
				Console.WriteLine("got item");
				Item ItemTaken = new Item(ItemName,1,ItemWeight,ItemVolume);
				ItemsPicked.Add(ItemTaken); // Load item into robot item list

			}

			//mutex.ReleaseMutex();
			Console.WriteLine("Robot Inventory = {0}", ItemsPicked[0].name);

			loadItemInTruck(RobotDictionary);
			//dockRobot(RobotDictionaryXCoord,RobotDictionaryYcoord);
			Console.WriteLine("Delivered item");
			returnAfterLoading(RobotDictionary);
			Console.WriteLine("Robot Charged");

		}
		/*
		 * Method that loads items from robot to delivery trucl
		 * @param truck robot is loading item onto
		 * @bool returns true if loaded else false
		*/
		public static bool loadItem(Truck DeliveryTruck)
		{


			if (DeliveryTruck.truckWeightCapacity + ItemsPicked[0].weight <= DeliveryTruck.maxWeight &&
				DeliveryTruck.truckVolumeCapacity + ItemsPicked[0].volume <= DeliveryTruck.maxVolume) //checks if not over truck weight and volume capacity
			{
				DeliveryTruck.TruckItems.Enqueue(ItemsPicked[0]); // add items if you can
				return true;
			}
            else
            {
				return false;
            }

		}
		/*
		 * Method that grabs item from stocking truck and loads onto robot
		 * @param strockingtruck is the truck that robot grabs from
		 * @param targetColumn is column item is located at
		 * @param targetRow is row item is located at
		 * @param dictionary that holds x coordinates of all the robots
		 * @param dictioanry that holds y cooridnates of all the robots
		 */
		//public void stockItem(Truck StockingTruck, int targetColumn, int targetRow, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
  //      {
		//	robotInMotion(0, maxColumn, RobotDictionaryXCoord, RobotDictionaryYcoord); // go to far right corner of ware house
		//	robotInMotion(maxRow, maxColumn, RobotDictionaryXCoord, RobotDictionaryYcoord); //go to top right corner
		//	robotInMotion(maxRow, 0, RobotDictionaryXCoord, RobotDictionaryYcoord); //go to top left corner (loading bay)
		//	Item robotStockItem = StockingTruck.TruckItems.Dequeue(); //pop item out of truck
		//	ItemsPicked.Add(robotStockItem); // add item to robot 
		//	dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord); // move robot to 0,0 location original stocking
		//	robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord); //send robot to item location
  //          int numberOfItemsInStock = DatabaseInterface.InventoryNumber(robotStockItem.name);//get item count
		//	DatabaseInterface.InventoryChange(robotStockItem.name,++numberOfItemsInStock);//increase item count
		//	ItemsPicked.Remove(robotStockItem);//take item off robot
		//	robotInMotion(0,0,RobotDictionaryXCoord, RobotDictionaryYcoord);//go back to docking location 0,0
		//}
	}
}
