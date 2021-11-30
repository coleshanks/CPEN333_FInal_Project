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
            //labelUser.Text = "Hello " + Login.username + "!"; 
        }

        private void labelLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
