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
    public class TruckQueue
    {
        public Queue<Truck> TruckList = new Queue<Truck>();
        public TruckQueue(int truckNumber)
        {
            for (int i = 0; i < truckNumber; i++)
            {
                TruckList.Enqueue(new Truck(i));
            }
        }
    }
}
