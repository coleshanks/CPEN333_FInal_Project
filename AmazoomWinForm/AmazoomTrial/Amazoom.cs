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
using System.Threading;

namespace AmazoomTrial
{
    public partial class Amazoom : Form
    {
        public static TruckQueue listOfTrucksAmazoom;
        public static WarehouseList warehouseListAmazoom;
        public static Actions FunctionsAmazoom;
        public Amazoom( ref TruckQueue listOfTrucks,  ref WarehouseList warehouseList, ref Actions Functions)
        {
            listOfTrucksAmazoom = listOfTrucks;
            warehouseListAmazoom = warehouseList;
            FunctionsAmazoom = Functions;
            InitializeComponent();
        }

        List<string> inStockItems = new List<string>();
        string username;

        private void Amazoom_Load(object sender, EventArgs e)
        {
            username = Login.username;
            labelUsername.Text = "Hello " + username + "!";

            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            for (int i = 0; i < obj.Count; i++)
            {
                checkedListBoxItems.Items.Add(obj[i].ItemName);
                inStockItems.Add(obj[i].ItemName);
            }
        }

        private void labelLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonAddtoCart_Click(object sender, EventArgs e)
        {
            foreach (object itemChecked in checkedListBoxItems.CheckedItems)
            {
                int numberOfStock = DatabaseInterface.InventoryNumber(itemChecked.ToString());
                if (numberOfStock > 0)
                {
                    listBoxSelectedItems.Items.Add(itemChecked);
                    DatabaseInterface.InventoryChange(itemChecked.ToString(), --numberOfStock);
                }
                else
                {
                    MessageBox.Show(itemChecked.ToString() + " is out of stock");
                }
            }
            foreach (int i in checkedListBoxItems.CheckedIndices)
            {
                checkedListBoxItems.SetItemCheckState(i, CheckState.Unchecked);
            }
        }

        private void buttonRemovefromCart_Click(object sender, EventArgs e)
        {
            int numberOfStock = DatabaseInterface.InventoryNumber(listBoxSelectedItems.SelectedItem.ToString());
            DatabaseInterface.InventoryChange(listBoxSelectedItems.SelectedItem.ToString(), ++numberOfStock);
            listBoxSelectedItems.Items.Remove(listBoxSelectedItems.SelectedItem);
        }

        private void listBoxSelectedItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listBoxSelectedItems.Items.Count == 0)
            {
                buttonRemovefromCart.Enabled = false;
            }
            else
            {
                buttonRemovefromCart.Enabled = true;
            }
        }

        private void buttonBuyItems_Click(object sender, EventArgs e)
        {
            if (listBoxSelectedItems.Items.Count == 0)
            {
                MessageBox.Show("No items in Cart");
            }
            else
            {
                foreach(var item in listBoxSelectedItems.Items)
                {
                    Task buy = Task.Run(() =>
                    {
                        Program.BuyProduct(item.ToString());
                    });
                }
                listBoxSelectedItems.Items.Clear();
                MessageBox.Show("Order placed!");
            }
        }

        private void textBoxSearch_KeyUp(object sender, KeyEventArgs e)
        {
            checkedListBoxItems.Items.Clear();
            foreach (string item in inStockItems)
            {
                if (item.IndexOf(textBoxSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    checkedListBoxItems.Items.Add(item);
                }
            }
        }

        private void Amazoom_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (listBoxSelectedItems.Items.Count > 0)
            {
                var result = MessageBox.Show("Items in Cart will be discarded. Continue?", "",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    foreach(var item in listBoxSelectedItems.Items)
                    {
                        int numberOfStock = DatabaseInterface.InventoryNumber(item.ToString());
                        DatabaseInterface.InventoryChange(item.ToString(), ++numberOfStock);
                    }
                }
            }
        }

        private void pictureBoxBanner_Click(object sender, EventArgs e)
        {

        }
    }
}
