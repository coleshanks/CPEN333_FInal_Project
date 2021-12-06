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
    public partial class ViewItemCount : Form
    {
        public ViewItemCount()
        {
            InitializeComponent();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ViewItemCount_Load(object sender, EventArgs e)
        {
            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            for (int i = 0; i < obj.Count; i++)
            {
                comboBoxItems.Items.Add(obj[i].ItemName);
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
            labelNumberInStock.Hide();
            amazoomButtonCheckStock.Enabled = true;
        }
    }
}
