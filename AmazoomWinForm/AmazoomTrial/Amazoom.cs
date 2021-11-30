using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmazoomWeb;

namespace AmazoomTrial
{
    public partial class Amazoom : Form
    {
        public Amazoom()
        {
            InitializeComponent();
        }

        private void Amazoom_Load(object sender, EventArgs e)
        {
            labelUsername.Text = "Hello " + Login.username + "!"; 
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
            //foreach(object items in checkedListBoxItems.Items)
            //{
            //    if (Convert.ToInt32(checkedListBoxItems.GetItemCheckState(checkedListBoxItems.Items.IndexOf(items)) ) == 1)
            //    {
            //        listBoxSelectedItems.Items.Add(items);
            //        checkedListBoxItems.SetItemCheckState(checkedListBoxItems.Items.IndexOf(items), 0);
            //    }
            //}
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
                // buy items in list box
            }
        }
    }
}
