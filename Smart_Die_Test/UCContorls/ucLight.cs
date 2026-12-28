using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public delegate void OnValueChange(int Value,string ObjName);
    public delegate void OnOffChange(string ObjName,bool Falg);
    public partial class ucLight : UserControl
    {
        public event OnOffChange OnValOFFValueChangeEvent;
        public event OnValueChange OnValueChangeEvent;
        public ucLight()
        {
            InitializeComponent();
        }
        public string LbName { set { groupBox1.Text = value; } }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
           
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton2.Checked)
                if (OnValOFFValueChangeEvent != null)
                    OnValOFFValueChangeEvent( groupBox1.Text,true);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
                if (OnValOFFValueChangeEvent != null)
                    OnValOFFValueChangeEvent(groupBox1.Text,false);
        }

        private void trackBar1_MouseUp(object sender, MouseEventArgs e)
        {
            label1.Text = trackBar1.Value.ToString();
            if (OnValueChangeEvent != null)
                OnValueChangeEvent(trackBar1.Value, groupBox1.Text);
        }
        public double LightValue { set { trackBar1.Value = Convert.ToInt16(value); label1.Text = trackBar1.Value.ToString(); } }
        
    }
}
