using System;

namespace AmazoomWeb
{
	public class ItemLocation
	{
		public char column;
		public int row;
		public string side;
		public int height;

		public ItemLocation(char locationColumn, int locationRow, string locationSide, int locationHeight)
		{
			column = locationColumn;
			row = locationRow;
			side = locationSide;
			height = locationHeight;
		}

		/* 
		 * The method generates a random location for the item
		 * @param xDim length of the warehouse (number of columns)
		 * @param yDim width of the warehouse (number of rows)
		 */
		public ItemLocation(Warehouse warehouseID)
        {
			int xDim = warehouseID.xDim;
			int yDim = warehouseID.yDim;
			Random rand = new Random();
			char maxColumn = (char)('A' + xDim - 1);

			// Random column of item
			column = (char)rand.Next('A', maxColumn);

			// Random row of item
			row = rand.Next(2, yDim - 1);

			// Random side of item
			if (column == 'A')
				side = "right";
			else if (column == maxColumn)
				side = "left";
			else if (rand.Next(0, 1) == 1)
				side = "right";
			else
				side = "left";

			// Random height of shelf
			height = rand.Next(1, 6);          
		}
	}
}
