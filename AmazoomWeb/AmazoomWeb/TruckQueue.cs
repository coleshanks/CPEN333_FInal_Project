using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace AmazoomWeb
{
    public class TruckQueue
    {
        public ConcurrentQueue<Truck> TruckList = new ConcurrentQueue<Truck>();
        public TruckQueue(int truckNumber)
        {
            for (int i = 0; i < truckNumber; i++)
            {
                TruckList.Enqueue(new Truck(i));
            }
        }
    }
}
