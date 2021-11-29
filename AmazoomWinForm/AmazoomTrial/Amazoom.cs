using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            labelUser.Text = "Hello " + Login.username + "!"; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (labelHello.Visible == true)
                labelHello.Hide();
            else
                labelHello.Show();
        }
    }
}
