using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Serialization;

namespace AmazoomWeb.Models
{
    public class ItemInventory
    {
        public string ItemName { get; set; }
        public int ItemCount { get; set; }
        public decimal ItemWeight { get; set; }
        public int ItemLocation_x { get; set; }
	    public int ItemLocation_y { get; set; }
        public int ItemID { get; set; }

    }
}
