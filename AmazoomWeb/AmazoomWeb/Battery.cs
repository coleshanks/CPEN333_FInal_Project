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
        
        public Battery(int xdim, int ydim)
        {
            BatteryCapacity = xdim + ydim;
        }

        public void BatteryCharge()
        {
            while (BatteryCapacity < 10)
            {
                BatteryCapacity++;
            }
        }

        public void BatteryUse()
        {
            BatteryCapacity--;
        }

    }
}
