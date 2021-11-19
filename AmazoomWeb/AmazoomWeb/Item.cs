using System;

namespace AmazoomWeb
{
	public class Item
	{
		public string name;
		public int count; // not sure if we need a count here or if the count would just be in the database
		public int weight;
		public ItemLocation location;
		public int volume;

        public Item(string itemName, int itemCount, int itemWeight, char column, int row, string side, int height)
        {
            name = itemName;
            count = itemCount;
            weight = itemWeight;
            location = new ItemLocation(column, row, side, height);
        }

        public Item(string itemName, int itemCount, int itemWeight, Warehouse warehouseID, int itemVolume)
        {
			name = itemName;
			count = itemCount;
			weight = itemWeight;
			location = new ItemLocation(warehouseID);
			volume = itemVolume;
		}
	}

}