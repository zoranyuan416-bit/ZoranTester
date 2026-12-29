using Aspose.Cells;
using Microsoft.Win32;
using NationalInstruments.Restricted;
using NetFwTypeLib;
using Oracle.ManagedDataAccess.Client;
using ProductionDatabase;
using Smart_Die_Test.AlgorithmOfflineTool;
using Smart_Die_Test.SubForm;
using STD_IFrameWork;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestPlanConfiguration;
using WeifenLuo.WinFormsUI.Docking;

namespace Smart_Die_Test
{
    public partial class Form1 : Form
    {

        [DllImport("user32")]//导入user32类库
        public static extern int SetParent(int children, int parent);
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        public void SetDoubleBufferd(Control mcontrol)
        {
            typeof(Control).InvokeMember("DoubleBuffered", BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, null, mcontrol, new object[] { true });
        }
        public Form1()
        {
            InitializeComponent();
        }
        private Thread WatchTECThread = null;
        private Thread WatchHLG2Thread = null;

        Pr3008 pr;


        public List<System.Windows.Forms.Timer> AsyncStopWatch = new List<System.Windows.Forms.Timer>();

        private void RunWatchAsyncThread()
        {
            // return;
            while (true)
            {
                System.Threading.Thread.Sleep(100);

                try
                {
                    double actulTemp2 = 0;
                    if (GlobalTool.Tcm1031.Keys.Contains(WorkStation.RightStageA) == true)
                    {
                        int SW = GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_SW_Query();
                        double tmp = GlobalTool.Tcm1031[WorkStation.RightStageA].Temp_Actual_Query();
                        double TargetValue = tmp;
                        if (GlobalTool.Tcm1031[WorkStation.RightStageA].TargetValue > 0)
                        {
                            TargetValue = GlobalTool.Tcm1031[WorkStation.RightStageA].TargetValue;
                        }

                        actulTemp2 = tmp - GlobalTool.Offset(TargetValue, WorkStation.RightStageA);
                        ChangeLb(FrmMain.Instance.textBox2, string.Format("{0}", new object[] { actulTemp2.ToString("0.000"), GlobalTool.HighTestATime }), Color.Black);
                        GlobalTool.TcmTempture[WorkStation.RightStageA] = actulTemp2;
                        try
                        {
                            if (Math.Abs(actulTemp2 - (double)FrmMain.Instance.numericUpDown4.Value) > GlobalTool.EquipSetting.TECRange && SW != 0)
                            {
                                if (GlobalTool.EquipSetting.IsWatchTec)
                                {
                                    //STD_IFrameWork.cFrameWork.SetTitleInfo("Tec Controller abnormal！", STD_IFrameWork.eTitleType.AlrmError);
                                    //WorkFlow.ActionTriggerPause("右平台A Tec温度异常！", "Abnormal temperature of Tec on platform A on the right");
                                }
                            }
                        }
                        catch
                        { }

                        if (actulTemp2 != 111)
                        {
                            FrmMain.Instance.label59.Text = SW != 0 ? "On" : "Off";
                            FrmMain.Instance.label59.BackColor = SW == 0 ? Color.Red : Color.Green;
                        }
                        else
                        {
                            FrmMain.Instance.label59.Text = "Off";
                            FrmMain.Instance.label59.BackColor = Color.Red;
                        }

                        // button2.Text = SW == 0 ? "On" : "Off";
                        string errorcode = GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_Err_Query().ToString();
                        try
                        {
                            if (errorcode.Trim() != "255")
                            {
                                if (GlobalTool.EquipSetting.IsWatchTec)
                                {
                                    STD_IFrameWork.cFrameWork.SetTitleInfo("Tec Controller abnormal！", STD_IFrameWork.eTitleType.AlrmError);

                                    WorkFlow.ActionTriggerPause("右平台A Tec Controller 异常！", "RightStageA TEC Controller error");
                                }
                            }
                        }
                        catch
                        { }
                    }
                    else
                    {
                        ChangeLb(FrmMain.Instance.textBox2, string.Format("{0} ", new object[] { "NG" }), Color.Red);
                    }


                    if (GlobalTool.Tcm1031.Keys.Contains(WorkStation.LeftStageA) == true)
                    {
                        int SW = GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_SW_Query();
                        double tmp = GlobalTool.Tcm1031[WorkStation.LeftStageA].Temp_Actual_Query();

                        double TargetValue = tmp;
                        if (GlobalTool.Tcm1031[WorkStation.LeftStageA].TargetValue > 0)
                        {
                            TargetValue = GlobalTool.Tcm1031[WorkStation.LeftStageA].TargetValue;
                        }

                        actulTemp2 = tmp - GlobalTool.Offset(TargetValue, WorkStation.LeftStageA);

                        GlobalTool.TcmTempture[WorkStation.LeftStageA] = actulTemp2;
                        ChangeLb(FrmMain.Instance.textBox4, string.Format("{0}", new object[] { actulTemp2.ToString("0.000"), GlobalTool.LowTestATime }), Color.Black);
                        try
                        {
                            if (Math.Abs(actulTemp2 - (double)FrmMain.Instance.numericUpDown6.Value) > GlobalTool.EquipSetting.TECRange && SW != 0)
                            {
                                if (GlobalTool.EquipSetting.IsWatchTec)
                                {
                                    //STD_IFrameWork.cFrameWork.SetTitleInfo("Tec Controller abnormal！", STD_IFrameWork.eTitleType.AlrmError);
                                    //WorkFlow.ActionTriggerPause("左平台A Tec温度异常！", "LeftStageA TEC temperature is out of range");
                                }
                            }
                        }
                        catch
                        { }

                        if (actulTemp2 != 111)
                        {
                            FrmMain.Instance.label63.Text = SW != 0 ? "On" : "Off";
                            FrmMain.Instance.label63.BackColor = SW == 0 ? Color.Red : Color.Green;
                        }
                        else
                        {
                            FrmMain.Instance.label63.Text = "Off";
                            FrmMain.Instance.label63.BackColor = Color.Red;
                        }
                        string errorcode = GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_Err_Query().ToString();

                        if (errorcode.Trim() != "255")
                        {
                            if (GlobalTool.EquipSetting.IsWatchTec)
                            {
                                STD_IFrameWork.cFrameWork.SetTitleInfo("Tec Controller abnormal！", STD_IFrameWork.eTitleType.AlrmError);
                                WorkFlow.ActionTriggerPause("左平台A Tec Controller 异常！", "LeftStageA TEC Controller error");
                            }
                        }
                    }
                    else
                    {
                        ChangeLb(FrmMain.Instance.textBox4, string.Format("{0}", new object[] { "NG" }), Color.Red);
                    }

                    if (GlobalTool.Tcm1031.Keys.Contains(WorkStation.基准A) == true)
                    {
                        double tmp = GlobalTool.Tcm1031[WorkStation.基准A].Temp_Actual_Query();
                        double TargetValue = tmp;
                        if (GlobalTool.Tcm1031[WorkStation.基准A].TargetValue > 0)
                        {
                            TargetValue = GlobalTool.Tcm1031[WorkStation.基准A].TargetValue;
                        }
                        actulTemp2 = tmp - GlobalTool.Offset(TargetValue, WorkStation.基准A);
                        GlobalTool.TcmTempture[WorkStation.基准A] = actulTemp2;
                        ChangeLb(FrmMain.Instance.textBox6, string.Format("{0}", new object[] { actulTemp2.ToString("0.000"), GlobalTool.LowTestBTime }), Color.Black);
                        int SW = GlobalTool.Tcm1031[WorkStation.基准A].TCM_SW_Query();
                        if (actulTemp2 != 111)
                        {
                            FrmMain.Instance.label1.Text = SW != 0 ? "On" : "Off";
                            FrmMain.Instance.label1.BackColor = SW == 0 ? Color.Red : Color.Green;
                        }
                        else
                        {
                            FrmMain.Instance.label1.Text = "Off";
                            FrmMain.Instance.label1.BackColor = Color.Red;
                        }

                    }
                    else
                    {
                        ChangeLb(FrmMain.Instance.textBox6, string.Format("{0} ", new object[] { "NG" }), Color.Red);
                    }
                    if (GlobalTool.Tcm1031.Keys.Contains(WorkStation.基准B) == true)
                    {
                        double tmp = GlobalTool.Tcm1031[WorkStation.基准B].Temp_Actual_Query();
                        double TargetValue = tmp;
                        if (GlobalTool.Tcm1031[WorkStation.基准B].TargetValue > 0)
                        {
                            TargetValue = GlobalTool.Tcm1031[WorkStation.基准B].TargetValue;
                        }
                        actulTemp2 = tmp - GlobalTool.Offset(TargetValue, WorkStation.基准B);
                        GlobalTool.TcmTempture[WorkStation.基准B] = actulTemp2;
                        ChangeLb(FrmMain.Instance.textBox7, string.Format("{0}", new object[] { actulTemp2.ToString("0.000"), GlobalTool.LowTestBTime }), Color.Black);
                        int SW = GlobalTool.Tcm1031[WorkStation.基准B].TCM_SW_Query();
                        if (actulTemp2 != 111)
                        {
                            FrmMain.Instance.label75.Text = SW != 0 ? "On" : "Off";
                            FrmMain.Instance.label75.BackColor = SW == 0 ? Color.Red : Color.Green;
                        }
                        else
                        {
                            FrmMain.Instance.label75.Text = "Off";
                            FrmMain.Instance.label75.BackColor = Color.Red;
                        }

                    }
                    else
                    {
                        ChangeLb(FrmMain.Instance.textBox7, string.Format("{0} ", new object[] { "NG" }), Color.Red);
                    }
                    if (GlobalTool.EquipSetting.IsEnablePr3008)
                    {
                        if (pr == null) pr = new Pr3008();
                        if (pr.sp.IsOpen == false)
                        {
                            pr.InitialHumTepPort(GlobalTool.EquipSetting.Pr3008Port);

                        }
                        double TempValue = 0;
                        double HumiValue = 0;
                        pr.ReadRs485Value(GlobalTool.EquipSetting.Pr3008MoudBusAdress, ref TempValue, ref HumiValue);
                        GlobalTool._HumiValue = HumiValue;
                        GlobalTool._TempValue = TempValue;
                    }
                    try
                    {
                        if (DriverExists(GlobalTool.SysIni.WatchDiskName1 + ":\\"))
                        {
                            if (GetHardDiskFreeSpace(GlobalTool.SysIni.WatchDiskName1) < GlobalTool.SysIni.Disk1MinSpace)
                            {
                                STD_IFrameWork.cFrameWork.SetTitleInfo(GlobalTool.SysIni.WatchDiskName1 + (Properties.Settings.Default.DefaultLanguage == "" ? "盘剩余容量过小，请联系对应工程师处理！": " The remaining capacity is too small, please contact the corresponding engineer for handling"), STD_IFrameWork.eTitleType.AlrmError);
                                WorkFlow.ActionTriggerPause(
                                    GlobalTool.SysIni.WatchDiskName1 + "剩余容量过小，请联系对应工程师处理！",
                                   GlobalTool.SysIni.WatchDiskName1 + " drive is running out of space") ;
                            }
                        }
                        if (DriverExists(GlobalTool.SysIni.WatchDiskName2 + ":\\"))
                        {
                            if (GetHardDiskFreeSpace(GlobalTool.SysIni.WatchDiskName2) < GlobalTool.SysIni.Disk2MinSpace)
                            {
                                STD_IFrameWork.cFrameWork.SetTitleInfo(GlobalTool.SysIni.WatchDiskName2 + (Properties.Settings.Default.DefaultLanguage == "" ? "盘剩余容量过小，请联系对应工程师处理！" : " The remaining capacity is too small, please contact the corresponding engineer for handling"), STD_IFrameWork.eTitleType.AlrmError);
                                WorkFlow.ActionTriggerPause(
                                    GlobalTool.SysIni.WatchDiskName2 + "剩余容量过小，请联系对应工程师处理！",
                                     GlobalTool.SysIni.WatchDiskName2 + " drive is running out of space");
                            }
                        }
                        if (DriverExists(GlobalTool.SysIni.WatchDiskName3 + ":\\"))
                        {
                            if (GetHardDiskFreeSpace(GlobalTool.SysIni.WatchDiskName3) < GlobalTool.SysIni.Disk3MinSpace)
                            {
                                STD_IFrameWork.cFrameWork.SetTitleInfo(GlobalTool.SysIni.WatchDiskName3 + (Properties.Settings.Default.DefaultLanguage == "" ? "盘剩余容量过小，请联系对应工程师处理！" : " The remaining capacity is too small, please contact the corresponding engineer for handling"), STD_IFrameWork.eTitleType.AlrmError);
                                WorkFlow.ActionTriggerPause(GlobalTool.SysIni.WatchDiskName3 + "剩余容量过小，请联系对应工程师处理！",
                                       GlobalTool.SysIni.WatchDiskName3 + " drive is running out of space");
                            }
                        }
                    }
                    catch
                    { }
                }
                catch
                { }
            }

        }
        private void RunWatchHLG2SensorAsyncThread()
        {
            // return;
            while (true)
            {
                try
                {

                    System.Threading.Thread.Sleep(100);

                    if (GlobalTool.EquipSetting.HLG_LoadSensor.Enable)
                    {
                        double RealHigh = GlobalTool.EquipSetting.HLG_LoadSensor.MeasureHigh();                       
                    }
                    if (GlobalTool.EquipSetting.HLG_UnloadSensor.Enable)
                    {
                        double RealHigh = GlobalTool.EquipSetting.HLG_UnloadSensor.MeasureHigh();
                    }

                }
                catch
                { }
            }

        }

        public bool DriverExists(string DriverName)
        {
            return System.IO.Directory.GetLogicalDrives().Contains(DriverName);
        }
        public long GetHardDiskFreeSpace(string str_HardDiskName)
        {
            long freeSpace = new long();
            str_HardDiskName = str_HardDiskName + ":\\";
            System.IO.DriveInfo[] drives = System.IO.DriveInfo.GetDrives();
            foreach (System.IO.DriveInfo drive in drives)
            {
                if (drive.Name == str_HardDiskName)
                {
                    freeSpace = drive.TotalFreeSpace / (1024 * 1024 * 1024);
                }
            }
            return freeSpace;
        }
        public void SetMachineStatus()
        {
            CurrentRunStatuslb.Text = GlobalTool.RunStatus.ToString();
            switch (GlobalTool.RunStatus)
            {
                case MachineRunStatu.Homing:
                    {
                        CurrentRunStatuslb.Text = GlobalTool.RunStatus.ToString();
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Red, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Yellow, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Green, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        CurrentRunStatuslb.BackColor = Color.Yellow;
                        try
                        {
                            trm.Enabled = false;
                            GlobalTool.IsAlarmUsed = true;

                        }
                        catch
                        { }
                        break;
                    }
                case MachineRunStatu.Pause:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Red, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Yellow, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Green, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        CurrentRunStatuslb.BackColor = Color.Yellow;
                        try
                        {
                            trm.Enabled = false;
                            GlobalTool.IsAlarmUsed = true;
                        }
                        catch
                        { }

                        break;
                    }
                case MachineRunStatu.Stop:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Red, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Yellow, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Green, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        CurrentRunStatuslb.BackColor = Color.Red;
                        try
                        {
                            trm.Enabled = false;
                            GlobalTool.IsAlarmUsed = true;
                        }
                        catch
                        { }

                        break;
                    }
                case MachineRunStatu.Running:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Red, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Green, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Yellow, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        CurrentRunStatuslb.BackColor = Color.Green;

                        try
                        {
                            trm.Enabled = false;
                            GlobalTool.IsAlarmUsed = true;
                        }
                        catch
                        { }
                        break;
                    }
                case MachineRunStatu.Alarm:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Red, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Yellow, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Green, false);
                        CurrentRunStatuslb.BackColor = Color.Red;

                        try
                        {
                            if (trm.Enabled == false)
                                AlramStartTime = DateTime.Now;
                            trm.Enabled = true;
                        }
                        catch
                        { }
                        break;
                    }
                case MachineRunStatu.WaitRun:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Red, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Yellow, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Green, true);
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        CurrentRunStatuslb.BackColor = Color.Yellow;
                        try
                        {
                            trm.Enabled = false;
                            GlobalTool.IsAlarmUsed = true;
                        }
                        catch
                        { }
                        break;
                    }
            }
        }
        private void UpdateUISheetRankInfor()
        {
            List<cSingleAreaRankSetting> tmp = FrmStorage.Instance.sheetRank1.GetParmeter();
            for (int j = 0; j < tmp.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp[j].AreaName)
                    {
                        tmp[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank1.SetParmeter(tmp);

            List<cSingleAreaRankSetting> tmp1 = FrmStorage.Instance.sheetRank2.GetParmeter();
            for (int j = 0; j < tmp1.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp1[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp1[j].AreaName)
                    {
                        tmp1[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank2.SetParmeter(tmp1);

            List<cSingleAreaRankSetting> tmp2 = FrmStorage.Instance.sheetRank3.GetParmeter();
            for (int j = 0; j < tmp2.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp2[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp2[j].AreaName)
                    {
                        tmp2[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank3.SetParmeter(tmp2);



            List<cSingleAreaRankSetting> tmp3 = FrmStorage.Instance.sheetRank4.GetParmeter();
            for (int j = 0; j < tmp3.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp3[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp3[j].AreaName)
                    {
                        tmp3[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank4.SetParmeter(tmp3);



            tmp3.Clear();
            tmp3 = FrmStorage.Instance.sheetRank5.GetParmeter();
            for (int j = 0; j < tmp3.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp3[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp3[j].AreaName)
                    {
                        tmp3[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank5.SetParmeter(tmp3);
        }

        public void FirewallOperateByObject(bool isOpenDomain = true, bool isOpenPublicState = true, bool isOpenStandard = true)
        {
            try
            {
                INetFwPolicy2 firewallPolicy = (INetFwPolicy2)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));
                // 启用<高级安全Windows防火墙> - 专有配置文件的防火墙
                firewallPolicy.set_FirewallEnabled(NET_FW_PROFILE_TYPE2_.NET_FW_PROFILE2_PRIVATE, isOpenStandard);
                // 启用<高级安全Windows防火墙> - 公用配置文件的防火墙
                firewallPolicy.set_FirewallEnabled(NET_FW_PROFILE_TYPE2_.NET_FW_PROFILE2_PUBLIC, isOpenPublicState);
                // 启用<高级安全Windows防火墙> - 域配置文件的防火墙
                firewallPolicy.set_FirewallEnabled(NET_FW_PROFILE_TYPE2_.NET_FW_PROFILE2_DOMAIN, isOpenDomain);
            }
            catch (Exception e)
            {
                GlobalTool.LogView.LogInfor("防火墙修改出错：" + e.Message, "Firewall modification error：" + e.Message, Color.Red);
            }

            try
            {
                var localmachine = Registry.LocalMachine;
                var windefer = localmachine.OpenSubKey("SYSTEM").OpenSubKey("CurrentControlSet").OpenSubKey("Services").OpenSubKey("SecurityHealthService", true);
                GlobalTool.LogView.LogInfor("启动关闭Windows Defender", "Close Windows Defender", Color.Black);
                windefer?.SetValue("start", 4);
            }
            catch (Exception ed)
            {
                GlobalTool.LogView.LogInfor("启动关闭Windows Defender 需要权限支持" + ed.Message, "Close Windows Defender Required Permission " + ed.Message, Color.Red);
            }

        }



        private System.Windows.Forms.Timer trm = new System.Windows.Forms.Timer();
        private DeserializeDockContent m_deserializeDockContent;
        private IDockContent GetContentFromPersistString(string persistString)
        {
            if (persistString == typeof(FrmMsg).ToString())
                return FrmMsg.Instance;
            if (persistString == typeof(FrmMain).ToString())
                return FrmMain.Instance;
            if (persistString == typeof(FrmProduct).ToString())
                return FrmProduct.Instance;
            else if (persistString == typeof(FrmStorage).ToString())
                return FrmStorage.Instance;
            else if (persistString == typeof(FrmMonitor).ToString())
                return FrmMonitor.Instance;
            else if (persistString == typeof(FrmCapacityInfor).ToString())
                return FrmCapacityInfor.Instance;
            else if (persistString == typeof(FrmFixtureInfo).ToString())
                return FrmFixtureInfo.Instance;            
            else
            {
                return null;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            Control.CheckForIllegalCrossThreadCalls = false;
            GlobalTool.LogView = FrmMsg.Instance.ucLog1;
            GlobalTool.FrmdockPanel = dockPanel1;
            trm.Interval = 1000;
            trm.Tick += trm_Tick;
            trm.Enabled = false;
            m_deserializeDockContent = new DeserializeDockContent(GetContentFromPersistString);
            if (File.Exists(Application.StartupPath + "\\LayOut.maincongfig") == false)
            {
                FrmMsg.Instance.Show(this.dockPanel1, DockState.DockBottom);
                FrmMain.Instance.Show(this.dockPanel1, DockState.Document);
                FrmCapacityInfor.Instance.Show(this.dockPanel1, DockState.Document);
                FrmMonitor.Instance.Show(this.dockPanel1, DockState.Document);
                FrmFixtureInfo.Instance.Show(this.dockPanel1, DockState.Document);
               
            }
            else
            {
                dockPanel1.LoadFromXml(Application.StartupPath + "\\LayOut.maincongfig", m_deserializeDockContent);              
            }

            //dockPanel1.AllowDrop = false;
            //dockPanel1.AllowEndUserNestedDocking = false;
            //dockPanel1.AllowEndUserDocking = false;
            GlobalTool.SheetLiveInfor.Add(SheetName.Sheet1, FrmStorage.Instance.sheetRank1);
            GlobalTool.SheetLiveInfor.Add(SheetName.Sheet2, FrmStorage.Instance.sheetRank2);
            GlobalTool.SheetLiveInfor.Add(SheetName.Sheet3, FrmStorage.Instance.sheetRank3);
            GlobalTool.SheetLiveInfor.Add(SheetName.Sheet4, FrmStorage.Instance.sheetRank4);
            GlobalTool.SheetLiveInfor.Add(SheetName.GLPAK, FrmStorage.Instance.sheetRank5);


            var screens = Screen.AllScreens;
            if (Screen.AllScreens.Length >= 2)
            {
                for (int i = 0; i < Screen.AllScreens.Length; i++)
                {
                    if (screens[i].Primary == true)
                    {
                        STD_IFrameWork.cFrameWork.SetFramworkRect = new Rectangle(screens[i].Bounds.Left, screens[i].Bounds.Top, screens[i].Bounds.Width - 10, screens[i].Bounds.Height - 40);
                    }
                }
            }
            else
            {
                STD_IFrameWork.cFrameWork.SetFramworkRect = new Rectangle(0, 0, this.Width, this.Height + 40);
            }
            STD_IFrameWork.cFrameWork.CreateIntarnce(this);

            GlobalTool.AlramAyasizeTree =FrmMsg.Instance. listView1;
            GlobalTool.InitialAll();
            FrmStorage.Instance.sheetRank1.UpdateUI();
            FrmStorage.Instance.sheetRank2.UpdateUI();
            FrmStorage.Instance.sheetRank3.UpdateUI();
            FrmStorage.Instance.sheetRank4.UpdateUI();

            if (GlobalTool.SysIni.IsInstallGelPak == false)
                FrmStorage.Instance.sheetRank5.Visible = false;
            timer1.Start();          
            WorkFlow.TriggerPause += FrmMain.Instance.WorkFlow_TriggerPause;
            WorkFlow.CounterChange += WorkFlow_CounterChange;
            手动操作.SheetChange += UpDateSheetRank;
            单元操作.SheetChange += UpDateSheetRank;
            FrmMsg.Instance.ucLog1.AlarmMsg += ucLog1_AlarmMsg;
            GlobalTool.LoadColNumValue = FrmMain.Instance.numericUpDown2;
            GlobalTool.LoadRowNumValue = FrmMain.Instance.numericUpDown1;
            Screen[] sc = Screen.AllScreens;
            for (int i = 0; i < Screen.AllScreens.Length; i++)
            {
                if (sc[i].Primary == false)
                {
                    FrmDataShow.Instance.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                }
            }
            WorkFlow.ChipContiunsNo = FrmMain.Instance.numericUpDown3;
            FrmDataShow.Instance.Show();
            FrmDataShow.Instance.UpdateLayOut("");
            for (int i = 0; i < 8; i++)
            {
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), "Sheet1_区域" + (i + 1).ToString())] = FrmStorage.Instance.sheetRank1.GetAreaStatus((eAreaNameType)Enum.Parse(typeof(eAreaNameType), "区域" + (i + 1).ToString()));
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), "Sheet2_区域" + (i + 1).ToString())] = FrmStorage.Instance.sheetRank2.GetAreaStatus((eAreaNameType)Enum.Parse(typeof(eAreaNameType), "区域" + (i + 1).ToString()));
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), "Sheet3_区域" + (i + 1).ToString())] = FrmStorage.Instance.sheetRank3.GetAreaStatus((eAreaNameType)Enum.Parse(typeof(eAreaNameType), "区域" + (i + 1).ToString()));
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), "Sheet4_区域" + (i + 1).ToString())] = FrmStorage.Instance.sheetRank4.GetAreaStatus((eAreaNameType)Enum.Parse(typeof(eAreaNameType), "区域" + (i + 1).ToString()));
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), "GLPAK_区域" + (i + 1).ToString())] = FrmStorage.Instance.sheetRank5.GetAreaStatus((eAreaNameType)Enum.Parse(typeof(eAreaNameType), "区域" + (i + 1).ToString()));
            }
            FrmMain.Instance.label2.Focus();
            FrmFixtureInfo.Instance.InitialFixTureInfor();

            if (GlobalTool.IsOffLine)
            {
                WorkFlow.IsHomeDown = true;
            }
            else
            {
                if (MyMessageBox.Show("设备是否需要复位,需要复位请点击OK", "Tip", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    WorkFlow.AllReset();
                }
            }

            FirewallOperateByObject(false, false, false);
            if (GlobalTool.EquipSetting.IsUsePunp)
            {
                label35.Visible = true;
                label36.Visible = true;
                label36.Text = GlobalTool.ReadAdc().ToString("0.0");
            }
            WatchTECThread = new Thread(() => { RunWatchAsyncThread(); });
            WatchTECThread.IsBackground = true;
            WatchHLG2Thread = new Thread(() => { RunWatchHLG2SensorAsyncThread(); });
            WatchHLG2Thread.IsBackground = true;
            if (!GlobalTool.IsOffLine)
            {
                WatchTECThread.Start();
                WatchHLG2Thread.Start();
            }
            try
            {
                FrmMonitor.Instance.nud_ToolACount.DecimalPlaces = GlobalTool.SysIni.Tool1SettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_BluePinCount.DecimalPlaces = GlobalTool.SysIni.BluePinSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_ToolBCount.DecimalPlaces = GlobalTool.SysIni.Tool2SettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_ToolCCount.DecimalPlaces = GlobalTool.SysIni.Tool3SettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_PinACount.DecimalPlaces = GlobalTool.SysIni.PinASettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_PinBCount.DecimalPlaces = GlobalTool.SysIni.PinBSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_RRCount.DecimalPlaces = GlobalTool.SysIni.RightRotationSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_LRCount.DecimalPlaces = GlobalTool.SysIni.LeftRotationSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_StageUseCount.DecimalPlaces = GlobalTool.SysIni.StageSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_ToolACount.Value = GlobalTool.SysIni.Tool1SettingUseCount ? (decimal)GlobalTool.SysIni.Tool1SettingCount : (decimal)GlobalTool.SysIni.Tool1SettingInterVal;
                FrmMonitor.Instance.nud_BluePinCount.Value = GlobalTool.SysIni.BluePinSettingUseCount ? (decimal)GlobalTool.SysIni.BluePinSettingCount : (decimal)GlobalTool.SysIni.BluePinSettingInterVal;
                FrmMonitor.Instance.nud_ToolBCount.Value = GlobalTool.SysIni.Tool2SettingUseCount ? (decimal)GlobalTool.SysIni.Tool2SettingCount : (decimal)GlobalTool.SysIni.Tool2SettingInterVal;
                FrmMonitor.Instance.nud_ToolCCount.Value = GlobalTool.SysIni.Tool3SettingUseCount ? (decimal)GlobalTool.SysIni.Tool3SettingCount : (decimal)GlobalTool.SysIni.Tool3SettingInterVal;
                FrmMonitor.Instance.nud_PinACount.Value = GlobalTool.SysIni.PinASettingUseCount ? (decimal)GlobalTool.SysIni.PinASettingCount : (decimal)GlobalTool.SysIni.PinASettingInterVal;
                FrmMonitor.Instance.nud_PinBCount.Value = GlobalTool.SysIni.PinBSettingUseCount ? (decimal)GlobalTool.SysIni.PinBSettingCount : (decimal)GlobalTool.SysIni.PinBSettingInterVal;
                FrmMonitor.Instance.nud_RRCount.Value = GlobalTool.SysIni.RightRotationSettingUseCount ? (decimal)GlobalTool.SysIni.RightRotationSettingCount : (decimal)GlobalTool.SysIni.RightRotationSettingInterVal;
                FrmMonitor.Instance.nud_LRCount.Value = GlobalTool.SysIni.LeftRotationSettingUseCount ? (decimal)GlobalTool.SysIni.LeftRotationSettingCount : (decimal)GlobalTool.SysIni.LeftRotationSettingInterVal;
                FrmMonitor.Instance.nud_StageUseCount.Value = GlobalTool.SysIni.StageSettingUseCount ? (decimal)GlobalTool.SysIni.StageUseCount : (decimal)GlobalTool.SysIni.StageUseInterVal;
                FrmMonitor.Instance.nud_LoadScrewCount.Value = GlobalTool.SysIni.LoadScrewSettingUseCount ? (decimal)GlobalTool.SysIni.LoadScrewUseCount : (decimal)GlobalTool.SysIni.LoadScrewUseInterVal;
                FrmMonitor.Instance.nud_UnLoadScrewCount.Value = GlobalTool.SysIni.UnLoadScrewSettingUseCount ? (decimal)GlobalTool.SysIni.UnLoadScrewUseCount : (decimal)GlobalTool.SysIni.UnLoadScrewUseInterVal;
                FrmMonitor.Instance.nud_LoadScrewCount.DecimalPlaces = GlobalTool.SysIni.LoadScrewSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_UnLoadScrewCount.DecimalPlaces = GlobalTool.SysIni.UnLoadScrewSettingUseCount ? 0 : 2;
                FrmMonitor.Instance.nud_ToolACurrentCount.Value = (decimal)GlobalTool.HardWareCount.Tool1CurrentCount;
                FrmMonitor.Instance.nud_BluePinCurrentCount.Value = (decimal)GlobalTool.HardWareCount.BluePinCurrentCount;
                FrmMonitor.Instance.nud_ToolBCurrentCount.Value = (decimal)GlobalTool.HardWareCount.Tool2CurrentCount;
                FrmMonitor.Instance.nud_ToolCCurrentCount.Value = (decimal)GlobalTool.HardWareCount.Tool3CurrentCount;
                FrmMonitor.Instance.nud_PinACurrentCount.Value = (decimal)GlobalTool.HardWareCount.PinACurrentCount;
                FrmMonitor.Instance.nud_PinBCurrentCount.Value = (decimal)GlobalTool.HardWareCount.PinBCurrentCount;
                FrmMonitor.Instance.nud_RRCurrentCount.Value = (decimal)GlobalTool.HardWareCount.RightRotationCurrentCount;
                FrmMonitor.Instance.nud_LRCurrentCount.Value = (decimal)GlobalTool.HardWareCount.LeftRotationCurrentCount;
                FrmMonitor.Instance.  numericUpDown9.Value = (decimal)GlobalTool.HardWareCount.StageCount;
                FrmMonitor.Instance.nud_LoadScrewCurrentCount.Value = (decimal)GlobalTool.HardWareCount.LoadSrewCount;
                FrmMonitor.Instance.nud_UnLoadScrewCurrentCount.Value = (decimal)GlobalTool.HardWareCount.UnLoadSrewCount;
                ConverDateFormat(GlobalTool.HardWareCount.Tool1CurrentCount, FrmMonitor.Instance.lbTool1Time);
                ConverDateFormat(GlobalTool.HardWareCount.BluePinCurrentCount, FrmMonitor.Instance.lbBlueTime);
                ConverDateFormat(GlobalTool.HardWareCount.Tool2CurrentCount, FrmMonitor.Instance.lbTool2Time);
                ConverDateFormat(GlobalTool.HardWareCount.Tool3CurrentCount, FrmMonitor.Instance.lbTool3Time);
                ConverDateFormat(GlobalTool.HardWareCount.PinACurrentCount, FrmMonitor.Instance.lbPinATime);
                ConverDateFormat(GlobalTool.HardWareCount.PinBCurrentCount, FrmMonitor.Instance.lbPinBTime);
                ConverDateFormat(GlobalTool.HardWareCount.RightRotationCurrentCount, FrmMonitor.Instance.lbRRTime);
                ConverDateFormat(GlobalTool.HardWareCount.LeftRotationCurrentCount, FrmMonitor.Instance.lbLRTime);
                ConverDateFormat(GlobalTool.HardWareCount.StageCount, FrmMonitor.Instance.lbStageTime);
                FrmMonitor.Instance.nud_ToolACurrentCount.Visible = GlobalTool.SysIni.Tool1SettingUseCount;
                FrmMonitor.Instance.nud_ToolBCurrentCount.Visible = GlobalTool.SysIni.Tool2SettingUseCount;
                FrmMonitor.Instance.nud_ToolCCurrentCount.Visible = GlobalTool.SysIni.Tool3SettingUseCount;
                //FrmMonitor.Instance.nud_BluePinCurrentCount.Visible = GlobalTool.SysIni.BluePinSettingUseCount;
                FrmMonitor.Instance.nud_LRCurrentCount.Visible = GlobalTool.SysIni.LeftRotationSettingUseCount;
                FrmMonitor.Instance.nud_RRCurrentCount.Visible = GlobalTool.SysIni.RightRotationSettingUseCount;
                FrmMonitor.Instance.nud_PinACurrentCount.Visible = GlobalTool.SysIni.PinASettingUseCount;
                FrmMonitor.Instance.nud_PinBCurrentCount.Visible = GlobalTool.SysIni.PinBSettingUseCount;
                //FrmMonitor.Instance.numericUpDown9.Visible = GlobalTool.SysIni.StageSettingUseCount;
                FrmMonitor.Instance.lbTool1Time.Visible = !GlobalTool.SysIni.Tool1SettingUseCount;
                FrmMonitor.Instance.lbTool2Time.Visible = !GlobalTool.SysIni.Tool2SettingUseCount;
                FrmMonitor.Instance.lbTool3Time.Visible = !GlobalTool.SysIni.Tool3SettingUseCount;
                FrmMonitor.Instance.lbBlueTime.Visible = !GlobalTool.SysIni.BluePinSettingUseCount;
                FrmMonitor.Instance.lbLRTime.Visible = !GlobalTool.SysIni.LeftRotationSettingUseCount;
                FrmMonitor.Instance.lbRRTime.Visible = !GlobalTool.SysIni.RightRotationSettingUseCount;
                FrmMonitor.Instance.lbPinATime.Visible = !GlobalTool.SysIni.PinASettingUseCount;
                FrmMonitor.Instance.lbPinBTime.Visible = !GlobalTool.SysIni.PinBSettingUseCount;
                FrmMonitor.Instance.lbStageTime.Visible = !GlobalTool.SysIni.StageSettingUseCount;
                FrmMonitor.Instance.nud_LoadScrewCount.Visible = GlobalTool.SysIni.LoadScrewSettingUseCount;
                FrmMonitor.Instance.nud_UnLoadScrewCount.Visible = GlobalTool.SysIni.UnLoadScrewSettingUseCount;
                FrmMonitor.Instance.lbLoadScrewTime.Visible = !GlobalTool.SysIni.LoadScrewSettingUseCount;
                FrmMonitor.Instance.lbUnLoadScrewTime.Visible = !GlobalTool.SysIni.UnLoadScrewSettingUseCount;
                FrmMonitor.Instance.nudRCleanCount.Value = (int)GlobalTool.SysIni.AutoCleanMaxCountR;
                FrmMonitor.Instance.nudLCleanCount.Value = (int)GlobalTool.SysIni.AutoCleanMaxCountL;
            }
            catch
            { }
            try
            {
                GlobalTool.HardWareCountUI.Add("ToolA", FrmMonitor.Instance.nud_ToolACurrentCount);
                GlobalTool.HardWareCountUI.Add("BluePin", FrmMonitor.Instance.nud_BluePinCurrentCount);
                GlobalTool.HardWareCountUI.Add("ToolB", FrmMonitor.Instance.nud_ToolBCurrentCount);
                GlobalTool.HardWareCountUI.Add("ToolC", FrmMonitor.Instance.nud_ToolCCurrentCount);
                GlobalTool.HardWareCountUI.Add("PinA", FrmMonitor.Instance.nud_PinACurrentCount);
                GlobalTool.HardWareCountUI.Add("PinB", FrmMonitor.Instance.nud_PinBCurrentCount);
                GlobalTool.HardWareCountUI.Add("RR", FrmMonitor.Instance.nud_RRCurrentCount);
                GlobalTool.HardWareCountUI.Add("LR", FrmMonitor.Instance.nud_LRCurrentCount);
                GlobalTool.HardWareCountUI.Add("Stage", FrmMonitor.Instance.numericUpDown9);
                GlobalTool.HardWareCountUI.Add("RClean", FrmMonitor.Instance.nudRCleanCurCount);
                GlobalTool.HardWareCountUI.Add("LClean", FrmMonitor.Instance.nudLCleanCurCount);
                GlobalTool.HardWareCountUI.Add("LoadSrewCount", FrmMonitor.Instance.nud_LoadScrewCurrentCount);
                GlobalTool.HardWareCountUI.Add("UnLoadSrewCount", FrmMonitor.Instance.nud_UnLoadScrewCurrentCount);
                GlobalTool.HardWareCount.PropertyChanged += HardWareCount_PropertyChanged;
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "ToolA";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "BluePin";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "ToolB";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "ToolC";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "PinA";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "PinB";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "RR";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "LR";
                AsyncStopWatch.Add(new System.Windows.Forms.Timer());
                AsyncStopWatch[AsyncStopWatch.Count - 1].Tag = "Stage";
                foreach (var item in AsyncStopWatch)
                {
                    item.Interval = 1000;
                    item.Tick += Item_Tick;
                    if (!GlobalTool.IsOffLine) item.Start();
                }
            }
            catch
            { }

            new Task(new Action(() =>
            {
                GlobalTool.CreatRankSettingTable("C:\\LIV\\Config\\TestData.mdb");
            })).Start();

            try
            {
             FrmCapacityInfor.Instance.   ucProductionCount1.Refresh();
                WorkFlow.MpsDgv = FrmCapacityInfor.Instance.ucProductionCount1;
            }
            catch
            { }

            try
            {
                string[] tectconfig = System.IO.File.ReadAllLines("C:\\LIV\\Config\\TECConfig.dat");
                FrmMain.Instance.numericUpDown4.Value = Convert.ToDecimal(tectconfig[0].Split(',')[0]);
                // numericUpDown5.Value = Convert.ToDecimal(tectconfig[0].Split(',')[1]);
                FrmMain.Instance.numericUpDown6.Value = Convert.ToDecimal(tectconfig[0].Split(',')[2]);
                // numericUpDown7.Value = Convert.ToDecimal(tectconfig[0].Split(',')[3]);
                FrmMain.Instance.numericUpDown8.Value = Convert.ToDecimal(tectconfig[0].Split(',')[4]);
                FrmMain.Instance.numericUpDown10.Value = Convert.ToDecimal(tectconfig[0].Split(',')[5]);                
            }
            catch
            { }

            FrmMain.Instance.checkBox1.Checked = GlobalTool.EquipSetting.IsCheckDoorAlarm;
            try
            {
                GlobalTool.Bs.DataSource = GlobalTool.MultipleBars;
                dgvBarList.DataSource = GlobalTool.Bs;
            }
            catch
            { }
            UpdateUISheetRankInfor();
            FrmStorage.Instance.sheetRank1.SetEnable(false);
            FrmStorage.Instance.sheetRank2.SetEnable(false);
            FrmStorage.Instance.sheetRank3.SetEnable(false);
            FrmStorage.Instance.sheetRank4.SetEnable(false);
            FrmStorage.Instance.sheetRank5.SetEnable(false);
            FrmAlarm.Instance.TopLevel = false;
            FrmAlarm.Instance.Parent = this;
            FrmAlarm.Instance.Show();
            FrmAlarm.Instance.Hide();
            SetParent((int)FrmAlarm.Instance.Handle, (int)this.Handle);
            MoveWindow(FrmAlarm.Instance.Handle, (this.Width / 2 - FrmAlarm.Instance.Width / 2), -10 + (this.Height / 2 - FrmAlarm.Instance.Height / 2), FrmAlarm.Instance.Width, FrmAlarm.Instance.Height, true);
            FrmMain.Instance.ucSplitLine_V20.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
            FrmMain.Instance.ucSplitLine_V19.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
            FrmMain.Instance.ucSplitLine_V21.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
            FrmMain.Instance.ucSplitLine_V22.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
            FrmMain.Instance.ucSplitLine_V23.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
            FrmMain.Instance.label77.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.numericUpDown10.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.textBox7.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.label75.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.label73.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.numericUpDown8.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.textBox6.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.label1.Visible = GlobalTool.SysIni.TOModeEnable;         
            FrmMain.Instance.ucSplitLine_H20.Visible = GlobalTool.SysIni.TOModeEnable;
            FrmMain.Instance.ucSplitLine_H27.Visible = GlobalTool.SysIni.TOModeEnable;
            GlobalTool.EquipSetting.IsRDTestMode = false;
            try
            {
                STD_IFrameWork.cFrameWork.ContainerMenu.Find(t => t.Text.Contains("Register")).Enabled = false;
            }
            catch
            { }
            try
            {
                GlobalTool.productionService = new ProductionService();
                if (GlobalTool.productionService != null)
                {
                    if (GlobalTool.EquipSetting.EnableAAVS)
                    {
                        GlobalTool.productionService.InitializeCurrentMonthDatabase();
                    }
                }
            }
            catch
            { }

            UserAccessManagement.ActionCloseSMU += CloseSMU;
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.前光Pd通道_LS, true);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFHPd通道_LS, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFVPd通道_LS, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.前光Pd通道, true);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFHPd通道, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFVPd通道, false);
        }

        private void ConverDateFormat(double ValueSec, Label lb)
        {
            TimeSpan ts = new TimeSpan(0, 0, Convert.ToInt32(ValueSec));
            string str = "";
            if (ts.Hours > 0)
            {
                str = String.Format("{0:00}", ts.Hours) + ":" + String.Format("{0:00}", ts.Minutes) + ":" + String.Format("{0:00}", ts.Seconds);
            }
            if (ts.Hours == 0 && ts.Minutes > 0)
            {
                str = "00:" + String.Format("{0:00}", ts.Minutes) + ":" + String.Format("{0:00}", ts.Seconds);
            }
            if (ts.Hours == 0 && ts.Minutes == 0)
            {
                str = "00:00:" + String.Format("{0:00}", ts.Seconds);
            }
            lb.Text = str;
        }
        private void Item_Tick(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                var tmp = (System.Windows.Forms.Timer)sender;
                double _InterVal = (double)tmp.Interval;
                _InterVal = _InterVal * 0.001;

                switch (tmp.Tag.ToString())
                {
                    case "ToolA":
                        {
                            if (GlobalTool.SysIni.Tool1SettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_ToolACurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_ToolACurrentCount.Value = (decimal)GlobalTool.HardWareCount.Tool1CurrentCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.Tool1CurrentCount = (double)FrmMonitor.Instance.nud_ToolACurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.Tool1CurrentCount, FrmMonitor.Instance.lbTool1Time);
                                    if (FrmMonitor.Instance.nud_ToolACurrentCount.Value > (decimal)GlobalTool.SysIni.Tool1SettingInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "右吸嘴使用时间到，请清洁吸嘴": "The right suction nozzle has expired, please clean the nozzle", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("右吸嘴使用时间到，请清洁吸嘴！", "Right nozzle has reached the end of the maintenance period");
                                    }
                                }));
                            }
                            break;
                        }
                    case "ToolB":
                        {
                            if (GlobalTool.SysIni.Tool2SettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_ToolBCurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_ToolBCurrentCount.Value = (decimal)GlobalTool.HardWareCount.Tool2CurrentCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.Tool2CurrentCount = (double)FrmMonitor.Instance.nud_ToolBCurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.Tool2CurrentCount, FrmMonitor.Instance.lbTool2Time);

                                    if (GlobalTool.HardWareCount.Tool2CurrentCount > GlobalTool.SysIni.Tool2SettingInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "中吸嘴使用时间到，请清洁吸嘴": "The Mid suction nozzle has expired, please clean the nozzle", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("中吸嘴使用时间到，请清洁吸嘴！", "Transfer nozzle has reached the end of the maintenance period");
                                    }

                                }));
                            }
                            break;
                        }
                    case "ToolC":
                        {
                            if (GlobalTool.SysIni.Tool3SettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_ToolCCurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_ToolCCurrentCount.Value = (decimal)GlobalTool.HardWareCount.Tool3CurrentCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.Tool3CurrentCount = (double)FrmMonitor.Instance.nud_ToolCCurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.Tool3CurrentCount, FrmMonitor.Instance.lbTool3Time);

                                    if (GlobalTool.HardWareCount.Tool3CurrentCount > GlobalTool.SysIni.Tool3SettingInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "下料吸嘴使用时间到，请清洁吸嘴": "The Left suction nozzle has expired, please clean the nozzle", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("下料吸嘴使用时间到，请清洁吸嘴！", "Left nozzle has reached the end of the maintenance period");
                                    }

                                }));
                            }
                            break;
                        }
                    case "BluePin":
                        {
                            //if (GlobalTool.SysIni.BluePinSettingUseCount == false)
                            //{
                            //    FrmMonitor.Instance.nud_BluePinCurrentCount.Invoke(new Action(() =>
                            //    {
                            //        FrmMonitor.Instance.nud_BluePinCurrentCount.Value = (decimal)GlobalTool.HardWareCount.BluePinCurrentCount + (decimal)_InterVal;
                            //        GlobalTool.HardWareCount.BluePinCurrentCount = (double)FrmMonitor.Instance.nud_BluePinCurrentCount.Value;
                            //        ConverDateFormat(GlobalTool.HardWareCount.BluePinCurrentCount, FrmMonitor.Instance.lbBlueTime);
                            //        if (GlobalTool.HardWareCount.BluePinCurrentCount > GlobalTool.SysIni.BluePinSettingInterVal * 60)
                            //        {
                            //            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "蓝膜顶针使用时间到，请更换": "The blue film ejector pin has expired, please replace it", STD_IFrameWork.eTitleType.AlrmError);
                            //            WorkFlow.ActionTriggerPause("蓝膜顶针使用时间到，请更换！", "The blue film ejector pin has expired, please replace it");
                            //        }


                            //    }));
                            //}
                            break;
                        }
                    case "PinA":
                        {
                            if (GlobalTool.SysIni.PinASettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_PinACurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_PinACurrentCount.Value = (decimal)GlobalTool.HardWareCount.PinACurrentCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.PinACurrentCount = (double)FrmMonitor.Instance.nud_PinACurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.PinACurrentCount, FrmMonitor.Instance.lbPinATime);

                                    if (GlobalTool.HardWareCount.PinACurrentCount > GlobalTool.SysIni.PinASettingInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "右探针使用时间到，请更换": "The right probe has expired, please replace it", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("右探针使用时间到，请更换！", "RightProbes has reached the end of the maintenance period");
                                    }
                                }));
                            }
                            break;
                        }
                    case "PinB":
                        {

                            if (GlobalTool.SysIni.PinBSettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_PinBCurrentCount.Invoke(new Action(() =>
                              {
                                  FrmMonitor.Instance.nud_PinBCurrentCount.Value = (decimal)GlobalTool.HardWareCount.PinBCurrentCount + (decimal)_InterVal;
                                  GlobalTool.HardWareCount.PinBCurrentCount = (double)FrmMonitor.Instance.nud_PinBCurrentCount.Value;
                                  ConverDateFormat(GlobalTool.HardWareCount.PinBCurrentCount, FrmMonitor.Instance.lbPinBTime);

                                  if (GlobalTool.HardWareCount.PinBCurrentCount > GlobalTool.SysIni.PinBSettingInterVal * 60)
                                  {
                                      STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "左探针使用时间到，请更换": "The Left probe has expired, please replace it", STD_IFrameWork.eTitleType.AlrmError);
                                      WorkFlow.ActionTriggerPause("左探针使用时间到，请更换！", "LeftProbes has reached the end of the maintenance period");
                                  }
                              }));
                            }
                            break;
                        }
                    case "RR":
                        {
                            if (GlobalTool.SysIni.RightRotationSettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_RRCurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_RRCurrentCount.Value = (decimal)GlobalTool.HardWareCount.RightRotationCurrentCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.RightRotationCurrentCount = (double)FrmMonitor.Instance.nud_RRCurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.RightRotationCurrentCount, FrmMonitor.Instance.lbRRTime);

                                    if (GlobalTool.HardWareCount.RightRotationCurrentCount > GlobalTool.SysIni.RightRotationSettingInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "右旋转平台使用时间到，请及时保养": "The right rotating platform has reached the end of its usage time, please maintain it in a timely manner", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("右旋转平台使用时间到，请及时保养！", "RightRotation has reached the end of the maintenance period");
                                    }
                                }));
                            }
                            break;
                        }
                    case "LR":
                        {
                            if (GlobalTool.SysIni.LeftRotationSettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_LRCurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_LRCurrentCount.Value = (decimal)GlobalTool.HardWareCount.LeftRotationCurrentCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.LeftRotationCurrentCount = (double)FrmMonitor.Instance.nud_LRCurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.LeftRotationCurrentCount, FrmMonitor.Instance.lbLRTime);

                                    if (GlobalTool.HardWareCount.LeftRotationCurrentCount > GlobalTool.SysIni.LeftRotationSettingInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "左旋转平台使用时间到，请及时保养": "The Left rotating platform has reached the end of its usage time, please maintain it in a timely manner", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("左旋转平台使用时间到，请及时保养！", "LeftRotation has reached the end of the maintenance period");
                                    }
                                }));
                            }
                            break;
                        }
                    case "Stage":
                        {
                            if (GlobalTool.SysIni.StageSettingUseCount == false)
                            {
                                FrmMonitor.Instance.numericUpDown9.Invoke(new Action(() =>
                                {

                                    FrmMonitor.Instance.numericUpDown9.Value = (decimal)GlobalTool.HardWareCount.StageCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.StageCount = (double)FrmMonitor.Instance.numericUpDown9.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.StageCount, FrmMonitor.Instance.lbStageTime);
                                    if (GlobalTool.HardWareCount.StageCount > GlobalTool.SysIni.StageUseInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "载台使用时间到，请及时保养": "The Stage has reached the end of its usage time, please maintain it in a timely manner", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("载台使用时间到，请及时保养！", "Stages has reached the end of the maintenance period");
                                    }
                                }));
                            }
                            break;
                        }
                    case "LoadSrewCount":
                        {
                            if (GlobalTool.SysIni.LoadScrewSettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_LoadScrewCurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_LoadScrewCurrentCount.Value = (decimal)GlobalTool.HardWareCount.LoadSrewCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.LoadSrewCount = (double)FrmMonitor.Instance.nud_LoadScrewCurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.LoadSrewCount, FrmMonitor.Instance.lbLoadScrewTime);

                                    if (GlobalTool.HardWareCount.LoadSrewCount > GlobalTool.SysIni.LoadScrewUseInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "LoadSrew使用时间到，请清洁LoadSrew" : "The LoadSrew has expired, please clean the LoadSrew", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("LoadSrew使用时间到，请清洁LoadSrew！", "The LoadSrew has expired, please clean the LoadSrew");
                                    }

                                }));
                            }
                            break;
                        }
                    case "UnLoadSrewCount":
                        {
                            if (GlobalTool.SysIni.UnLoadScrewSettingUseCount == false)
                            {
                                FrmMonitor.Instance.nud_UnLoadScrewCurrentCount.Invoke(new Action(() =>
                                {
                                    FrmMonitor.Instance.nud_LoadScrewCurrentCount.Value = (decimal)GlobalTool.HardWareCount.UnLoadSrewCount + (decimal)_InterVal;
                                    GlobalTool.HardWareCount.LoadSrewCount = (double)FrmMonitor.Instance.nud_UnLoadScrewCurrentCount.Value;
                                    ConverDateFormat(GlobalTool.HardWareCount.UnLoadSrewCount, FrmMonitor.Instance.lbUnLoadScrewTime);

                                    if (GlobalTool.HardWareCount.UnLoadSrewCount > GlobalTool.SysIni.UnLoadScrewUseInterVal * 60)
                                    {
                                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "UnLoadSrew使用时间到，请清洁UnLoadSrew" : "The UnLoadSrew has expired, please clean the UnLoadSrew", STD_IFrameWork.eTitleType.AlrmError);
                                        WorkFlow.ActionTriggerPause("UnLoadSrew使用时间到，请清洁LoadSrew！", "The UnLoadSrew has expired, please clean the UnLoadSrew");
                                    }

                                }));
                            }
                            break;
                        }

                }
            }
        }


        void WorkFlow_CounterChange()
        {

            try
            {
                try
                {

                    FrmProduct.Instance.lbTotalCount.Text = (GlobalTool.AutoRunTotoalCount + GlobalTool.AutoRunTotoalLsCount).ToString("0");
                    FrmProduct.Instance.lbTotalOKCount.Text = (GlobalTool.AutoRunTotoalCount - GlobalTool.AutoRunTotoalNGCount).ToString("0");
                    FrmProduct.Instance.lbTotalNGCount.Text = GlobalTool.AutoRunTotoalNGCount.ToString("0");
                    FrmProduct.Instance.lbLsCount.Text = GlobalTool.AutoRunTotoalLsCount.ToString("0");

                    FrmProduct.Instance.lbRank1Count.Text = GlobalTool.AutoRunTotoalRankACount.ToString("0");
                    FrmProduct.Instance.lbRank2Count.Text = GlobalTool.AutoRunTotoalRankBCount.ToString("0");
                    FrmProduct.Instance.lbRank3Count.Text = GlobalTool.AutoRunTotoalRankCCount.ToString("0");
                    FrmProduct.Instance.lbRank4Count.Text = GlobalTool.AutoRunTotoalRankDCount.ToString("0");
                    FrmProduct.Instance.lbRank5Count.Text = GlobalTool.AutoRunTotoalRankECount.ToString("0");
                    FrmProduct.Instance.lbRank6Count.Text = GlobalTool.AutoRunTotoalRankFCount.ToString("0");
                    FrmProduct.Instance.lbRank7Count.Text = GlobalTool.AutoRunTotoalRankGCount.ToString("0");
                    FrmProduct.Instance.lbRank8Count.Text = GlobalTool.AutoRunTotoalRankHCount.ToString("0");
                    FrmProduct.Instance.lbRank9Count.Text = GlobalTool.AutoRunTotoalRankICount.ToString("0");
                    FrmProduct.Instance.lbRank10Count.Text = GlobalTool.AutoRunTotoalRankJCount.ToString("0");
                    FrmProduct.Instance.lbRank11Count.Text = GlobalTool.AutoRunTotoalRankKCount.ToString("0");
                    FrmProduct.Instance.lbRank12Count.Text = GlobalTool.AutoRunTotoalRankLCount.ToString("0");
                    FrmProduct.Instance.lbRank13Count.Text = GlobalTool.AutoRunTotoalRankMCount.ToString("0");
                    FrmProduct.Instance.lbRank14Count.Text = GlobalTool.AutoRunTotoalRankNCount.ToString("0");
                    FrmProduct.Instance.lbRank15Count.Text = GlobalTool.AutoRunTotoalRankOCount.ToString("0");
                    FrmProduct.Instance.lbRank16Count.Text = GlobalTool.AutoRunTotoalRankPCount.ToString("0");

                    double RunTotoalCount = GlobalTool.AutoRunTotoalCount + GlobalTool.AutoRunTotoalLsCount;
                    try
                    {

                        //  double OKPrecent = Convert.ToDouble(lbTotalOKCount.Text) / Convert.ToDouble(lbTotalCount.Text);
                        FrmProduct.Instance.lbTotalOKPecenter.Text = (((RunTotoalCount - GlobalTool.AutoRunTotoalNGCount) / RunTotoalCount) * 100).ToString("0.00");
                        FrmProduct.Instance.lbTotalNGPrecent.Text = ((GlobalTool.AutoRunTotoalNGCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableNG)
                            if (Convert.ToDouble(FrmProduct.Instance.lbTotalNGPrecent.Text) > GlobalTool.SysIni.NGPrecentUpper)
                                WorkFlow.ActionTriggerPause("测试NG率过高！", "NG rate is too high");
                    }
                    catch
                    { }

                    try
                    {
                        FrmProduct.Instance.lbRank1Precent.Text = ((GlobalTool.AutoRunTotoalRankACount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankA)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank1Precent.Text) < GlobalTool.SysIni.RankAPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankA 比例过低！", "RankA rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank2Precent.Text = ((GlobalTool.AutoRunTotoalRankBCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankB)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank2Precent.Text) < GlobalTool.SysIni.RankBPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankB 比例过低！", "RankB rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank3Precent.Text = ((GlobalTool.AutoRunTotoalRankCCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankC)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank3Precent.Text) < GlobalTool.SysIni.RankCPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankC 比例过低！", "RankC rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank4Precent.Text = ((GlobalTool.AutoRunTotoalRankDCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankD)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank4Precent.Text) < GlobalTool.SysIni.RankDPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankD 比例过低！", "RankD rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank5Precent.Text = ((GlobalTool.AutoRunTotoalRankECount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankE)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank5Precent.Text) < GlobalTool.SysIni.RankEPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankE 比例过低！", "RankE rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank6Precent.Text = ((GlobalTool.AutoRunTotoalRankFCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankF)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank6Precent.Text) < GlobalTool.SysIni.RankFPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankF 比例过低！", "RankF rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank7Precent.Text = ((GlobalTool.AutoRunTotoalRankGCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankG)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank7Precent.Text) < GlobalTool.SysIni.RankGPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankG 比例过低！", "RankG rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank8Precent.Text = ((GlobalTool.AutoRunTotoalRankHCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankH)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank8Precent.Text) < GlobalTool.SysIni.RankHPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankH 比例过低！", "RankH rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank9Precent.Text = ((GlobalTool.AutoRunTotoalRankICount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankI)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank9Precent.Text) < GlobalTool.SysIni.RankIPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankI 比例过低！", "RankI rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank10Precent.Text = ((GlobalTool.AutoRunTotoalRankJCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankJ)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank10Precent.Text) < GlobalTool.SysIni.RankJPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankJ 比例过低！", "RankJ rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank11Precent.Text = ((GlobalTool.AutoRunTotoalRankKCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankK)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank11Precent.Text) < GlobalTool.SysIni.RankKPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankK 比例过低！", "RankK rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank12Precent.Text = ((GlobalTool.AutoRunTotoalRankLCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankL)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank12Precent.Text) < GlobalTool.SysIni.RankLPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankL 比例过低！", "RankL rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank13Precent.Text = ((GlobalTool.AutoRunTotoalRankMCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankM)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank13Precent.Text) < GlobalTool.SysIni.RankMPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankM 比例过低！", "RankM rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank14Precent.Text = ((GlobalTool.AutoRunTotoalRankNCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankN)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank14Precent.Text) < GlobalTool.SysIni.RankNPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankN 比例过低！", " RankN rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank15Precent.Text = ((GlobalTool.AutoRunTotoalRankOCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankO)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank15Precent.Text) < GlobalTool.SysIni.RankOPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankO 比例过低！", "RankO rate is too low");
                    }
                    catch
                    { }
                    try
                    {
                        FrmProduct.Instance.lbRank16Precent.Text = ((GlobalTool.AutoRunTotoalRankPCount / RunTotoalCount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableRankP)
                            if (Convert.ToDouble(FrmProduct.Instance.lbRank16Precent.Text) < GlobalTool.SysIni.RankPPrecentLower)
                                WorkFlow.ActionTriggerPause("测试RankP 比例过低！", "RankP rate is too low");
                    }
                    catch
                    { }

                    try
                    {
                        FrmProduct.Instance. lbLeftATotalCount.Text = GlobalTool.AutoRunTotalLeftStationACount.ToString("0");
                        FrmProduct.Instance.lbLeftARank1Count.Text = GlobalTool.AutoRunTotalLeftStationARank1Count.ToString("0");
                        FrmProduct.Instance.lbLeftANG.Text = GlobalTool.AutoRunTotalLeftStationANGCount.ToString("0");
                        FrmProduct.Instance.lbLeftANGPrecent.Text = ((GlobalTool.AutoRunTotalLeftStationANGCount / GlobalTool.AutoRunTotalLeftStationACount) * 100).ToString("0.00");
                        FrmProduct.Instance.lbLeftARank1Precent.Text = ((GlobalTool.AutoRunTotalLeftStationARank1Count / GlobalTool.AutoRunTotalLeftStationACount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableWatch)
                        {
                            if (Convert.ToDouble(FrmProduct.Instance.lbLeftARank1Precent.Text) < GlobalTool.SysIni.LeftAPrecentLower)
                                WorkFlow.ActionTriggerPause("左平台A良率过低！", "LeftStageA OK rate is too low");
                        }
                    }
                    catch
                    { }

                    try
                    {
                        FrmProduct.Instance.lbRightATotalCount.Text = GlobalTool.AutoRunTotalRightStationACount.ToString("0");
                        FrmProduct.Instance.lbRightARank1Count.Text = GlobalTool.AutoRunTotalRightStationARank1Count.ToString("0");
                        FrmProduct.Instance.lbRightANG.Text = GlobalTool.AutoRunTotalRightStationANGCount.ToString("0");
                        FrmProduct.Instance.lbRightANGPrecent.Text = ((GlobalTool.AutoRunTotalRightStationANGCount / GlobalTool.AutoRunTotalRightStationACount) * 100).ToString("0.00");
                        FrmProduct.Instance.lbRightARank1Precent.Text = ((GlobalTool.AutoRunTotalRightStationARank1Count / GlobalTool.AutoRunTotalRightStationACount) * 100).ToString("0.00");
                        if (GlobalTool.SysIni.IsEnableWatch)
                        {
                            if (Convert.ToDouble(FrmProduct.Instance.lbRightARank1Precent.Text) < GlobalTool.SysIni.RightAPrecentLower)
                                WorkFlow.ActionTriggerPause("右平台A良率过低！", "RightStageA OK rate is too low");
                        }
                    }
                    catch
                    { }

                }
                catch (Exception exp)
                {

                }
            }
            catch (Exception exp)
            {

            }
        }

        private void HardWareCount_PropertyChanged(string Msg, double NewValue)
        {
            if (GlobalTool.HardWareCountUI.ContainsKey(Msg) == true)
            {
                GlobalTool.HardWareCountUI[Msg].BeginInvoke(new Action(() =>
                {
                    try
                    {

                        switch (Msg)
                        {
                            case "ToolA":
                                {
                                    if (GlobalTool.SysIni.Tool1SettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.Tool1SettingCount)
                                        WorkFlow.ActionTriggerPause("右吸嘴使用次数超标，请检查！", "Right nozzle has reached its usage limit");
                                    break;
                                }
                            case "BluePin":
                                {
                                    //if (GlobalTool.SysIni.BluePinSettingUseCount == false)
                                    //    return;
                                    //if (NewValue > GlobalTool.SysIni.BluePinSettingCount)
                                    //    WorkFlow.ActionTriggerPause("蓝膜顶针使用次数超标，请检查！", "The number of times the blue film top pin has been used exceeds the limit, please check!");
                                    break;
                                }
                            case "ToolB":
                                {
                                    if (GlobalTool.SysIni.Tool2SettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.Tool2SettingCount)
                                        WorkFlow.ActionTriggerPause("中间吸嘴使用次数超标，请检查！", "Transfer nozzle has reached its usage limit");
                                    break;
                                }
                            case "ToolC":
                                {
                                    if (GlobalTool.SysIni.Tool3SettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.Tool3SettingCount)
                                        WorkFlow.ActionTriggerPause("下料吸嘴使用次数超标，请检查！", "Left nozzle has reached its usage limit");
                                    break;
                                }
                            case "PinA":
                                {
                                    if (GlobalTool.SysIni.PinASettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.PinASettingCount)
                                        WorkFlow.ActionTriggerPause("右探针使用次数超标，请检查！", "Right probes has reached its usage limit");
                                    break;
                                }
                            case "PinB":
                                {
                                    if (GlobalTool.SysIni.PinBSettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.PinBSettingCount)
                                        WorkFlow.ActionTriggerPause("左探针使用次数超标，请检查！", "Left probes has reached its usage limit");
                                    break;
                                }
                            case "Stage":
                                {
                                    if (GlobalTool.SysIni.StageSettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.StageUseCount)
                                        WorkFlow.ActionTriggerPause("载台使用次数超标，请检查！", "Stages has reached its usage limit");
                                    break;
                                }
                            case "RR":
                                {
                                    if (GlobalTool.SysIni.RightRotationSettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.RightRotationSettingCount)
                                        WorkFlow.ActionTriggerPause("右旋转轴使用次数超标，请检查！", "Right rotation has reached its usage limit");
                                    break;
                                }
                            case "LR":
                                {
                                    if (GlobalTool.SysIni.LeftRotationSettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.LeftRotationSettingCount)
                                        WorkFlow.ActionTriggerPause("左旋转轴使用次数超标，请检查！", "Left rotation has reached its usage limit");
                                    break;
                                }
                            case "LClean":
                                {
                                    if (NewValue > GlobalTool.SysIni.AutoCleanMaxCountL)
                                        WorkFlow.ActionTriggerPause("【左探针清洁区域】使用次数超标，请检查！", "Right Probes CleanTime has reached its usage limit");
                                    break;
                                }
                            case "RClean":
                                {
                                    if (NewValue > GlobalTool.SysIni.AutoCleanMaxCountR)
                                        WorkFlow.ActionTriggerPause("【右探针清洁区域】使用次数超标，请检查！", "Left rotation CleanTime has reached its usage limit");
                                    break;
                                }
                            case "LoadSrewCount":
                                {
                                    if (GlobalTool.SysIni.LoadScrewSettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.LoadScrewUseCount)
                                        WorkFlow.ActionTriggerPause("【LoadSrewCount】使用次数超标，请检查！", "LoadSrew has reached its usage limit");
                                    break;
                                }
                            case "UnLoadSrewCount":
                                {
                                    if (GlobalTool.SysIni.UnLoadScrewSettingUseCount == false)
                                    {
                                        return;
                                    }
                                    if (NewValue > GlobalTool.SysIni.UnLoadScrewUseCount)
                                        WorkFlow.ActionTriggerPause("【UnLoadSrewCount】使用次数超标，请检查！", "UnLoadSrew has reached its usage limit");
                                    break;
                                }

                                // GlobalTool.HardWareCountUI.Add("LoadSrewCount", FrmMonitor.Instance.nud_LoadScrewCurrentCount);
                                //GlobalTool.HardWareCountUI.Add("UnLoadSrewCount", FrmMonitor.Instance.nud_UnLoadScrewCurrentCount);
                        }
                        GlobalTool.HardWareCountUI[Msg].Value = (decimal)NewValue;
                        IAutomationDevice.mGlobal.TryToSave<HardWareCountInfor>(GlobalTool.HardWareCount, @"C:\LIV\Config" + "\\" + "HardWareCount.xml");
                    }
                    catch
                    { }
                }));
            }
        }


        DateTime AlramStartTime = DateTime.Now;
        DateTime runBZTime = DateTime.Now;
        void trm_Tick(object sender, EventArgs e)
        {
            if (!GlobalTool.IsAlarmUsed)
            {
                trm.Interval = 500;
                GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                return;
            }
            trm.Interval = 5;
            if (GlobalTool.SysIni.IsAlarmDIYEnable)//自定义
            {
                if (DateTime.Now.Subtract(AlramStartTime).TotalMinutes < GlobalTool.SysIni.AlarmDIYWorkMinTime)//每轮
                {
                    if (GlobalTool.SysIni.IsAlarmMusic)
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, true);
                    }
                    else
                    {
                        if (DateTime.Now.Subtract(runBZTime).TotalMilliseconds < GlobalTool.SysIni.AlarmDIYPerOnMsTime)
                        {
                            GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, true);
                        }
                        else if (DateTime.Now.Subtract(runBZTime).TotalMilliseconds > GlobalTool.SysIni.AlarmDIYPerOnMsTime &&
                            DateTime.Now.Subtract(runBZTime).TotalMilliseconds < GlobalTool.SysIni.AlarmDIYPerOffMsTime)
                        {
                            GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        }
                        else
                        {
                            runBZTime = DateTime.Now;
                        }
                    }
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                }

                if (DateTime.Now.Subtract(AlramStartTime).TotalMinutes > GlobalTool.SysIni.AlarmDIYPeriodMin)//周期
                {
                    AlramStartTime = DateTime.Now;
                }
            }
            else
            {
                if (DateTime.Now.Subtract(AlramStartTime).TotalMinutes < 1)//每轮
                {
                    if (GlobalTool.SysIni.IsAlarmMusic)
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, true);
                    }
                    else
                    {
                        if (DateTime.Now.Subtract(runBZTime).TotalMilliseconds < 5)
                        {
                            GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, true);
                        }
                        else if (DateTime.Now.Subtract(runBZTime).TotalMilliseconds > 5 &&
                            DateTime.Now.Subtract(runBZTime).TotalMilliseconds < 40)
                        {
                            GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                        }
                        else
                        {
                            runBZTime = DateTime.Now;
                        }
                    }
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.Tower_Buzzer, false);
                }

                if (DateTime.Now.Subtract(AlramStartTime).TotalMinutes > 10)//周期
                {
                    AlramStartTime = DateTime.Now;
                }
            }

        }
        void ucLog1_AlarmMsg(string Msg, string EnMsg)
        {
            FrmMsg.Instance.ucLog2.InsertAlarmInfor(Msg);
            FrmMsg.Instance.ucLog2.Invoke(new Action(() => { FrmMsg.Instance.ucLog2.LogInfor(Msg, EnMsg, Color.Red); }));
        }

        /// <summary>
        /// 实时更新线程
        /// </summary>
        private void UpdateAll()
        {
            try
            {
                if (FrmMain.Instance.txtOpID.Text != STD_IFrameWork.cFrameWork.UserInforData.User)
                {
                    FrmMain.Instance.txtOpID.Invoke(new Action(() =>
                    {
                        FrmMain.Instance.txtOpID.Text = STD_IFrameWork.cFrameWork.UserInforData.User;
                    }));
                }
                if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Operator.ToString())
                {
                    if (FrmMain.Instance.txtOpID.Enabled)
                    {
                        FrmMain.Instance.txtOpID.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txtOpID.Enabled = false;
                        }));
                    }

                    if (FrmMain.Instance.txtWaferNo.Enabled)
                    {
                        FrmMain.Instance.txtWaferNo.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txtWaferNo.Enabled = false;
                        }));
                    }

                    if (FrmMain.Instance.txt_WO.Enabled)
                    {
                        FrmMain.Instance.txt_WO.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txt_WO.Enabled = false;
                        }));
                    }

                    if (FrmMain.Instance.txtLotNo.Enabled)
                    {
                        FrmMain.Instance.txtLotNo.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txtLotNo.Enabled = false;
                        }));
                    }
                }
                else
                {
                    if (!FrmMain.Instance.txtOpID.Enabled)
                    {
                        FrmMain.Instance.txtOpID.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txtOpID.Enabled = true;
                        }));
                    }

                    if (!FrmMain.Instance.txtWaferNo.Enabled)
                    {
                        FrmMain.Instance.txtWaferNo.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txtWaferNo.Enabled = true;
                        }));
                    }
                    if (!FrmMain.Instance.txt_WO.Enabled)
                    {
                        FrmMain.Instance.txt_WO.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txt_WO.Enabled = true;
                        }));
                    }
                    if (!FrmMain.Instance.txtLotNo.Enabled)
                    {
                        FrmMain.Instance.txtLotNo.Invoke(new Action(() =>
                        {
                            FrmMain.Instance.txtLotNo.Enabled = true;
                        }));
                    }
                }
            }
            catch (Exception)
            {

            }
            if (GlobalTool.IsOffLine)
                return;
            try
            {
                if (GlobalTool.ReadInPutStatus(InPutNameType.EMS) == false)
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.IsHomeDown = false;
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "停止被按下,设备已自动停机，请检查！" : "Stop pressed, the device has automatically stopped, please check!", eTitleType.AlrmError);
                    //急停按钮被按下调用轴立即停止
                    if (GlobalTool.AxisContorl != null)
                    {
                        for (int i = 0; i < 36; i++)
                        {
                            var TEMP = (GlobalTool.AxisContorl.StopImmediate(i));
                        }
                    }

                    AbortAutoRunThread();
                    IsFromClosingStop = false;
                    GlobalTool.IsAutoRun = false;
                    GC.Collect();
                    FrmMain.Instance.numericUpDown3.Value = (decimal)WorkFlow.IDIndex;
                    //  GlobalTool.LogView.LogInfor("设备已经退出自动流程！", Color.Red);
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "设备已经退出自动流程........." : "The device has exited the automatic process", STD_IFrameWork.eTitleType.Completed);
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "运动轴异常,设备已自动停机，请检查！" : "The motion axis is abnormal and the equipment has automatically stopped. Please check!", eTitleType.AlrmError);
                    //   GlobalTool.RunStatus = MachineRunStatu.Stop;
                    WorkFlow.IsNeedClear = false;
                    FrmMain.Instance.btnStart.BackColor = Color.Green;
                    FrmMain.Instance.btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start))/*"开   始"*/;
                    //if (MultiLanguage.DefaultLanguage == "en")
                    //{
                    //    FrmMain.Instance.btnStart.Text = "Start";
                    //}
                    //else
                    //{
                    //    FrmMain.Instance.btnStart.Text = "开   始";
                    //}
                }

                if (GlobalTool.EquipSetting.IsDebugMode)//调试模式
                {
                    GlobalTool.SetOutPut(OutPutNameType.DebugMode, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.DebugMode, true);
                }

                if (GlobalTool.IsAutoRun && GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    //if (GlobalTool.EquipSetting.IsDebugMode)//调试模式
                    //{
                    //    GlobalTool.SetOutPut(OutPutNameType.DebugMode, false);
                    //}
                    //else
                    //{
                    //    GlobalTool.SetOutPut(OutPutNameType.DebugMode, true);
                    //}
                    FrmMain.Instance.cb_DoorLock.Enabled = false;
                    FrmMain.Instance.cb_DoorLock.Checked = true;

                }
                else
                {
                    FrmMain.Instance.cb_DoorLock.Enabled = true;
                }
                //else
                //{
                //    //读取当前IO状态然
                //    GlobalTool.SetOutPut(OutPutNameType.DebugMode, false);
                //    //Thread.Sleep(1000);
                //    FrmMain.Instance.cb_DoorLock.Enabled = true;
                //}

                //if (GlobalTool.IsAutoRun && GlobalTool.RunStatus != MachineRunStatu.Running)
                //{
                //    GlobalTool. SetDoorStatus(false);
                //}

                if (GlobalTool.SysIni.EnableDoor && GlobalTool.IsDoorOpen == false && GlobalTool.IsAutoRun && GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    if (GlobalTool.DoorOpenState())
                    {
                        GlobalTool.IsDoorOpen = true;
                        FrmMain.Instance.WorkFlow_TriggerPause("Door is open, Please check!", "Door is open, Please check!");
                    }
                }
                else
                {
                    GlobalTool.IsDoorOpen = false;
                }
            }
            catch (Exception e)
            {
            }

            try
            {
                try
                {
                    toolStripStatusLabel11.Text = GlobalTool._TempValue.ToString();
                    toolStripStatusLabel13.Text = GlobalTool._HumiValue.ToString();

                    //var Tmp = toolStripStatusLabel11.BackColor;
                    if (GlobalTool.EquipSetting.IsPr3008TemptrueAlarm)
                    {
                        if (GlobalTool._TempValue > GlobalTool.EquipSetting.Pr3008AlarmUpValue || GlobalTool._TempValue < GlobalTool.EquipSetting.Pr3008AlarmDownValue)
                        {
                            toolStripStatusLabel11.BackColor = Color.Red;
                            FrmMain.Instance.WorkFlow_TriggerPause("机台温度异常！请打开机台门进行散热！", "Abnormal the machine temperature");
                        }
                        else
                        {
                            toolStripStatusLabel11.BackColor = Color.White;
                        }
                    }

                    if (GlobalTool.EquipSetting.IsPr3008HumiTemptrueAlarm)
                    {
                        if (GlobalTool._HumiValue > GlobalTool.EquipSetting.Pr3008HumiAlarmUpValue || GlobalTool._HumiValue < GlobalTool.EquipSetting.Pr3008HumiAlarmDownValue)
                        {
                            FrmMain.Instance.WorkFlow_TriggerPause("机台湿度异常！请打开机台门进行通风！", "Abnormal the machine humidity");
                            toolStripStatusLabel13.BackColor = Color.Red;
                        }
                        else
                        {
                            toolStripStatusLabel13.BackColor = Color.White;
                        }

                    }
                }
                catch
                { }
                
                if (FrmMain.Instance. AxisAlarm)
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.IsHomeDown = false;
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "运动轴异常,设备已自动停机，请检查！": "The motion axis is abnormal and the equipment has automatically stopped. Please check!", eTitleType.AlrmError);
                    AbortAutoRunThread();
                    IsFromClosingStop = false;
                    GlobalTool.IsAutoRun = false;
                    GC.Collect();
                    FrmMain.Instance.numericUpDown3.Value = (decimal)WorkFlow.IDIndex;
                    //   GlobalTool.LogView.LogInfor("设备已经退出自动流程！", Color.Red);
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "设备已经退出自动流程.........": "The device has exited the automatic process", STD_IFrameWork.eTitleType.Completed);
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "运动轴异常,设备已自动停机，请检查！": "The motion axis is abnormal and the equipment has automatically stopped. Please check!", eTitleType.AlrmError);
                    //  GlobalTool.RunStatus = MachineRunStatu.Stop;
                    WorkFlow.IsNeedClear = false;
                    FrmMain.Instance.btnStart.BackColor = Color.Green;
                    //FrmMain.Instance.btnStart.Tag = "开   始";
                    //if (MultiLanguage.DefaultLanguage == "en")
                    //{
                        FrmMain.Instance.btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start))/*"Start"*/;
                    //}
                    //else
                    //{
                    //    FrmMain.Instance.btnStart.Text = "开   始";
                    //}
                }


                if (GlobalTool.IsAutoRun && GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    var Carry_X1AxisStatus = GlobalTool.AxisContorl.CardAxisStatus(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1));
                    var Carry_X2AxisStatus = GlobalTool.AxisContorl.CardAxisStatus(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2));
                    var Carry_X3AxisStatus = GlobalTool.AxisContorl.CardAxisStatus(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3));

                    if (((bool)Carry_X1AxisStatus["EL+"] == true))
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("上料轴正限位异常！", "Carry_X1 axis has reached its positive limit");
                    }
                    if (((bool)Carry_X1AxisStatus["EL-"] == true))
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("上料轴负限位异常！", "Carry_X1 axis has reached its negative limit");
                    }

                    if (((bool)Carry_X2AxisStatus["EL+"] == true))
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("中转轴正限位异常！", "Carry_X2 axis has reached its positive limit");
                    }
                    if (((bool)Carry_X2AxisStatus["EL-"] == true))
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("中转轴负限位异常！", "Carry_X2 axis has reached its negative limit");
                    }

                    if (((bool)Carry_X3AxisStatus["EL+"] == true))
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("下料轴正限位异常！", "Carry_X3 axis has reached its positive limit");
                    }
                    if (((bool)Carry_X3AxisStatus["EL-"] == true))
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("下料轴负限位异常！", "Carry_X3 axis has reached its negative limit");
                    }
                }
                IsAir_Vaccum_NitrogenOK();
                IsCheckDewPoint();

                FrmMain.Instance.button6.Enabled = GlobalTool.RunStatus != MachineRunStatu.Running;
                //FrmMain.Instance.button6.Text = GlobalTool.IsAutoRun ? "调整位置" : "选择位置文件";
                FrmMain.Instance.button6.Text = GlobalTool.IsAutoRun ? MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_AdjustPos)) : MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_SelectFile));
                FrmMain.Instance.button18.Enabled = GlobalTool.RunStatus == MachineRunStatu.Stop;
                if (WorkFlow.IsNeedClear == true)
                {
                    if (GlobalTool.RightLoadToolAStatus.IsInCurrentStation == false && GlobalTool.MidLoadToolBStatus.IsInCurrentStation == false && GlobalTool.LeftUnLoadToolCStatus.IsInCurrentStation == false && GlobalTool.RightRoationFront.IsInCurrentStation == false && GlobalTool.RightRoationRear.IsInCurrentStation == false && GlobalTool.LeftRoationFront.IsInCurrentStation == false && GlobalTool.LeftRoationRear.IsInCurrentStation == false && GlobalTool.LoadCameraWorkingStatus == LoadStationWorkingStatus.清料)
                    {
                        FrmMain.Instance.ClearCount--;
                        if (FrmMain.Instance.ClearCount < 0)
                        {
                            if (GlobalTool.SysIni.IsMidAxisREnable)
                            {
                                //GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_θ), WorkFlow.MidNozzleR_PosOrig, 1, false);
                            }
                            //增加旋转
                            //if (GlobalTool.SysIni.IsMidAxisREnable)
                            //{

                            //}

                            FrmMain.Instance.IsClearStop = true;
                            DateTime StartWaitTime = DateTime.Now;
                            while (true)
                            {
                                Application.DoEvents();
                                System.Threading.Thread.Sleep(100);
                                if (GlobalTool.UnLoadLeftGantryStatus == TransportStationStatus.清料锁附夹具完成 && GlobalTool.LoadRightGantryStatus == TransportStationStatus.清料锁附夹具完成)
                                {
                                    break;
                                }
                                if (DateTime.Now.Subtract(StartWaitTime).TotalSeconds > 4*60)
                                {
                                    break;
                                }
                            }
                           
                            btnEMS.PerformClick();                                 
                            WorkFlow.IsNeedClear = false;
                            FrmStorage.Instance.sheetRank1.UpdateClearStatusValue();
                            FrmStorage.Instance.sheetRank2.UpdateClearStatusValue();
                            FrmStorage.Instance.sheetRank3.UpdateClearStatusValue();
                            FrmStorage.Instance.sheetRank4.UpdateClearStatusValue();
                            this.BeginInvoke(new Action(() =>
                            {
                                FrmMain.Instance.EnableUI(true);
                                FrmMain.Instance.ClearLotsnBarCode();

                                if (手动操作.Instance.Created)
                                    手动操作.Instance.Enabled = true;
                                if (单元操作.Instance.Created)
                                    单元操作.Instance.Enabled = true;
                            }));

                        }
                    }
                    else
                    {
                        FrmMain.Instance.ClearCount = 5;
                    }
                }

                SetMachineStatus();

                if (GlobalTool.ReadInPutStatus(InPutNameType.Total_Air_Sensor) == true)
                {
                    toolStripStatusLabel3.BackgroundImage = imageList1.Images[1];
                }
                else
                {
                    toolStripStatusLabel3.BackgroundImage = imageList1.Images[0];
                }
                if (GlobalTool.ReadInPutStatus(InPutNameType.Totoal_Vaccum_Sensor) == true)
                {
                    toolStripStatusLabel6.BackgroundImage = imageList1.Images[1];
                }
                else
                {
                    toolStripStatusLabel6.BackgroundImage = imageList1.Images[0];
                }

                if (GlobalTool.ReadInPutStatus(InPutNameType.Totoal_Nitrogen_Sensor) == true)
                {
                    toolStripStatusLabel7.BackgroundImage = imageList1.Images[1];
                }
                else
                {
                    toolStripStatusLabel7.BackgroundImage = imageList1.Images[0];
                }

                toolStripStatusLabel15.BackgroundImage = GlobalTool.IsStartWriteData_RS ? imageList1.Images[1] : imageList1.Images[0];
                toolStripStatusLabel16.BackgroundImage = GlobalTool.IsStartWriteData_LS ? imageList1.Images[1] : imageList1.Images[0];




                if (GlobalTool.AxisContorl != null)
                {
                    List<bool> AxisAlrm = new List<bool>();
                    for (int i = 0; i < Enum.GetNames(typeof(AxisNameType)).Length; i++)
                    {
                        AxisAlrm.Add(GlobalTool.AxisContorl.GetAlrmStatus(GlobalTool.GetAxisIdByAxisName((AxisNameType)Enum.Parse(typeof(AxisNameType), Enum.GetNames(typeof(AxisNameType))[i]))));
                    }
                    var AxisAlarmStatus = false;
                    for (int i = 0; i < 36; i++)
                    {
                        var TEMP = (GlobalTool.AxisContorl.CardAxisStatus(i));
                        if (((bool)TEMP["ALM"] == true))
                        {
                            AxisAlarmStatus = true;
                            string alarmInfo = string.Format("{0} 异常,设备已自动停机，请检查！", new object[] { GlobalTool.GetAxisNameByAxisID(i) });
                            string EngalarmInfo = string.Format("{0} Abnormal, the device has automatically shut down. Please check！", new object[] { GlobalTool.GetAxisNameByAxisID(i) });
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? alarmInfo : EngalarmInfo, eTitleType.AlrmError);
                            break;
                        }

                    }
                    FrmMain.Instance.AxisAlarm = AxisAlarmStatus;
                    if (AxisAlarmStatus==true)
                    {
                        int a = 1;
                    }
                  
                }

                try
                {
                    if (GlobalTool.SysIni.IsUseBlueVacCheck)
                    {
                        FrmMain.Instance.groupBox5.Visible = true;
                        FrmMain.Instance.pb1.Image = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳1真空) ? imageList1.Images[1] : imageList1.Images[0];
                        FrmMain.Instance.pb2.Image = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳2真空) ? imageList1.Images[1] : imageList1.Images[0];
                        FrmMain.Instance.pb3.Image = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳3真空) ? imageList1.Images[1] : imageList1.Images[0];
                        FrmMain.Instance.pb4.Image = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳4真空) ? imageList1.Images[1] : imageList1.Images[0];



                        FrmMain.Instance.btnSheet1.BackColor = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳1真空) ? Color.Green : Color.Red;
                        FrmMain.Instance.btnSheet2.BackColor = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳2真空) ? Color.Green : Color.Red;
                        FrmMain.Instance.btnSheet3.BackColor = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳3真空) ? Color.Green : Color.Red;
                        FrmMain.Instance.btnSheet4.BackColor = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳4真空) ? Color.Green : Color.Red;

                        //btnSheet1.Text = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳1真空) ? "Off" : "On";
                        //btnSheet2.Text = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳2真空) ? "Off" : "On";
                        //btnSheet3.Text = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳3真空) ? "Off" : "On";
                        //btnSheet4.Text = GlobalTool.ReadOutPutStatus(OutPutNameType.收纳4真空) ? "Off" : "On";

                        FrmMain.Instance.pbv.Image = GlobalTool.ReadInPutStatus(InPutNameType.收纳真空) ? imageList1.Images[1] : imageList1.Images[0];
                    }
                    else
                    {
                        FrmMain.Instance.groupBox5.Visible = false;
                    }
                }
                catch
                { }
                try
                {
                    if (tabControl1.TabPages.Contains(tabPage6) == true)
                        tabControl1.TabPages.Remove(tabPage6);
                }
                catch
                { }

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }



        }
        private void ChangeLb(TextBox lb, string Msg, Color setColor)
        {
            lb.BeginInvoke(new Action(() => { lb.Text = Msg; }));
        }
        private void axisConfirgurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Administrators.ToString())
            {
                IAutomationDevice.FrmAxisConfig frm = new IAutomationDevice.FrmAxisConfig(GlobalTool.AxisContorl);
                frm.ShowDialog();
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        private void gUIGAOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
            {
                IAutomationDevice.FrmAxisController.Instance.SetAxisControlObj(GlobalTool.AxisContorl);
                IAutomationDevice.FrmAxisController.Instance.Show();
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void productionConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
            {
                if (GlobalTool.ProductIni != null && GlobalTool.IsAutoRun == true)
                {
                    产品配置 frm = new 产品配置(GlobalTool.IsAutoRun, GlobalTool.ProductFullName);
                    frm.currentProduct = GlobalTool.ProductIni;
                    // frm.UpdateConfigToUI();
                    frm.ShowDialog();
                    GlobalTool.ProductIni = frm.currentProduct;
                }
                else
                {
                    产品配置 frm = new 产品配置();
                    frm.ShowDialog();
                }

                if (GlobalTool.ProductIni != null)
                {
                    GlobalTool.SysIni.ToolAPickHight = GlobalTool.ProductIni.ToolR_PickPosZ;
                    GlobalTool.SysIni.ToolAPlaceHight = GlobalTool.ProductIni.ToolR_PutPosZA;
                    GlobalTool.SysIni.ToolAPlaceBHight = GlobalTool.ProductIni.ToolR_PutPosZB;

                    GlobalTool.SysIni.ToolBPickHight = GlobalTool.ProductIni.ToolM_PickPosZA;
                    GlobalTool.SysIni.ToolBPickBHight = GlobalTool.ProductIni.ToolM_PickPosZB;
                    GlobalTool.SysIni.ToolBPlaceHight = GlobalTool.ProductIni.ToolM_PutPosZA;
                    GlobalTool.SysIni.ToolBRearPlaceHight = GlobalTool.ProductIni.ToolM_PutPosZB;

                    GlobalTool.SysIni.ToolCPickHight = GlobalTool.ProductIni.ToolL_PickPosZA;
                    GlobalTool.SysIni.ToolCRearPickHight = GlobalTool.ProductIni.ToolL_PickPosZB;
                }
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }



        }


        private void testPlanConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                MyMessageBox.Show("当前系统正在全自动运行无法操作该动作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
            {
                GlobalTool.LogView.LogInfor($"测试条件按钮按下 starfID:{FrmMain.Instance.txtOpID.Text}, WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User} ！", $"Test Plan button click WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text} ！", Color.Black);
                if (GlobalTool.MachineIsEML)
                {
                    Smart_Die_Test.测试条件设定.测试条件设定界面 frm = new 测试条件设定.测试条件设定界面();
                    frm.ShowDialog();
                }
                else
                {
                    Smart_Die_Test.测试条件设定.测试条件设定界面DFB frm = new 测试条件设定.测试条件设定界面DFB();
                    frm.ShowDialog();
                }
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


        private void 设备归位ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalTool.IsOcrVerify = false;
            GlobalTool.IsClearAllChips = false;
            if (FrmMain.Instance.AxisAlarm == true)
            {
                MyMessageBox.Show("机台轴异常无法自动复位！");
                return;
            }
            if (GlobalTool.RunStatus != MachineRunStatu.Stop)
            {
                MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
                return;
            }
            try
            {
                if (手动操作.Instance.IsHandleCreated)
                {
                    if (手动操作.Instance.IsDisposed == false)
                    {
                        手动操作.Instance.Dispose();
                    }
                }
                if (单元操作.Instance.IsHandleCreated)
                {
                    if (单元操作.Instance.IsDisposed == false)
                    {
                        单元操作.Instance.Dispose();
                    }
                }
            }
            catch
            { }
            if (!GlobalTool.GetEQAxisSafe()) return;
            WorkFlow.AllReset();
        }



        private void iO操作ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmIO.Instance.Show();
        }

        private void ssssToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus == MachineRunStatu.Running || GlobalTool.RunStatus == MachineRunStatu.Homing)
            {
                if (GlobalTool.RunStatus == MachineRunStatu.Homing)
                {
                    GlobalTool.LogView.LogInfor("设备复位中，请复位完成后开始", "During device reset, please start after the reset is completed", Color.Red);
                    return;
                }
                if (GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                    return;
                }
            }
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Administrators.ToString())
            {
                frmSetting frm = new frmSetting("HardwareConfig", GlobalTool.EquipSetting, GlobalTool.Path_Equipment_Setting);
                frm.ShowDialog();
                toolStripStatusLabel10.Visible = GlobalTool.EquipSetting.IsEnablePr3008;
                toolStripStatusLabel11.Visible = GlobalTool.EquipSetting.IsEnablePr3008;
                toolStripStatusLabel12.Visible = GlobalTool.EquipSetting.IsEnablePr3008;
                toolStripStatusLabel13.Visible = GlobalTool.EquipSetting.IsEnablePr3008;               

            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void systemConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus == MachineRunStatu.Running || GlobalTool.RunStatus == MachineRunStatu.Homing)
            {
                if (GlobalTool.RunStatus == MachineRunStatu.Homing)
                {
                    GlobalTool.LogView.LogInfor("设备复位中，请复位完成后开始", "During device reset, please start after the reset is completed", Color.Red);
                    return;
                }
                if (GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                    return;
                }
            }
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Administrators.ToString())
            {
                FrmSystemConfiguration frm = new FrmSystemConfiguration();
                frm.ShowDialog();
                try
                {
                    FrmMonitor.Instance.nud_ToolACount.DecimalPlaces = GlobalTool.SysIni.Tool1SettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_BluePinCount.DecimalPlaces = GlobalTool.SysIni.BluePinSettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_ToolBCount.DecimalPlaces = GlobalTool.SysIni.Tool2SettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_ToolCCount.DecimalPlaces = GlobalTool.SysIni.Tool3SettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_PinACount.DecimalPlaces = GlobalTool.SysIni.PinASettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_PinBCount.DecimalPlaces = GlobalTool.SysIni.PinBSettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_RRCount.DecimalPlaces = GlobalTool.SysIni.RightRotationSettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_LRCount.DecimalPlaces = GlobalTool.SysIni.LeftRotationSettingUseCount ? 0 : 2;
                    FrmMonitor.Instance.nud_StageUseCount.DecimalPlaces = GlobalTool.SysIni.StageSettingUseCount ? 0 : 2;

                    FrmMonitor.Instance.nud_ToolACount.Value = GlobalTool.SysIni.Tool1SettingUseCount ? (decimal)GlobalTool.SysIni.Tool1SettingCount : (decimal)GlobalTool.SysIni.Tool1SettingInterVal;
                    FrmMonitor.Instance.nud_BluePinCount.Value = GlobalTool.SysIni.BluePinSettingUseCount ? (decimal)GlobalTool.SysIni.BluePinSettingCount : (decimal)GlobalTool.SysIni.BluePinSettingInterVal;
                    FrmMonitor.Instance.nud_ToolBCount.Value = GlobalTool.SysIni.Tool2SettingUseCount ? (decimal)GlobalTool.SysIni.Tool2SettingCount : (decimal)GlobalTool.SysIni.Tool2SettingInterVal;
                    FrmMonitor.Instance.nud_ToolCCount.Value = GlobalTool.SysIni.Tool3SettingUseCount ? (decimal)GlobalTool.SysIni.Tool3SettingCount : (decimal)GlobalTool.SysIni.Tool3SettingInterVal;
                    FrmMonitor.Instance.nud_PinACount.Value = GlobalTool.SysIni.PinASettingUseCount ? (decimal)GlobalTool.SysIni.PinASettingCount : (decimal)GlobalTool.SysIni.PinASettingInterVal;
                    FrmMonitor.Instance.nud_PinBCount.Value = GlobalTool.SysIni.PinBSettingUseCount ? (decimal)GlobalTool.SysIni.PinBSettingCount : (decimal)GlobalTool.SysIni.PinBSettingInterVal;
                    FrmMonitor.Instance.nud_RRCount.Value = GlobalTool.SysIni.RightRotationSettingUseCount ? (decimal)GlobalTool.SysIni.RightRotationSettingCount : (decimal)GlobalTool.SysIni.RightRotationSettingInterVal;
                    FrmMonitor.Instance.nud_LRCount.Value = GlobalTool.SysIni.LeftRotationSettingUseCount ? (decimal)GlobalTool.SysIni.LeftRotationSettingCount : (decimal)GlobalTool.SysIni.LeftRotationSettingInterVal;
                    FrmMonitor.Instance.nud_StageUseCount.Value = GlobalTool.SysIni.StageSettingUseCount ? (decimal)GlobalTool.SysIni.StageUseCount : (decimal)GlobalTool.SysIni.StageUseInterVal;
                    FrmMonitor.Instance.nud_ToolACurrentCount.Visible = GlobalTool.SysIni.Tool1SettingUseCount;
                    FrmMonitor.Instance.nud_ToolBCurrentCount.Visible = GlobalTool.SysIni.Tool2SettingUseCount;
                    FrmMonitor.Instance.nud_ToolCCurrentCount.Visible = GlobalTool.SysIni.Tool3SettingUseCount;
                    //FrmMonitor.Instance.nud_BluePinCurrentCount.Visible = GlobalTool.SysIni.BluePinSettingUseCount;
                    FrmMonitor.Instance.nud_LRCurrentCount.Visible = GlobalTool.SysIni.LeftRotationSettingUseCount;
                    FrmMonitor.Instance.nud_RRCurrentCount.Visible = GlobalTool.SysIni.RightRotationSettingUseCount;
                    FrmMonitor.Instance.nud_PinACurrentCount.Visible = GlobalTool.SysIni.PinASettingUseCount;
                    FrmMonitor.Instance.nud_PinBCurrentCount.Visible = GlobalTool.SysIni.PinBSettingUseCount;
                    //FrmMonitor.Instance.numericUpDown9.Visible = GlobalTool.SysIni.StageSettingUseCount;

                    FrmMonitor.Instance.lbTool1Time.Visible = !GlobalTool.SysIni.Tool1SettingUseCount;
                    FrmMonitor.Instance.lbTool2Time.Visible = !GlobalTool.SysIni.Tool2SettingUseCount;
                    FrmMonitor.Instance.lbTool3Time.Visible = !GlobalTool.SysIni.Tool3SettingUseCount;
                    FrmMonitor.Instance.lbBlueTime.Visible = !GlobalTool.SysIni.BluePinSettingUseCount;
                    FrmMonitor.Instance.lbLRTime.Visible = !GlobalTool.SysIni.LeftRotationSettingUseCount;
                    FrmMonitor.Instance.lbRRTime.Visible = !GlobalTool.SysIni.RightRotationSettingUseCount;
                    FrmMonitor.Instance.lbPinATime.Visible = !GlobalTool.SysIni.PinASettingUseCount;
                    FrmMonitor.Instance.lbPinBTime.Visible = !GlobalTool.SysIni.PinBSettingUseCount;
                    FrmMonitor.Instance.lbStageTime.Visible = !GlobalTool.SysIni.StageSettingUseCount;



                    FrmMonitor.Instance.nud_LoadScrewCount.Visible = GlobalTool.SysIni.LoadScrewSettingUseCount;
                    FrmMonitor.Instance.nud_UnLoadScrewCount.Visible = GlobalTool.SysIni.UnLoadScrewSettingUseCount;
                    FrmMonitor.Instance.lbLoadScrewTime.Visible = !GlobalTool.SysIni.LoadScrewSettingUseCount;
                    FrmMonitor.Instance.lbUnLoadScrewTime.Visible = !GlobalTool.SysIni.UnLoadScrewSettingUseCount;

                    FrmMonitor.Instance.nudRCleanCount.Value = (int)GlobalTool.SysIni.AutoCleanMaxCountR;
                    FrmMonitor.Instance.nudLCleanCount.Value = (int)GlobalTool.SysIni.AutoCleanMaxCountL;
                    FrmMonitor.Instance.nud_LoadScrewCount.Value = GlobalTool.SysIni.LoadScrewSettingUseCount ? (decimal)GlobalTool.SysIni.LoadScrewUseCount : (decimal)GlobalTool.SysIni.LoadScrewUseInterVal;
                    FrmMonitor.Instance.nud_UnLoadScrewCount.Value = GlobalTool.SysIni.UnLoadScrewSettingUseCount ? (decimal)GlobalTool.SysIni.UnLoadScrewUseCount : (decimal)GlobalTool.SysIni.UnLoadScrewUseInterVal;

                    if (GlobalTool.SysIni.AutoCleanPinModeEnable == false)
                    {
                        FrmMonitor.Instance.tabControl4.TabPages.Remove(FrmMonitor.Instance.tabPage9);
                    }
                    else
                    {
                        if (FrmMonitor.Instance.tabControl4.TabPages.Contains(FrmMonitor.Instance.tabPage9) == false)
                            FrmMonitor.Instance.tabControl4.TabPages.Add(FrmMonitor.Instance.tabPage9);
                    }

                    FrmMain.Instance.ucSplitLine_V20.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
                    FrmMain.Instance.ucSplitLine_V19.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
                    FrmMain.Instance.ucSplitLine_V21.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
                    FrmMain.Instance.ucSplitLine_V22.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);
                    FrmMain.Instance.ucSplitLine_V23.Size = new Size(1, GlobalTool.SysIni.TOModeEnable ? 184 : 110);


                    FrmMain.Instance.label77.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.numericUpDown10.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.textBox7.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.label75.Visible = GlobalTool.SysIni.TOModeEnable;

                    FrmMain.Instance.label73.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.numericUpDown8.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.textBox6.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.label1.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.ucSplitLine_H20.Visible = GlobalTool.SysIni.TOModeEnable;
                    FrmMain.Instance.ucSplitLine_H27.Visible = GlobalTool.SysIni.TOModeEnable;
                }
                catch
                { }
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void TecControl()
        {
            try
            {
                if (GlobalTool.CurrentTestPlanParameter.IsAutoSwitchTemptrue == false) return;

                Action<double, WorkStation> action = new Action<double, WorkStation>((TargetValue, workStation) =>
                {
                    GlobalTool.Tcm1031[workStation].TargetValue = TargetValue;

                    GlobalTool.SetPID(TargetValue + GlobalTool.Offset(TargetValue, workStation), workStation);
                    GlobalTool.Tcm1031[workStation].TargetTemp_Adjust(TargetValue + GlobalTool.Offset(TargetValue, workStation));
                    bool FindMode = false;
                    GlobalTool.Tcm1031[workStation].TCM_OutPutMode_SET((int)GlobalTool.TECOutMode(TargetValue, workStation, ref FindMode));
                    if (FindMode == false)
                    {
                        MyMessageBox.Show(workStation + "指定温度未找到补偿设置，无法控温！");
                        return;
                    }

                    GlobalTool.Tcm1031[workStation].TCM_OutputStatus_SET(1);
                    GlobalTool.StartTecSafeWatch(workStation, TargetValue);

                    if (GlobalTool.IsNeedAirWork(TargetValue, workStation))
                    {
                        GlobalTool.SetOutPut((workStation == WorkStation.RightStageA || workStation == WorkStation.RightStageB) ? OutPutNameType.Platform_A_Air : OutPutNameType.Platform_B_Air, true);
                    }

                    //若开启控低温自动吹气
                    if (GlobalTool.SysIni.IsPutAutoBlow)
                    {
                        if (TargetValue < 0)
                        {
                            DialogResult DiaRes = MyMessageBox.Show("当前控温温度低于0度，请确认是否开启吸嘴吹气？", "提示", MessageBoxButtons.YesNo);
                            if (DiaRes == DialogResult.Yes)
                            {
                                //吸嘴回到安全位置
                              if(  GlobalTool.EQGoToSafePostion()==false)return;
                                //吸嘴关闭真空并打开吹气
                                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, false);
                                Thread.Sleep(50);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);
                                Thread.Sleep(50);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, false);
                                Thread.Sleep(50);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, true);
                                Thread.Sleep(50);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, true);
                                Thread.Sleep(50);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, true);

                                GlobalTool.LogView.LogInfor(workStation + "控温低于0度，开始进行吹气！", workStation + "the temperature control is below 0 degrees, perform automatic blowing！", Color.Black);
                                倒计时界面 CountDownForm = new 倒计时界面();
                                CountDownForm.ShowDialog();
                            }
                            else
                            {
                                GlobalTool.LogView.LogInfor(workStation + "控温低于0度，不进行自动吹气！", workStation + "the temperature control is below 0 degrees, do not perform automatic blowing！", Color.Black);
                            }
                        }
                    }
                });

                action.Invoke(GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA, WorkStation.LeftStageA);
                System.Threading.Thread.Sleep(200);
                action.Invoke(GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA, WorkStation.RightStageA);

                this.Invoke(new Action(() =>
                {
                    FrmMain.Instance.numericUpDown4.Value = (decimal)GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA;
                    FrmMain.Instance.numericUpDown6.Value = (decimal)GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA;
                }));

                if (GlobalTool.EquipSetting.IsWatchTec)
                {
                    DateTime StartTime = DateTime.Now;
                    GlobalTool.EquipSetting.IsWatchTec = false;
                    new Task(new Action(() =>
                    {
                        while (true)
                        {
                            if (DateTime.Now.Subtract(StartTime).TotalSeconds > 50)
                            {
                                GlobalTool.EquipSetting.IsWatchTec = true;
                                break;
                            }
                        }
                    })).Start();
                }
            }
            catch (Exception)
            {
                MyMessageBox.Show("温度控制异常");
            }

        }

        private bool IsStopRefresh = false;

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            try
            {
                //  return;

                if (IsStopRefresh == false)
                {
                    UpdateAll();
                    UpdateNGContiunsInfor();
                }

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            try
            {
                string Newstring = STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigName.Replace("_Lumentum Customized", "");
                //STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo.Replace("_AOI Customized", "");
                STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigName = Newstring + "_Lumentum Customized";
                //STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo += "_AOI Customized";
            }
            catch
            { }
            timer1.Start();

        }

        private void ResetNGCountContiuns()
        {
            GlobalTool.NGCountContiuns = 0;
            GlobalTool.RightANGCountContiuns = 0;
            GlobalTool.RightBNGCountContiuns = 0; ;
            GlobalTool.LeftANGCountContiuns = 0;
            GlobalTool.LeftBNGCountContiuns = 0; ;
        }
        private void UpdateNGContiunsInfor()
        {
            FrmMonitor.Instance.lbAllTestReslutContuineNG.Text = GlobalTool.NGCountContiuns.ToString();
            FrmMonitor.Instance.lbAllTestReslutRightAContuineNG.Text = GlobalTool.RightANGCountContiuns.ToString();
            FrmMonitor.Instance.lbAllTestReslutLeftAContuineNG.Text = GlobalTool.LeftANGCountContiuns.ToString();
        }
        private bool ReJugdgCountiunNG()
        {
            if (GlobalTool.SysIni.IsJudgSigleStationContiunsNGCount)
            {
                if (GlobalTool.RightANGCountContiuns > GlobalTool.SysIni.SigleStationContiunsNGCount)
                {
                    STD_IFrameWork.cFrameWork.SetTitleInfo(String.Format((Properties.Settings.Default.DefaultLanguage == "" ? "{0}测试结果连续 {1} 个数NG超标！": "{0} Test results have exceeded the limit for {1} consecutive NG occurrences!"), new object[] { DATAStationAB.RightStageA, GlobalTool.RightANGCountContiuns }), eTitleType.AlrmError);
                    MyMessageBox.Show(String.Format("{0}测试结果连续 {1} 个数NG超标！", new object[] { DATAStationAB.RightStageA, GlobalTool.RightANGCountContiuns }));
                    return false;
                }

                if (GlobalTool.LeftANGCountContiuns > GlobalTool.SysIni.SigleStationContiunsNGCount)
                {
                    STD_IFrameWork.cFrameWork.SetTitleInfo(String.Format((Properties.Settings.Default.DefaultLanguage == "" ? "{0}测试结果连续 {1} 个数NG超标！" : "{0} Test results have exceeded the limit for {1} consecutive NG occurrences!"), new object[] { DATAStationAB.LeftStageA, GlobalTool.LeftANGCountContiuns }), eTitleType.AlrmError);
                    MyMessageBox.Show(String.Format("{0}测试结果连续 {1} 个数NG超标！", new object[] { DATAStationAB.LeftStageA, GlobalTool.LeftANGCountContiuns }));
                    return false;
                }

            }
            if (GlobalTool.SysIni.IsJudgContiunsNGCount)
            {
                if (GlobalTool.NGCountContiuns > GlobalTool.SysIni.ContiunsNGCount)
                {
                    STD_IFrameWork.cFrameWork.SetTitleInfo((Properties.Settings.Default.DefaultLanguage == "" ? "测试结果连续 NG 个数超标！": "The number of consecutive NG test results exceeds the standard"), eTitleType.AlrmError);
                    MyMessageBox.Show("测试结果连续 NG 个数超标！");
                    return false;
                }
            }
            return true;
        }


        private void 手动操作ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                return;
            }
            if (GlobalTool.IsLoadProductConfig1 == false || GlobalTool.IsLoadProductConfig2 == false)
            {
                MyMessageBox.Show("请先选择位置文件和测试条件进行手动操作！");
                return;
            }
            手动操作.Instance.Show();
        }

        private System.Threading.ManualResetEvent MainThreadManualResetEvent = new ManualResetEvent(true);

        #region 不用了

        public void RunLoadCameraThread()
        {
            while (GlobalTool.IsAutoRun)
            {

                System.Threading.Thread.Sleep(10);
                MainThreadManualResetEvent.WaitOne();
                try
                {
                    WorkFlow.LoadStationWorkingRun();
                }
                catch (Exception exp)
                {
                    //  GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
                }
            }
        }
        public void RunLoadThread()
        {
            while (GlobalTool.IsAutoRun)
            {
                //    if (AxisAlarm) return;
                System.Threading.Thread.Sleep(10);
                MainThreadManualResetEvent.WaitOne();
                try
                {
                    WorkFlow.LoadRightGantryRun();
                }
                catch (Exception exp)
                {
                    //  GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
                }
            }
        }
        public void RunMidTransThread()
        {
            while (GlobalTool.IsAutoRun)
            {
                // if (AxisAlarm) return;
                System.Threading.Thread.Sleep(10);
                MainThreadManualResetEvent.WaitOne();
                try
                { WorkFlow.MidTransportRun(); }
                catch (Exception exp)
                {
                    //GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
                }
            }
        }

        public void RunUnLoadThread()
        {
            WorkFlow.RunAutomaticUnloadDispatcher(MainThreadManualResetEvent);
        }
        public void RunRightRotationThread()
        {
            while (GlobalTool.IsAutoRun)
            {
                //   if (AxisAlarm) return;
                System.Threading.Thread.Sleep(10);
                MainThreadManualResetEvent.WaitOne();
                try
                {
                    WorkFlow.RightRoationRun();
                }
                catch (Exception exp)
                {
                    // GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
                }
            }
        }
        public void RunLeftRoationThread()
        {

            while (GlobalTool.IsAutoRun)
            {
                System.Threading.Thread.Sleep(10);
                MainThreadManualResetEvent.WaitOne();
                //  if (AxisAlarm) return;
                try
                {
                    WorkFlow.LeftRoationRun();
                }
                catch (Exception exp)
                {
                    //GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
                }

            }
        }

        #endregion

        int ColDeviceAlrmIndex = 0;
        int ColDeviceAlrmIndex1 = 0;

        private bool IsCheckDewPoint()
        {
            if (GlobalTool.EquipSetting.IsCheckDewPoint)
            {

                if (GlobalTool.ReadInPutStatus(InPutNameType.露点仪报警) == true)
                {
                    FrmMain.Instance.WorkFlow_TriggerPause("露点仪异常，请检查压缩空气", "Dew point meter is abnormal, please check the compressed air");
                    try
                    {
                        GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(0);
                        GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(0);
                    }
                    catch
                    { }
                    //  MyMessageBox.Show("露点仪异常，请检查压缩空气！"); return false;
                }

                if (GlobalTool.ReadInPutStatus(InPutNameType.漏液检测) == (GlobalTool.EquipSetting.SingalRevse == false ? false : true))
                {
                    FrmMain.Instance.WorkFlow_TriggerPause("机台存在漏液,请检修！", "The machine is leaking, please repair it");
                    try
                    {
                        GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(0);
                        GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(0);
                        GlobalTool.SetOutPut(OutPutNameType.插座4开关, false);
                        GlobalTool.SetOutPut(OutPutNameType.插座4开关_关, false);
                        GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(0);
                        GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(0);
                    }
                    catch (Exception)
                    { }
                    //  MyMessageBox.Show("露点仪异常，请检查压缩空气！"); return false;
                }

                if (GlobalTool.ReadInPutStatus(InPutNameType.水冷机报警) == true)
                {
                    if (ColDeviceAlrmIndex == 200)
                    {
                        ColDeviceAlrmIndex = 0;
                        FrmMain.Instance.WorkFlow_TriggerPause("水冷机异常", "Abnormal water cooling machine");
                        GlobalTool.SetOutPut(OutPutNameType.插座4开关, false);
                        try
                        {
                            GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(0);
                            GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(0);
                        }
                        catch
                        { }
                        // MyMessageBox.Show("水冷机异常，请检查压缩空气！"); return false;
                    }
                    ColDeviceAlrmIndex++;

                }
                else
                    ColDeviceAlrmIndex = 0;
                if (GlobalTool.ReadInPutStatus(InPutNameType.水冷机流量) == false)
                {
                    if (ColDeviceAlrmIndex1 == 2)
                    {
                        ColDeviceAlrmIndex1 = 0;
                        FrmMain.Instance.WorkFlow_TriggerPause("水冷机流量异常", "Water Cooler Abnormal");
                        //  GlobalTool.SetOutPut(OutPutNameType.插座4开关, true);
                        try
                        {
                            GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(0);
                            GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(0);
                        }
                        catch
                        { }
                        // MyMessageBox.Show("水冷机流量异常，请检查压缩空气！"); return false;
                    }
                    ColDeviceAlrmIndex1++;

                }
                else
                {
                    ColDeviceAlrmIndex1 = 0;
                }
            }

            return true;
            return true;


        }

        private void IsAir_Vaccum_NitrogenOK()
        {
            try
            {

                if (GlobalTool.EquipSetting.IsUsePunp &&
             GlobalTool.CurrentTestPlanParameter.PunpTemperature >= 5 &&
             GlobalTool.CurrentTestPlanParameter.PunpTemperature <= 30 &&
             GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    if (Math.Abs(GlobalTool.Punp.punp.ReadTemperature() - GlobalTool.Punp.punp.ReadTargetTemperature()) > 2)
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("冷却机温度与目标温度过大，请检查冷却机", "The temperature of the cooling machine is too high compared to the target temperature. Please check the cooling machine");
                        //MyMessageBox.Show("冷却机温度与目标温度过大，请检查冷却机"); return false;
                    }

                }
                //  return true;
                if (GlobalTool.EquipSetting.IsCheckVac_Air_N && GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    if (GlobalTool.ReadInPutStatus(InPutNameType.Total_Air_Sensor) == false)
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("压缩空气异常，请检查压缩空气", "Compressed air supply error");
                        //   MyMessageBox.Show("压缩空气异常，请检查压缩空气！"); return false;
                    }
                    if (GlobalTool.ReadInPutStatus(InPutNameType.Totoal_Vaccum_Sensor) == false)
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("真空异常，请检查真空异常！", "Vacuum supply error");
                        // MyMessageBox.Show("真空异常，请检查真空异常！"); return false;
                    }
                    if ( GlobalTool.ReadInPutStatus(InPutNameType.Totoal_Nitrogen_Sensor) == false)
                    {
                        FrmMain.Instance.WorkFlow_TriggerPause("氮气异常，请检查氮气异常！", "Nitrogen supply error");
                        //   MyMessageBox.Show("氮气异常，请检查氮气异常！"); return false;
                    }
                }

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

            //  return true;
        }
        private void UpdateRankToExcle()
        {

        }

        System.Diagnostics.Stopwatch Stopwatch = new System.Diagnostics.Stopwatch();

        private bool waitingForUnloadStop;
        private async void btnEMS_Click(object sender, EventArgs e)
        {
            if (waitingForUnloadStop) return;
            GlobalTool.LogView.LogInfor($"清料按钮按下 starfID:{FrmMain.Instance.txtOpID.Text}, WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User} ！", $"Clear button click WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text} ！", Color.Black);

            if (IsFromClosingStop == false)
            {
                if (GlobalTool.IsAutoRun == true && FrmMain.Instance.IsClearStop == false)
                {
                    if (MyMessageBox.Show("是否结束自动生产？", "", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    { return; }
                    if (FrmMain.Instance.IsClearStop == false)
                    {
                        if (GlobalTool.IsJudgkillCurrentProduct == false)
                        {
                            GlobalTool.Judgcontinue();
                        }
                        WorkFlow.IsNeedClear = true;
                        FrmMain.Instance.IsClearStop = false;
                        return;
                    }

                }
            }
            WorkFlow.StopAutomaticUnloadDispatch();
            bool closingStop = IsFromClosingStop;
            if (!closingStop)
            {
                waitingForUnloadStop = true;
                try { await Task.Run(() => WorkFlow.WaitForAutomaticUnloadExit(1000)); }
                finally { waitingForUnloadStop = false; }
            }
            bool unloadCanFinalize = WorkFlow.TryClearPendingUnload(null, out string unloadStopReason);
            if (!unloadCanFinalize)
                GlobalTool.LogView.LogInfor(unloadStopReason, unloadStopReason, Color.Red);
            if (IsFromClosingStop == false && unloadCanFinalize)
            {
                if (GlobalTool.IsJudgkillCurrentProduct == true)
                {
                    string file = "C:\\LIV\\Config\\机台运行辅助信息.mdb";
                    if (System.IO.File.Exists(file))
                    {
                        new Thread(() =>
                        {
                            List<string> mdblist = new List<string>();
                            string MainPath = GlobalTool.DataSavePathString + "\\" + GlobalTool.DataSavePathString2 + "\\" + "Summary\\TotalSummary\\";
                            OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + "C:\\LIV\\Config\\机台运行辅助信息.mdb");
                            conn.Open();
                            string sql = "UPDATE 档案记录 SET IsLotEnd='1' Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'and FileIndex='" + WorkFlow.MdbFileIndex + "'";

                            OleDbCommand command = new OleDbCommand(sql, conn);
                            command.ExecuteNonQuery();
                            DataSet ds = new DataSet();
                            sql = "SELECT * FROM 档案记录 Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'";
                            OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                            od.Fill(ds);

                            if (ds.Tables[0].Rows.Count > 0)
                            {

                                ds.Clear();

                                sql = "SELECT FilePath FROM 档案记录 Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'AND IsLotEnd ='1'";
                                od = new OleDbDataAdapter(sql, conn);
                                od.Fill(ds);
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    mdblist.Add(MainPath + ds.Tables[0].Rows[i]["FilePath"].ToString());
                                }

                            }
                            conn.Close();
                            GlobalTool.SearchProductInfoTest(mdblist);
                            try
                            {
                                GlobalTool.LeftAlgorithm.DisposeCollect();
                                GlobalTool.RightAlgorithm.DisposeCollect();
                                GlobalTool.ResetCount();
                            }
                            catch
                            { }
                            GlobalTool.SystemStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                        }).Start();
                    }
                        
                    GlobalTool.IsJudgkillCurrentProduct = false;
                }
            }
            AbortAutoRunThread(leaveUnloadToExit: !closingStop);
            IsFromClosingStop = false;
            GlobalTool.IsAutoRun = false;
            GC.Collect();
            FrmMain.Instance.numericUpDown3.Value = (decimal)WorkFlow.IDIndex;
            if (unloadCanFinalize)
            {
                GlobalTool.LogView.LogInfor("设备已经退出自动流程！", "The device has exited the automatic process！", Color.Red);
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "设备已经退出自动流程.........": "The device has exited the automatic process！", STD_IFrameWork.eTitleType.Completed);
            }
            else
                STD_IFrameWork.cFrameWork.SetTitleInfo(unloadStopReason, STD_IFrameWork.eTitleType.AlrmError);
            GlobalTool.RunStatus = MachineRunStatu.Stop;
            WorkFlow.IsNeedClear = false;
            FrmMain.Instance.btnStart.BackColor = Color.Green;
            FrmStorage.Instance.sheetRank1.SetEnable(true);
            FrmStorage.Instance.sheetRank2.SetEnable(true);
            FrmStorage.Instance.sheetRank3.SetEnable(true);
            FrmStorage.Instance.sheetRank4.SetEnable(true);

            FrmMain.Instance.btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start));
            FrmMain.Instance.btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start));
            GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);
           
        }
        private void AbortAutoRunThread(bool leaveUnloadToExit = false)
        {

            //GlobalTool.AbortTecAutoRunWatch();
            try
            {
                if (GlobalTool.LoadCameraThread != null)
                {
                    GlobalTool.LoadCameraThread.Abort();
                    GlobalTool.LoadCameraThread.DisableComObjectEagerCleanup();
                    GlobalTool.LoadCameraThread = null;
                }
            }
            catch
            { }

            try
            {
                WorkFlow.LocationEvent.Set();
                if (GlobalTool.LoadRightGantryThread != null)
                {
                    GlobalTool.LoadRightGantryThread.Abort();
                    GlobalTool.LoadRightGantryThread.DisableComObjectEagerCleanup();
                    GlobalTool.LoadRightGantryThread = null;
                }
            }
            catch
            { }
            try
            {
                if (GlobalTool.MidGantryThread != null)
                {
                    GlobalTool.MidGantryThread.Abort();
                    GlobalTool.MidGantryThread.DisableComObjectEagerCleanup();
                    GlobalTool.MidGantryThread = null;
                }
            }
            catch { }
            try
            {
                if (!leaveUnloadToExit && GlobalTool.UnLoadLeftGantry != null)
                {
                    GlobalTool.UnLoadLeftGantry.Abort();
                    GlobalTool.UnLoadLeftGantry.DisableComObjectEagerCleanup();
                    GlobalTool.UnLoadLeftGantry = null;
                }
            }
            catch
            { }
            try
            {
                if (GlobalTool.RightRoationThread != null)
                {
                    GlobalTool.RightRoationThread.Abort();
                    GlobalTool.RightRoationThread.DisableComObjectEagerCleanup();
                    GlobalTool.RightRoationThread = null;
                }
            }
            catch
            { }
            try
            {
                if (GlobalTool.LeftRoationThread != null)
                {
                    GlobalTool.LeftRoationThread.Abort();
                    GlobalTool.LeftRoationThread.DisableComObjectEagerCleanup();
                    GlobalTool.LeftRoationThread = null;
                }
            }
            catch
            { }
            try
            {
                if (WorkFlow.LoadCameraLocationThread != null)
                {
                    WorkFlow.LoadCameraLocationThread.Abort();
                    WorkFlow.LoadCameraLocationThread.DisableComObjectEagerCleanup();
                    WorkFlow.LoadCameraLocationThread = null;
                }
            }
            catch
            { }
            try
            {
                WorkFlow.LoadCameraLocationThread?.Abort();
                WorkFlow.LoadCameraLocationThread?.DisableComObjectEagerCleanup();
                WorkFlow.LoadCameraLocationThread = null;
            }
            catch
            { }
        }
        private void CloseSMU()
        {
            frmSMU.Invoke(new Action(() =>
            {
                frmSMU?.Close();

            }));

        }
        public IStelightSMU.SmuTestRunFrm frmSMU = null;
        private void 源表测试ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
                {
                    frmSMU = new IStelightSMU.SmuTestRunFrm(GlobalTool.RightSMU, GlobalTool.LeftSMU);
                    Screen[] sc = Screen.AllScreens;
                    for (int i = 0; i < Screen.AllScreens.Length; i++)
                    {
                        if (sc[i].Primary == true)
                        {
                            frmSMU.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                        }
                    }
                    try
                    {
                        GlobalTool.SendCmdPLimitWatch(DATAStation.RightStage);
                        GlobalTool.SendCmdPLimitWatch(DATAStation.LeftStage);
                    }
                    catch
                    { }
                    frmSMU.Show();
                }
                else
                {
                    MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            { }
        }



        private bool IsFromClosingStop = false;
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (System.IO.File.Exists(Application.StartupPath + "\\LayOut.maincongfig"))
                    System.IO.File.Delete(Application.StartupPath + "\\LayOut.maincongfig");
                string configFile = Application.StartupPath + "\\LayOut.maincongfig";
                dockPanel1.SaveAsXml(configFile);
            }
            catch
            { }
            IsFromClosingStop = true;
            btnEMS.PerformClick();
            GlobalTool.ShutdownLightControl();

            try
            {
                System.IO.Ports.SerialPort sp = new SerialPort();
                sp.PortName = "COM" + GlobalTool.EquipSetting.LowTestZAdrr;
                sp.Close();
                sp.Open();
                sp.Close();
            }
            catch
            { }
            try
            {
                WorkFlow.LoadCameraLocationThread?.Abort();
            }
            catch { }
            IsStopRefresh = true;
            FrmDataShow.Instance.Dispose();
            FrmIO.Instance.Dispose();
            手动操作.Instance.IsStopRefresh = false;
            手动操作.Instance.Dispose();
            //GlobalTool.LogView.CloseLog();



        }
        private void 单元测试ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行全自动生产！");
                return;
            }
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                return;
            }
            if (GlobalTool.IsAutoRun)
            {
                GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                return;
            }
            if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Administrators.ToString())
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (GlobalTool.IsLoadProductConfig1 == false || GlobalTool.IsLoadProductConfig2 == false)
            {
                MyMessageBox.Show("请先选择位置文件和测试条件进行手动操作！");
                return;
            }

            单元操作.Instance.Show();

        }


        private void UpdateUnLoadUI()
        {
            List<cSingleAreaRankSetting> tmp = FrmStorage.Instance.sheetRank1.GetParmeter();
            for (int j = 0; j < tmp.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp[j].AreaName)
                    {
                        tmp[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank1.AearRankSet = GlobalTool.SheetAreaCollectIni.Sheet1AearSettingCollection;

            FrmStorage.Instance.sheetRank1.SetParmeter(tmp);

            List<cSingleAreaRankSetting> tmp1 = FrmStorage.Instance.sheetRank2.GetParmeter();
            for (int j = 0; j < tmp1.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp1[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp1[j].AreaName)
                    {
                        tmp1[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank2.AearRankSet = GlobalTool.SheetAreaCollectIni.Sheet2AearSettingCollection;

            FrmStorage.Instance.sheetRank2.SetParmeter(tmp1);

            List<cSingleAreaRankSetting> tmp2 = FrmStorage.Instance.sheetRank3.GetParmeter();
            for (int j = 0; j < tmp2.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp2[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp2[j].AreaName)
                    {
                        tmp2[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank3.AearRankSet = GlobalTool.SheetAreaCollectIni.Sheet3AearSettingCollection;
            FrmStorage.Instance.sheetRank3.SetParmeter(tmp2);



            List<cSingleAreaRankSetting> tmp3 = FrmStorage.Instance.sheetRank4.GetParmeter();
            for (int j = 0; j < tmp3.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp3[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp3[j].AreaName)
                    {
                        tmp3[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank4.AearRankSet = GlobalTool.SheetAreaCollectIni.Sheet4AearSettingCollection;

            FrmStorage.Instance.sheetRank4.SetParmeter(tmp3);

            tmp3.Clear();
            tmp3 = FrmStorage.Instance.sheetRank5.GetParmeter();
            for (int j = 0; j < tmp3.Count; j++)
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                {
                    if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName == tmp3[j].SheetName && GlobalTool.SheetAreaCollectIni.StotageSetting[i].AreaName == tmp3[j].AreaName)
                    {
                        tmp3[j].RankName = GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName;
                    }
                }
            }
            FrmStorage.Instance.sheetRank5.AearRankSet = GlobalTool.SheetAreaCollectIni.SheetAearSettingCollection_Unload;

            FrmStorage.Instance.sheetRank5.SetParmeter(tmp3);
        }



        private void 探测器校准ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Administrators.ToString())
            {
                FrmPowerDetectCaliration frm = new FrmPowerDetectCaliration();
                frm.ShowDialog();

            }
            else
            {

                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void label36_DoubleClick(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsUsePunp)
            {
                label35.Visible = true;
                label36.Visible = true;
                label36.Text = GlobalTool.ReadAdc().ToString("0.0");
            }
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label59_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void label59_MouseLeave(object sender, EventArgs e)
        {

        }

        private void label59_MouseEnter(object sender, EventArgs e)
        {

        }

        private void 数据导出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsAutoRun)
            {
                MyMessageBox.Show("请等待系统停止后在操作！");
                return;
            }
            WorkFlow.TotoalTestItemValue.Clear();

            GlobalTool.DeviceInfor = STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo;
            GlobalTool.LotNo = FrmMain.Instance.txtLotNo.Text;
            GlobalTool.Wafer = FrmMain.Instance.txtWaferNo.Text;
            GlobalTool.OpName = FrmMain.Instance.txtOpID.Text;
            GlobalTool.TypeString = FrmMain.Instance.txt_WO.Text;
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "*|*.mdb";
            op.Multiselect = true;
            if (op.ShowDialog() == DialogResult.OK)
            {
                new Thread(() => { GlobalTool.SearchProductInfoTest(op.FileNames.ToList(), false,true); }).Start();
            }
        }

        private void HelptoolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void 图形及数据分析ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process process = new System.Diagnostics.Process();
                process.StartInfo.FileName = Application.StartupPath + "\\Stelight_Die_Test_SQL.exe"; //"输入完整的路径"
                process.Start();
            }
            catch
            { }
        }

        private void 运行信息查看ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RunLogQury frm = new RunLogQury();
            frm.Show();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 4)
            {
                // ucProductionCount1.UpdateInfor();
            }
        }

        private void 点检ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行TO操作！");
                return;
            }
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                return;
            }

            if (GlobalTool.ProductIni != null)
            {               
                tabControl1.SelectedIndex = 0;
            }
            else
                MyMessageBox.Show("请先选择位置文件后再进行TO操作！");

            if (单元操作.Instance.IsHandleCreated)
            {
                if (单元操作.Instance.IsDisposed == false)
                {
                    单元操作.Instance.Dispose();
                }
            }
            if (MatrixSwitchConfig.Instance.IsHandleCreated)
            {
                if (MatrixSwitchConfig.Instance.IsDisposed == false)
                {
                    MatrixSwitchConfig.Instance.Dispose();
                }
            }
        }

        private void referenceStandardToolStripMenuItem_Click(object sender, EventArgs e)
        {
          ;
        }
        private void 全局补偿系数设定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            全局补偿参数设定 frm = new 全局补偿参数设定();
            frm.ShowDialog();
        }
        private void 清除报警ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalTool.IsOcrVerify = false;
            GlobalTool.IsClearAllChips = false;
            GlobalTool.LogView.LogInfor($"停止按钮按下 starfID:{FrmMain.Instance.txtOpID.Text}, WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User} ！", $"Stop button click WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text} ！", Color.Black);

            if (IsFromClosingStop == false)
            {
                if (GlobalTool.IsAutoRun == true && FrmMain.Instance.IsClearStop == false)
                {
                    if (MyMessageBox.Show("是否结束自动生产？", "", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    { return; }

                    if (FrmMain.Instance.IsClearStop == false)
                    {
                        if (GlobalTool.IsJudgkillCurrentProduct == false)
                        {
                            GlobalTool.Judgcontinue();
                        }
                        WorkFlow.IsNeedClear = true;
                        FrmMain.Instance.IsClearStop = false;
                        return;
                    }

                }
            }
            if (IsFromClosingStop == false)
            {
                if (GlobalTool.IsJudgkillCurrentProduct == true)
                {
                    string file = "C:\\LIV\\Config\\机台运行辅助信息.mdb";
                    if (System.IO.File.Exists(file))
                    {
                        new Thread(() =>
                        {
                            List<string> mdblist = new List<string>();
                            string MainPath = GlobalTool.DataSavePathString + "\\" + GlobalTool.DataSavePathString2 + "\\" + "Summary\\TotalSummary\\";
                            OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + "C:\\LIV\\Config\\机台运行辅助信息.mdb");
                            conn.Open();
                            string sql = "UPDATE 档案记录 SET IsLotEnd='1' Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'and FileIndex='" + WorkFlow.MdbFileIndex + "'";

                            OleDbCommand command = new OleDbCommand(sql, conn);
                            command.ExecuteNonQuery();
                            DataSet ds = new DataSet();
                            sql = "SELECT * FROM 档案记录 Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'";
                            OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                            od.Fill(ds);

                            if (ds.Tables[0].Rows.Count > 0)
                            {

                                ds.Clear();

                                sql = "SELECT FilePath FROM 档案记录 Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'AND IsLotEnd ='1'";
                                od = new OleDbDataAdapter(sql, conn);
                                od.Fill(ds);
                                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                {
                                    mdblist.Add(MainPath + ds.Tables[0].Rows[i]["FilePath"].ToString());
                                }

                            }
                            conn.Close();
                            GlobalTool.SearchProductInfoTest(mdblist);
                            try
                            {
                                GlobalTool.LeftAlgorithm.DisposeCollect();
                                GlobalTool.RightAlgorithm.DisposeCollect();
                                GlobalTool.ResetCount();
                            }
                            catch
                            { }
                            GlobalTool.SystemStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                        }).Start();
                    }
                        

                    GlobalTool.IsJudgkillCurrentProduct = false;
                }
            }
            AbortAutoRunThread();
            IsFromClosingStop = false;
            GlobalTool.IsAutoRun = false;
            GC.Collect();
            FrmMain.Instance.numericUpDown3.Value = (decimal)WorkFlow.IDIndex;
            GlobalTool.LogView.LogInfor("设备已经退出自动流程！", "The device has exited the automatic process！", Color.Red);
            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "设备已经退出自动流程........." : "The device has exited the automatic process！", STD_IFrameWork.eTitleType.Completed);
            GlobalTool.RunStatus = MachineRunStatu.Stop;
            WorkFlow.IsNeedClear = false;
            GlobalTool.IsTotalDataExporting = false;

          FrmStorage.Instance.  sheetRank1.UpdateClearStatusValue();
            FrmStorage.Instance.sheetRank2.UpdateClearStatusValue();
            FrmStorage.Instance.sheetRank3.UpdateClearStatusValue();
            FrmStorage.Instance.sheetRank4.UpdateClearStatusValue();

            FrmMain.Instance.btnStart.BackColor = Color.Green;
            FrmStorage.Instance.sheetRank1.SetEnable(true);
            FrmStorage.Instance.sheetRank2.SetEnable(true);
            FrmStorage.Instance.sheetRank3.SetEnable(true);
            FrmStorage.Instance.sheetRank4.SetEnable(true);
            FrmMain.Instance.btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start));          
            GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);
            FrmMain.Instance.EnableUI(true); 
            FrmFixtureInfo.Instance.InitialFixTureInfor(); // zxf 20241202
            FrmFixtureInfo.Instance.btn_Update.PerformClick(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                return;
            }
            if (GlobalTool.IsLoadProductConfig1 == false || GlobalTool.IsLoadProductConfig2 == false)
            {
                MyMessageBox.Show("请先选择位置文件和测试条件进行手动操作！");
                return;
            }
            手动操作.Instance.Show();
        }

        private void btnSheet1_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                OutPutNameType OutPutType = OutPutNameType.收纳1真空;
                int _Tag = Convert.ToInt32(btn.Tag);
                switch (_Tag)
                {
                    case 1:
                        OutPutType = OutPutNameType.收纳1真空; break;
                    case 2:
                        OutPutType = OutPutNameType.收纳2真空; break;
                    case 3:
                        OutPutType = OutPutNameType.收纳3真空; break;
                    case 4:
                        OutPutType = OutPutNameType.收纳4真空; break;

                }
                if (btn.BackColor == Color.Green)
                {
                    GlobalTool.SetOutPut(OutPutType, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutType, true);
                }
            }
            catch
            { }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            GlobalTool.NGCountContiuns = 0;
            //lbAllTestReslutContuineNG.Text = "0";
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            GlobalTool.RightANGCountContiuns = 0;
            //  lbAllTestReslutRightAContuineNG.Text = "0";
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            GlobalTool.RightBNGCountContiuns = 0;
            // lbAllTestReslutRightBContuineNG.Text = "0";
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            GlobalTool.LeftANGCountContiuns = 0;
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            GlobalTool.LeftBNGCountContiuns = 0;
        }

        private void ModuleToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 异常停止ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalTool.IsOcrVerify = false;
            GlobalTool.IsClearAllChips = false;
            GlobalTool.RunStatus = MachineRunStatu.Alarm;
            WorkFlow.ActionTriggerPause("提示是否结束档案！", "Confirm whether to end production!");
            GlobalTool.LogView.LogInfor($"异常停止按钮按下 starfID:{FrmMain.Instance.txtOpID.Text}, WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User} ！", $"abnormalStop button click WafferSN:{FrmMain.Instance.txtWaferNo.Text}, LotSN:{FrmMain.Instance.txtLotNo.Text}, TypeSN:{FrmMain.Instance.txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{FrmMain.Instance.cbbTestPlanProductList.Text}, product:{FrmMain.Instance.cbbProductList.Text} ！", Color.Black);

            if (MyMessageBox.Show("是否结束当前档案？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string file = "C:\\LIV\\Config\\机台运行辅助信息.mdb";
                if (System.IO.File.Exists(file))
                {
                    new Thread(() =>
                    {
                        List<string> mdblist = new List<string>();
                        string MainPath = GlobalTool.DataSavePathString + "\\" + GlobalTool.DataSavePathString2 + "\\" + "Summary\\TotalSummary\\";
                        OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + "C:\\LIV\\Config\\机台运行辅助信息.mdb");
                        if (conn != null) conn.Open();
                        string sql = "UPDATE 档案记录 SET IsLotEnd='1' Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'and FileIndex='" + WorkFlow.MdbFileIndex + "'";

                        OleDbCommand command = new OleDbCommand(sql, conn);
                        command.ExecuteNonQuery();
                        DataSet ds = new DataSet();
                        sql = "SELECT * FROM 档案记录 Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'";
                        OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                        od.Fill(ds);

                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            ds.Clear();

                            sql = "SELECT FilePath FROM 档案记录 Where Wafer='" + GlobalTool.Wafer + "' AND TypeString ='" + GlobalTool.TypeString + "'AND LotNo ='" + GlobalTool.LotNo + "'AND SystemFileStarTime ='" + GlobalTool.SystemFileStarTime + "'AND IsLotEnd ='1'";
                            od = new OleDbDataAdapter(sql, conn);
                            od.Fill(ds);
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                mdblist.Add(MainPath + ds.Tables[0].Rows[i]["FilePath"].ToString());
                            }

                        }
                        conn.Close();
                        GlobalTool.SearchProductInfoTest(mdblist);
                        try
                        {
                            GlobalTool.LeftAlgorithm.DisposeCollect();
                            GlobalTool.RightAlgorithm.DisposeCollect();
                            GlobalTool.ResetCount();
                        }
                        catch
                        { }
                        GlobalTool.SystemStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                    }).Start();
                }

                FrmMain.Instance.EnableUI(true); // zxf 20241202
                FrmFixtureInfo.Instance.InitialFixTureInfor(); // zxf 20241202
                FrmFixtureInfo.Instance.btn_Update.PerformClick(); // zxf 20241202
                AbortAutoRunThread();
                IsFromClosingStop = false;
                GlobalTool.IsAutoRun = false;
                GC.Collect();
                FrmMain.Instance. numericUpDown3.Value = (decimal)WorkFlow.IDIndex;
                GlobalTool.LogView.LogInfor("设备已经退出自动流程！", "The device has exited the automatic process！", Color.Red);
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "设备已经退出自动流程........." : "The device has exited the automatic process！", STD_IFrameWork.eTitleType.Completed);
                GlobalTool.RunStatus = MachineRunStatu.Stop;
                WorkFlow.IsNeedClear = false;
                FrmMain.Instance.btnStart.BackColor = Color.Green;
                FrmStorage.Instance.sheetRank1.SetEnable(true);
                FrmStorage.Instance.sheetRank2.SetEnable(true);
                FrmStorage.Instance.sheetRank3.SetEnable(true);
                FrmStorage.Instance.sheetRank4.SetEnable(true);

                FrmStorage.Instance.sheetRank1.UpdateClearStatusValue();
                FrmStorage.Instance.sheetRank2.UpdateClearStatusValue();
                FrmStorage.Instance.sheetRank3.UpdateClearStatusValue();
                FrmStorage.Instance.sheetRank4.UpdateClearStatusValue();
                FrmMain.Instance.btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start));
                GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);
                WorkFlow.IsHomeDown = false;
                GlobalTool.IsTotalDataExporting = false;
            }
        }

        private void 矩阵开关调试ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
                    return;
                }

                if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Administrators.ToString())
                {
                    MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (GlobalTool.IsLoadProductConfig1 == false || GlobalTool.IsLoadProductConfig2 == false)
                {
                    MyMessageBox.Show("请先选择位置文件和测试条件进行手动操作！");
                    return;
                }

                MatrixSwitchConfig.Instance.Show();

            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }

        }

        public void UpDateSheetRank()
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    FrmStorage.Instance.sheetRank1.UpdateClearStatusValue();
                    FrmStorage.Instance.sheetRank2.UpdateClearStatusValue();
                    FrmStorage.Instance.sheetRank3.UpdateClearStatusValue();
                    FrmStorage.Instance.sheetRank4.UpdateClearStatusValue();

                }));
            }
            catch { }
        }


        private static object obj = new object();

        string LogCSVPath = "C:\\LIV\\Log\\LogCSV\\";
        public void SetLogCSV(string Message)
        {
            try
            {
                if (!Directory.Exists(LogCSVPath))
                    Directory.CreateDirectory(LogCSVPath);
                string fileName = string.Format("{0}{1}_log_{2}.csv", new object[] { LogCSVPath, DateTime.Now.ToString("yyyyMM"), STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigName });
                lock (obj)
                {
                    if (!File.Exists(fileName))
                    {
                        using (StreamWriter sw = new StreamWriter(fileName, true, Encoding.Default))
                        {
                            sw.Write(string.Format("Report time,code,content \r\n", new object[] { }));
                        }
                    }
                    using (StreamWriter sw = new StreamWriter(fileName, true, Encoding.Default))
                    {
                        sw.Write(string.Format("{0},{1},{2}\r\n", new object[] { DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), 0, Message }));
                    }
                }
            }
            catch
            {
            }
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                TextBox txt = sender as TextBox;
                string Parttern = "[\\\\/\'\"?:*<>|]";
                Regex regExp = new Regex(Parttern);
                if (regExp.IsMatch(txt.Text))
                {
                    MyMessageBox.Show("输入包含特殊字符，请检查！" + Parttern);
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
        }

        public string DateTime1 = "07:00";
        public string DateTime2 = "19:00";

        private void timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!WorkFlow.IsNeedResetAll)
                {
                    string dt = DateTime.Now.ToString("HH:mm");
                    if (dt == DateTime1)
                    {
                        WorkFlow.IsNeedResetAll = true;
                        GlobalTool.LogView.LogInfor(string.Format("机台【整机复位】时间到了，当前时间 {0}！", new object[] { dt }),
                            string.Format("The machine has reached the reset time and the current time is up {0}！", new object[] { dt }), Color.Black);
                    }
                }
            }
            catch (Exception ex)
            {
            }

            try
            {
                UserAccessManagement.RecordUserInfor();
            }
            catch (Exception ex)
            {

            }
        }

        private void button24_Click(object sender, EventArgs e)
        {

        }

        private void 英语ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MultiLanguage.SetDefaultLanguage("en");
            MultiLanguage.LoadLanguage(FrmMain.Instance, typeof(FrmMain));
            MultiLanguage.LoadLanguage(FrmFixtureInfo.Instance, typeof(FrmFixtureInfo));
            MultiLanguage.LoadLanguage(FrmMonitor.Instance, typeof(FrmMonitor));
            MultiLanguage.LoadLanguage(FrmMsg.Instance, typeof(FrmMsg));
            MultiLanguage.LoadLanguage(FrmProduct.Instance, typeof(FrmProduct));
            MultiLanguage.LoadLanguage(FrmStorage.Instance, typeof(FrmStorage));

        }

        private void 中文ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MultiLanguage.SetDefaultLanguage("");
            MultiLanguage.LoadLanguage(FrmMain.Instance, typeof(FrmMain));
            MultiLanguage.LoadLanguage(FrmFixtureInfo.Instance, typeof(FrmFixtureInfo));
            MultiLanguage.LoadLanguage(FrmMonitor.Instance, typeof(FrmMonitor));
            MultiLanguage.LoadLanguage(FrmMsg.Instance, typeof(FrmMsg));
            MultiLanguage.LoadLanguage(FrmProduct.Instance, typeof(FrmProduct));
            MultiLanguage.LoadLanguage(FrmStorage.Instance, typeof(FrmStorage));
        }

        private void ToolStripMenuItem_Logoff_Click(object sender, EventArgs e)
        {

        }

        private void ToolStripMenuItem_Login_Click(object sender, EventArgs e)
        {

        }

        private void finhBoneConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                MyMessageBox.Show("当前系统正在全自动运行无法操作该动作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
            {
                FrmFishboneParameters frm = new FrmFishboneParameters();
                frm.ShowDialog();
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void wafflePackConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                MyMessageBox.Show("当前系统正在全自动运行无法操作该动作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
            {
                FrmWafflePackParameters frm = new  FrmWafflePackParameters();
                frm.ShowDialog();
            }
            else
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void calculateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmOfflineCal frmOfflineCal = new FrmOfflineCal();
            frmOfflineCal.Show();
        }
    }
}
