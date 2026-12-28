using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class 机台轴等待位置配置 : Form
    {
        public 机台轴等待位置配置(SystemConfiguration Obj=null)
        {
            InitializeComponent();
            Ini = Obj;
        }
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        public static SystemConfiguration Ini = null;
        private void 机台轴等待位置配置_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            UpdateIniToUI();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UpdateUIToIn();
            
        }
        private void UpdateIniToUI()
        {
            if (Ini == null)
                return;
            nud_BluePinZ_SafePos.Value = (decimal)Ini.BlueTape_ZSafePostition;
            nud_Carry_X1_SafePos.Value = (decimal)Ini.CarryX1SafePostition;
            nud_Carry_X2_SafePos.Value = (decimal)Ini.CarryX2SafePostition;
            nud_Carry_X3_SafePos.Value = (decimal)Ini.CarryX3SafePostition;
            nud_Carry_Z1_SafePos.Value = (decimal)Ini.CarryZ1SafePostition;
            nud_Carry_Z2_SafePos.Value = (decimal)Ini.CarryZ2SafePostition;
            nud_Carry_Z3_SafePos.Value = (decimal)Ini.CarryZ3SafePostition;
            nud_LeftPinZ_SafePos.Value = (decimal)Ini.LeftPinZSafePostition;
            nud_OCRZ_SafePos.Value = (decimal)Ini.OCRZSafePostition;
            nud_RightPinZ_SafePos.Value = (decimal)Ini.RightPinZSafePostition;
            
        }
        private void UpdateUIToIn()
        {
            if (Ini == null)
                return;
            Ini.BlueTape_ZSafePostition = (double)nud_BluePinZ_SafePos.Value;
            Ini.CarryX1SafePostition = (double)nud_Carry_X1_SafePos.Value;
            Ini.CarryX2SafePostition = (double)nud_Carry_X2_SafePos.Value;
            Ini.CarryX3SafePostition = (double)nud_Carry_X3_SafePos.Value;
            Ini.CarryZ1SafePostition = (double)nud_Carry_Z1_SafePos.Value;
            Ini.CarryZ2SafePostition = (double)nud_Carry_Z2_SafePos.Value;
            Ini.CarryZ3SafePostition = (double)nud_Carry_Z3_SafePos.Value;
            Ini.LeftPinZSafePostition = (double)nud_LeftPinZ_SafePos.Value;
            Ini.OCRZSafePostition = (double)nud_OCRZ_SafePos.Value;
            Ini.RightPinZSafePostition = (double)nud_RightPinZ_SafePos.Value;

        }
        private void button2_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Carry_X1, nud_Carry_X1_SafePos);
        }
        private void TeachCurrentPos(AxisNameType name, System.Windows.Forms.NumericUpDown nud)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(name), ref Pos);
            nud.Value = (decimal)Pos;
        }
        private bool JudgAxisOnSafePos()
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos);
            if (Math.Abs(Pos - Ini.CarryZ1SafePostition) > 0.1)
            {
                MyMessageBox.Show("Tool_A_Z不在安全位置");
                return false;
            }
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos);
            if (Math.Abs(Pos - Ini.CarryZ2SafePostition) > 0.1)
            {
                MyMessageBox.Show("Tool_B_Z不在安全位置");
                return false;
            }
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z ), ref Pos);
            if (Math.Abs(Pos - Ini.CarryZ3SafePostition) > 0.1)
            {
                MyMessageBox.Show("Tool_C_Z不在安全位置");
                return false;
            }
            return true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            if (JudgAxisOnSafePos() == false) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), Ini.CarryX3SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), Ini.CarryX2SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), Ini.CarryX1SafePostition);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), Ini.CarryZ1SafePostition);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            if (JudgAxisOnSafePos() == false) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), Ini.CarryX3SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), Ini.CarryX2SafePostition);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), Ini.CarryZ2SafePostition);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            if (JudgAxisOnSafePos() == false) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), Ini.CarryX3SafePostition);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), Ini.CarryZ3SafePostition);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), Ini.RightPinZSafePostition);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z ), Ini.LeftPinZSafePostition);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
            //GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_Z), Ini.BlueTape_ZSafePostition);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (GlobalTool.AxisContorl == null) return;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Tool_A_Z, nud_Carry_Z1_SafePos);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Carry_X2, nud_Carry_X2_SafePos);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Tool_B_Z, nud_Carry_Z2_SafePos);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Carry_X3, nud_Carry_X3_SafePos);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Tool_C_Z, nud_Carry_Z3_SafePos);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Pin_A_Z, nud_RightPinZ_SafePos);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            TeachCurrentPos(AxisNameType.Pin_B_Z, nud_LeftPinZ_SafePos);
        }

        private void button18_Click(object sender, EventArgs e)
        {
           // TeachCurrentPos(AxisNameType.BlueTape_Z, nud_BluePinZ_SafePos);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            手动操作.Instance.Show();
        }

        private void button20_Click(object sender, EventArgs e)
        {
           
        }
    }
}
