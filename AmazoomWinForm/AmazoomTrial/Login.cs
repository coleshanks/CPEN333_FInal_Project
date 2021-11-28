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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void buttonLogin_MouseClick(object sender, MouseEventArgs e)
        {
            if (textBoxUsername.Text == "User" && textBoxPassword.Text == "12345")
            {
                labelInvalid.Hide();
                Amazoom form2 = new Amazoom();
                form2.ShowDialog();
            }
            else
            {
                labelInvalid.Show();
            }
        }
    }
}
