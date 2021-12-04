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
    public partial class WarehouseCreation : Form
    {
        public WarehouseCreation()
        {
            InitializeComponent();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
                this.Close();
            }
        }

        private void textBox_KeyUp(object sender, KeyEventArgs e)
        {
            labelInvalidNumber.Hide();
            if (textBoxxDim.Text != "" && textBoxyDim.Text != "")
            {
                buttonCreate.Enabled = true;
            }
            else
            {
                buttonCreate.Enabled = false;
            }
        }

    }
}
