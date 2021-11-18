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

namespace AmazoomWeb
{
	public class Robot
	{
		int robotID = 0;
		static int currentRow = 0;//start at origin 0,0
		static int currentColumn = 0; //start at origin 0,0
		static int weightCapacity = 0;
		static List<Item> ItemsPicked = new List<Item>();
		static int maxRow = 0; // Warehouse max size
		static int maxColumn = 0; // Warehouse max size
		static Battery robotBattery;
		static int numberOfTrucks = 10;
		public static TruckQueue QueueofTrucks = new TruckQueue(numberOfTrucks);
		public static int truckIndex = 0;
		static int lastIndex = 0;
		

		public Robot(int IDValue, Warehouse warehouseID)
		{
			robotID = IDValue;
			maxColumn = warehouseID.xDim;
			maxRow = warehouseID.yDim;
			robotBattery = new Battery(warehouseID.xDim, warehouseID.yDim);
		}

		/*
		 * Method that matches current location to target location
		 * @param targetRow row to be reached
		 * @param targetColumn column to be reached
		 */
		public static void movement(int targetRow, int targetColumn)
        {
			if (targetColumn + targetRow > robotBattery.BatteryCapacity) // not enough battery
			{
				dockRobot();
			}
			else
			{
                if (targetColumn == /*some data value in hash*/ && targetRow > /*some value in hash*/)
                {
					dockRobot();
                }
                else
                {
					robotInMotion(targetRow, targetColumn);
                }
			}
        }
		public static void robotInMotion(int targetRow, int targetColumn)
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
					robotBattery.BatteryUse();
			}
		}

		public static void dockRobot()
        {
			if(currentColumn > 0 && currentRow > 0)//move to dock station
			{
				robotInMotion(maxRow-1, currentColumn);
				if (maxRow == /*a robot in hash row value */) {
					while (currentColumn == /*robot in return column value*/)//do nothing
					{
					}
				}
				robotInMotion(currentRow,0); //go left
				for (truckIndex = 0; truckIndex < numberOfTrucks; truckIndex++) {//waits for truck
					if (loadItem(QueueofTrucks.TruckList.Peek()) == false)
					{
						Truck holderTruck = QueueofTrucks.TruckList.Peek();
						holderTruck.SendForDelivery(holderTruck);
						QueueofTrucks.TruckList.Dequeue();
					}
					else
					{

						QueueofTrucks.TruckList.Peek().truckWeightCapacity += ItemsPicked[0].weight;
						QueueofTrucks.TruckList.Peek().truckVolumeaCapacity += ItemsPicked[0].volume;
						ItemsPicked.RemoveAt(0);

						robotInMotion(0, 0);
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
		public static void grabItem(Item ItemTaken)
		{

			int targetcolumn = ItemTaken.location.column - 'A' + 1;
			int targetrow = ItemTaken.location.row;

			movement(targetrow, targetcolumn);
	
			ItemsPicked.Add(ItemTaken);

		}

		public static bool loadItem(Truck DeliveryTruck)
		{

			if (DeliveryTruck.truckWeightCapacity + ItemsPicked[0].weight <= DeliveryTruck.maxWeight &&
				DeliveryTruck.truckVolumeaCapacity + ItemsPicked[0].volume <= DeliveryTruck.maxVolume)
			{
				DeliveryTruck.TruckItems.Add(ItemsPicked[0]);
			}
            else
            {
				return false;
            }
			return true;
		}
	}
}