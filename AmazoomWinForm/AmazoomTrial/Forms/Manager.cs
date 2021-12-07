using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomTrial.Models;
using AmazoomWeb;
using AmazoomTrial.Forms;

namespace AmazoomTrial
{
    public partial class Manager : Form
    {
        public Manager()
        {
            InitializeComponent();
            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            for (int i = 0; i < obj.Count; i++)
            {
                comboBoxItems.Items.Add(obj[i].ItemName);
            }

            int NumWarehouse = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.WarehouseData");
            int NumItem = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.ItemInventory");
            int NumUsers = Login.usernameCSV.Count();
            double totalRev = Amazoom.TotalRevenue;

            NumWarehousesLabel.Text = "Number of Warehouses: " + NumWarehouse.ToString();
            NumTotalItemsLabel.Text = "Number of Total Items: " + NumItem.ToString();
            NumUsersLabel.Text = "Number of Users: " + NumUsers.ToString();
            TotalRevenueLabel.Text = "Total Revenue: $ " + totalRev.ToString("n");

            for (int i = 0; i < NumWarehouse; i++)
            {
                comboBoxWarehouseList.Items.Add(i);
            }
        }

        private void buttonCreateWarehouse_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(textBoxxDim.Text) <= 3 || Convert.ToInt32(textBoxyDim.Text) <= 3)
            {
                labelInvalidNumber.Show();
            }
            else
            {
                int idVal = Warehouse.createNewWarehouse(textBoxxDim.Text, textBoxyDim.Text);
                Program.warehouseList.addWarehouse(Convert.ToInt32(textBoxxDim.Text), Convert.ToInt32(textBoxyDim.Text), idVal, ref Program.deliveryTrucks, ref Program.stockingTrucks);

                MessageBox.Show("Warehouse Created!");
            }

            int NumWarehouse = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.WarehouseData");
            NumWarehousesLabel.Text = "Number of Warehouses: " + NumWarehouse.ToString();
            textBoxxDim.Clear();
            textBoxyDim.Clear();
            buttonCreateWarehouse.Enabled = false;

            for (int i = 0; i < NumWarehouse; i++)
            {
                if (comboBoxWarehouseList.Items.Contains(i) == false)
                {
                    comboBoxWarehouseList.Items.Add(i);
                }              
            }
        }

        private void buttonStockItems_Click(object sender, EventArgs e)
        {
            buttonStockItems.Enabled = false;
            Task stock = Task.Run(() =>
            {
                ItemsRestocking form = new ItemsRestocking();
                form.ShowDialog();
                EnableButtonAgain();
            });
        }

        private delegate void EnableButtonDelegate();

        private void EnableButtonAgain()
        {
            buttonStockItems.Invoke(new EnableButtonDelegate(EnableButton));
        }

        private void EnableButton()
        {
            buttonStockItems.Enabled = true;
        }

        private void buttonViewInventory_Click(object sender, EventArgs e)
        {
            Inventory form4 = new Inventory();
            form4.ShowDialog();
        }

        private void buttonSendTruck_Click(object sender, EventArgs e)
        {
            Truck holderTruck;
            if(Program.stockingTrucks.TruckList.TryDequeue(out holderTruck))
            {

                holderTruck.SendForDelivery(holderTruck, Program.stockingTrucks.TruckList);
                Console.WriteLine("Sent truck {0} for delivery", holderTruck.IDNum);
                MessageBox.Show("Truck sent for delivery");
            }

        }

        private void buttonCheckStock_Click(object sender, EventArgs e)
        {
            int stock = DatabaseInterface.InventoryNumber(comboBoxItems.SelectedItem.ToString());
            labelNumberInStock.Text = "Number in Stock: " + stock.ToString();
            labelNumberInStock.Show();
        }

        private void comboBoxItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonCheckStock.Enabled = true;
            DeleteItemButton.Enabled = true;
            labelNumberInStock.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox_KeyUp(object sender, KeyEventArgs e)
        {
            labelInvalidNumber.Hide();
            if (textBoxxDim.Text != "" && textBoxyDim.Text != "")
            {
                buttonCreateWarehouse.Enabled = true;
            }
            else
            {
                buttonCreateWarehouse.Enabled = false;
            }
        }

        private void AddItemButton_Click(object sender, EventArgs e)
        {
            if (ItemNameText.Text != "" && comboBoxWarehouseList.SelectedIndex != -1)
            {
                bool successful = Warehouse.addProduct(Convert.ToInt32(comboBoxWarehouseList.SelectedItem), ItemNameText.Text);

                if (successful)
                {
                    MessageBox.Show("Item added!");
                }

                else
                {
                    MessageBox.Show("Unable to add new item: warehouse chosen is full");
                }
                int NumItem = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.ItemInventory");
                NumTotalItemsLabel.Text = "Number of Total Items: " + NumItem.ToString();

                ItemNameText.Clear();
                comboBoxWarehouseList.SelectedIndex = -1;

                // Update Catalog Combobox
                List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

                for (int i = 0; i < obj.Count; i++)
                {
                    if (comboBoxItems.Items.Contains(obj[i].ItemName) == false)
                    {
                        comboBoxItems.Items.Add(obj[i].ItemName);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter an item and choose Warehouse");
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {
            int NumWarehouse = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.WarehouseData");
            int NumItem = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.ItemInventory");
            int NumUsers = Login.usernameCSV.Count();
            double totalRev = Amazoom.TotalRevenue;
            labelNumberInStock.Hide();

            NumWarehousesLabel.Text = "Number of Warehouses: " + NumWarehouse.ToString();
            NumTotalItemsLabel.Text = "Number of Total Items: " + NumItem.ToString();
            NumUsersLabel.Text = "Number of Users: " + NumUsers.ToString();
            TotalRevenueLabel.Text = "Total Revenue: $ " + totalRev.ToString("n");

            //Update combobox Items
            comboBoxItems.Items.Clear();
            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();
            for (int i = 0; i < obj.Count; i++)
            {
                comboBoxItems.Items.Add(obj[i].ItemName);
            }
            comboBoxItems.SelectedIndex = -1;


            //Update warehouse combobox
            comboBoxWarehouseList.Items.Clear();
            for (int i = 0; i < NumWarehouse; i++)
            {
                comboBoxWarehouseList.Items.Add(i);
            }
        }

        private void comboBoxWarehouseList_SelectedIndexChanged(object sender, EventArgs e)
        {
            AddItemButton.Enabled = true;
        }

        private void DeleteItemButton_Click(object sender, EventArgs e)
        {
            labelNumberInStock.Hide();

            DeleteItem Form = new DeleteItem(comboBoxItems.SelectedItem.ToString(), comboBoxItems);
            Form.ShowDialog();

            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            comboBoxItems.Items.Clear();
            for (int i = 0; i < obj.Count; i++)
            {
                comboBoxItems.Items.Add(obj[i].ItemName);
            }
            comboBoxItems.SelectedIndex = -1;

            int NumItem = DatabaseInterface.CustomGet(@"SELECT COUNT(*) from dbo.ItemInventory");
            NumTotalItemsLabel.Text = "Number of Total Items: " + NumItem.ToString();

            buttonCheckStock.Enabled = false;
            DeleteItemButton.Enabled = false;
        }
    }
}
