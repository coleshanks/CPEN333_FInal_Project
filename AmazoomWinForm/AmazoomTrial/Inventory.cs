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
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridViewInventory.DataSource = bindingSourceInventory;
            bindingSourceInventory.DataSource = DatabaseInterface.wholeDatabase();
        }
    }
}
