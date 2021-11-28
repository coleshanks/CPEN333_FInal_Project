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

        //static List<Amazoom> users = new List<Amazoom>();
        //static Amazoom[] users = new Amazoom[100];
        //static int i = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            Amazoom f2 = new Amazoom();
            f2.ShowDialog();
            //users[i] = new Amazoom();
            //users[i].ShowDialog();
            //i++;
        }
    }
}
