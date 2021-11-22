using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;

namespace AmazoomWeb
{
	public class Robot
	{
		static int robotID = 0;
		static int currentRow = 0;//start at origin 0,0
		static int currentColumn = 0; //start at origin 0,0
		static int weightCapacity = 0;
		static List<Item> ItemsPicked = new List<Item>();
		static int maxRow = 0; // Warehouse max size
		static int maxColumn = 0; // Warehouse max size
		static Battery robotBattery;
		static int numberOfTrucks = 10;
		public static TruckQueue QueueofDeliveryTrucks = new TruckQueue(numberOfTrucks);
		public static int truckIndex = 0;
		static int lastIndex = 0;
		int[] Coordinate = new int[2];
		

		public Robot(int IDValue, Warehouse warehouseID)
		{
			robotID = IDValue;
			maxColumn = warehouseID.xDim;
			maxRow = warehouseID.yDim - 1;
			robotBattery = new Battery(warehouseID.xDim, warehouseID.yDim);
		}

		/*
		 * Method that matches current location to target location
		 * @param targetRow row to be reached
		 * @param targetColumn column to be reached
		 */
		public static bool movement(int targetRow, int targetColumn, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
        {
			if (targetColumn + targetRow > robotBattery.BatteryCapacity) // not enough battery
			{
				dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord);
				return false;
			}
			else
			{
				if (RobotDictionaryXCoord.ContainsValue(targetColumn))
				{
					int keyHolderMovement = RobotDictionaryXCoord.FirstOrDefault(x => x.Value == targetColumn).Key;
					if (targetRow > RobotDictionaryYcoord[keyHolderMovement])//if there is another robot in the way
					{
						dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord);
					}
					else
					{
						robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
					}
					return true;
				}
				else
				{
					robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
				}
				return true;

			}
        }
		public static void robotInMotion(int targetRow, int targetColumn, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
		{
			while (targetColumn != currentColumn || targetRow != currentRow)
			{
					if (currentColumn == targetColumn) // robot already in same column as item
					{
						if (currentRow < targetRow)
							currentRow++;
						else
							currentRow--;
					}
					else if (currentRow == maxRow || currentRow == 1) // robot reached end of shelves, need to reach correct column
					{
						if (currentColumn < targetColumn)
							currentColumn++;
						else
							currentColumn--;
					}
					else // need to reach end of shelves
					{
						if (currentRow > maxRow / 2)
							currentRow++;
						else
							currentRow--;
					}

					RobotDictionaryXCoord[robotID] = currentColumn;
					RobotDictionaryYcoord[robotID] = currentRow;
					
					robotBattery.BatteryUse();
			}
		}

		public static void dockRobot(Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
        {
			if(currentColumn > 0 && currentRow > 0)//move to dock station
			{
				robotInMotion(maxRow-1, currentColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
				if (RobotDictionaryYcoord.ContainsValue(maxRow)) {
					int keyHolderDock = RobotDictionaryYcoord.FirstOrDefault(x => x.Value == maxRow).Key;
					while (RobotDictionaryYcoord[keyHolderDock] == maxRow)//do nothing
					{
					}
				}
				robotInMotion(maxRow,0, RobotDictionaryXCoord, RobotDictionaryYcoord); //go left
				for (truckIndex = 0; truckIndex < numberOfTrucks; truckIndex++) {//waits for truck
					if (loadItem(QueueofDeliveryTrucks.TruckList.Peek()) == false)
					{
						Truck holderTruck = QueueofDeliveryTrucks.TruckList.Peek();
						holderTruck.SendForDelivery(holderTruck);
						QueueofDeliveryTrucks.TruckList.Dequeue();
					}
					else
					{

						QueueofDeliveryTrucks.TruckList.Peek().truckWeightCapacity += ItemsPicked[0].weight;
						QueueofDeliveryTrucks.TruckList.Peek().truckVolumeaCapacity += ItemsPicked[0].volume;
						ItemsPicked.RemoveAt(0);

						robotInMotion(0, 0, RobotDictionaryXCoord, RobotDictionaryYcoord);
					}
				}
            }
			
			robotBattery.BatteryCharge();
        }

		/*
		 * Method that moves the robot to grab an item
		 * @param ItemTaken item to be taken by the robot
		 * @returns false if the item would exceed weight limit of robot, true if the item was grabbed
		 */
		public static void grabItem(Item ItemTaken, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
		{

			int targetcolumn = ItemTaken.location.column - 'A' + 1;
			int targetrow = ItemTaken.location.row;

			if (movement(targetrow, targetcolumn, RobotDictionaryXCoord, RobotDictionaryYcoord))
			{

				ItemsPicked.Add(ItemTaken);
			}

		}

		public static bool loadItem(Truck DeliveryTruck)
		{

			if (DeliveryTruck.truckWeightCapacity + ItemsPicked[0].weight <= DeliveryTruck.maxWeight &&
				DeliveryTruck.truckVolumeaCapacity + ItemsPicked[0].volume <= DeliveryTruck.maxVolume)
			{
				DeliveryTruck.TruckItems.Enqueue(ItemsPicked[0]);
			}
            else
            {
				return false;
            }
			//decrease item count 
			return true;
		}
		public static void stockItem(Truck StockingTruck, int targetColumn, int targetRow, Dictionary<int, int> RobotDictionaryXCoord, Dictionary<int, int> RobotDictionaryYcoord)
        {
			robotInMotion(0, maxColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
			robotInMotion(maxRow, maxColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
			robotInMotion(maxRow, 0, RobotDictionaryXCoord, RobotDictionaryYcoord);
			Item robotStockItem = StockingTruck.TruckItems.Dequeue();
			ItemsPicked.Add(robotStockItem);
			dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord);
			robotInMotion(targetRow, targetColumn, RobotDictionaryXCoord, RobotDictionaryYcoord);
			//increase item count
			dockRobot(RobotDictionaryXCoord, RobotDictionaryYcoord);
		}
	}
}