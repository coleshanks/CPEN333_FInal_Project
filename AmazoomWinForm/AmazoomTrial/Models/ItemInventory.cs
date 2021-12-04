using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AmazoomTrial.Models
{
    public class ItemInventory
    {
        public string ItemName { get; set; }
        public int ItemCount { get; set; }
        public int ItemWeight { get; set; }
        public int ItemVolume { get; set; }
        public int ItemLocation_x { get; set; }
        public int ItemLocation_y { get; set; }
        public double Price { get; set; }
        public int ItemID { get; set; }
    }
    
    public class UpdateStockList
    {
        public string ItemName { get; set; }
    }
}
