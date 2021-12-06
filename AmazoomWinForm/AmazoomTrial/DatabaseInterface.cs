using System;
using System.Data.SqlClient;
using System.Data;
using AmazoomTrial.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace AmazoomWeb
{
    public class DatabaseInterface
    {
        //public static string connectionString = "Data Source = localhost;Initial Catalog=AmazoomDB; Integrated Security=false; User ID = sa; Password=Password.1";
        public static string connectionString = "Data Source = localhost;Initial Catalog = AmazoomDB; Integrated Security = true";
        public static bool lastWarehouseBool = false;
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

        public static int ItemXLocation(string Item)
        {
           string query = @"
                select
                    ItemLocation_x
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";;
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
           int ItemLocationX = table.Rows[0].Field<int>(0);
            return ItemLocationX;
        }

        public static int ItemWeight(string Item)
        {
           string query = @"
                select
                    ItemWeight
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";;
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
           int ItemWeight = table.Rows[0].Field<int>(0);
            return ItemWeight;
        }
        
        public static int ItemVolume(string Item)
        {
           string query = @"
                select
                    ItemVolume
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";;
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
           int ItemVolume = table.Rows[0].Field<int>(0);
            return ItemVolume;
        }

        public static int ItemYLocation(string Item)
        {
           string query = @"
                select
                    ItemLocation_y
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";;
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
           int ItemLocationX = table.Rows[0].Field<int>(0);
            return ItemLocationX;
        }

        public static int ShelfLocation(string Item)
        {
           string query = @"
                select
                    ShelfNum
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";;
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
           int ShelfLocation = table.Rows[0].Field<int>(0);
            return ShelfLocation;
        }

        public static int FindWarehouseID(string Item)
        {
           string query = @"
                select
                    WarehouseID
                from dbo.ItemInventory
                where ItemName  = '" + Item + @"'";;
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
           int WarehouseID = table.Rows[0].Field<int>(0);
            return WarehouseID;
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

         public static int warehouseXsize(int WarehouseId)
        {
            string query = @"
                select
                    Xsize
                from dbo.WarehouseData
                where WarehouseID  = '" + WarehouseId + @"'";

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
            int Xsize = table.Rows[0].Field<int>(0);
            return Xsize;
        }
         public static int warehouseYsize(int WarehouseId)
        {
            string query = @"
                select
                    Ysize
                from dbo.WarehouseData
                where WarehouseID  = '" + WarehouseId + @"'";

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
            int Ysize = table.Rows[0].Field<int>(0);
            return Ysize;
        }

        public static void addWarehouse(string Xnum, string Ynum)
        {
            string query = @"
            INSERT INTO dbo.WarehouseData(Xsize,Ysize, WarehouseCapacity, WarehouseFull)
            VALUES ("+ Xnum +","+ Ynum +",0, 0)";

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
        public static int WarehouseStock()
        {
            string query = @"
            select ItemID from dbo.ItemInventory where ItemCount = 0 ";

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
            int ItemRestocked;
            try
            {
                ItemRestocked = table.Rows[0].Field<int>(0);
            }
            catch
            {
                Console.WriteLine("There are no items that need to be restocked");
                ItemRestocked = 0;
            }
            
            return ItemRestocked;
        }
        public static string NameFromID(int ItemID)
        {
            string query = @"
            select ItemName from dbo.ItemInventory where ItemID = " + ItemID.ToString() + @"";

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
            string ItemRestocked = table.Rows[0].Field<string>(0);
            return ItemRestocked;
        }
        public static int WeightFromID(int ItemID)
        {
            string query = @"
            select ItemWeight from dbo.ItemInventory where ItemID = " + ItemID.ToString() + @"";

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
            int ItemWeight = table.Rows[0].Field<int>(0);
            return ItemWeight;
        }
        public static int VolumeFromID(int ItemID)
        {
            string query = @"
            select ItemVolume from dbo.ItemInventory where ItemID = " + ItemID.ToString() + @"";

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
            int ItemVolume = table.Rows[0].Field<int>(0);
            return ItemVolume;
        }
        public static int WarehouseFromID(int ItemID)
        {
            string query = @"
            select WarehouseID from dbo.ItemInventory where ItemID = " + ItemID.ToString() + @"";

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
            int WarehouseID = table.Rows[0].Field<int>(0);
            return WarehouseID;
        }
        public static int XFromID(int ItemID)
        {
            string query = @"
            select ItemLocation_x from dbo.ItemInventory where ItemID = " + ItemID.ToString() + @"";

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
            int ItemX = table.Rows[0].Field<int>(0);
            return ItemX;
        }
        public static int YFromID(int ItemID)
        {
            string query = @"
            select ItemLocation_y from dbo.ItemInventory where ItemID = " + ItemID.ToString() + @"";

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
            int ItemY = table.Rows[0].Field<int>(0);
            return ItemY;
        }

        public static List<UpdateStockList> UpdateStockList()
        {
            string query = @"
            select ItemName from dbo.ItemInventory where ItemCount > 0 ";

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

            string json = JsonConvert.SerializeObject(table);
            List<UpdateStockList> ItemList = JsonConvert.DeserializeObject<List<UpdateStockList>>(json);

            return ItemList;
        }

        public static List<UpdateStockList> AllItemsList()
        {
            string query = @"
            select ItemName from dbo.ItemInventory";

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

            string json = JsonConvert.SerializeObject(table);
            List<UpdateStockList> ItemList = JsonConvert.DeserializeObject<List<UpdateStockList>>(json);

            return ItemList;
        }

        public static DataTable wholeDatabase()
        {
            string query = @"
                select *                    
                from dbo.ItemInventory";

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

            return table;
        }

        public static bool addItemToWarehouse(int WarehouseID, string ItemName, int WarehouseX, int WarehouseY)
        {
            Random r = new Random();
            int ItemCount = 0;
            int ItemWeight = r.Next(1,3);
            int ItemVolume = r.Next(1, 3); 
            int ShelfNum = 0;
            int ItemLocation_X = 0;
            int ItemLocation_Y = 0;
            double ItemPrice = double.Parse(Math.Round(r.NextDouble() * 100.00, 2).ToString());

            bool LocationOccupied = true;
            DataTable table = new DataTable();
            string sqlDataSource = connectionString;
            SqlDataReader myReader;

            // CHECK FOR AVAILBLE WAREHOUSE 
            string query3 = @"
            SELECT WarehouseFull from dbo.WarehouseData where WarehouseID = " + WarehouseID.ToString() + @"
            ";

            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query3, myCon))
                {
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader); 

                    myReader.Close();
                    myCon.Close();
                }
            }

            //IF THERE IS CAPACITY IN WAREHOUSE
            if (table.Rows[0].Field<bool>(0) == false) //  || table.Rows[0].Field<bool>(0) == true && lastWarehouseBool == false) 
            {
                // SEARCH FOR EMPTY LOCATION (keep randomly generating location and match to see if location is used)
                //do
                //{
                //    ShelfNum = r.Next(1, 3);
                //    ItemLocation_X = r.Next(1, WarehouseX - 2);
                //    ItemLocation_Y = r.Next(1, WarehouseY - 2);

                //    string query0 = @"
                //        Select count(*) from dbo.ItemInventory where (ItemLocation_x = " + ItemLocation_X + " and ItemLocation_y = " + ItemLocation_Y + " and ShelfNum = " + ShelfNum + " and WarehouseID = " + WarehouseID + ")";

                //    using (SqlConnection myCon = new SqlConnection(sqlDataSource))
                //    {
                //        myCon.Open();
                //        using (SqlCommand myCommand = new SqlCommand(query0, myCon))
                //        {
                //            int count = (int)myCommand.ExecuteScalar();
                //            myCon.Close();

                //            if (count == 0)
                //            {
                //                LocationOccupied = false;
                //            }
                //        }
                //    }

                //} while (LocationOccupied);

                for (int i = 1; i <= WarehouseX - 2; i++)
                {
                    for (int j = 1; i <= WarehouseY - 2; j++)
                    {
                        for (int k = 1; k <= 3; k++)
                        {
                            ItemLocation_X = i;
                            ItemLocation_Y = j;
                            ShelfNum = k;

                            string query0 = @"
                                 Select count(*) from dbo.ItemInventory where (ItemLocation_x = " + ItemLocation_X + " and ItemLocation_y = " + ItemLocation_Y + " and ShelfNum = " + ShelfNum + " and WarehouseID = " + WarehouseID + ")";

                            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
                            {
                                myCon.Open();
                                using (SqlCommand myCommand = new SqlCommand(query0, myCon))
                                {
                                    int count = (int)myCommand.ExecuteScalar();
                                    myCon.Close();

                                    if (count == 0)
                                    {
                                        goto FoundEmpty;
                                    }
                                }
                            }
                        }
                    }
                }

            FoundEmpty:
                Console.WriteLine("Found empty location!");

                // UPDATE ITEMINVENTORY TABLE
                string query1 = @"
                    DECLARE @MaxCapacity int
                    DECLARE @ID int
                    SET @ID = " + WarehouseID.ToString() + @"
                    SET @MaxCapacity = (((Select Xsize from dbo.WarehouseData where WarehouseID = @ID) -2)*((Select Xsize from dbo.WarehouseData where WarehouseID = @ID)-2) *3) 
                    update dbo.WarehouseData set WarehouseCapacity = WarehouseCapacity + 1 where WarehouseID = @ID
                    IF @MaxCapacity <= (Select WarehouseCapacity from dbo.WarehouseData where WarehouseID = @ID)
                    update dbo.WarehouseData set WarehouseFull = 1 where WarehouseID = @ID
                    insert into dbo.ItemInventory values ('" + ItemName + "', " + ItemCount + ", " + ItemWeight + ", " + ItemVolume + ", " + ItemLocation_X + ", " + ItemLocation_Y + ", " + ShelfNum + ", " + WarehouseID + ", " + ItemPrice + ")";
                    

                using (SqlConnection myCon = new SqlConnection(sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query1, myCon))
                    {
                        myReader = myCommand.ExecuteReader();
                        //table.Load(myReader); ;

                        myReader.Close();
                        myCon.Close();
                    }
                }
                Console.WriteLine("{0} now added to Warehouse: {1} in Location: ({2},{3}) on shelf: {4}", ItemName, WarehouseID, ItemLocation_X, ItemLocation_Y, ShelfNum);
                return true;
            }

            else
            {
                Console.WriteLine("Warehouse {0} full", WarehouseID);
                return false;
            }



        }        
        public static double ItemPrice(string Item)
        {
            string query = @"
                select
                    Price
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
            
            double Price = table.Rows[0].Field<double>(0);
            return Price;
        }

        public static int CustomGet(string query)
        {
            string sqlDataSource = connectionString;
            int count;
            using (SqlConnection myCon = new SqlConnection(sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    count = (int)myCommand.ExecuteScalar();
                    myCon.Close();
                }
            }
            return count;
        }

        public static void DeleteItem(string ItemName)
        {
            string query = @"
                Declare @WarehouseNum int
                set @WarehouseNum = (Select WarehouseID from dbo.ItemInventory where ItemName = '" + ItemName + @"')
                update dbo.WarehouseData set WarehouseFull = 0, WarehouseCapacity = WarehouseCapacity-1 where WarehouseID = @WarehouseNum
                delete from dbo.ItemInventory where ItemName  = '" + ItemName + @"'";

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
    }
}