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
        public WarehouseList(TruckQueue deliveryTrucks, TruckQueue stockingTrucks)
        {
            int warehouseCount = DatabaseInterface.WarehouseLoad();
            for (int i = 0; i <= warehouseCount; i++)
            {
                warehouseCount = DatabaseInterface.WarehouseLoad();
                warehouses.Add(new Warehouse(DatabaseInterface.warehouseXsize(i), DatabaseInterface.warehouseYsize(i), 10, i, ref deliveryTrucks, ref stockingTrucks));
            }
        }
        public void addWarehouse(int xSize, int ySize, int ID, ref TruckQueue deliveryTrucks, ref TruckQueue stockingTrucks)
        {
            warehouses.Add(new Warehouse(xSize, ySize, 10, ID, ref deliveryTrucks, ref stockingTrucks));

        }

    }
}
