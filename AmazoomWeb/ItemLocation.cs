using System;

namespace AmazoomWeb
{
	public class ItemLocation
	{
		char column;
		int row;
		string side;
		int height;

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
		public ItemLocation(int xDim, int yDim)
        {
			Random rand = new Random();
			char maxColumn = (char)('A' + xDim - 1);
			column = (char)rand.Next('A', maxColumn);
			row = rand.Next(2, yDim - 1);
			if (column == 'A')
				side = "right";
			else if (column == maxColumn)
				side = "left";
			else if (rand.Next(0, 1) == 1)
				side = "right";
			else
				side = "left";
			height = rand.Next(1, 6);          
		}
	}
}
