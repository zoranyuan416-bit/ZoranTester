using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace Smart_Die_Test
{
    public partial class 倒计时界面 : Form
    {
        public 倒计时界面()
        {
            InitializeComponent();
        }

        int TotalSeconds = 0;
        bool CloseFlag = false;

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("确认停止控低温吸嘴吹气吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                GlobalTool.LogView.LogInfor("控低温吸嘴吹气中途停止！", "Stop blowing air halfway through the low-temperature suction nozzle！", Color.Black);
                TotalSeconds = 0;
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                Thread.Sleep(50);
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                Thread.Sleep(50);
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                CloseFlag = true;
                this.Close();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
         
            try
            {
                TotalSeconds -= 1;
                tb_CountDown.Text = (TotalSeconds / 60).ToString("D2") + " : " + (TotalSeconds % 60).ToString("D2");
                if (TotalSeconds <= 0)
                {
                    GlobalTool.LogView.LogInfor("控低温吸嘴吹气完成！", "Low temperature control nozzle blowing completed！", Color.Black);
                    TotalSeconds = 0;

                    GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                    Thread.Sleep(50);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                    Thread.Sleep(50);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                    this.Close();
                }
            }
            catch (Exception exp)
            {
              
            }
        }

        private void 倒计时界面_Load(object sender, EventArgs e)
        {
    
            try
            {
                TotalSeconds = (int)(GlobalTool.SysIni.PutAutoBlowCountDown * 60);
                timer1.Enabled = true;
               // tb_CountDown.Text = GlobalTool.SysIni.PutAutoBlowCountDown.ToString("00") + " : " + "00";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void 倒计时界面_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!CloseFlag)
            {
                if (MyMessageBox.Show("确认停止控低温吸嘴吹气吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    GlobalTool.LogView.LogInfor("控低温吸嘴吹气中途停止！", "Stop blowing air halfway through the low-temperature suction nozzle！", Color.Black);
                    TotalSeconds = 0;
                    GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                    Thread.Sleep(50);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                    Thread.Sleep(50);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                    this.Close();
                }
            }

        }
    }
}
