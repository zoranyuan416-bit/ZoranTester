using Smart_Die_Test.SubForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace Smart_Die_Test
{
    public partial class 蓝膜报警提示 : Form
    {
        public 蓝膜报警提示()
        {
            InitializeComponent();
        }

        private void 蓝膜报警提示_Load(object sender, EventArgs e)
        {
            button3.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                button3.Enabled = false;
                button1.Enabled = false;
                string ErrorMsg = "";
                if (WorkFlow.JudgAnyNeedTightScrew(eFishBoneFunType.Load, ref ErrorMsg) == false)
                {
                    //只记录一下异常日志
                    GlobalTool.LogView.LogInfor($"更换上料盘锁螺丝时异常:{ErrorMsg}", $"Replace the feeding tray error:{ErrorMsg}", Color.Red);
                }

                ///到安全位置旋转到初始位置
                WorkFlow.LoadToRotateSafe(GlobalTool.SysIni.BlueTapLoadInitR);
                GlobalTool.LogView.LogInfor($"旋转轴运动记录：{AxisNameType.BlueTape_θ} 移动到 {GlobalTool.SysIni.BlueTapLoadInitR}",
    $"Rotate Axis Record：{AxisNameType.BlueTape_θ} move to {GlobalTool.SysIni.BlueTapLoadInitR}", Color.Black);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.BlueTapLoadInitR, 1, true);
                //移动至上料载台换夹具位置
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, true);
                GlobalTool.LogView.LogInfor($"上料区记录：上料区回到初始位置",
$"Load area record: load area returns to its initial position", Color.Black);
                this.Hide();
                GlobalTool.LogView.LogInfor($"报警界面：报警界面隐藏完成",
$"Load area Alarm Form hide ", Color.Black);
                FrmRepeatLoad.Instance.IsUpdateLoad = true;
                GlobalTool.LogView.LogInfor($"FrmRepeatLoad.Instance.IsUpdateLoad = false",
$"FrmRepeatLoad.Instance.IsUpdateLoad = false", Color.Black);
                FrmRepeatLoad.Instance.ShowDialog();
                button3.Enabled = true;

            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"操作上料区回初始位置时出现异常: {ex.ToString()}", $"An exception occurred when operating the load area back to the initial position: {ex.ToString()}", Color.Red);
            }
            finally
            {
                button1.Enabled = true;
                this.Show();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //FrmMain.Instance.btnStart.PerformClick();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button3.Enabled = false;           
            button1.Enabled = true;
            button3.Enabled = true;
            WorkFlow.FinalPick = 0;
            this.Close();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
