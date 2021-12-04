using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
<<<<<<< HEAD
=======
using AmazoomTrial.Models;
>>>>>>> fee290898fa91c12f427fd153d1508136769757c
using AmazoomWeb;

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
        }

        //this is never run
        private void Manager_Load(object sender, EventArgs e)
        {
            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            for (int i = 0; i < obj.Count; i++)
            {
                comboBoxItems.Items.Add(obj[i].ItemName);
            }
        }

        private void buttonCreateWarehouse_Click(object sender, EventArgs e)
        {
            //WarehouseCreation form1 = new WarehouseCreation();
            //form1.ShowDialog();
            if (Convert.ToInt32(textBoxxDim.Text) <= 3 || Convert.ToInt32(textBoxyDim.Text) <= 3)
            {
                labelInvalidNumber.Show();
            }
            else
            {
                // Code to create warehouse, might need to do it in a background thread
                int idVal = Warehouse.createNewWarehouse(textBoxxDim.Text, textBoxyDim.Text);
                Program.warehouseList.addWarehouse(Convert.ToInt32(textBoxxDim.Text), Convert.ToInt32(textBoxyDim.Text), idVal, ref Program.deliveryTrucks, ref Program.stockingTrucks);

                MessageBox.Show("Warehouse Created!");
                this.Close();
            }
        }

        private void buttonStockItems_Click(object sender, EventArgs e)
        {
            Task stock = Task.Run(() =>
            {
                Program.StockItems();
            });
        }

        private void buttonViewInventory_Click(object sender, EventArgs e)
        {
            Inventory form4 = new Inventory();
            form4.ShowDialog();
        }

        private void buttonViewItemCount_Click(object sender, EventArgs e)
        {
            ViewItemCount form3 = new ViewItemCount();
            form3.ShowDialog();
        }

        private void buttonSendTruck_Click(object sender, EventArgs e)
        {
            Truck holderTruck;
            if(Program.stockingTrucks.TruckList.TryDequeue(out holderTruck))
            {
                holderTruck.SendForDelivery(holderTruck, Program.stockingTrucks.TruckList);
            }

        }

        private void amazoomAddItemButton_Click(object sender, EventArgs e)
        {

        }

        private void buttonCheckStock_Click(object sender, EventArgs e)
        {
            int stock = DatabaseInterface.InventoryNumber(comboBoxItems.SelectedItem.ToString());
            labelNumberInStock.Text = "Number in Stock: " + stock.ToString();
            labelNumberInStock.Show();
        }

        private void comboBoxItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelNumberInStock.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void amazoomButton1_Click(object sender, EventArgs e)
        {
                    }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(textBoxxDim.Text) <= 3 || Convert.ToInt32(textBoxyDim.Text) <= 3)
            {
                labelInvalidNumber.Show();
            }
            else
            {
                // Code to create warehouse, might need to do it in a background thread
                int idVal = Warehouse.createNewWarehouse(textBoxxDim.Text, textBoxyDim.Text);
                Program.warehouseList.addWarehouse(Convert.ToInt32(textBoxxDim.Text), Convert.ToInt32(textBoxyDim.Text), idVal, ref Program.deliveryTrucks, ref Program.stockingTrucks);

                MessageBox.Show("Warehouse Created!");
            }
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
            if (WarehouseNumberTextbox.Text != "" && ItemNameText.Text != "")
            {
                bool successful = Warehouse.addProduct(Convert.ToInt32(WarehouseNumberTextbox.Text), ItemNameText.Text);

                if (successful)
                {
                    MessageBox.Show("Item added!");
                }

                else
                {
                    MessageBox.Show("Unable to add new item: all warehouses are full, please add new warehouse first");
                }
            }
        }
    }
}
