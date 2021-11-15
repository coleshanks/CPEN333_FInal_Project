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
		int xLocation = 0;
		int yLocation = 0;
		static int weightCapacity = 0;
		static List<Item> ItemList = new List<Item>();

		public Robot(int IDValue)
		{
			robotID = IDValue;
		}

		public static void movement()
        {
			// if robot is in first row, can move left, right and down
			// if robot is in last row, can move left, right and up
			// if robot is in middle rows, can only move up or down
			// this is assuming the layout is always like in the diagram in the project description
			// and different warehouses only vary in number of rows and columns they have.
        }

		public static void grabItem(Item ItemTaken)
        {
			if (weightCapacity + ItemTaken.weight > 3)
            {
				return;
            }
            else
            {
				ItemList.Add(ItemTaken);
				weightCapacity = weightCapacity + ItemTaken.weight;
            }

        }
		public static void loadItem()
        {

        }
	}
}