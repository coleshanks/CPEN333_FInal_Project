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

        public static string username;
        private void buttonLogin_MouseClick(object sender, MouseEventArgs e)
        {
            if (textBoxUsername.Text == "User" && textBoxPassword.Text == "12345")
            {
                labelInvalid.Hide();
                username = textBoxUsername.Text;
                Task t = Task.Run(() =>
                {                  
                    Amazoom form2 = new Amazoom();
                    form2.ShowDialog();
                });
            }
            else
            {
                labelInvalid.Show();
            }
            textBoxUsername.Text = "";
            textBoxPassword.Text = "";
        }

        private void textBoxUsername_KeyDown(object sender, KeyEventArgs e)
        {
            labelInvalid.Hide();
        }
    }
}
