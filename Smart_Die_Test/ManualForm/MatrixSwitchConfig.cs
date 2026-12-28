using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class MatrixSwitchConfig : Form
    {
        public MatrixSwitchConfig()
        {
            InitializeComponent();
        }

        private static MatrixSwitchConfig _instance;
        public static MatrixSwitchConfig Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new MatrixSwitchConfig();
                return _instance;
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            button2.PerformClick();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.GreenYellow;
            btn.Enabled = false;
            try
            {
                DATAStation Dst = DATAStation.RightStage;
                if (btn.Text.Contains("右"))
                {
                    Dst = DATAStation.RightStage;
                }
                else if (btn.Text.Contains("左"))
                {
                    Dst = DATAStation.LeftStage;
                }

                if (btn.Text.Contains("初始化"))
                {
                    GlobalTool.MatSwitchInitial(Dst);
                }
                else if (btn.Text.Contains("Normal"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("RO1"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.RO1, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("RO2"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.RO2, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("TO1"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.TO1, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("TO2"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.TO2, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("FFH"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.FFH, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("FFV"))
                {
                    GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.FFV, GlobalTool.CurrentTestPlanParameter);
                }
                else if (btn.Text.Contains("Pulse"))
                {
                    if (GlobalTool.EquipSetting.SMUType == eSMUType.SMU2013C_3026P)
                    {
                        if (MyMessageBox.Show("是否关闭其他电源？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                        {
                            try
                            {
                                string LDDev = Dst == DATAStation.RightStage ? "Dev1" : "Dev4";
                                string EADev = Dst == DATAStation.RightStage ? "Dev7" : "Dev8";
                                string SOADev = Dst == DATAStation.RightStage ? "Dev9" : "Dev10";
                                IStelightSMU.ISMU Smu = Dst == DATAStation.RightStage ? GlobalTool.RightSMU : GlobalTool.LeftSMU;
                                Smu.SetOutputStatus(SOADev, 2);
                                Smu.SetOutputStatus(EADev, 2);
                                Smu.SetOutputStatus(LDDev, 2);
                            }
                            catch(Exception ex) { }
                         
                        }
                        GlobalTool.SendMatSwitchCommand(Dst, eMatrixTestType.Pulse, GlobalTool.CurrentTestPlanParameter);
                    }
                }

                switch (Dst)
                {
                    case DATAStation.RightStage:
                        if (GlobalTool.EquipSetting.IsRightMatSwitchEnable)
                        {
                            if (GlobalTool.RightMatSwitch != null && GlobalTool.RightMatSwitch.IsConnect)
                            {
                                GlobalTool.RightMatSwitch.IsCheckRight();
                                ucMatrixSwitch2.UpdateMatSWStatus(GlobalTool.RightMatSwitch.ReadSwitchDic);

                            }
                        }
                        break;
                    case DATAStation.LeftStage:
                        if (GlobalTool.EquipSetting.IsLeftMatSwitchEnable)
                        {
                            if (GlobalTool.LeftMatSwitch != null && GlobalTool.LeftMatSwitch.IsConnect)
                            {
                                GlobalTool.LeftMatSwitch.IsCheckRight();
                                ucMatrixSwitch1.UpdateMatSWStatus(GlobalTool.LeftMatSwitch.ReadSwitchDic);
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            btn.BackColor = Color.Transparent;
            btn.Enabled = true;
        }

        private void MatrixSwitchConfig_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.RightMatSwitch != null)
            {
                if (GlobalTool.RightMatSwitch.SwitchPort != null)
                {
                    GlobalTool.RightMatSwitch.SwitchPort.Close();
                    GlobalTool.RightMatSwitch.SwitchPort.Dispose();
                    GlobalTool.RightMatSwitch.SwitchPort = null;
                }
            }

            if (GlobalTool.LeftMatSwitch != null)
            {
                if (GlobalTool.LeftMatSwitch.SwitchPort != null)
                {
                    GlobalTool.LeftMatSwitch.SwitchPort.Close();
                    GlobalTool.LeftMatSwitch.SwitchPort.Dispose();
                    GlobalTool.LeftMatSwitch.SwitchPort = null;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalTool.EquipSetting.IsRightMatSwitchEnable)
                {
                    if (GlobalTool.RightMatSwitch != null && GlobalTool.RightMatSwitch.IsConnect)
                    {
                        GlobalTool.RightMatSwitch.IsCheckRight();

                        this.Invoke(new Action(() =>
                        {
                            ucMatrixSwitch2.UpdateMatSWStatus(GlobalTool.RightMatSwitch.ReadSwitchDic);
                        }));
                    }
                }
                if (GlobalTool.EquipSetting.IsLeftMatSwitchEnable)
                {
                    if (GlobalTool.LeftMatSwitch != null && GlobalTool.LeftMatSwitch.IsConnect)
                    {
                        GlobalTool.LeftMatSwitch.IsCheckRight();

                        this.Invoke(new Action(() =>
                        {
                            ucMatrixSwitch1.UpdateMatSWStatus(GlobalTool.LeftMatSwitch.ReadSwitchDic);
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }
    }
}
