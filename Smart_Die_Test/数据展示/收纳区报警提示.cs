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
    public partial class 收纳区报警提示 : Form
    {
        public 收纳区报警提示()
        {
            InitializeComponent();
        }

        private void 收纳区报警提示_Load(object sender, EventArgs e)
        {
            button3.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                button3.Enabled = false;
                button1.Enabled = false;

                // 到安全位置旋转到初始位置
                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
                GlobalTool.LogView.LogInfor($"旋转轴运动记录：{AxisNameType.UnLoad_θ} 移动到 {GlobalTool.SysIni.UnLoadInitialθ}",
    $"Rotate Axis Record：{AxisNameType.UnLoad_θ} move to {GlobalTool.SysIni.UnLoadInitialθ}", Color.Black);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
                //移动至下料载台换夹具位置
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1,true);//, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1,true);//, false);
                GlobalTool.LogView.LogInfor($"收纳区记录：收纳区回到初始位置",
    $"RStorage area record: Storage area returns to its initial position", Color.Black);
                this.Hide();
                GlobalTool.LogView.LogInfor($"报警界面：报警界面隐藏完成",
$"RStorage area Alarm Form hide ", Color.Black);
                try
                {
                    FrmRepeatLoad.Instance.IsUpdateLoad = false;
                    GlobalTool.LogView.LogInfor($"FrmRepeatLoad.Instance.IsUpdateLoad = false",
$"FrmRepeatLoad.Instance.IsUpdateLoad = false", Color.Black);
                    FrmRepeatLoad.Instance.ShowDialog();
                    button3.Enabled = true;
                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor($"选择收纳区域时出现异常：{ex.ToString()}",
    $"An exception occurred when selecting a storage area:{ex.ToString()}", Color.Black);
                }

            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"操作收纳区回初始位置时出现异常: {ex.ToString()}", $"An exception occurred when operating the storage area back to the initial position: {ex.ToString()}",Color.Red);
            }
            finally
            {
                this.Show();
                button1.Enabled = true;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //FrmMain.Instance.btnStart.PerformClick();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;
            button1.Enabled = false;
            string ErrorMsg="";       
            button3.Enabled = true;
            button1.Enabled = true;
            WorkFlow.UnLoadStageY = -9999;
            WorkFlow.UnLoadStageX = -9999;
            this.Close();

        }
    }
}
