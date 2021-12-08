using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomTrial.Models;
using AmazoomWeb;
using System.Threading;
using AmazoomTrial.Forms;
using AmazoomTrial.Components;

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
        Mutex mutex = new Mutex();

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

            DisplayOrder();
        }

        private void DisplayOrder()
        {
            mutex.WaitOne();
            foreach(var item in Login.ordersCSV)
            {
                if (item.Value[0] == username)
                {
                    AmazoomPanel newPanel = new AmazoomPanel();
                    newPanel.Width = flowLayoutPanel1.Width - 10;
                    newPanel.AutoSize = true;

                    Label order = new Label();
                    order.AutoSize = true;
                    order.Padding = new Padding(10);
                    order.ForeColor = System.Drawing.Color.Black;
                    order.Font = new System.Drawing.Font("Microsoft Sans Serif", 12);

                    order.Text = "Order #" + item.Key.ToString() + ":\n";
                    for (int i = 1; i < item.Value.Count - 1; i++)
                    {
                        order.Text = order.Text + "\n" + item.Value[i];
                    }

                    Label price = new Label();
                    price.Text = "Total: $ " + item.Value[item.Value.Count - 1];
                    price.AutoSize = true;
                    price.Padding = new Padding(10);
                    price.ForeColor = System.Drawing.Color.Black;
                    price.Font = new System.Drawing.Font("Microsoft Sans Serif", 12);
                    price.Location = new System.Drawing.Point(flowLayoutPanel1.Width - price.Width - 100, order.Location.Y);

                    flowLayoutPanel1.Controls.Add(newPanel);
                    newPanel.Controls.Add(order);
                    newPanel.Controls.Add(price);
                }
            }
            mutex.ReleaseMutex();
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
                List<string> ItemsBought = new List<string>();
                ItemsBought.Add(username);

                foreach (var item in listBoxSelectedItems.Items)
                {
                    if (checkingDeletedItems.Contains(item.ToString()))
                    {
                        ItemsBought.Add(item.ToString());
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
                ItemsBought.Add(labelAmount.Text);
                listBoxSelectedItems.Items.Clear();
                listBoxPrice.Items.Clear();
                labelAmount.Text = "0.00";
                MessageBox.Show("Order placed!");

                addOrder(ItemsBought);
            }
        }

        private void addOrder(List<string> BoughtItems)
        {
            Random rand = new Random();
            int OrderID = rand.Next(100000, 999999);

            mutex.WaitOne();
            while (Login.ordersCSV.ContainsKey(OrderID))
            {
                OrderID = rand.Next(100000, 999999);
            }
            Login.ordersCSV.Add(OrderID, BoughtItems);
            mutex.ReleaseMutex();

            AmazoomPanel newPanel = new AmazoomPanel();
            newPanel.Width = flowLayoutPanel1.Width - 10;
            newPanel.AutoSize = true;

            Label order = new Label();
            order.AutoSize = true;
            order.Padding = new Padding(10);
            order.ForeColor = System.Drawing.Color.Black;
            order.Font = new System.Drawing.Font("Microsoft Sans Serif", 12);

            order.Text = "Order #" + OrderID.ToString() + ":\n";
            for (int i = 1; i < BoughtItems.Count - 1; i++)
            {
                order.Text = order.Text + "\n" + BoughtItems[i];
            }

            Label price = new Label();
            price.Text = "Total: $ " + BoughtItems[BoughtItems.Count - 1];
            price.AutoSize = true;
            price.Padding = new Padding(10);
            price.ForeColor = System.Drawing.Color.Black;
            price.Font = new System.Drawing.Font("Microsoft Sans Serif", 12);
            price.Location = new System.Drawing.Point(flowLayoutPanel1.Width - price.Width - 100, order.Location.Y);

            flowLayoutPanel1.Controls.Add(newPanel);
            newPanel.Controls.Add(order);
            newPanel.Controls.Add(price);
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
