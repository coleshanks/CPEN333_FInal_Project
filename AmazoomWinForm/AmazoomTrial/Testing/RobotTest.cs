using System;
using System.Collections.Generic;
namespace AmazoomWeb
{
    public class RobotTest
    {
        public static TruckQueue listOfTrucks = new TruckQueue(10);
        public static List<Warehouse> testWarehouse = new List<Warehouse>();
        Actions Functions;

        public RobotTest()
        {
            testWarehouse.Add(new Warehouse(10,10,10,0,ref listOfTrucks));
            testWarehouse.Add(new Warehouse(10,10,10,1,ref listOfTrucks));
            Functions = new Actions(testWarehouse, listOfTrucks);
        }
        public void TestBuy()
        {
            string Item = "Halo";
            Functions.BuyProduct(Item);
        }

        public void TestRestock()
        {
            Functions.StockProduct();
        }
    }
}
