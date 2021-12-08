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
        static string newPath;
        static string orderPath;
        public static Dictionary<string, string> usernameCSV = new Dictionary<string, string>();
        public static Dictionary<int, List<string>> ordersCSV = new Dictionary<int, List<string>>();

        private void amazoomButtonSignIn_Click(object sender, EventArgs e)
        {
            if (textBoxUsername.Text == "Manager" && textBoxPassword.Text == "qwerty")
            {
                Task manager = Task.Run(() =>
                {
                    Manager form1 = new Manager();
                    form1.ShowDialog();
                });

            }
            else if (usernameCSV.ContainsKey(textBoxUsername.Text))
            {
                if (usernameCSV[textBoxUsername.Text] == textBoxPassword.Text)
                {
                    username = textBoxUsername.Text;

                    Task user = Task.Run(() =>
                    {
                        Amazoom form1 = new Amazoom();
                        form1.ShowDialog();
                    });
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

            orderPath = Path.GetFullPath(Path.Combine(path, @"..\..\Files\Orders.csv"));

            using (StreamReader sr = new StreamReader(orderPath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    List<string> orderInfo = new List<string>();
                    var values = line.Split(',');
                    for (int i = 1; i < values.Length; i++)
                    {
                        orderInfo.Add(values[i]);
                    }
                    ordersCSV.Add(Convert.ToInt32(values[0]), orderInfo);
                }
            }
        }

        private void labelSignUp_Click(object sender, EventArgs e)
        {
            textBoxUsername.Text = "";
            textBoxPassword.Text = "";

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

            using (StreamWriter sw = new StreamWriter(orderPath, false))
            {
                foreach (var item in ordersCSV)
                {
                    sw.Write(item.Key.ToString());
                    foreach(string info in item.Value)
                    {
                        sw.Write("," + info);
                    }
                    sw.WriteLine();                    
                }
            }
        }
    }
}
