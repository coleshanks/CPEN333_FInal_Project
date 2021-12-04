using System;
using System.Collections.Generic;
namespace AmazoomWeb
{
    public class RobotTest
    {
        public static TruckQueue deliveryTrucks = new TruckQueue(10);
        public static TruckQueue stockingTrucks = new TruckQueue(10);
        public static List<Warehouse> testWarehouse = new List<Warehouse>();
        Actions Functions;

        public RobotTest()
        {
            testWarehouse.Add(new Warehouse(10,10,10,0,ref deliveryTrucks, ref stockingTrucks));
            testWarehouse.Add(new Warehouse(10,10,10,1,ref deliveryTrucks, ref stockingTrucks));
            Functions = new Actions(ref testWarehouse, ref deliveryTrucks, ref stockingTrucks);
        }
        public void TestBuy(string Item){
            Functions.BuyProduct(Item);
        }

        public void TestRestock()
        {
            Functions.StockProduct();
        }
    }
}
