using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;
using AmazoomTrial;

namespace AmazoomWeb
{
	public class Warehouse
	{
		public int xDim = 0;
		public int yDim = 0;
		public int ID = 0;
		Random rand = new Random();
		public Dictionary<int,List<int>> RobotDictionary = new Dictionary<int, List<int>>();
		public ConcurrentStack<Robot> robotInWarehouse = new ConcurrentStack<Robot>();

		public Warehouse(int xsize, int ysize, int numOfRobots, int warehouseID, ref TruckQueue deliveryTrucks, ref TruckQueue stockingTrucks)//Constructor
		{
			//Size of warehouse
			xDim = xsize;
			yDim = ysize;
			ID = warehouseID;

			for (int i = 0; i < numOfRobots; i++)
            {
				robotInWarehouse.Push(new Robot(i, xsize, ysize, ref deliveryTrucks, ref stockingTrucks));
            }

		}
		public static int createNewWarehouse(string Xvalue, string Yvalue)
		{
			int IDholder = DatabaseInterface.WarehouseLoad();
			IDholder++;
			string IDValue = IDholder.ToString();

            DatabaseInterface.addWarehouse(Xvalue, Yvalue);
			return IDholder;

        }

		public static bool addProduct(int warehouseID, string itemName)
        {
			int warehouseX = DatabaseInterface.warehouseXsize(warehouseID);
			int warehouseY = DatabaseInterface.warehouseYsize(warehouseID);

			bool successful = DatabaseInterface.addItemToWarehouse(warehouseID, itemName, warehouseX, warehouseY);

			return successful;
		}

    }
}
