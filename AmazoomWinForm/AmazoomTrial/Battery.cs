using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AmazoomTrial;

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
