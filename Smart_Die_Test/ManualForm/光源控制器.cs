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
    public partial class 光源控制器 : Form
    {
        public 光源控制器()
        {
            InitializeComponent();
        }

        private void 光源控制器_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(Enum.GetNames(typeof(LightControllerName)));
        }

        void 光源控制器_OnValOFFValueChangeEvent(string ObjName, bool Falg)
        {
            try
            {
                if (Falg == false)
                {
                    LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), ObjName);
                    GlobalTool.CloseLight(name);
                }
            }
            catch
            { }
        }

        void 光源控制器_OnValueChangeEvent(int Value, string ObjName)
        {
            try
            {
                LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), ObjName);
                GlobalTool.OpenLight(name, Value);
            }
            catch
            { }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), comboBox1.Text);
            GlobalTool.OpenLight(name, trackBar1.Value);
            label2.Text = trackBar1.Value.ToString();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), comboBox1.Text);
            GlobalTool.OpenLight(name, trackBar1.Value);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), comboBox1.Text);
            GlobalTool.CloseLight(name);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), comboBox1.Text);
           label2.Text= GlobalTool.ReadLightValue(name).ToString();
        }
    }
}
