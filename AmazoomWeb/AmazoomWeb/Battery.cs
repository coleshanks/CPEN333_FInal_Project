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
        public int BatteryCapacity = 0;
        int xdim;
        int ydim;
        
        public Battery(int warehouseRows, int warehouseColumns)
        {
            xdim = warehouseColumns;
            ydim = warehouseRows;
            BatteryCapacity = xdim * ydim;
        }

        public void BatteryCharge()
        {
            while (BatteryCapacity < (xdim*ydim))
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
