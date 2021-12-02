using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Collections.Concurrent;

namespace AmazoomWeb
{
	public class Robot
	{
		static Mutex mutex = new Mutex();
		public int robotID = 0;
		static int currentRow = 0;//start at origin 0,0
		static int currentColumn = 0; //start at origin 0,0
		static int weightCapacity = 0;
		static List<Item> ItemsPicked = new List<Item>();
		static int maxRow = 0; // Warehouse max size
		static int maxColumn = 0; // Warehouse max size
		static Battery robotBattery;
		static int numberOfTrucks = 10;
		public static TruckQueue QueueofDeliveryTrucks;
		public static int truckIndex = 0;
		static int lastIndex = 0;
		int[] Coordinate = new int[2];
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
		public bool movement(int targetRow, int targetColumn, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
        {
			if (2*targetColumn + 2*targetRow > robotBattery.BatteryCapacity) // not enough battery
			{
				dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord);
				return false;
			}
			else
			{
				robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
				return true;
			}

        }
		/*
		 * @param targetRow is the row to send robot
		 * @param targetColumn is the column to send robot
		 * @param dictionary that holds x coords of all the robots
		 * @param dictionary that holds y coords of all the robots
		 */
		public void robotInMotion(int targetRow, int targetColumn, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
		{
			while (targetColumn != currentColumn || targetRow != currentRow)
			{

				if (currentColumn == targetColumn) // robot already in same column as item
				{

					if (currentRow < targetRow)
					{
						mutex.WaitOne();
						//var matches = RobotDictionaryXCoord.Where(pair => pair.Value == currentColumn).Select(pair => pair.Key);
						//bool cantMove = false;
						//foreach ( int i in matches)
		//                  {
						//	if (currentRow < RobotDictionaryYcoord[i])
						//		cantMove = true;
						//}
						//if (cantMove)
						//{
						//	Thread.Sleep(100);
						//}
						//else
						//	int keyHolderMovement = RobotDictionaryXCoord.FirstOrDefault(x => x.Value == targetColumn).Key;
						//	if (currentRow > RobotDictionaryYcoord[keyHolderMovement])//if there is another robot in the way
						//	{
						//		Thread.Sleep(100);
						//	}
						//	else
						bool cantMove = false;

						do
						{
							var robot_in_same_column = RobotDictionaryXCoord.Where(pair => pair.Value == currentColumn).Select(pair => pair.Key);
							if (robot_in_same_column.Count() > 1)
                            {
								foreach (int idNum in robot_in_same_column)
								{
									if ((currentRow+1) == RobotDictionaryYcoord[idNum] && idNum != robotID)
									{
										cantMove = true;
									}
								}
							}

                            else
                            {
								cantMove = false;
                            }
						}
						while (cantMove);

						currentRow++;
						mutex.ReleaseMutex();
					}

					else
					{
						mutex.WaitOne();
						//var matches = RobotDictionaryXCoord.Where(pair => pair.Value == currentColumn).Select(pair => pair.Key);
						//bool cantMove = false;
						//foreach (int i in matches)
						//{
						//	if (currentRow > RobotDictionaryYcoord[i])
						//		cantMove = true;
						//}
						//if (cantMove)
						//{
						//	Thread.Sleep(100);
						//}
						//	int keyHolderMovement = RobotDictionaryXCoord.FirstOrDefault(x => x.Value == targetColumn).Key;
						//	if (currentRow < RobotDictionaryYcoord[keyHolderMovement])//if there is another robot in the way
						//	{
						//		Thread.Sleep(100);
						//	}
						//else
						bool cantMove = false;

						do
						{
							var robot_in_same_column = RobotDictionaryXCoord.Where(pair => pair.Value == currentColumn).Select(pair => pair.Key);
							if (robot_in_same_column.Count() > 1)
							{
								foreach (int idNum in robot_in_same_column)
								{
									if ((currentRow+1) == RobotDictionaryYcoord[idNum] && idNum != robotID)
									{
										cantMove = true;
									}
								}
							}

							else
							{
								cantMove = false;
							}
						}
						while (cantMove);

						currentRow--;
						mutex.ReleaseMutex();
					}
				}

				else if (currentRow == maxRow || currentRow == 0) // robot reached end of shelves, need to reach correct column
				{
					
					if (currentColumn < targetColumn)
					{
						mutex.WaitOne();
						bool cantMove = false;

						do
						{
							var robot_in_same_row = RobotDictionaryYcoord.Where(pair => pair.Value == currentRow).Select(pair => pair.Key);
							if (robot_in_same_row.Count() > 1)
							{
								foreach (int idNum in robot_in_same_row)
								{
									if ((currentColumn+1) == RobotDictionaryYcoord[idNum] && idNum != robotID)
									{
										cantMove = true;
									}
								}
							}

							else
							{
								cantMove = false;
							}
						}
						while (cantMove);

						currentColumn++;
						mutex.ReleaseMutex();
					}
					else
					{
						mutex.WaitOne();
						bool cantMove = false;

						do
						{
							var robot_in_same_row = RobotDictionaryYcoord.Where(pair => pair.Value == currentRow).Select(pair => pair.Key);
							if (robot_in_same_row.Count() > 1)
							{
								foreach (int idNum in robot_in_same_row)
								{
									if ((currentColumn-1) == RobotDictionaryYcoord[idNum] && idNum != robotID)
									{
										cantMove = true;
									}
								}
							}

							else
							{
								cantMove = false;
							}
						}
						while (cantMove);
						currentColumn--;

						mutex.ReleaseMutex();
					}
					
				}
				else // need to reach end of shelves
				{
					mutex.WaitOne();
					//var matches = RobotDictionaryXCoord.Where(pair => pair.Value == currentColumn).Select(pair => pair.Key);
					//bool cantMove = false;
					//foreach (int i in matches)
					//{
					//	if (currentRow < RobotDictionaryYcoord[i])
					//		cantMove = true;
					//}
					//if (cantMove)
					//{
					//	Thread.Sleep(100);
					//}
					//	int keyHolderMovement = RobotDictionaryXCoord.FirstOrDefault(x => x.Value == currentColumn).Key;
					//	if (currentRow > RobotDictionaryYcoord[keyHolderMovement])//if there is another robot in the way
					//	{
					//	Thread.Sleep(100);
					//	}
					//else
					bool cantMove = false;

					do
					{
						var robot_in_same_column = RobotDictionaryXCoord.Where(pair => pair.Value == currentColumn).Select(pair => pair.Key);
						if (robot_in_same_column.Count() > 0)
						{
							foreach (int idNum in robot_in_same_column)
							{
								if ((currentRow+1) == RobotDictionaryYcoord[idNum] && idNum != robotID)
								{
									cantMove = true;
								}
							}
						}

						else
						{
							cantMove = false;
						}
					}
					while (cantMove);

					currentRow++;
					mutex.ReleaseMutex();

                }

				mutex.WaitOne();
				RobotDictionaryXCoord[robotID] = currentColumn;
				RobotDictionaryYcoord[robotID] = currentRow;
				Console.WriteLine("Robot X position = {0}, Robot Y position = {1}, Robot ID = {2}", RobotDictionaryXCoord[robotID], RobotDictionaryYcoord[robotID],robotID);

				mutex.ReleaseMutex();

              //  Console.WriteLine("Robot ID = {0} XLoc = {1} YLoc ={2}",robotID, currentColumn, currentRow);
				robotBattery.BatteryUse();
			}
		}


		/*
		 * Method to move robot to eitehr charge or to an original location
		 * @param Dictioanry that hold x coordinates of all the robots
		 * @param Dictionary that holds y coordinates of all the robots
		 * 
		 */
		public void dockRobot(Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
        {
			if(currentColumn > 0 && currentRow > 0)//move to dock station
			{
				robotInMotion(maxRow, currentColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
				robotInMotion(maxRow,0, RobotDictionaryXCoord, RobotDictionaryYcoord); //go left
				for (truckIndex = 0; truckIndex < numberOfTrucks; truckIndex++) {//waits for truck
					Truck holderTruck;
					QueueofDeliveryTrucks.TruckList.TryPeek(out holderTruck);
					if (loadItem(holderTruck) == false) //if you can't add items to truck anymore
					{
                        QueueofDeliveryTrucks.TruckList.TryDequeue(out holderTruck); //get the item of top of queue and pops it
						holderTruck.SendForDelivery(holderTruck, QueueofDeliveryTrucks.TruckList); //sends the truck out for delivery
					}
					else
					{
						mutex.WaitOne();
						QueueofDeliveryTrucks.TruckList.TryPeek(out holderTruck);
						holderTruck.truckWeightCapacity += ItemsPicked[0].weight; //looks at top of queue and adds the weight
						QueueofDeliveryTrucks.TruckList.TryPeek(out holderTruck);
						holderTruck.truckVolumeCapacity += ItemsPicked[0].volume;//looks at top of queue and adds the volume
						mutex.ReleaseMutex();
						ItemsPicked.RemoveAt(0);
						Console.WriteLine("Item put into truck");
						robotInMotion(0,0,RobotDictionaryXCoord, RobotDictionaryYcoord);//move it back to origin
						break;
					}
				}
            }
			
			robotBattery.BatteryCharge();
        }

		/*
		 * Method that moves the robot to grab an item
		 * @param ItemTaken item to be taken by the robot
		 * @param Dictioanry that hold x coordinates of all the robots
		 * @param Dictionary that holds y coordinates of all the robots
		 * @returns false if the item would exceed weight limit of robot, true if the item was grabbed
		 */
		public void grabItem(string ItemName, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
		{

			int targetcolumn = DatabaseInterface.ItemXLocation(ItemName);
			int targetrow = DatabaseInterface.ItemYLocation(ItemName);
			int ItemVolume = DatabaseInterface.ItemVolume(ItemName);
			int ItemWeight = DatabaseInterface.ItemWeight(ItemName);

			mutex.WaitOne();
			if (movement(targetrow, targetcolumn, RobotDictionaryXCoord, RobotDictionaryYcoord)) //if you can move to that location
			{
				Console.WriteLine("got item");
				//int numberOfItemsInstock = DatabaseInterface.InventoryNumber(ItemName);
				//DatabaseInterface.InventoryChange(ItemName, --numberOfItemsInstock);
				Item ItemTaken = new Item(ItemName,1,ItemWeight,ItemVolume);
				ItemsPicked.Add(ItemTaken); // Load item into robot item list

			}
			mutex.ReleaseMutex();
			Console.WriteLine("{0}", ItemsPicked[0].name);
			dockRobot(RobotDictionaryXCoord,RobotDictionaryYcoord);
			Console.WriteLine("Delivered item");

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
		public void stockItem(Truck StockingTruck, int targetColumn, int targetRow, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
        {
			robotInMotion(0, maxColumn, RobotDictionaryXCoord, RobotDictionaryYcoord); // go to far right corner of ware house
			robotInMotion(maxRow, maxColumn, RobotDictionaryXCoord, RobotDictionaryYcoord); //go to top right corner
			robotInMotion(maxRow, 0, RobotDictionaryXCoord, RobotDictionaryYcoord); //go to top left corner (loading bay)
			Item robotStockItem = StockingTruck.TruckItems.Dequeue(); //pop item out of truck
			ItemsPicked.Add(robotStockItem); // add item to robot 
			dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord); // move robot to 0,0 location original stocking
			robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord); //send robot to item location
            int numberOfItemsInStock = DatabaseInterface.InventoryNumber(robotStockItem.name);//get item count
			DatabaseInterface.InventoryChange(robotStockItem.name,++numberOfItemsInStock);//increase item count
			ItemsPicked.Remove(robotStockItem);//take item off robot
			dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord);//go back to docking location 0,0
		}
		public void grabOrStock(string holderStarter, int targetColumn, int targetRow, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord, string ItemName){
			if(holderStarter == "g")
				grabItem(ItemName,RobotDictionaryXCoord,RobotDictionaryYcoord);
			else if(holderStarter == "s")
				stockItem(RobotTruck, targetColumn, targetRow, RobotDictionaryXCoord,RobotDictionaryYcoord);
		}


	}

}
