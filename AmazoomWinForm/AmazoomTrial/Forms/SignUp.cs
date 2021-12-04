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
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (Login.usernameCSV.ContainsKey(textBoxUsername.Text))
            {
                labelInvalid.Show();
            }
            else if(textBoxPassword.Text != textBoxRePassword.Text)
            {
                labelNoMatch.Show();
            }
            else
            {
                Login.usernameCSV.Add(textBoxUsername.Text, textBoxPassword.Text);
                MessageBox.Show("Account created!");
                this.Close();
            }
            textBoxUsername.Text = "";
            textBoxPassword.Text = "";
            textBoxRePassword.Text = "";
        }

        private void textbox_KeyDown(object sender, KeyEventArgs e)
        {
            labelInvalid.Hide();
            labelNoMatch.Hide();
        }

        private void textbox_TextChanged(object sender, EventArgs e)
        {
            if (textBoxUsername.Text == "" || textBoxPassword.Text == "" || textBoxRePassword.Text == "")
            {
                amazoomButtonCreate.Enabled = false;
            }
            else
            {
                amazoomButtonCreate.Enabled = true;
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
