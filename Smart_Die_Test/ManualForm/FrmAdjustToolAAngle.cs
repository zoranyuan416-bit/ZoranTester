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
    public partial class FrmAdjustToolAAngle : Form
    {
        public List<RadioButton> rd = new List<RadioButton>();
        public FrmAdjustToolAAngle()
        {
            InitializeComponent();
            rd.Add(radioButton1);
            rd.Add(radioButton2);
            rd.Add(radioButton3);
            rd.Add(radioButton4);
            rd.Add(radioButton5);
            rd.Add(radioButton6);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            RadioButton tmp=rd.Find(ex=>ex.Checked==true);
            if(tmp==null)
                return;
            if (GlobalTool.AxisContorl != null)
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), Convert.ToDouble(tmp.Text));
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            RadioButton tmp = rd.Find(ex => ex.Checked == true);
            if (tmp == null)
                return;
            if (GlobalTool.AxisContorl != null)
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), -1*Convert.ToDouble(tmp.Text));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            if (GlobalTool.AxisContorl != null)
            {
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_θ),ref Pos);
                textBox1.Text = Pos.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (GlobalTool.ProductIni == null) return;
            GlobalTool.ProductIni.ToolAθStandByPos = Convert.ToDouble(textBox1.Text);
            IAutomationDevice.mGlobal.TryToSave<ProducConfiguration>(GlobalTool.ProductIni, GlobalTool.ProductFilePath);
            GlobalTool.LogView.LogInfor("吸嘴A角度等待位置更新为：" + GlobalTool.ProductIni.ToolAθStandByPos,
                "The angle of nozzle A is waiting for the position to be updated to:：" + GlobalTool.ProductIni.ToolAθStandByPos, Color.Black);
        }
    }
}
