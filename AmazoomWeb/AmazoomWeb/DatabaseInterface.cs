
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
        public static string connectionString = "Data Source = localhost;Initial Catalog=AmazoomDB; Integrated Security=false; User Id=sa; Password=Password.1";

      

        public DatabaseInterface()
        {

        }

        public static int InventoryNumber(string Item)
        {
            string query = @"
                select
                    ItemCount
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";

            DataTable table = new DataTable();
            string sqlDataSource = connectionString;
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
            int inventoryNumber = table.Rows[0].Field<int>(0);
            return inventoryNumber;
        }

        public static void InventoryChange(string ItemName, int ItemCount)
        {
           string query = @"
                        update dbo.ItemInventory set 
                            ItemCount = '" + ItemCount + @"'
                        From dbo.ItemInventory
                        where ItemName = '" + ItemName + @"' 
                        ";
           DataTable table = new DataTable();
           string sqlDataSource = connectionString;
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
        public static void LocationChange(string ItemName, int Xlocation, int Ylocation)
        {
           string query = @"
                        update dbo.ItemInventory set 
                            ItemLocation_x = '" + Xlocation + @"'
                            ItemLocation_y = '" + Ylocation + @"'
                        From dbo.ItemInventory
                        where ItemName = '" + ItemName + @"' 
                        ";
           DataTable table = new DataTable();
           string sqlDataSource = connectionString;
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

        public static int WarehouseLoad()
        {
           string query = @"SELECT MAX(WarehouseID) AS max_WarehouseID
                        FROM dbo.ItemInventory
                        ";
           DataTable table = new DataTable();
           string sqlDataSource = connectionString;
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
           int warehouseNum = table.Rows[0].Field<int>(0);
           return warehouseNum;
        }

        


    }
}
