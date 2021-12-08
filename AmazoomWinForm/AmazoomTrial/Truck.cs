using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using AmazoomTrial;

namespace AmazoomWeb
{
    public class Truck
    {
        public int IDNum = 0;
        public int maxWeight = 100;
        public int maxVolume = 100;
        public int truckVolumeCapacity = 0;
        public int truckWeightCapacity = 0;
        public Queue<Item> TruckItems = new Queue<Item>();
        public Truck(int ID)
        {
            IDNum = ID;
        }
        public void SendForDelivery(Truck TruckForDelivery, ConcurrentQueue<Truck> QueueofDeliveryTrucks)
        {
            Console.WriteLine("Sent truck {0} for delivery",TruckForDelivery.IDNum);
            TruckForDelivery.truckVolumeCapacity = 0;
            TruckForDelivery.truckWeightCapacity = 0;
            QueueofDeliveryTrucks.Enqueue(TruckForDelivery); //put it at end of queue
        }
        public void stockItems(Item stockItem) //pull from database and stock it into truck
        {
            TruckItems.Enqueue(stockItem);
        }
    }
}
