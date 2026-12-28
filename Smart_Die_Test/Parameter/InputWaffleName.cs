using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class InputWaffleName : Form
    {
        public bool change = false;
        public string name { get { return textBox1.Text; } }
        public string type { get { return comboBox3.Text; } }
        public InputWaffleName()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            change = false;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            change = true;
            this.Close();
        }
    }
}
