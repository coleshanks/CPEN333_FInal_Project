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

namespace AmazoomTrial
{
    public partial class Amazoom : Form
    {
        public Amazoom()
        {
            InitializeComponent();
        }

        List<string> inStockItems = new List<string>();

        private void Amazoom_Load(object sender, EventArgs e)
        {
            labelUsername.Text = "Hello " + Login.username + "!";

            List<UpdateStockList> obj = DatabaseInterface.UpdateStockList();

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
                listBoxSelectedItems.Items.Add(itemChecked);
            }
            foreach (int i in checkedListBoxItems.CheckedIndices)
            {
                checkedListBoxItems.SetItemCheckState(i, CheckState.Unchecked);
            }
        }

        private void buttonRemovefromCart_Click(object sender, EventArgs e)
        {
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
                    //Program.BuyProduct(item.ToString());
                }
                listBoxSelectedItems.Items.Clear();
                MessageBox.Show("Order placed!");
            }
        }

        private void textBoxSearch_KeyUp(object sender, KeyEventArgs e)
        {
            checkedListBoxItems.Items.Clear();
            if (textBoxSearch.Text == "")
            {
                foreach (string item in inStockItems)
                {
                    checkedListBoxItems.Items.Add(item);
                }
            }
            else
            {
                foreach (string item in inStockItems)
                {
                    if (item.IndexOf(textBoxSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        checkedListBoxItems.Items.Add(item);
                    }
                }
            }
        }
    }
}
