using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Threading;
namespace AmazoomWeb
{
	public class Warehouse
	{
		public int xDim = 0;
		public int yDim = 0;
		public int ID = 0;
		Random rand = new Random();
		public Dictionary<int,int> RobotDictionaryXcoord;
        public Dictionary<int,int> RobotDictionaryYcoord;
		public ConcurrentStack<Robot> robotInWarehouse = new ConcurrentStack<Robot>();

		public Warehouse(int xsize, int ysize, int numOfRobots, int warehouseID, ref TruckQueue truckQueue)//Constructor
		{
			//Size of warehouse
			xDim = xsize;
			yDim = ysize;
			ID = warehouseID;

			for (int i = 0; i < numOfRobots; i++)
            {
				robotInWarehouse.Push(new Robot(i, xsize, ysize, ref truckQueue));
            }

		}
		// public static void createNewWarehouse()
		// {
		// 	int IDholder = DatabaseInterface.WarehouseLoad();
		// 	IDholder++;
		// 	string IDValue = IDholder.ToString();
		// 	string Xvalue = .Text;
		// 	string Yvalue = .Text;

		// 	DatabaseInterface.addWarehouse(Xvalue,Yvalue,IDValue);
			
		// }

	}
}
