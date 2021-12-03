using System;
using System.Collections.Generic;
using System.Linq;
using AmazoomTrial;

namespace AmazoomWeb
{
    public class WarehouseList
    {
        int robotNum = 10;
        public List<Warehouse> warehouses = new List<Warehouse>();
        public WarehouseList(TruckQueue listOfTrucks)
        {

            for(int i = 0; i <= DatabaseInterface.WarehouseLoad(); i++)
            {
                warehouses.Add(new Warehouse(DatabaseInterface.warehouseXsize(i), DatabaseInterface.warehouseYsize(i), i, robotNum, ref listOfTrucks));
            }
        }
    }
}
