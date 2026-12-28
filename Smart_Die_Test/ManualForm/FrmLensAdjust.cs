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
    public partial class FrmLensAdjust : Form
    {
        public FrmLensAdjust()
        {
            InitializeComponent();
        }

        private void FrmLensAdjust_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < System.IO.Ports.SerialPort.GetPortNames().Length; i++)
                comboBox1.Items.Add(System.IO.Ports.SerialPort.GetPortNames()[i]);
            if (GlobalTool.LensControl != null)
                if (GlobalTool.LensControl.IsOpen == true)
                {
                    comboBox1.Text = GlobalTool.EquipSetting.LensCOMAddr;
                    comboBox1.Enabled = false;
                    button1.Enabled = false;
                    button2.Enabled = false;
                }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (GlobalTool.LensControl != null)
                GlobalTool.LensControl.Close();
            comboBox1.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalTool.LensControl.Initial(comboBox1.Text);
            if (GlobalTool.LensControl != null)
                if (GlobalTool.LensControl.IsOpen == true)
                {
                    comboBox1.Text = GlobalTool.EquipSetting.LensCOMAddr;
                    comboBox1.Enabled = false;
                    button1.Enabled = false;
                    button2.Enabled = false;
                }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GlobalTool.EquipSetting.LensCOMAddr = comboBox1.Text;
            IAutomationDevice.mGlobal.TryToSave<EquipmentSetting>(GlobalTool.EquipSetting, GlobalTool.Path_Equipment_Setting);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GlobalTool.LensControl.HomeAction();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GlobalTool.LensControl.ActionAutoZoom(Convert.ToDouble(textBox1.Text));
        }
    }
}
