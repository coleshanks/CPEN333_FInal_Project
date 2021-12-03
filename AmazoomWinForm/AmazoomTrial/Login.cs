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
using System.IO;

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
        static string newPath;
        public static Dictionary<string, string> usernameCSV = new Dictionary<string, string>();

        //private void buttonLogin_MouseClick(object sender, MouseEventArgs e)
        private void AmazoomButton1_MouseClick(object sender, MouseEventArgs e)
        {
            //if (textBoxUsername.Text == "User" && textBoxPassword.Text == "12345")
            //{
            //    username = textBoxUsername.Text;

            //    amazooms[i] = new Amazoom();
            //    amazooms[i].Show();
            //    i++;
            //}
            //else if (textBoxUsername.Text == "Manager" && textBoxPassword.Text == "qwerty")
            //{
            //    managers[j] = new Manager();
            //    managers[j].Show();
            //    j++;
            //}
            if (textBoxUsername.Text == "Manager" && textBoxPassword.Text == "qwerty")
            {
                managers[j] = new Manager();
                managers[j].Show();
                j++;
            }
            else if (usernameCSV.ContainsKey(textBoxUsername.Text))
            {
                if (usernameCSV[textBoxUsername.Text] == textBoxPassword.Text)
                {
                    username = textBoxUsername.Text;

                    amazooms[i] = new Amazoom();
                    amazooms[i].Show();
                    i++;
                }
                else
                {
                    labelInvalid.Show();
                }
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

        private void Login_Load(object sender, EventArgs e)
        {
            string path = Directory.GetCurrentDirectory();
            newPath = Path.GetFullPath(Path.Combine(path, @"..\..\Files\Usernames.csv"));

            using (StreamReader sr = new StreamReader(newPath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var values = line.Split(',');
                    usernameCSV.Add(values[0], values[1]);
                }
            }
        }

        private void labelSignUp_Click(object sender, EventArgs e)
        {
            SignUp form1 = new SignUp();
            form1.ShowDialog();
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(newPath, false))
            {
                foreach (var item in usernameCSV)
                {
                    sw.WriteLine(item.Key + "," + item.Value);
                }
            }
        }

        private void labelWelcome_Click(object sender, EventArgs e)
        {

        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxBanner_Click(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {

        }

        private void amazoomButton1_Click(object sender, EventArgs e)
        {

        }
    }
}
