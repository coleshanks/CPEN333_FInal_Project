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

namespace AmazoomTrial.Forms
{
    public partial class DeleteItem : Form
    {
        string ItemToDelete;
        ComboBox comboBox;
        public DeleteItem(string ItemName, ComboBox comboBoxItems)
        {
            InitializeComponent();
            ItemToDelete = ItemName;
            comboBox = comboBoxItems;

            label1.Text = ItemName + " will be permanently deleted";

        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            DatabaseInterface.DeleteItem(ItemToDelete);
            MessageBox.Show("Deleted Item " + ItemToDelete);

            // Update Catalog Combobox
            List<UpdateStockList> obj = DatabaseInterface.AllItemsList();

            for (int i = 0; i < obj.Count; i++)
            {
                comboBox.Items.Add(obj[i].ItemName);
            }

            comboBox.SelectedIndex = -1;

            this.Close();
        }
    }
}
