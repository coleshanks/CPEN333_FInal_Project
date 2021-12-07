using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomTrial.Models;
using AmazoomWeb;
using System.Threading;
using AmazoomTrial.Forms;

namespace AmazoomTrial
{
    public partial class Amazoom : Form
    {
        public static double TotalRevenue = 0.00;
        public Amazoom()
        {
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
            double tempPrice = 0;
            foreach (object itemChecked in checkedListBoxItems.CheckedItems)
            {
                int numberOfStock = DatabaseInterface.InventoryNumber(itemChecked.ToString());
                if (numberOfStock > 0)
                {
                    listBoxSelectedItems.Items.Add(itemChecked);
                    double price = DatabaseInterface.ItemPrice(itemChecked.ToString());
                    listBoxPrice.Items.Add(price.ToString("n"));
                    tempPrice += price;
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
            labelAmount.Text = (Convert.ToDouble(labelAmount.Text) + tempPrice).ToString("n");
        }

        private void buttonRemovefromCart_Click(object sender, EventArgs e)
        {
            int numberOfStock = DatabaseInterface.InventoryNumber(listBoxSelectedItems.SelectedItem.ToString());
            double price = DatabaseInterface.ItemPrice(listBoxSelectedItems.SelectedItem.ToString());
            DatabaseInterface.InventoryChange(listBoxSelectedItems.SelectedItem.ToString(), ++numberOfStock);
            int index = listBoxSelectedItems.SelectedIndex;
            listBoxPrice.Items.RemoveAt(index);
            listBoxSelectedItems.Items.RemoveAt(index);
            labelAmount.Text = (Convert.ToDouble(labelAmount.Text) - price).ToString("n");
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
                List<UpdateStockList> obj = DatabaseInterface.AllItemsList();
                List<string> checkingDeletedItems = new List<string>();

                for (int i = 0; i < obj.Count; i++)
                {
                    checkingDeletedItems.Add(obj[i].ItemName);
                }

                int count = 0;
                double price;
                foreach (var item in listBoxSelectedItems.Items)
                {
                    if (checkingDeletedItems.Contains(item.ToString()))
                    {
                        Task buy = Task.Run(() =>
                        {
                            Program.BuyProduct(item.ToString());
                        });
                    }
                    else
                    {
                        MessageBox.Show(item.ToString() + " is no longer available at Amazoom. ");
                        price = Convert.ToDouble(listBoxPrice.Items[count]);
                        labelAmount.Text = (Convert.ToDouble(labelAmount.Text) - price).ToString("n");
                    }
                    count++;
                }

                TotalRevenue += Convert.ToDouble(labelAmount.Text);
                listBoxSelectedItems.Items.Clear();
                listBoxPrice.Items.Clear();
                labelAmount.Text = "0.00";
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

        private void RefreshLabel_Click(object sender, EventArgs e)
        {
            //Update Combo box items
            checkedListBoxItems.Items.Clear();
            inStockItems.Clear();

            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            for (int i = 0; i < obj.Count; i++)
            {
                checkedListBoxItems.Items.Add(obj[i].ItemName);
                inStockItems.Add(obj[i].ItemName);
            }
        }

        private void amazoomButtonAvailability_Click(object sender, EventArgs e)
        {
            ViewItemCount form1 = new ViewItemCount();
            form1.ShowDialog();
        }
    }
}
