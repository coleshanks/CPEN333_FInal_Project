using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace AmazoomTrial.Forms
{
    public partial class ItemsRestocking : Form
    {
        public ItemsRestocking()
        {
            InitializeComponent();
        }

        private void ItemsRestocking_Load(object sender, EventArgs e)
        {
            Task stock = Task.Run(() =>
            {
                Program.StockItems();
                DisplayDone();
            });         
        }

        private delegate void ItemStockingDoneDelegate();

        private void DisplayDone()
        {
            labelRestockMessage.Invoke(new ItemStockingDoneDelegate(ItemStockingDone));
        }

        private void ItemStockingDone()
        {
            labelRestockMessage.TabIndex = 3;
        }

        private void progressBarRestocking_EnabledChanged(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelRestockMessage_TabIndexChanged(object sender, EventArgs e)
        {
            //Thread.Sleep(2000);
            progressBarRestocking.Enabled = false;
        }
    }
}
