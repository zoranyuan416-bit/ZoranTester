using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.测试条件设定
{
    public partial class WstProbeBinding : UserControl
    {
        public WstProbeBinding()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }

        public ProbeBindingModel GetParamter()
        {
            ProbeBindingModel tmp = new ProbeBindingModel();
            try
            {
                tmp.LeftProbe = comboBox1.Text;
                tmp.MidProbe = comboBox2.Text;
                tmp.RightProbe = comboBox3.Text;
                tmp.PogoPin = comboBox4.Text;
            }
            catch
            { }
            return tmp;
        }
        public void SetParamter(ProbeBindingModel tmp)
        {
            try
            {
                this.comboBox1.Text = tmp.LeftProbe.ToString();
                this.comboBox2.Text = tmp.MidProbe.ToString();
                this.comboBox3.Text = tmp.RightProbe.ToString();
                this.comboBox4.Text = tmp.PogoPin.ToString();
            }
            catch
            { }
        }
    }
}
