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
    public partial class Manager : Form
    {
        public Manager()
        {
            InitializeComponent();
        }

        private void buttonCreateWarehouse_Click(object sender, EventArgs e)
        {
            WarehouseCreation form1 = new WarehouseCreation();
            form1.ShowDialog();
        }

        private void buttonStockItems_Click(object sender, EventArgs e)
        {
            Task stock = Task.Run(() =>
            {
                Program.StockItems();
            });
        }

        private void labelLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
