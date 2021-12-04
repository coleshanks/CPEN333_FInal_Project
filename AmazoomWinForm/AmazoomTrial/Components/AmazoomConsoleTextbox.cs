using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace AmazoomTrial.Components
{
    public class AmazoomConsoleTextbox : TextWriter
    {
        // The control where we will write text.
        private Control MyControl;
        public AmazoomConsoleTextbox(Control control)
        {
            MyControl = control;
        }

        public override void Write(char value)
        {
            MyControl.Text += value;
        }

        public override void Write(string value)
        {
            MyControl.Text += value;
        }

        public override Encoding Encoding
        {
            get { return Encoding.Unicode; }
        }
    }
}
