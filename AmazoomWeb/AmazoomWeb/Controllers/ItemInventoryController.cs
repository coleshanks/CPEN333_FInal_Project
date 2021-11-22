using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Data;
using AmazoomWeb.Models;
using Microsoft.AspNetCore.Hosting;


namespace AmazoomWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ItemInventoryController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public ItemInventoryController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        [HttpGet]
        public JsonResult Get()
        {
            string query = @"
                select
                    ItemName,
                    ItemCount,
                    ItemWeight,
                    ItemLocation_x,
                    ItemLocation_y,
                    ItemID
                from dbo.ItemInventory";
            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("AmazoomWebAppCon");
            SqlDataReader myReader;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }
            }
            return new JsonResult(table);
        }
        
        
        [HttpPost]
        public JsonResult Post(ItemInventory item)
        {
            string query = @"
                insert into dbo.ItemInventory 
                (ItemName, ItemCount, ItemWeight, ItemLocation_x, ItemLocation_y)
                values
                (
                '" + item.ItemName + @"',
                '" + item.ItemCount + @"',
                '" + item.ItemWeight + @"',
                '" + item.ItemLocation_x + @"',
                '" + item.ItemLocation_y + @"'
                )
                ";
            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("AmazoomWebAppCon");
            SqlDataReader myReader;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }
            }
            return new JsonResult("Added Successfully");
        }

        [HttpPut]
        public JsonResult Put(ItemInventory item)
        {
            string query = @"
                    update dbo.ItemInventory set 
                        ItemName = '" + item.ItemName + @"',
                        ItemCount = '"+ item.ItemCount + @"', 
                        ItemWeight = '" + item.ItemWeight + @"',
                        ItemLocation_x = '" + item.ItemLocation_x + @"', 
                        ItemLocation_y = '" + item.ItemLocation_y + @"'
                    where ItemID = " + item.ItemID + @" 
                    ";
            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("AmazoomWebAppCon");
            SqlDataReader myReader;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader); ;

                    myReader.Close();
                    myCon.Close();
                }
            }
            return new JsonResult("Updated Successfully");
        }

        [HttpDelete]
        public JsonResult Delete(ItemInventory item)
        {
            string query = @"
                    delete from dbo.ItemInventory
                    where ItemID = " + item.ItemID + @"
                    ";
            DataTable table = new DataTable();
            string sqlDataSource = _configuration.GetConnectionString("AmazoomWebAppCon");
            SqlDataReader myReader;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader); ;

                    myReader.Close();
                    myCon.Close();
                }
            }
            return new JsonResult("Deleted Successfully");
        }
    }
}