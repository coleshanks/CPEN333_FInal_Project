using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AmazoomWeb
{
	public class Warehouse
	{
		public int xDim = 0;
		public int yDim = 0;
		public int ID = 0;
		public List<Robot> robotInWarehouse = new List<Robot>();
		public Warehouse(int xsize, int ysize, int numOfRobots, int warehouseID, ref TruckQueue truckQueue)//Constructor
		{
			//Size of warehouse
			xDim = xsize;
			yDim = ysize;
			ID = warehouseID;

			for (int i = 0; i < numOfRobots; i++)
            {
				robotInWarehouse.Add(new Robot(i, xsize, ysize, ref truckQueue));
            }

		}

	}
}
