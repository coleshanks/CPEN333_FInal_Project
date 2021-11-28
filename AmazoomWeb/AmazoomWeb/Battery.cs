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
    public class Battery
    {
        public int BatteryCapacity = 10;
        public int BatteryLevel = 10;
        
        public Battery(warehouse warehouseID)
        {
            BatteryCapacity = (warehouseID.xdim + warehouseID.ydim)*2;
            BatteryLevel = BatteryCapacity;
        }

        public void BatteryCharge()
        {
            while (BatteryLevel < BatteryCapacity)
            {
                BatteryLevel++;
            }
        }

        public void BatteryUse()
        {
            BatteryLevel--;
        }

    }
}
