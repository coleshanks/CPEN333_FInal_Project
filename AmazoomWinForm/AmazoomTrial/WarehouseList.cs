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
                warehouses.Add(new Warehouse(DatabaseInterface.warehouseXsize(i), DatabaseInterface.warehouseYsize(i), 10, i, ref listOfTrucks));
            }
        }
        public void addWarehouse(int xSize, int ySize, int ID, ref TruckQueue listOfTrucks)
        {
            warehouses.Add(new Warehouse(xSize, ySize, 10, ID, ref listOfTrucks));

        }

    }
}
