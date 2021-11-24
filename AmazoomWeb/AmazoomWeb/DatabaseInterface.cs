
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Data;
using AmazoomWeb.Models;
using Microsoft.AspNetCore.Hosting;

namespace AmazoomWeb
{
    public class DatabaseInterface
    {
        public DatabaseInterface()
        {
        }

    public static int InventoryNumber(string ItemName)
        {
            string query = @"
                select
                    ItemCount,
                from dbo.ItemInventory",
                where ItemName = " + ItemName + @";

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
            return table.Itemcount;
        }

    public void InventoryChange(string ItemName,int ItemCount){
        string query = @"
                        update dbo.ItemInventory set 
                            ItemCount = '"+ ItemCount + @"', 
                        where ItemName = " + ItemName + @" 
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
            }


    }
}
