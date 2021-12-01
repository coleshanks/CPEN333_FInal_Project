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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        public static string username;
        static Amazoom[] amazooms = new Amazoom[100];
        static Manager[] managers = new Manager[100];
        static int i = 0;
        static int j = 0;

        private void buttonLogin_MouseClick(object sender, MouseEventArgs e)
        {
            if (textBoxUsername.Text == "User" && textBoxPassword.Text == "12345")
            {
                username = textBoxUsername.Text;

                amazooms[i] = new Amazoom();
                amazooms[i].Show();
                i++;
            }
            else if (textBoxUsername.Text == "Manager" && textBoxPassword.Text == "qwerty")
            {
                managers[j] = new Manager();
                managers[j].Show();
                j++;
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
