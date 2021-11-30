using System;
using AmazoomTrial;

namespace AmazoomWeb
{
	public class Item
	{
		public string name;
		public int count; // not sure if we need a count here or if the count would just be in the database
		public int weight;
		public int volume;

        public Item(string itemName, int itemCount, int itemWeight, int itemVolume)
        {
			name = itemName;
			count = itemCount;
			weight = itemWeight;
			volume = itemVolume;
		}
	}

}