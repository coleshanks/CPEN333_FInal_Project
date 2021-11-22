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
    public class Truck
    {
        public int IDNum = 0;
        public int maxWeight = 10;
        public int maxVolume = 10;
        public int truckVolumeaCapacity = 0;
        public int truckWeightCapacity = 0;
        public Queue<Item> TruckItems = new Queue<Item>();
        public Truck(int ID)
        {
            IDNum = ID;
        }
        public void SendForDelivery(Truck TruckForDelivery)
        {
            TruckForDelivery.truckVolumeaCapacity = 0;
            TruckForDelivery.truckWeightCapacity = 0;
        }
        public void stockItems(Item stockItem) //pull from database and stock it into truck
        {
            TruckItems.Enqueue(stockItem);
        }
    }
}
