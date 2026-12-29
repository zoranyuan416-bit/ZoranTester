using Aspose.Cells;
using IStelightSMU;
using Smart_Die_Test.SubForm;
using STD_IFrameWork;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class 手动操作 : Form
    {
        /// <summary>
      /// 窗体对象实例
      /// </summary>
        private static 手动操作 _instance;
        public static 手动操作 Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new 手动操作();
                return _instance;
            }
        }

        public static event OnSheetCountChange SheetChange;

        Dictionary<LightControllerName, TextBox> lightdic = new Dictionary<LightControllerName, TextBox>();
        public 手动操作()
        {
            InitializeComponent();
            button197.Enabled = false;
            nud_FixtureNo.ValueChanged += delegate { CancelManualScan(); };
            nud_UnLoadCol.ValueChanged += delegate { InvalidateManualUnloadLocation(); };
            VisibleChanged += delegate { if (!Visible) CancelManualScan(); };
            Disposed += delegate { CancelManualScan(); };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            if (!WorkFlow.CheckSafeDivergeL())
            {
                MyMessageBox.Show("左平台发散角位置不安全，请检查！"); return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            btn.Enabled = true;
        }
        bool IsAutoFindFirstDie = false;
        private void button3_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.LoadRightGantryStatus = TransportStationStatus.移动轴去取料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            btn.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            Button btn = (Button)sender;
            btn.Enabled = false;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.CarryX1SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            btn.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            Button btn = (Button)sender;
            if (GlobalTool.EQGoToSafePostion() == false) return;

            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}

            WorkFlow.IsMaunalLoadViewInspection = false;
            btn.Enabled = false;
            if (MyMessageBox.Show("右平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
            }
            GlobalTool.LoadRightGantryStatus = TransportStationStatus.半自动移动轴去放料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            btn.Enabled = true;
        }
        private void button8_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            WorkFlow.RightCameraZMoveToWorkPos();
            WorkFlow.WaitRightCameraZDone();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            Button btn = (Button)sender;
            btn.Enabled = false;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.CarryX2SafePostition);
            btn.Enabled = true;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            Button btn = (Button)sender;
            btn.Enabled = false;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.SysIni.CarryX3SafePostition);
            btn.Enabled = true;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            Button btn = (Button)sender;
            btn.Enabled = false;
            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
            GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去取料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            btn.Enabled = true;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;

            Button btn = (Button)sender;
            btn.Enabled = false;
            if (MyMessageBox.Show("左平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
            }
            GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            btn.Enabled = true;

        }   
        private void button17_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            button17.Enabled = false;
            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);

            GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去取料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            button17.Enabled = true;
        }

        /// <summary>
        /// 右平台测试位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button21_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            GlobalTool.HardWareCount.RightRotationCurrentCount++;
            WorkFlow.PinGoSafekPos(DATAStation.RightStage);
            WorkFlow.CarrierGoWorkPos(DATAStation.RightStage); 
            btn.Enabled = true;

        }


        private void button23_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }

            Button btn = (Button)sender;
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            btn.Enabled = false;
            WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
            GlobalTool.HardWareCount.LeftRotationCurrentCount++;
            btn.Enabled = true;

        }


        private void button25_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20) || !GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.ToolCInDownCameraCenterPostition.Z3, 1, true);
            //GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViewNozzleRingLightValue); // zxf 2024130
            //GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue);

            //try
            //{
            //    GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DownCameraViewNozzleExp);
            //}
            //catch (Exception exp)
            //{
            //    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            //}
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViewNozzleRingLightValue); // zxf 2024130
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DownCameraViewNozzleExp);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button19_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20) || !GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}

            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.ToolAInDownCameraCenterPostition.Z1, 1, true);
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViewNozzleRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DownCameraViewNozzleExp);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }


        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20) || !GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.ToolBInDownCameraCenterPostition.Z2, 1, true);

            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViewNozzleRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DownCameraViewNozzleExp);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(),Color.Red);
            }
        }

        private void button26_Click(object sender, EventArgs e)
        {

        }

        private void button26_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            try
            {
                WorkFlow.LeftCameraZMoveToWorkPos();
                WorkFlow.WaitLeftCameraZDone();
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }

            WorkFlow.PinGoWorkPos(DATAStation.RightStage, RotationType.A);
        }
        double Ith = 0;
        private double Dis(GroupBox gp)
        {
            List<RadioButton> Rb = new List<RadioButton>();
            Rb.Clear();
            for (int i = 0; i < gp.Controls.Count; i++)
            {
                if (gp.Controls[i] is RadioButton)
                    Rb.Add((RadioButton)gp.Controls[i]);
            }
            RadioButton tmp = Rb.Find(e => e.Checked);
            if (tmp.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Other))/*"其他"*/)
            {
                for (int i = 0; i < gp.Controls.Count; i++)
                {
                    if (gp.Controls[i] is TextBox)
                    {
                        if (Convert.ToDouble(((TextBox)gp.Controls[i]).Text) < 5)
                        {
                            return Convert.ToDouble(((TextBox)gp.Controls[i]).Text);
                        }
                        else
                        {
                            if (MyMessageBox.Show("移动距离过大，是否移动！", "AlarMessage", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            {
                                return Convert.ToDouble(((TextBox)gp.Controls[i]).Text);
                            }
                            else
                                return 0;
                        }
                    }
                }
                return Convert.ToDouble(textBox1.Text);
            }
            else
                return Convert.ToDouble(tmp.Text);
            return 0;
        }





        #region  LMT
        public  Thread TecAutoRunWatch = null;
        public Thread TecAutoRunWatch_L = null;
        public  void StartTecAutoRunWatch()
        {
            TecAutoRunWatch = new Thread(new ThreadStart(LMTRecordTempture));
            TecAutoRunWatch.IsBackground = true;
            TecAutoRunWatch.Start();
        }
        public  void AbortTecAutoRunWatch()
        {
            try
            {
                if (TecAutoRunWatch != null)
                {
                    TecAutoRunWatch.Abort();
                }
            }
            catch
            { }
        }

        public void StartTecAutoRunWatch_L()
        {
            TecAutoRunWatch_L = new Thread(new ThreadStart(LMTRecordTempture_L));
            TecAutoRunWatch_L.IsBackground = true;
            TecAutoRunWatch_L.Start();
        }
        public void AbortTecAutoRunWatch_L()
        {
            try
            {
                if (TecAutoRunWatch_L != null)
                {
                    TecAutoRunWatch_L.Abort();
                }
            }
            catch
            { }
        }

        bool IsStartRecordTempture = false;
        bool IsStartRecordVolt= false;
      
        [DllImport("winmm")]
        static extern uint timeGetTime(); // 单位：ms
        public  bool IsStartWriteData = false;
        public  void LMTRecordTempture()
        {
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                //TecAutoRunWatchResetEvent.WaitOne();
                try
                {
                    string TemptureDir = "D:\\AutoRunTestRecordTemp\\RightStage\\";
                    while (true)
                    {
                        System.Threading.Thread.Sleep(10);
                        if (IsStartRecordTempture)
                        {
                            System.IO.Directory.CreateDirectory(TemptureDir);
                            string TemptureFile = TemptureDir +  DateTime.Now.ToString("yyyy-MM-dd") + ".csv";
                            double Volt = 0;
                            if(IsStartRecordVolt)
                                Volt = GlobalTool.RightSMU.ReadNormalVoltage("Dev7");
                            using (StreamWriter sw = new StreamWriter(TemptureFile, true))
                            {
                                sw.WriteLine(timeGetTime() + "," + GlobalTool.TcmTempture[WorkStation.RightStageA]+","+ Volt);
                            }
                            IsStartWriteData = true;
                        }
                        else
                        {
                            IsStartWriteData = false;
                        }
                    }
                }
                catch (Exception exp)
                {

                }

            }
        }
        bool IsStartRecordTempture_L = false;
        bool IsStartRecordVolt_L = false;

        public void LMTRecordTempture_L()
        {
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                //TecAutoRunWatchResetEvent.WaitOne();
                try
                {
                    string TemptureDir = "D:\\AutoRunTestRecordTemp\\LeftStage\\";
                    while (true)
                    {
                        System.Threading.Thread.Sleep(10);
                        if (IsStartRecordTempture_L)
                        {
                            System.IO.Directory.CreateDirectory(TemptureDir);
                            string TemptureFile = TemptureDir + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";
                            double Volt = 0;
                            if (IsStartRecordVolt_L)
                                Volt = GlobalTool.LeftSMU.ReadNormalVoltage("Dev8");
                            using (StreamWriter sw = new StreamWriter(TemptureFile, true))
                            {
                                sw.WriteLine(timeGetTime() + "," + GlobalTool.TcmTempture[WorkStation.LeftStageA] + "," + Volt);
                            }
                            IsStartWriteData = true;
                        }
                        else
                        {
                            IsStartWriteData = false;
                        }
                    }
                }
                catch (Exception exp)
                {

                }

            }
        }
        #endregion
        /// <summary>
        /// 右平台测试（验证）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button30_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;
            if (!GlobalTool.GetEQAxisSafe())
            {
                button3.Enabled = true;
                return;
            }

            GlobalTool.RD_DataPath = @"d:\Product\" + GlobalTool.ProductName + "\\" + DateTime.Now.ToString("yyyyMMdd");
            WorkFlow.IsMaunalLoadViewInspection = false;

            int SNIndex = 0;
     
            IssTOP = false;
            int timecount = (int)numericUpDown6.Value;
            int pinCount = (int)numericUpDown5.Value;
            bool IsOnlyTestMpdVoltage = checkBox6.Checked;
            double AdcTime = (double)numericUpDown16.Value;
            IsStartRecordTempture = false;
            IsStartRecordVolt = false;
            if (IsOnlyTestMpdVoltage == true)
            {
                GlobalTool.RightSMU.MeasureVolt("Dev7", "0", 0.01, 3, 100, 6);
                GlobalTool.RightSMU.SetOutputStatus("Dev7", 0);
                StartTecAutoRunWatch();
            }        
            new Task(new Action(() =>
            {
                for (int i = 0; i < timecount; i++)
                {
                    if (IssTOP == true)
                    {
                        AbortTecAutoRunWatch();
                        button3.Enabled = true; return;
                    }
                    SNIndex = i + 1;

                    if (GlobalTool.EQGoToSafePostion() == false)
                    {
                        AbortTecAutoRunWatch();
                        button3.Enabled = true; return;
                    }
                    GlobalTool.LoadRightGantryStatus = TransportStationStatus.半自动移动轴去放料;
                    WorkFlow.LoadRightGantryRun();
                    IsStartRecordTempture = true;
                    WorkFlow.RightCameraZMoveToWorkPos();
                    WorkFlow.CarrierGoTestPos(DATAStation.RightStage);
                    WorkFlow.WaitRightCameraZDone();
                    bool retLocate = WorkFlow.RightLastLocation(); 

                    if (retLocate == false || GlobalTool.RunStatus == MachineRunStatu.Alarm)
                    {
                        button3.Enabled = true; return;
                    }

                    for (int j = 0; j < pinCount; j++)
                    {
                        if (IssTOP == true)
                        {
                            button3.Enabled = true;
                            AbortTecAutoRunWatch();
                            return;
                        }

                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            bool MotionDown1 = false;
                            bool MotionDown2 = false;
                            bool MotionDown3 = false;
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), ref MotionDown1);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), ref MotionDown2);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_θ1), ref MotionDown3);
                            if (MotionDown1 && MotionDown2 && MotionDown3)
                                break;
                        }
                        WorkFlow.PinGoWorkPos(DATAStation.RightStage, RotationType.A);
                        GlobalTool.RightSMU.SetOutputStatus("Dev7", 1);

                        
                        if (IsOnlyTestMpdVoltage == true)

                        #region LMT 测试热敏电阻
                        {
                            GlobalTool.RightSMU.StartLd("Dev7", "", 0.1,3);
                            IsStartRecordVolt = true;
                            Thread.Sleep(Convert.ToInt32(AdcTime * 1000));
                            IsStartRecordTempture = false;
                            IsStartRecordVolt = false;
                            GlobalTool.RightSMU.EndLd("Dev7");
                           
                            AbortTecAutoRunWatch();
                        }
                        #endregion

                        else
                        {

                            WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.LIV);

                            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "SN", SNIndex + "_" + j);
                            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                            RotationType tmp = RotationType.A;
                            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Station", "RightStageA");
                            //GlobalTool.UpdateReslutToView(DATAStation.RightStage, "温度", GlobalTool.TcmTempture[WorkStation.右平台A].ToString()); // zxf 20241204
                            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Tec", GlobalTool.TcmTempture[WorkStation.RightStageA].ToString()); // zxf 20241204

                            if (GlobalTool.EquipSetting.IsRDTestMode)
                            {
                                var SNNo = SNIndex + "_" + j;
                                GlobalTool.TestQueueExe(DateTime.Now, 0, SNNo, DATAStation.RightStage, tmp);
                                GlobalTool.UpdateReslutToView(DATAStation.RightStage, "EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            }
                            else
                            {
                                List<double> Powerlst = new List<double>();
                                List<double> Currentlst = new List<double>();
                                Ith = WorkFlow.ExeLIVTest(DATAStation.RightStage, SNIndex + "_" + j, tmp, ref Powerlst, ref Currentlst);
                                WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.OSA);
                                GlobalTool.ExeSpectrumTest(DATAStation.RightStage, tmp == RotationType.A ? WorkStation.RightStageA : WorkStation.RightStageB, "", Ith, Currentlst, Powerlst);

                                // 发散角
                                // if (Wst == DATAStation.RightStage)  // zxf 20241211
                                {
                                    var CurListTemp = Currentlst.ToList();
                                    var PowerlstTemp = Powerlst.ToList();
                                    WorkFlow.StartDivergeRSweep_Ex(DATAStation.RightStage, tmp, SNIndex + "_" + j, Ith, CurListTemp, PowerlstTemp);
                                }

                            }
                            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "PinPress", GlobalTool.SysIni.Pin1.RealVal.ToString()); // zxf 20241204
                            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Operation", GlobalTool.CurrentTestPlanParameter.TestStep.ToString()); // zxf 20241204
                            string JudgPlan = "";
                            GlobalTool.SaveSummaryData(DATAStation.RightStage, 0, tmp, GlobalTool.JudgReslt(DATAStation.RightStage, ref JudgPlan));
                            WorkFlow.PinGoSafekPos(DATAStation.RightStage, tmp);
                            Task.Run(() => { GlobalTool.AutoPinZero(DATAStation.RightStage); });
                            Thread.Sleep(500);
                        }

                        WorkFlow.PinGoSafekPos(DATAStation.RightStage);
                       
                    }
                    WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.RightStage);
                    GlobalTool.LoadRightGantryStatus = TransportStationStatus.重复取料放料;
                    WorkFlow.LoadRightGantryRun();
                }

                MyMessageBox.Show("Test Over");
                button30.Invoke(new Action(() => { button30.Enabled = true; }));
            })).Start();
        }



        private void button32_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.LIV);
        }

        private void button33_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }

            WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.OSA);
        }

        private void button35_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }

            WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.LIV);

        }

        private void button34_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.OSA);

        }

        List<double> RightPowerlst = new List<double>();
        List<double> RightCurrentlst = new List<double>();

        List<double> LeftPowerlst = new List<double>();
        List<double> LeftCurrentlst = new List<double>();

        private void button36_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            string Sn = "111111";// GlobalTool.InputBox("Please Input SN", "", "");
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "SN", Sn);
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            RotationType tmp = RotationType.A;
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Station", "RS-A");
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Tec", GlobalTool.TcmTempture[WorkStation.RightStageA].ToString());
            GlobalTool.CheckConnection(DATAStation.RightStage);

            GlobalTool.IsMunualOp = true;
            Ith = WorkFlow.ExeLIVTest(DATAStation.RightStage, Sn, tmp, ref RightPowerlst, ref RightCurrentlst);

            // 发散角
            // if (Wst == DATAStation.RightStage)  // zxf 20241211
            {
                //var CurListTemp = RightCurrentlst.ToList();
                //var PowerlstTemp = RightPowerlst.ToList();
                //WorkFlow.StartDivergeRSweep_Ex(DATAStation.RightStage, tmp, Sn, Ith, CurListTemp, PowerlstTemp);
            }

            GlobalTool.IsMunualOp = false;
        }

        private void button38_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            GlobalTool.SendMatSwitchCommand(DATAStation.RightStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
            string Sn = GlobalTool.InputBox("Please Input SN", "", "");
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "SN", Sn);
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            RotationType tmp = RotationType.A;

            // 设置光谱参数
            var Wst = DATAStation.RightStage;
            List<SpectrumParameter> TmpSpectrumParameter = Wst == DATAStation.RightStage ? GlobalTool.CurrentTestPlanParameter.RightSpectrumParameter : GlobalTool.CurrentTestPlanParameter.LeftSpectrumParameter;
            MeasSequenceParameter TmpMeasSequence = Wst == DATAStation.RightStage ? GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence : GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence;
            if (TmpSpectrumParameter?.Count > 0 && TmpMeasSequence.Spectrum1Enable.ToUpper() == "ON") GlobalTool.ConfigOSA(Wst, TmpSpectrumParameter[0]);

            GlobalTool.ExeSpectrumTest(DATAStation.RightStage, tmp == RotationType.A ? WorkStation.RightStageA : WorkStation.RightStageB, "", Ith, RightCurrentlst, RightPowerlst);

        }
        
        /// <summary>
        /// 测定相机定位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button9_Click(object sender, EventArgs e)
        {
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            button10.Enabled= WorkFlow.LeftLastLocation();
        }

        private void ContorllerEnable()
        {
            bool Falg = STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString() ? true : false;
            button30.Enabled = Falg;
            button31.Enabled = Falg;
            label5.Enabled = Falg;
            numericUpDown6.Enabled = Falg;
            button50.Enabled = Falg;

            EnableRadiouButton(groupBox2, Falg);
            EnableRadiouButton(groupBox4, Falg);
            EnableRadiouButton(groupBox7, Falg);
            EnableRadiouButton(groupBox6, Falg);
            EnableRadiouButton(groupBox12, Falg);
            EnableRadiouButton(groupBox10, Falg);
            trackBar1.Enabled = Falg;
            txtLoadSpotLight.Enabled = Falg;
            trackBar3.Enabled = Falg;
            txtLoadRingLight.Enabled = Falg;
            trackBar2.Enabled = Falg;
            txtFrontRightSpotLightValue.Enabled = Falg;
            //trackBar4.Enabled = Falg;
            //txtLoadRoughLight.Enabled = Falg;

            trackBar6.Enabled = Falg;
            textBox12.Enabled = Falg;
            trackBar7.Enabled = Falg;
            textBox13.Enabled = Falg;
            trackBar12.Enabled = Falg;
            txtFrontLeftSpotLightValue.Enabled = Falg;

            trackBar9.Enabled = Falg;
            textBox16.Enabled = Falg;
            trackBar8.Enabled = Falg;
            textBox17.Enabled = Falg;
            trackBar13.Enabled = Falg;
            textBox18.Enabled = Falg;
            trackBar11.Enabled = Falg;
            textBox19.Enabled = Falg;
            trackBar14.Enabled = Falg;
            textBox20.Enabled = Falg;
            button93.Enabled = Falg;
            button92.Enabled = Falg;
            button90.Enabled = Falg;
            button91.Enabled = Falg;
            button89.Enabled = Falg;
            button88.Enabled = Falg;
            button87.Enabled = Falg;
            //button94.Enabled = Falg;

            if (GlobalTool.EquipSetting.IsMonitorPress)
            {
                //button151.Visible = true;
                //button150.Visible = true;
                //button48.Visible = true;
                //button44.Visible = true;
                //groupBox21.Visible = true;
                //groupBox16.Visible = true;
                lblPin1.Visible = GlobalTool.SysIni.Pin1.PinEnable;
                lblPin2.Visible = GlobalTool.SysIni.Pin2.PinEnable;
                lblPin3.Visible = GlobalTool.SysIni.Pin3.PinEnable;
                lblPin4.Visible = GlobalTool.SysIni.Pin4.PinEnable;
                lblPin5.Visible = GlobalTool.SysIni.Pin5.PinEnable;
                lblPin6.Visible = GlobalTool.SysIni.Pin6.PinEnable;
            }
            else
            {
                //button151.Visible = false;
                //button150.Visible = false;
                //button48.Visible = false;
                //button44.Visible = false;
                groupBox21.Visible = false;
                groupBox16.Visible = false;
                lblPin1.Visible = false;
                lblPin2.Visible = false;
                lblPin3.Visible = false;
                lblPin3.Visible = false;
                lblPin4.Visible = false;
                lblPin5.Visible = false;
                lblPin6.Visible = false;

            }

            label167.Enabled = GlobalTool.SysIni.TOModeEnable;
            button141.Enabled = GlobalTool.SysIni.TOModeEnable;
            button51.Enabled = GlobalTool.SysIni.TOModeEnable;

            label156.Enabled = GlobalTool.SysIni.TOModeEnable;
            button83.Enabled = GlobalTool.SysIni.TOModeEnable;
            button49.Enabled = GlobalTool.SysIni.TOModeEnable;

            nud_SpecA_Tagert.Enabled = GlobalTool.SysIni.TOModeEnable;
            nud_SpecB_Tagert.Enabled = GlobalTool.SysIni.TOModeEnable;
        }
        private void EnableRadiouButton(GroupBox gp, bool falg)
        {
            List<RadioButton> Rb = new List<RadioButton>();
            Rb.Clear();
            for (int i = 0; i < gp.Controls.Count; i++)
            {
                if (gp.Controls[i] is RadioButton)
                {
                    RadioButton tmp = (RadioButton)gp.Controls[i];
                    if (tmp.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Other)) /*"其他"*/)
                    {
                        tmp.Enabled = falg;
                    }
                    else
                    {
                        double tmpV = 0;
                        if (double.TryParse(tmp.Text, out tmpV) && tmpV > 1)
                            tmp.Enabled = falg;
                    }
                }
            }
        }
        private void lblPin1_DoubleClick(object sender, EventArgs e)
        {
            if (!GlobalTool.EquipSetting.IsMonitorPress || !GlobalTool.IsLoadProductConfig || GlobalTool.modbusClient == null)
                return;
            if (MyMessageBox.Show("【清零操作】是否执行", "Tips", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;
            Label btn = (Label)sender;
            try
            {
                switch (btn.Name)
                {
                    case "lblPin1":
                        if (GlobalTool.SysIni.Pin1.MonitorEnable)
                            GlobalTool.modbusClient.ZeroClear(GlobalTool.EquipSetting.RightPinChannel);
                        break;
                    case "lblPin2":
                        if (GlobalTool.SysIni.Pin2.MonitorEnable)
                            GlobalTool.modbusClient.ZeroClear(2);
                        break;
                    case "lblPin3":
                        if (GlobalTool.SysIni.Pin3.MonitorEnable)
                            GlobalTool.modbusClient.ZeroClear(3);
                        break;
                    case "lblPin4":
                        if (GlobalTool.SysIni.Pin4.MonitorEnable)
                            GlobalTool.modbusClient.ZeroClear(GlobalTool.EquipSetting.LeftPinChannel);
                        break;
                    case "lblPin5":
                        if (GlobalTool.SysIni.Pin5.MonitorEnable)
                            GlobalTool.modbusClient.ZeroClear(5);
                        break;
                    case "lblPin6":
                        if (GlobalTool.SysIni.Pin6.MonitorEnable)
                            GlobalTool.modbusClient.ZeroClear(6);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void 手动操作_Load(object sender, EventArgs e)
        {
            try
            {
                label140.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                pictureBox114.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                label151.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                pictureBox115.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                label152.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                pictureBox116.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                groupBox32.Visible = GlobalTool.SysIni.IsNozzleTouchEnable;
                nud_UnLoadRow.Value = 1;
                if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone) nud_UnLoadCol.Maximum = GlobalTool.UnLoadFishBoneParam.FixtureSlotCount;

                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone) nud_FixtureRow.Maximum = 2;
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone) nud_FixtureCol.Maximum = GlobalTool.LoadFishBoneParam.FixtureSlotCount;

                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack) nud_FixtureCol.Maximum = GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Load[0].ColMaxCount;
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack) nud_FixtureRow.Maximum = GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Load[0].RowMaxCount;


            }
            catch (Exception ex)
            {
            }
            try
            {

                if (GlobalTool.ProductIni != null && GlobalTool.IsLoadProductConfig1)
                {
                    textBox19.Text = GlobalTool.ProductIni.DownCameraViewPartRingLightValue.ToString();
                    textBox20.Text = GlobalTool.ProductIni.DownCameraViewPartSpotLightValue.ToString();
                    textBox27.Text = GlobalTool.ProductIni.DownCameraViewPartExpValue.ToString();

                    textBox36.Text = GlobalTool.ProductIni.MidDownCameraRingLightValue.ToString();
                    textBox38.Text = GlobalTool.ProductIni.MidDownCameraSpotLightValue.ToString();
                    textBox34.Text = GlobalTool.ProductIni.MidDownCameraExpValue.ToString();

                    txtFrontRightCameraEx.Text = GlobalTool.ProductIni.RightFrontCameraExpTime.ToString();
                    textBox23.Text = GlobalTool.ProductIni.RightRearCameraExpTime.ToString();

                    txtFrontLeftCameraEx.Text = GlobalTool.ProductIni.RightFrontCameraExpTime.ToString();
                    textBox25.Text = GlobalTool.ProductIni.RightRearCameraExpTime.ToString();


                    txtFrontRightSpotLightValue.Text = GlobalTool.ProductIni.OCRStationLightValue.ToString();

                    txtFrontLeftSpotLightValue.Text = GlobalTool.ProductIni.LeftStationALightValue.ToString();

                    //txtLoadRoughLight.Text = GlobalTool.ProductIni.SecondLocationLightValue.ToString();
                    txtLoadSpotLight.Text = GlobalTool.ProductIni.FristLocationLightValue.ToString();

                    txtRoughCameraEx.Text = GlobalTool.ProductIni.PreLoadCameraExpTime.ToString();
                    txtLoadCameraEx.Text = GlobalTool.LoadFishBoneParam.RoughLoadCameraExpTime.ToString();
                }
            }
            catch (Exception ex)
            {
            }
            ContorllerEnable();
            if (GlobalTool.SysIni.IsSrcapCylenderByPass)
            {
                //button85.Enabled = false;
                //button79.Enabled = false;
            }

            if (!GlobalTool.SysIni.IsMidDownCameraByPass)
            {
                //button157.Enabled = false;
                //button159.Enabled = false;
                groupBox25.Enabled = false;
            }
            if (GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                pictureBox48.Visible = true;
                pictureBox49.Visible = true;
                pictureBox16.Visible = true;
                pictureBox15.Visible = true;
            }
            if (!GlobalTool.SysIni.IsDivergeRAxisEnable)
            {
                groupBox26.Visible = false;
            }
            if (!GlobalTool.SysIni.IsDivergeLAxisEnable)
            {
                groupBox18.Visible = false;
            }
            if (GlobalTool.SysIni.ThimbleActionByCyLine == true)
            {
                label148.Visible = false;
                label149.Visible = false;
            }
            comboBox1.Items.Clear();
            string[] AxisName = Enum.GetNames(typeof(AxisNameType));
            for (int i = 0; i < AxisName.Length; i++)
            {
                if (GlobalTool.UserDefineNameDic.ContainsKey(AxisName[i]) == true)
                    comboBox1.Items.Add(GlobalTool.UserDefineNameDic[AxisName[i]]);
                else
                    comboBox1.Items.Add(AxisName[i]);
            }
            IsStopRefresh = false;           
            lightdic.Clear();
            lightdic.Add(LightControllerName.中下相机点光源, textBox18);
            lightdic.Add(LightControllerName.中下相机环形光源, textBox38);

            trackBar18.Tag = LightControllerName.中下相机点光源;
            trackBar19.Tag = LightControllerName.中下相机环形光源;

            lightdic.Add(LightControllerName.下相机点光源, textBox20);
            lightdic.Add(LightControllerName.下相机环形光源, textBox19);

            trackBar13.Tag = LightControllerName.中下相机点光源;
            trackBar14.Tag = LightControllerName.下相机点光源;
            trackBar11.Tag = LightControllerName.下相机环形光源;
            lightdic.Add(LightControllerName.下料相机点光源, TxtUnLoadCameraSpotLight);
            lightdic.Add(LightControllerName.收纳光源, textBox_TxtUnLoadCameraRingLight);

            //trackBar15.Tag = LightControllerName.收纳光源;

            lightdic.Add(LightControllerName.上料相机点光源, txtLoadSpotLight);
            lightdic.Add(LightControllerName.蓝魔条形光源, txtLoadRingLight);

            trackBar1.Tag = LightControllerName.上料相机点光源;
            trackBar3.Tag = LightControllerName.蓝魔条形光源;

            lightdic.Add(LightControllerName.ORC相机点光源, txtFrontRightSpotLightValue);
            //lightdic.Add(LightControllerName.蓝膜辅助条形光源, txtLoadRoughLight);
            lightdic.Add(LightControllerName.右监控前光源, textBox12);
            lightdic.Add(LightControllerName.右监控后光源, textBox13);

            trackBar2.Tag = LightControllerName.ORC相机点光源;
            //trackBar4.Tag = LightControllerName.蓝膜辅助条形光源;
            trackBar6.Tag = LightControllerName.右监控前光源;
            trackBar7.Tag = LightControllerName.右监控后光源;


            lightdic.Add(LightControllerName.左相机点光源, txtFrontLeftSpotLightValue);
            lightdic.Add(LightControllerName.左监控前光源, textBox16);
            lightdic.Add(LightControllerName.左监控后光源, textBox17);

            trackBar12.Tag = LightControllerName.左相机点光源;
            trackBar9.Tag = LightControllerName.左监控前光源;
            trackBar8.Tag = LightControllerName.左监控后光源;
            trackBar5.Tag = LightControllerName.下料相机点光源;
            trackBar10.Tag = LightControllerName.收纳光源;
            IsStopRefresh = true;
            if (!GlobalTool.IsOffLine) timer1.Enabled = true;
            if (GlobalTool.EquipSetting.IsMonitorPress)
            {
                WatchPressThread = new Thread(() => { RunWatchPressThread(); });
                WatchPressThread.IsBackground = true;
                if (!GlobalTool.IsOffLine) WatchPressThread.Start();
            }
            tabControl1.SelectedIndex = 5;
            radioButtonOK.Checked = true;
        }

        /// <summary>
        /// 上料吸嘴取载台物料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button42_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            Button btn = (Button)sender;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            btn.Enabled = false;
            if (MyMessageBox.Show("右平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
            }
            GlobalTool.LoadRightGantryStatus = TransportStationStatus.重复取料放料;
            WorkFlow.LoadRightGantryRun();
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.CarryX1SafePostition);
            btn.Enabled = true;
        }

        private void button43_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (MyMessageBox.Show("左平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
            }
            GlobalTool.MidGantryStatus = TransportStationStatus.重复取料放料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.CarryX2SafePostition);
            btn.Enabled = true;
        }

        private void button45_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            btn.Enabled = false;
            GlobalTool.LoadRightGantryStatus = TransportStationStatus.放置物料到常温工位;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            btn.Enabled = true;
        }

        private void button46_Click(object sender, EventArgs e)
        {
            string JudgPlan = "";
            GlobalTool.SaveSummaryData(DATAStation.RightStage, 0, RotationType.A, GlobalTool.JudgReslt(DATAStation.RightStage, ref JudgPlan));
        }

        private void button39_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            Button btn = sender as Button;
            btn.Enabled = false;
            string Sn = GlobalTool.InputBox("Please Input SN", "", "");
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "SN", Sn);
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            RotationType tmp = RotationType.A;
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Station", "LS-A");
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Tec", GlobalTool.TcmTempture[WorkStation.LeftStageA].ToString());

            GlobalTool.CheckConnection(DATAStation.LeftStage);
            Ith = WorkFlow.ExeLIVTest(DATAStation.LeftStage, Sn, tmp, ref LeftPowerlst, ref LeftCurrentlst);
            btn.Enabled = true;
        }

        private void button47_Click(object sender, EventArgs e)
        {
            string JudgPlan = "";
            GlobalTool.SaveSummaryData(DATAStation.LeftStage, 0, RotationType.B, GlobalTool.JudgReslt(DATAStation.LeftStage, ref JudgPlan));
        }

        private void button37_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            string Sn = GlobalTool.InputBox("Please Input SN", "", "");
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "SN", Sn);
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            RotationType tmp = RotationType.A;

            GlobalTool.SendMatSwitchCommand(DATAStation.LeftStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
            GlobalTool.ExeSpectrumTest(DATAStation.LeftStage, tmp == RotationType.A ? WorkStation.LeftStageA : WorkStation.LeftStageB, "", Ith, LeftCurrentlst, LeftPowerlst);
        }

        /// <summary>
        /// 左平台测试（验证）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button31_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.RD_DataPath = @"d:\生产数据\" + GlobalTool.ProductName + "\\" + DateTime.Now.ToString("yyyyMMdd");

            int SnIndex = 0;

            IssTOP = false;
            button30.Invoke(new Action(() => { button30.Enabled = false; }));
            int pinCount = (int)numericUpDown5.Value;


            bool IsOnlyTestMpdVoltage = checkBox6.Checked;
            double AdcTime = (double)numericUpDown16.Value;
            IsStartRecordTempture_L = false;
            IsStartRecordVolt_L = false;
            if (IsOnlyTestMpdVoltage == true)
            {
                GlobalTool.RightSMU.MeasureVolt("Dev8", "0", 0.01, 3, 100, 6);
                GlobalTool.RightSMU.SetOutputStatus("Dev8", 0);
                StartTecAutoRunWatch_L();
            }


            new Task(new Action(() =>
            {
                for (int i = 0; i < (int)numericUpDown6.Value; i++)
                {
                    if (IssTOP == true)
                    {
                        button30.Enabled = true;
                        AbortTecAutoRunWatch_L();
                    }
                        SnIndex = i + 1;

                    if (GlobalTool.EQGoToSafePostion() == false) return;
                    WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                    GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
                    WorkFlow.IsMidCameraAdjusted = false;
                    WorkFlow.MidTransportRun();
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.CarryX2SafePostition);
                    WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);
                    WorkFlow.LeftCameraZMoveToWorkPos();
                    WorkFlow.WaitLeftCameraZDone();
                    bool retLocate = WorkFlow.LeftLastLocation();

                    if (retLocate == false || GlobalTool.RunStatus == MachineRunStatu.Alarm)
                    {
                        button30.Invoke(new Action(() => { button30.Enabled = true; }));
                        return;
                    }

                    for (int j = 0; j < pinCount; j++)
                    {
                        if (IssTOP == true)
                        {
                            button30.Enabled = true;
                            AbortTecAutoRunWatch_L();
                        }

                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            bool MotionDown1 = false;
                            bool MotionDown2 = false;
                            bool MotionDown3 = false;
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), ref MotionDown1);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), ref MotionDown2);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_θ1), ref MotionDown3);
                            if (MotionDown1 && MotionDown2 && MotionDown3)
                                break;
                        }

                        WorkFlow.PinGoWorkPos(DATAStation.LeftStage, RotationType.A);

                        GlobalTool.LeftSMU.SetOutputStatus("Dev8", 1);


                        if (IsOnlyTestMpdVoltage == true)
                        {
                            GlobalTool.LeftSMU.StartLd("Dev8", "", 0.1, 3);
                            IsStartRecordVolt_L = true;
                            Thread.Sleep(Convert.ToInt32(AdcTime * 1000));
                            IsStartRecordTempture_L = false;
                            IsStartRecordVolt_L = false;
                            GlobalTool.LeftSMU.EndLd("Dev8");
                            AbortTecAutoRunWatch_L();
                        }
                        else
                        {
                            WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.LIV);

                            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "SN", SnIndex + "_" + j);
                            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                            RotationType tmp = RotationType.A;
                            WorkFlow.LeftATestInfor.Clear();
                            WorkFlow.LeftATestInfor.Enqueue(new cPartInformation());
                            tmp = RotationType.A;
                            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Station", "LS-A");
                            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Tec", GlobalTool.TcmTempture[WorkStation.LeftStageA].ToString());

                            if (GlobalTool.EquipSetting.IsRDTestMode)
                            {
                                var SNNo = SnIndex + "_" + j;
                                GlobalTool.TestQueueExe(DateTime.Now, 0, SNNo, DATAStation.LeftStage, tmp);
                                GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            }
                            else
                            {

                                List<double> Powerlst = new List<double>();
                                List<double> Currentlst = new List<double>();
                                Ith = WorkFlow.ExeLIVTest(DATAStation.LeftStage, SnIndex + "_" + j, tmp, ref Powerlst, ref Currentlst);
                                WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.OSA);
                                tmp = RotationType.A;
                                GlobalTool.ExeSpectrumTest(DATAStation.LeftStage, tmp == RotationType.A ? WorkStation.LeftStageA : WorkStation.LeftStageB, "", Ith, Currentlst, Powerlst);

                                {
                                    var CurListTemp = Currentlst.ToList();
                                    var PowerlstTemp = Powerlst.ToList();
                                    WorkFlow.StartDivergeRSweep_Ex(DATAStation.LeftStage, tmp, SnIndex + "_" + j, Ith, CurListTemp, PowerlstTemp);
                                }

                            }
                            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "PinPress", GlobalTool.SysIni.Pin4.RealVal.ToString());
                            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Operation", GlobalTool.CurrentTestPlanParameter.TestStep_L.ToString());
                            string JudgPlan = "";
                            GlobalTool.SaveSummaryData(DATAStation.LeftStage, 0, tmp, GlobalTool.JudgReslt(DATAStation.LeftStage, ref JudgPlan));
                            WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                            Task.Run(() => { GlobalTool.AutoPinZero(DATAStation.LeftStage); });
                            Thread.Sleep(500);
                        }

                        WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                    }
                    if (GlobalTool.RunStatus == MachineRunStatu.Alarm)
                        return;
                    WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                    WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);
                    GlobalTool.MidGantryStatus = TransportStationStatus.重复取料放料;
                    WorkFlow.MidTransportRun();

                }
                button30.Invoke(new Action(() => { button30.Enabled = true; }));
                MyMessageBox.Show("Test Over");
            })).Start();
        }


        private bool IssTOP = false;
        private void button50_Click(object sender, EventArgs e)
        {
            IssTOP = true;
            CancelManualScan();
            InvalidateManualUnloadLocation();
        }

        #region 刷新坐标
        public bool IsStopRefresh = false;
        private void UpdateAxisStatus()
        {
            // Application.DoEvents();
            System.Threading.Thread.Sleep(100);

            try
            {
                RefreshIO(pictureBox114, InPutNameType.NozzleL_Touch);
                RefreshIO(pictureBox115, InPutNameType.NozzleM_Touch);
                RefreshIO(pictureBox116, InPutNameType.NozzleR_Touch);

                if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                {
                    GetAxisPos(label187, AxisNameType.Coupling_A_Y);
                    GetAxisPos(label172, AxisNameType.Coupling_B_Y);
                }

                GetAxisPos(label82, AxisNameType.Ocr_A_Z);
                GetAxisPos(label111, AxisNameType.Ocr_B_Z);
            }
            catch (Exception e)
            {
            }

            #region 下料单元
            GetAxisPos(lbUnLoadXCurrentPos, AxisNameType.UnLoad_X);
            GetAxisPos(lbUnLoadYCurrentPos, AxisNameType.UnLoad_Y);
            GetAxisPos(lbUnLoadƟCurrentPos, AxisNameType.UnLoad_θ);
            GetAxisPos(lbUnLoadCameraZCurrentPos, AxisNameType.UnLoad_Z);
            #endregion

            #region 上料单元
            GetAxisPos(label13, AxisNameType.Load_X);
            GetAxisPos(label14, AxisNameType.Load_Y);
            GetAxisPos(label15, AxisNameType.BlueTape_θ);
           // GetAxisPos(label103, AxisNameType.BlueTape_Z);
            GetAxisPos(label102, AxisNameType.Material_Z);
           // GetAxisPos(label148, AxisNameType.Thimble_Z);
            #endregion

            #region 右搬运
            GetAxisPos(label18, AxisNameType.Carry_X1);
            GetAxisPos(label17, AxisNameType.Tool_A_Z);
            GetAxisPos(label16, AxisNameType.Tool_A_θ);
            #endregion

            #region Mid搬运
            GetAxisPos(label30, AxisNameType.Carry_X2);
            GetAxisPos(label29, AxisNameType.Tool_B_Z);
            #endregion

            #region 左搬运
            GetAxisPos(label45, AxisNameType.Carry_X3);
            GetAxisPos(label44, AxisNameType.Tool_C_Z);
            GetAxisPos(label144, AxisNameType.UnLoad_Y);
            #endregion

            #region 右旋转
            GetAxisPos(label97, AxisNameType.Chip_A_X1);
            GetAxisPos(label96, AxisNameType.Chip_A_Y1);
            GetAxisPos(label94, AxisNameType.Chip_A_θ1);

            GetAxisPos(label88, AxisNameType.Coupling_A_X);

            GetAxisPos(label108, AxisNameType.Pin_A_Z);
            GetAxisPos(label84, AxisNameType.Coupling_A_Z);

            #endregion

            #region 左旋转
            GetAxisPos(label60, AxisNameType.Chip_B_X1);
            GetAxisPos(label59, AxisNameType.Chip_B_Y1);
            GetAxisPos(label58, AxisNameType.Chip_B_θ1);

            GetAxisPos(label72, AxisNameType.Coupling_B_X);

            GetAxisPos(label106, AxisNameType.Pin_B_Z);
            GetAxisPos(label70, AxisNameType.Coupling_B_Z);
            #endregion

            //RefreshIO(pictureBox81, InPutNameType.Thimble_Cylinder_Up);
            //RefreshIO(pictureBox82, InPutNameType.Thimble_Cylinder_Down);

            //RefreshIO(pictureBox84, InPutNameType.Scrap_Cylinder_A_Front);
            //RefreshIO(pictureBox83, InPutNameType.Scrap_Cylinder_A_Back);

            //RefreshIO(pictureBox88, InPutNameType.Scrap_Cylinder_B_Front);
            //RefreshIO(pictureBox87, InPutNameType.Scrap_Cylinder_B_Back);
            RefreshIO(pictureBox90, InPutNameType.Pin_A_1_Contact);
            RefreshIO(pictureBox89, InPutNameType.右平台探针安全信号);
            RefreshIO(pictureBox92, InPutNameType.Pin_B_1_Contact);
            RefreshIO(pictureBox91, InPutNameType.左平台探针安全信号);

            RefreshIO(pictureBox93, InPutNameType.Tool_A_Sensor);
            RefreshIO(pictureBox94, InPutNameType.Tool_C_Sensor);
            RefreshIO(pictureBox95, InPutNameType.Tool_C_Sensor);

            RefreshIO(pictureBox97, InPutNameType.Pin_A_2_Contact);
            RefreshIO(pictureBox96, InPutNameType.Pin_B_2_Contact);
            RefreshIO(pbxLeftMid, InPutNameType.Pin_B_3_Contact);
            RefreshIO(pbxRightMid, InPutNameType.Pin_A_3_Contact);

            RefreshOutIO(pictureBox98, OutPutNameType.Materiel_B_Vaccuum_1);
            RefreshOutIO(pictureBox101, OutPutNameType.Meteriel_B_Air_1);
            RefreshOutIO(pictureBox102, OutPutNameType.Platform_Air_Switch);

            RefreshOutIO(pictureBox107, OutPutNameType.Materiel_A_Vaccuum_1);
            RefreshOutIO(pictureBox105, OutPutNameType.Meteriel_A_Air_1);
            RefreshOutIO(pictureBox103, OutPutNameType.Platform_Air_Switch);

            RefreshIO(pb_RSFlow, InPutNameType.右平台载台流量表);
            RefreshIO(pb_LSFlow, InPutNameType.左平台载台流量表);
            //测高仪测量值
            if (GlobalTool.EquipSetting.HLG_LoadSensor.Enable)
            {
                txt_LoadLaserValue.Text = GlobalTool.EquipSetting.HLG_LoadSensor.MeasureHigh().ToString() + "mm";
            }
            if (GlobalTool.EquipSetting.HLG_UnloadSensor.Enable)
            {
                txt_UnLoadLaserValue.Text = GlobalTool.EquipSetting.HLG_UnloadSensor.MeasureHigh().ToString() + "mm";
            }

            bool falg = !GlobalTool.IsAutoRun;
            groupBox22.Enabled = falg;
            button30.Enabled = falg;
            button31.Enabled = falg;
            button3.Enabled = falg;
            button5.Enabled = falg;

            button36.Enabled = falg;
            button38.Enabled = falg;
            button42.Enabled = falg;
            button17.Enabled = falg;

            button39.Enabled = falg;
            button37.Enabled = falg;

            button12.Enabled = falg;
            button13.Enabled = falg;

            button43.Enabled = falg;
            button20.Enabled = falg;
            button149.Enabled = falg;
            button19.Enabled = falg;
            button28.Enabled = falg;

            pictureBox67.Enabled = falg;
            pictureBox68.Enabled = falg;
            pictureBox69.Enabled = falg;
            pictureBox70.Enabled = falg;
            pictureBox71.Enabled = falg;
            pictureBox72.Enabled = falg;

            pictureBox35.Enabled = falg;
            pictureBox36.Enabled = falg;
            pictureBox37.Enabled = falg;
            pictureBox38.Enabled = falg;
            pictureBox39.Enabled = falg;
            pictureBox40.Enabled = falg;

        }
        private void GetAxisPos(Label lb, AxisNameType AxiName)
        {
            lb.Invoke(new Action(() =>
            {
                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxiName), ref Pos);
                lb.Text = Pos.ToString("0.000");
            }));
        }

        private void RefreshIO(PictureBox pbx, InPutNameType inputio)
        {
            pbx.Invoke(new Action(() => { pbx.Image = GlobalTool.ReadInPutStatus(inputio) ? imageList1.Images[1] : imageList1.Images[0]; }));
        }
        private void RefreshOutIO(PictureBox pbx, OutPutNameType outputio)
        {
            pbx.Invoke(new Action(() => { pbx.Image = GlobalTool.ReadOutPutStatus(outputio) ? imageList1.Images[1] : imageList1.Images[0]; }));
        }
        #endregion



        private void 手动操作_FormClosing(object sender, FormClosingEventArgs e)
        {
            CancelManualScan();
            InvalidateManualUnloadLocation();
            IsStopRefresh = false;
            timer1.Enabled = false;
            _instance = null;
            GC.Collect();
            //try
            //{
            //    UpdateStatus.Abort();
            //}
            //catch
            //{ }
        }


        private void button28_Click(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
                return;
            }

            if (GlobalTool.UnLoadScrewHandlerUp() == false)
            {
                MyMessageBox.Show("下料螺丝批不在安全高度，请检查！");
                return;
            }
            if (GlobalTool.LoadScrewHandlerUp() == false)
            {
                MyMessageBox.Show("上料螺丝批不在安全高度，请检查！");
                return;
            }

            //  GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);

            DateTime StartTime1 = DateTime.Now;
            bool IsSafe = false;
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (DateTime.Now.Subtract(StartTime1).TotalSeconds > 10)
                {
                    MyMessageBox.Show("机台不安全无法复位,请检查废料气缸后限位+顶针下限位！");
                    break;
                }

                //bool status1 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20);
                //bool status2 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20);
                //bool status3 = GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down, 3, 2, 20);
                bool status1 = GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝气缸上位, 3, 2, 20);
                bool status2 = GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝气缸上位, 3, 2, 20);
                if (status1 && status2)
                {
                    IsSafe = true;
                    break;
                }
            }

            if (IsSafe == false) return;

            if (!GlobalTool.GetEQAxisSafe()) return;
            if (MyMessageBox.Show("请确认是否机台安全，在进行复位动作？", "Tips", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }
            //var status1 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20);
            //var status2 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20);
            //if (!status1 || !status2)
            //{
            //    MyMessageBox.Show("清洁气缸不在安全位置！请排查");
            //    GlobalTool.LogView.LogInfor("清洁气缸不在安全位置！请排查", "The cleaning cylinder is not in a safe position! Please investigate", Color.Red);
            //    return;
            //}

            var status4 = GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号, 3, 2, 20);
            var status5 = GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号, 3, 2, 20);

            if (status4 || status5)
            {
                MyMessageBox.Show("探针组件不在安全位置！请排查安全信号");
                GlobalTool.LogView.LogInfor("探针组件不在安全位置！请排查", "The probe component is not in a safe position! Please investigate", Color.Red);
                return;
            }

            AxisNameType tmp = AxisNameType.Ocr_A_Z;
            for (int i = 0; i < GlobalTool.UserDefineNameDic.Keys.Count; i++)
            {
                if (GlobalTool.UserDefineNameDic[GlobalTool.UserDefineNameDic.Keys.ToArray()[i]] == comboBox1.Text)
                {
                    tmp = (AxisNameType)Enum.Parse(typeof(AxisNameType), GlobalTool.UserDefineNameDic.Keys.ToArray()[i]);
                }
            }

            if (tmp == AxisNameType.DivergeR_X || tmp == AxisNameType.DivergeR_Y
            || tmp == AxisNameType.Tool_A_θ /*|| tmp == AxisNameType.Tool_B_θ*/
            || tmp == AxisNameType.Tool_C_θ|| tmp == AxisNameType.DivergeL_X || tmp == AxisNameType.DivergeL_Y) return;

            if (tmp == AxisNameType.Tool_A_Z)
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), -20, GlobalTool.SysIni.ZAvoidSpeedRate, true);

                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
                if (Math.Abs(Pos - GlobalTool.SysIni.CarryX1SafePostition) > 0.1)
                {
                    MyMessageBox.Show("上料搬运轴不在安全位置，请确认后在复位！");
                    return;
                }
            }
            if (tmp == AxisNameType.Tool_B_Z)
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), -20, GlobalTool.SysIni.ZAvoidSpeedRate, true);

                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
                if (Math.Abs(Pos - GlobalTool.SysIni.CarryX2SafePostition) > 0.1)
                {
                    MyMessageBox.Show("中间搬运轴不在安全位置，请确认后在复位！");
                    return;
                }
            }
            if (tmp == AxisNameType.Tool_C_Z)
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), -20, GlobalTool.SysIni.ZAvoidSpeedRate, true);

                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
                if (Math.Abs(Pos - GlobalTool.SysIni.CarryX3SafePostition) > 0.1)
                {
                    MyMessageBox.Show("下料搬运轴不在安全位置，请确认后在复位！");
                    return;
                }
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref Pos);
                if (Math.Abs(Pos - GlobalTool.SysIni.BlueTapUnLoadX) > 0.1)
                {
                    MyMessageBox.Show("下料Y轴不在安全位置，请确认后在复位！");
                    return;
                }
            }
            if (tmp == AxisNameType.Load_X)
            {
                if (GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down) == false)
                {
                    MyMessageBox.Show("顶针气缸不在安全位置，请确认后在复位！");
                    return;
                }
            }
            if (tmp == AxisNameType.Load_Y)
            {
                if (GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down) == false)
                {
                    MyMessageBox.Show("顶针气缸不在安全位置，请确认后在复位！");
                    return;
                }
            }

            try
            {
                if (GlobalTool.AxisContorl.SearchHome(GlobalTool.GetAxisIdByAxisName(tmp)) == false)
                {
                    MyMessageBox.Show("Home 失败");
                }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            if (tmp == AxisNameType.Tool_C_Z)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
            }
            if (tmp == AxisNameType.Tool_B_Z)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
            }
            if (tmp == AxisNameType.Tool_A_Z)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            }
        }

        private void button55_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            System.Threading.Thread t2 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t3 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            t2.IsBackground = true;
            t3.IsBackground = true;
            t2.Start(AxisNameType.Coupling_A_X.ToString());
            t3.Start(AxisNameType.Coupling_A_Z.ToString());
            while (true)
            {
                System.Threading.Thread.Sleep(10);
                Application.DoEvents();
                if (t2.ThreadState == System.Threading.ThreadState.Stopped && t3.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            MyMessageBox.Show("复位完成！");
        }
        public void eSingleAxisHome(object tmp)
        {
            AxisNameType _tmp = (AxisNameType)Enum.Parse(typeof(AxisNameType), tmp.ToString());
            GlobalTool.AxisContorl.SearchHome(GlobalTool.GetAxisIdByAxisName(_tmp));
        }

        private void button56_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            System.Threading.Thread t1 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t2 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t3 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            t1.IsBackground = true;
            t2.IsBackground = true;
            t3.IsBackground = true;
            t1.Start(AxisNameType.Chip_A_X1.ToString());
            t2.Start(AxisNameType.Chip_A_Y1.ToString());
            t3.Start(AxisNameType.Chip_A_θ1.ToString());

            while (true)
            {
                Application.DoEvents();
                if (t2.ThreadState == System.Threading.ThreadState.Stopped && t3.ThreadState == System.Threading.ThreadState.Stopped && t1.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            MyMessageBox.Show("复位完成！");
        }

        private void button59_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }

            System.Threading.Thread t1 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t2 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t3 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            t1.IsBackground = true;
            t2.IsBackground = true;
            t3.IsBackground = true;
            t1.Start(AxisNameType.Chip_B_X1.ToString());
            t2.Start(AxisNameType.Chip_B_Y1.ToString());
            t3.Start(AxisNameType.Chip_B_θ1.ToString());

            while (true)
            {
                Application.DoEvents();
                if (t2.ThreadState == System.Threading.ThreadState.Stopped && t3.ThreadState == System.Threading.ThreadState.Stopped && t1.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            MyMessageBox.Show("复位完成！");
        }

        /// <summary>
        /// 左测定平台
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button60_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }

            System.Threading.Thread t1 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t2 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            System.Threading.Thread t3 = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(eSingleAxisHome));
            t1.IsBackground = true;
            t2.IsBackground = true;
            t3.IsBackground = true;
            t2.Start(AxisNameType.Coupling_B_X.ToString());
            t3.Start(AxisNameType.Coupling_B_Z.ToString());
            while (true)
            {
                Application.DoEvents();
                if (t2.ThreadState == System.Threading.ThreadState.Stopped && t3.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            MyMessageBox.Show("复位完成！");
        }

        private void button61_Click(object sender, EventArgs e)
        {
            FrmIO.Instance.Show();
        }


        private void TracBar_Scroll(object Sender, EventArgs e)
        {
            TrackBar tb = (TrackBar)Sender;
            LightControllerName name = (LightControllerName)Enum.Parse(typeof(LightControllerName), tb.Tag.ToString());
            GlobalTool.OpenLight(name, tb.Value);
            lightdic[name].Text = tb.Value.ToString();
        }

        private void button63_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            WorkFlow.SrcapPickAction(true, DATAStation.LeftStage);
            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
        }


        private void button70_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            WorkFlow.SrcapPickAction(true, DATAStation.RightStage);
            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
        }



        private void button72_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            button24.Enabled= WorkFlow.RightLastLocation();
        }

        private void button41_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            WorkFlow.PinGoSafekPos(DATAStation.RightStage, RotationType.A);
        }

        private void button76_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            WorkFlow.PinGoWorkPos(DATAStation.LeftStage, RotationType.A);
        }

        private void button75_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
        }

        private void button85_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.SetOutPut(OutPutNameType.Scrap_Cylinder_B, true);
        }

        private void button84_Click(object sender, EventArgs e)
        {

            GlobalTool.SetOutPut(OutPutNameType.Scrap_Cylinder_B, false);
        }

        private void button83_Click(object sender, EventArgs e)
        {

        }


        private void button79_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.SetOutPut(OutPutNameType.Scrap_Cylinder_A, true);
        }

        private void button78_Click(object sender, EventArgs e)
        {
            GlobalTool.SetOutPut(OutPutNameType.Scrap_Cylinder_A, false);
        }


        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.上料相机点光源, Convert.ToInt16(txtLoadSpotLight.Text));
            }
        }

        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.蓝魔条形光源, Convert.ToInt16(txtLoadRingLight.Text));
            }
        }

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.ORC相机点光源, Convert.ToInt16(txtFrontRightSpotLightValue.Text));
            }
        }

        //private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    TextBox txt = (TextBox)sender;
        //    if (txt.Text.Contains(".") == true)
        //    {
        //        MyMessageBox.Show("请输入整数！");
        //        return;
        //    }
        //    if (txt.Text.Contains("-") == true)
        //    {
        //        MyMessageBox.Show("请输入正整数！");
        //        return;
        //    }
        //    if (e.KeyChar == '\r')
        //    {
        //        GlobalTool.OpenLight(LightControllerName.蓝膜辅助条形光源, Convert.ToInt16(txtLoadRoughLight.Text));
        //    }
        //}

        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.右监控前光源, Convert.ToInt16(textBox12.Text));
            }
        }

        private void textBox13_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.右监控后光源, Convert.ToInt16(textBox13.Text));
            }
        }

        private void textBox14_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.左相机点光源, Convert.ToInt16(txtFrontLeftSpotLightValue.Text));
            }
        }

        private void textBox16_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.左监控前光源, Convert.ToInt16(textBox16.Text));
            }
        }

        private void textBox17_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.左监控后光源, Convert.ToInt16(textBox17.Text));
            }
        }

        private void textBox18_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.下料相机点光源, Convert.ToInt16(Convert.ToDouble(textBox18.Text)));
            }
        }

        private void textBox19_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.下相机环形光源, Convert.ToInt16(textBox19.Text));
            }
        }

        private void textBox20_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.下相机点光源, Convert.ToInt16(textBox20.Text));
            }
        }

        private void button87_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.LoadCamera.ToString() + "," + txtLoadCameraEx.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void groupBox14_Enter(object sender, EventArgs e)
        {

        }

        private void button89_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.RightCamera.ToString()+"," + txtFrontRightCameraEx.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button88_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("RightRearCamera," + textBox23.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button90_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.LeftCamera.ToString() + "," + txtFrontLeftCameraEx.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button91_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("LeftRearCamera," + textBox25.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button93_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + textBox26.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button92_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + textBox27.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private bool IsSaftPos()
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.CarryZ1SafePostition - Pos) < 0.01))
                return false;

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.CarryZ2SafePostition - Pos) < 0.01))
                return false;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.CarryZ3SafePostition - Pos) < 0.01))
                return false;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.CarryX1SafePostition - Pos) < 0.01))
                return false;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.CarryX2SafePostition - Pos) < 0.01))
                return false;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.CarryX3SafePostition - Pos) < 0.01))
                return false;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.RightPinZSafePostition - Pos) < 0.01))
                return false;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref Pos);
            if (!(Math.Abs(GlobalTool.SysIni.LeftPinZSafePostition - Pos) < 0.01))
                return false;
            return true;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {

            try
            {
                if (IsStopRefresh)
                {
                    UpdateAxisStatus();
                    button1.BackColor = IsSaftPos() ? Color.Green : Color.Orange;

                }
            }
            catch (Exception exp)
            {
                // GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
            }

        }

        /// <summary>
        /// 测定端水平相机
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button96_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }

            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            (sender as Control).Enabled = false;

            WorkFlow.CupplingAxisMoveWatch(DATAStation.RightStage);
            (sender as Control).Enabled = true;
        }

        private void button95_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            (sender as Control).Enabled = false;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (MyMessageBox.Show("请确认位置是否安全？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                WorkFlow.CupplingAxisMoveWatch(DATAStation.LeftStage);
            }

            (sender as Control).Enabled = true;
        }

        /// <summary>
        /// 下相机识别
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button97_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!GlobalTool.OpenLightScene("ManualDownCamera",
                new GlobalTool.LightSceneSetting(LightControllerName.下相机环形光源, GlobalTool.ProductIni.DownCameraViewPartRingLightValue),
                new GlobalTool.LightSceneSetting(LightControllerName.下相机点光源, GlobalTool.ProductIni.DownCameraViewPartSpotLightValue)))
            {
                MyMessageBox.Show("下相机光源未就绪，禁止拍照！");
                return;
            }
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.ProductIni.DownCameraViewPartExpValue);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            double PosViewDown = GlobalTool.ProductIni.DownCameraViewToolCPos == 0 ? GlobalTool.SysIni.ToolCInDownCameraCenterPostition.Z3 : GlobalTool.ProductIni.DownCameraViewToolCPos;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PosViewDown, 1, true);
            if (!WorkFlow.DownCameraViewPart())
                return;
            MyMessageBox.Show($"下相机计算出的偏移量为，X:{GlobalTool.DownCameraInformation.OffSetX},Y:{GlobalTool.DownCameraInformation.OffSetY},θ:{GlobalTool.DownCameraInformation.OffSetAngle}"); // zxf 20241130
        }


        private void button99_Click(object sender, EventArgs e)
        {
            if (button99.BackColor == Color.Transparent)
            {
                GlobalTool.SetOutPut(OutPutNameType.Blue_Tape_Vaccuum, true);
                button99.BackColor = Color.Green;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Blue_Tape_Vaccuum, false);
                button99.BackColor = Color.Transparent;
            }
        }

        private void button100_Click(object sender, EventArgs e)
        {
            if (button100.BackColor == Color.Transparent)
            {
                button103.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, true);
                button100.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, false);
                button100.BackColor = Color.Transparent;
            }
        }

        private void button101_Click(object sender, EventArgs e)
        {
            if (button101.BackColor == Color.Transparent)
            {
                button104.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, true);
                button101.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);
                button101.BackColor = Color.Transparent;
            }
        }

        private void button102_Click(object sender, EventArgs e)
        {
            if (button102.BackColor == Color.Transparent)
            {
                button105.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, true);
                button102.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                button102.BackColor = Color.Transparent;
            }

        }

        private void button103_Click(object sender, EventArgs e)
        {
            if (button103.BackColor == Color.Transparent)
            {
                button100.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, true);
                button103.BackColor = Color.GreenYellow;

            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                button103.BackColor = Color.Transparent;
            }
        }

        private void button104_Click(object sender, EventArgs e)
        {
            if (button104.BackColor == Color.Transparent)
            {
                button101.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, true);
                button104.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                button104.BackColor = Color.Transparent;
            }
        }

        private void button105_Click(object sender, EventArgs e)
        {
            if (button105.BackColor == Color.Transparent)
            {
                button102.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, true);
                button105.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, false);
                button105.BackColor = Color.Transparent;
            }

        }

        /// <summary>
        /// 上料吸嘴去取料位置(辅助)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button108_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            GlobalTool.LogView.LogInfor("吸嘴A,X轴到取料位置：" + GlobalTool.SysIni.ToolAPickPartXPos,
                "Suction nozzle A, X-axis to material pickup position：" + GlobalTool.SysIni.ToolAPickPartXPos, System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.ToolAPickPartXPos + GlobalTool.SysIni.ToolAPickOffset + GlobalTool.ProductIni.ToolAPickOffset);
            GlobalTool.LogView.LogInfor("吸嘴A,X轴走到取料预压位置：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis),
                "Suction nozzle A, X-axis moves to the material pre pressing position：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis), System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);
            GlobalTool.LogView.LogInfor("吸嘴A,Z轴走到取料预压位置：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis),
                "Suction nozzle A, Z-axis move to the material pre pressing position：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis), System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.ToolAPickHight, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed);
        }

        private void button107_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            if (MyMessageBox.Show("右平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
            }

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolAPlaceOffset + GlobalTool.ProductIni.ToolAPlaceOffset;
            GlobalTool.LogView.LogInfor("右吸嘴移动到放置物料到右平台的位置",
                "Move the right suction nozzle to the position where the material is placed on the right platform", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), PickPos);

            double ToolAPalceHight = 0;
            ToolAPalceHight = GlobalTool.SysIni.ToolAPlaceHight - GlobalTool.ProductIni.DieSizeThick;
            GlobalTool.LogView.LogInfor(string.Format("右吸嘴放置物料高度为{0}", new object[] { ToolAPalceHight }),
                string.Format("The height of the material placed on the right suction nozzle is{0}", new object[] { ToolAPalceHight }), Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ToolAPalceHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ToolAPalceHight, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed);
        }

        private void button106_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            if (MyMessageBox.Show("右平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
            }
            GlobalTool.LogView.LogInfor("中吸嘴移动到安全位置", "Move the suction nozzle to a safe position", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));

                        break;
                    }
            }

            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos);
            GlobalTool.LogView.LogInfor("中吸嘴移动到取料位置",
                "Move the suction nozzle to the feeding position", System.Drawing.Color.Black);

            double ToolBPickH = 0;
            ToolBPickH = GlobalTool.SysIni.ToolBPickHight - GlobalTool.ProductIni.DieSizeThick;
            GlobalTool.LogView.LogInfor("中吸嘴下降到取料高度", "Lower the suction nozzle to the material collection height", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ToolBPickH - GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ToolBPickH, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed, false, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed);
        }

        private void button69_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            if (MyMessageBox.Show("左平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
            }

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
            double PickPos = 0;
            GlobalTool.LogView.LogInfor("中吸嘴移动到放置物料位置", "Move the suction nozzle to the material placement position", System.Drawing.Color.Black);

            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPlaceOffset + GlobalTool.ProductIni.ToolBPlaceOffset;

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos);

            double PlaceHight = 0;
            PlaceHight = GlobalTool.SysIni.ToolBPlaceHight - GlobalTool.ProductIni.DieSizeThick;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), PlaceHight - GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), PlaceHight, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed);
        }

        private void button68_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (MyMessageBox.Show("左平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
            }
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), PickPos);

            double PlaceHight = 0;
            PlaceHight = GlobalTool.SysIni.ToolCPickHight - GlobalTool.ProductIni.DieSizeThick;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PlaceHight - GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PlaceHight, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed);
        }

        private void button119_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20) || !GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}

            WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);

            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), 1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z3, 1, true);


                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z2, 1, true);

                        break;

                    }
                case eUpCameraPostion.上料轴:
                    {
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z1, 1, true);


                        break;
                    }
            }

            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraViweRightCricleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewRightExpTime);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button118_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20) || !GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}

            WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);

            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), 1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z3, 1, true);


                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z2, 1, true);


                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z1, 1, true);


                        break;
                    }
            }

            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraViweLeftCricleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewLeftExpTime);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button117_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), 1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z3, 1, true);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z2, 1, true);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1, 1, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z1, 1, true);

                        break;
                    }
            }


            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraViweMarkUpSpotLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.UpCameraViweMarkDownRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.UpCameraViweMarkDownSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewMarkExpTime);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button116_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.DownCameraViweMarkUpSpotLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViweMarkDownRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViweMarkDownSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DowmCameraViewMarkExpTime);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private bool IsPlatform_Air_Switch = false;

        /// <summary>
        /// 清洁载台
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button126_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            var btn = sender as Button;
            btn.Enabled = false;
            if (btn.BackColor == Color.YellowGreen)
            {
                if (MyMessageBox.Show("是否要恢复位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    btn.BackColor = Color.Transparent;

                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), GlobalTool.SysIni.Coupilng_A_FrontXpos, 1, true);
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), GlobalTool.SysIni.Coupling_B_FrontXpos, 1, true);


                    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                    {
                        double PosY1 = 0;
                        PosY1 = GlobalTool.SysIni.Coupling_A_SafeYpos;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), PosY1);

                        double PosY2 = 0;
                        PosY2 = GlobalTool.SysIni.Coupling_B_SafeYpos;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), PosY2);
                    }

                    GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
                    GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);

                    GlobalTool.SetOutPut(OutPutNameType.Platform_Air_Switch, IsPlatform_Air_Switch);

                    //探针回到安全高度
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), GlobalTool.SysIni.RightPinZSafePostition, 1, false);
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), GlobalTool.SysIni.LeftPinZSafePostition, 1, false);

                }
            }
            else
            {

                if (MyMessageBox.Show("是否要到清洁载台位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (GlobalTool.EQGoToSafePostion() == false) return;

                    if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
                    {
                        MyMessageBox.Show("右探针轴不在安全位置，请确认后在运动！");
                        return;
                    }
                    if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
                    {
                        MyMessageBox.Show("左探针轴不在安全位置，请确认后在运动！");
                        return;
                    }

                    WorkFlow.CarrierGoTestPos(DATAStation.RightStage);
                    WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);

                    btn.BackColor = Color.YellowGreen;

                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), -1, 1, false);//YXG 20250730 在探针安全位不方便清洁载台，所以升高至-1处
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), -1, 1, false);

                    GlobalTool.SetOutPut(OutPutNameType.Materiel_A_Vaccuum_1, false);
                    GlobalTool.SetOutPut(OutPutNameType.Materiel_B_Vaccuum_1, false);

                    GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, true);
                    GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, true);
                    GlobalTool.OpenLight(LightControllerName.左相机点光源,Convert.ToInt16( GlobalTool.SysIni.CameraFocusChuck_Light_Left));
                    GlobalTool.OpenLight(LightControllerName.ORC相机点光源, Convert.ToInt16(GlobalTool.SysIni.CameraFocusChuck_Light_Right));
                    IsPlatform_Air_Switch = GlobalTool.ReadOutPutStatus(OutPutNameType.Platform_Air_Switch);
                    GlobalTool.SetOutPut(OutPutNameType.Platform_Air_Switch, true);

                    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                    {
                        double PosY1 = 0;
                        PosY1 = GlobalTool.SysIni.Coupling_A_SafeYpos;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), PosY1);

                        double PosY2 = 0;
                        PosY2 = GlobalTool.SysIni.Coupling_B_SafeYpos;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), PosY2);
                    }

                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), GlobalTool.SysIni.Coupilng_A_ClearXpos, GlobalTool.SysIni.AvoidSpeedRate, true);
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), GlobalTool.SysIni.Coupling_B_ClearXpos, GlobalTool.SysIni.AvoidSpeedRate, true);

                    //FrmClearStage frmClearStage = new FrmClearStage();
                    //frmClearStage.ShowDialog();
                }

            }
            btn.Enabled = true;
        }

        private void button127_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn.BackColor == Color.Transparent)
            {
                button129.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Materiel_B_Vaccuum_1, true);
                btn.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Materiel_B_Vaccuum_1, false);
                btn.BackColor = Color.Transparent;
            }
        }
        private void button129_Click_1(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn.BackColor == Color.Transparent)
            {
                button127.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Materiel_B_Vaccuum_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, true);
                btn.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Materiel_B_Vaccuum_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);
                btn.BackColor = Color.Transparent;
            }

        }




        private void button136_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn.BackColor == Color.Transparent)
            {
                button133.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Materiel_A_Vaccuum_1, true);
                btn.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Materiel_A_Vaccuum_1, false);
                btn.BackColor = Color.Transparent;
            }

        }
        private void button133_Click_1(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn.BackColor == Color.Transparent)
            {
                button136.BackColor = Color.Transparent;
                GlobalTool.SetOutPut(OutPutNameType.Materiel_A_Vaccuum_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, true);
                btn.BackColor = Color.GreenYellow;
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.Materiel_A_Vaccuum_1, false);
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
                btn.BackColor = Color.Transparent;
            }

        }





        private void button131_Click_1(object sender, EventArgs e)
        {
            GlobalTool.SetOutPut(OutPutNameType.Platform_Air_Switch, !(GlobalTool.ReadOutPutStatus(OutPutNameType.Platform_Air_Switch)));
        }

        private void button135_Click(object sender, EventArgs e)
        {
            GlobalTool.SetOutPut(OutPutNameType.Platform_Air_Switch, !(GlobalTool.ReadOutPutStatus(OutPutNameType.Platform_Air_Switch)));
        }
        private DATAStation Dst = DATAStation.RightStage;
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CancelManualScan();
            try
            {
                
                if (((TabControl)sender).SelectedTab.Text == "右平台单元"|| ((TabControl)sender).SelectedTab.Text == "RS Unit")
                    Dst = DATAStation.RightStage;
                if (((TabControl)sender).SelectedTab.Text == "左平台单元"|| ((TabControl)sender).SelectedTab.Text == "LS Unit")
                    Dst = DATAStation.LeftStage;
            }
            catch
            { }
        }


        #region 运动按钮
        private void pictureBox80_Click_1(object sender, EventArgs e)
        {

            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_θ), 1 * Dis(groupBox4));

        }

        private void pictureBox79_Click(object sender, EventArgs e)
        {

            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_θ), -1 * Dis(groupBox4));

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            if (Pos < GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3)
            {
                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos1);
                if (Pos1 - GlobalTool.ProductIni.UnLoadPutDieZPos/*GlobalTool.SysIni.ToolCPlaceHight1*/ > GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {
                    MyMessageBox.Show("Z轴不在安全位置，请确认！");
                    return;
                }
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), -1 * Dis(groupBox10));
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), 1 * Dis(groupBox10));
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), 1 * Dis(groupBox7));
        }

        /// <summary>
        /// 探针Z
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref Pos);
            double SafePos = 0;
            SafePos = GlobalTool.ProductIni.PinAWorkFrontPos;
            double TagertPos = Pos + (-1 * Dis(groupBox7));

            // 探针不安全时，不下压
            if (GlobalTool.SysIni.Pin1.MonitorEnable)
            {
                System.Threading.Thread.Sleep(Convert.ToInt32(GlobalTool.SysIni.Pin1.ReadDelayTime * 1000));
                GlobalTool.SysIni.Pin1.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(GlobalTool.EquipSetting.RightPinChannel), 2);
                if (GlobalTool.SysIni.Pin1.RealVal > GlobalTool.SysIni.Pin1.MonitorUp ||
                    GlobalTool.SysIni.Pin1.RealVal < GlobalTool.SysIni.Pin1.MonitorDown)
                {
                    string msg = string.Format("Pin1  扎针压力异常！监测压力值：{0}，压力上限：{1}，压力下限：{2}",
                        new object[] { GlobalTool.SysIni.Pin1.RealVal, GlobalTool.SysIni.Pin1.MonitorUp, GlobalTool.SysIni.Pin1.MonitorDown });
                    string Enmsg = string.Format("Pin1 1 Abnormal needle pressure!Monitoring pressure values：{0}，pressure Upper：{1}，pressure Lower：{2}",
                      new object[] { GlobalTool.SysIni.Pin1.RealVal, GlobalTool.SysIni.Pin1.MonitorUp, GlobalTool.SysIni.Pin1.MonitorDown });
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                    WorkFlow.ActionTriggerPause(msg, Enmsg);
                    GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Red);
                    return;
                }
            }

            if (TagertPos < SafePos)
            {
                if (MyMessageBox.Show("探针降到不安全位置是否需要进行下降！", "AlarMessage", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
                /*
                {
                    GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), -1 * Dis(groupBox7));

                    // 探针不安全时，抬到安全位置
                    if (GlobalTool.SysIni.Pin1.MonitorEnable)
                    {
                        System.Threading.Thread.Sleep(Convert.ToInt32(GlobalTool.SysIni.Pin1.ReadDelayTime * 1000));
                        GlobalTool.SysIni.Pin1.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(1), 2);
                        if (GlobalTool.SysIni.Pin1.RealVal > GlobalTool.SysIni.Pin1.MonitorUp ||
                            GlobalTool.SysIni.Pin1.RealVal < GlobalTool.SysIni.Pin1.MonitorDown)
                        {
                            WorkFlow.PinGoSafekPos(DATAStation.RightStage, RotationType.A);
                            string msg = string.Format("Pin1  扎针压力异常！监测压力值：{0}，压力上限：{1}，压力下限：{2}",
                                new object[] { GlobalTool.SysIni.Pin1.RealVal, GlobalTool.SysIni.Pin1.MonitorUp, GlobalTool.SysIni.Pin1.MonitorDown });
                            string Enmsg = string.Format("Pin1 1 Abnormal needle pressure!Monitoring pressure values：{0}，pressure Upper：{1}，pressure Lower：{2}",
                              new object[] { GlobalTool.SysIni.Pin1.RealVal, GlobalTool.SysIni.Pin1.MonitorUp, GlobalTool.SysIni.Pin1.MonitorDown });
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                            WorkFlow.ActionTriggerPause(msg, Enmsg);
                            GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Red);
                        }
                    }

                    return;
                }
                else
                    return;
                */
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), -1 * Dis(groupBox7));

            // 探针不安全时，抬到安全位置
            if (GlobalTool.SysIni.Pin1.MonitorEnable)
            {
                System.Threading.Thread.Sleep(Convert.ToInt32(GlobalTool.SysIni.Pin1.ReadDelayTime * 1000));
                GlobalTool.SysIni.Pin1.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(GlobalTool.EquipSetting.RightPinChannel), 2);
                if (GlobalTool.SysIni.Pin1.RealVal > GlobalTool.SysIni.Pin1.MonitorUp ||
                    GlobalTool.SysIni.Pin1.RealVal < GlobalTool.SysIni.Pin1.MonitorDown)
                {
                    WorkFlow.PinGoSafekPos(DATAStation.RightStage, RotationType.A);
                    string msg = string.Format("Pin1  扎针压力异常！监测压力值：{0}，压力上限：{1}，压力下限：{2}",
                        new object[] { GlobalTool.SysIni.Pin1.RealVal, GlobalTool.SysIni.Pin1.MonitorUp, GlobalTool.SysIni.Pin1.MonitorDown });
                    string Enmsg = string.Format("Pin1 1 Abnormal needle pressure!Monitoring pressure values：{0}，pressure Upper：{1}，pressure Lower：{2}",
                      new object[] { GlobalTool.SysIni.Pin1.RealVal, GlobalTool.SysIni.Pin1.MonitorUp, GlobalTool.SysIni.Pin1.MonitorDown });
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                    WorkFlow.ActionTriggerPause(msg, Enmsg);
                    GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Red);
                }
            }

        }

        private void pictureBox73_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), 1 * Dis(groupBox12));
        }

        private void pictureBox74_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref Pos);
            double SafePos = 0;
            SafePos = GlobalTool.ProductIni.PinBWorkFrontPos;
            double TagertPos = Pos + (-1 * Dis(groupBox12));
            if (TagertPos < SafePos)
            {
                if (MyMessageBox.Show("探针降到不安全位置是否需要进行下降！", "AlarMessage", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), -1 * Dis(groupBox12));
                    return;
                }
                else
                    return;

            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), -1 * Dis(groupBox12));

        }

        private void pictureBox29_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_θ), -1 * Dis(groupBox10));
        }

        private void pictureBox30_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_θ), Dis(groupBox10));
        }


        private void pictureBox65_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Material_Z), -1 * Dis(groupBox2));
        }

        private void pictureBox66_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Material_Z), 1 * Dis(groupBox2));
        }

        /// <summary>
        /// 上料X+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox21_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsNozzleSafe(1) == false) // zxf 20241128
            {
                if (MyMessageBox.Show("上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            //if (GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down) == false)
            //{
            //    MyMessageBox.Show("顶针气缸不在安全位置，请确认后在复位！");
            //    return;
            //}
            //double Pos22 = 0;
            //GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref Pos22);
            //double Pos23 = 0;
            //GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref Pos23);

            //if (WorkFlow.IsPointInCricle(Pos23 + 1 * Dis(groupBox2), Pos22) == false)
            //{
            //    return;
            //}
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), +1 * Dis(groupBox2));

        }

        /// <summary>
        /// 上料X-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox22_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsNozzleSafe(1) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }

            //if (GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down) == false)
            //{
            //    MyMessageBox.Show("顶针气缸不在安全位置，请确认后在复位！");
            //    return;
            //}
            //double Pos22 = 0;
            //GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref Pos22);
            //double Pos23 = 0;
            //GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref Pos23);

            //if (WorkFlow.IsPointInCricle(Pos23 - 1 * Dis(groupBox2), Pos22) == false)
            //{
            //    return;
            //}
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), -1 * Dis(groupBox2));

        }

        /// <summary>
        /// 上料顺时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(1) == false) // zxf 20241128
            {
                if (MyMessageBox.Show("上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), -1 * Dis(groupBox2));

        }

        /// <summary>
        /// 上料逆时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(1) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), 1 * Dis(groupBox2));

        }

        /// <summary>
        /// 上料Y-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox19_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsNozzleSafe(1) == false) // zxf 20241128
            {
                if (MyMessageBox.Show("上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }

            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), -1 * Dis(groupBox2));

        }

        /// <summary>
        /// 上料Y-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox20_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsNozzleSafe(1) == false) // zxf 20241128
            {
                if (MyMessageBox.Show("上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            //if (GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down) == false)
            //{
            //    MyMessageBox.Show("顶针气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            //double Pos22 = 0;
            //GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref Pos22);
            //double Pos23 = 0;
            //GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref Pos23);

            //if (WorkFlow.IsPointInCricle(Pos23, Pos22 + 1 * Dis(groupBox2)) == false)
            //{
            //    return;
            //}
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), 1 * Dis(groupBox2));

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), -1 * Dis(groupBox4));

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (Dis(groupBox4) >= 5)
            {
                MyMessageBox.Show("位移过大，请重新选择位移量！");
                return;
            }
            double Pos = 0;
            double ZMotionRatio = 1;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolAPlaceOffset + GlobalTool.ProductIni.ToolAPlaceOffset;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                double Pos1 = 0;
                ZMotionRatio = GlobalTool.SysIni.ZLowSpeedRation;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos1);
                if (Dis(groupBox4) >= 1)
                {
                    //MyMessageBox.Show("位移过大，请重新选择位移量！");
                    //return;
                }
            }
            if (Pos < GlobalTool.SysIni.CarryX1SafePostition)
            {
                ZMotionRatio = GlobalTool.SysIni.ZLowSpeedRation;
                if (Dis(groupBox4) >= 0.1)
                {
                    //MyMessageBox.Show("位移过大，请重新选择位移量！");
                    //return;
                }
            }
            if (ZMotionRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), 1 * Dis(groupBox4), ZMotionRatio, true, ZMotionRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), 1 * Dis(groupBox4));

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            double XMotionRatio = 1;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolAPlaceOffset + GlobalTool.ProductIni.ToolAPlaceOffset;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                XMotionRatio = GlobalTool.SysIni.XLowSpeedRation;
                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos1);
                if ((GlobalTool.SysIni.ToolAPickHight - Pos1) < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {
                    if (Dis(groupBox4) >= 1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }
            }
            if (Pos < GlobalTool.SysIni.CarryX1SafePostition)
                XMotionRatio = GlobalTool.SysIni.XLowSpeedRation;
            if (XMotionRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1 * Dis(groupBox4), XMotionRatio, true, XMotionRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1 * Dis(groupBox4));

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            double XMotionRatio = 1;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolAPlaceOffset + GlobalTool.ProductIni.ToolAPlaceOffset;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                XMotionRatio = GlobalTool.SysIni.XLowSpeedRation;

                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos1);
                if ((GlobalTool.SysIni.ToolAPickHight - Pos1) < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {
                    if (Dis(groupBox4) >= 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }

            }
            if (Pos < GlobalTool.SysIni.CarryX1SafePostition)
                XMotionRatio = GlobalTool.SysIni.XLowSpeedRation;
            if (XMotionRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), 1 * Dis(groupBox4), XMotionRatio, true, XMotionRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), 1 * Dis(groupBox4));
        }

        private void pictureBox35_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), 1 * Dis(groupBox7));
        }

        private void pictureBox36_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), -1 * Dis(groupBox7));
        }

        private void pictureBox37_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), 1 * Dis(groupBox7));
        }

        private void pictureBox38_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), -1 * Dis(groupBox7));
        }

        private void pictureBox39_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_θ1), -1 * Dis(groupBox7));
        }

        private void pictureBox40_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_θ1), 1 * Dis(groupBox7));
        }

        private void pictureBox23_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Z), 1 * Dis(groupBox7));

        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Z), -1 * Dis(groupBox7));

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                MyMessageBox.Show("功能未启用！"); return;
            }
            try
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), 1 * Dis(groupBox7));
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                MyMessageBox.Show("功能未启用！"); return;
            }
            try
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), -1 * Dis(groupBox7));
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            if (Dis(groupBox7) > 2)
            {
                if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                {
                    double PosY1 = 0;
                    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                        PosY1 = GlobalTool.SysIni.Coupling_A_SafeYpos;//.RightOSASafeY;
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), PosY1);
                }


            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), -1 * Dis(groupBox7));

        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            if (Dis(groupBox7) > 2)
            {
                if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                {
                    double PosY1 = 0;
                    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                        PosY1 = GlobalTool.SysIni.Coupling_A_SafeYpos;//.RightOSASafeY;
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), PosY1);
                }

            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), 1 * Dis(groupBox7));

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), -1 * Dis(groupBox6));

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (Dis(groupBox6) >= 5)
            {
                MyMessageBox.Show("位移过大，请重新选择位移量！");
                return;
            }
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            double ZMoveRatio = 1;
            double TagertPos1 = 0;
            double TagertPos2 = 0;
            //放料料位置判断
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPlaceOffset + GlobalTool.ProductIni.ToolBPlaceOffset;
            bool IsCarryInPutPos = false;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                TagertPos2 = Math.Min(GlobalTool.SysIni.ToolBPlaceHight, GlobalTool.SysIni.ToolBRearPlaceHight);
                IsCarryInPutPos = true;

            }
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            bool IsCarryInPickPos = false;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                TagertPos1 = Math.Min(GlobalTool.SysIni.ToolBPickBHight, GlobalTool.SysIni.ToolBPickHight);
                IsCarryInPickPos = true;

            }
            if (IsCarryInPickPos || IsCarryInPutPos)
            {
                double Pos1 = 0;
                double TagertPos = 0;
                if (IsCarryInPutPos) TagertPos = TagertPos2;
                if (IsCarryInPickPos) TagertPos = TagertPos1;
                ZMoveRatio = GlobalTool.SysIni.ZLowSpeedRation;
                if (Dis(groupBox6) >= 1)
                {
                    //MyMessageBox.Show("位移过大，请重新选择位移量！");
                    //return;
                }
            }

            if (ZMoveRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), 1 * Dis(groupBox6), ZMoveRatio, true, ZMoveRatio / 2);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), 1 * Dis(groupBox6));

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            double XMoveRatio = 1;
            double TagertPos1 = 0;
            double TagertPos2 = 0;
            //放料料位置判断
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPlaceOffset + GlobalTool.ProductIni.ToolBPlaceOffset;
            bool IsCarryInPutPos = false;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                TagertPos2 = Math.Min(GlobalTool.SysIni.ToolBPlaceHight, GlobalTool.SysIni.ToolBRearPlaceHight);
                IsCarryInPutPos = true;

            }
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            bool IsCarryInPickPos = false;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                TagertPos1 = Math.Min(GlobalTool.SysIni.ToolBPickBHight, GlobalTool.SysIni.ToolBPickHight);
                IsCarryInPickPos = true;

            }
            if (IsCarryInPickPos || IsCarryInPutPos)
            {
                XMoveRatio = GlobalTool.SysIni.XLowSpeedRation;

                double Pos1 = 0;
                double TagertPos = 0;
                if (IsCarryInPutPos) TagertPos = TagertPos2;
                if (IsCarryInPickPos) TagertPos = TagertPos1;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos1);
                if ((TagertPos - Pos1) < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {

                    if (Dis(groupBox6) >= 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }
            }
            if (XMoveRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), 1 * Dis(groupBox6), XMoveRatio, true, XMoveRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), 1 * Dis(groupBox6));
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            double XMoveRatio = 1;
            double TagertPos1 = 0;
            double TagertPos2 = 0;
            //放料料位置判断
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPlaceOffset + GlobalTool.ProductIni.ToolBPlaceOffset;
            bool IsCarryInPutPos = false;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                TagertPos2 = Math.Min(GlobalTool.SysIni.ToolBPlaceHight, GlobalTool.SysIni.ToolBRearPlaceHight);
                IsCarryInPutPos = true;

            }
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            bool IsCarryInPickPos = false;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                TagertPos1 = Math.Min(GlobalTool.SysIni.ToolBPickBHight, GlobalTool.SysIni.ToolBPickHight);
                IsCarryInPickPos = true;

            }
            if (IsCarryInPickPos || IsCarryInPutPos)
            {
                XMoveRatio = GlobalTool.SysIni.XLowSpeedRation;

                double Pos1 = 0;
                double TagertPos = 0;
                if (IsCarryInPutPos) TagertPos = TagertPos2;
                if (IsCarryInPickPos) TagertPos = TagertPos1;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos1);
                if ((TagertPos - Pos1) < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {

                    if (Dis(groupBox6) >= 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }
            }
            if (XMoveRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), -1 * Dis(groupBox6), XMoveRatio, true, XMoveRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), -1 * Dis(groupBox6));
        }

        private void pictureBox63_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_A_Z), -1 * Dis(groupBox7));

        }

        private void pictureBox64_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_A_Z), 1 * Dis(groupBox7));
        }



        private void pictureBox68_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), 1 * Dis(groupBox12));

        }

        private void pictureBox70_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), -1 * Dis(groupBox12));
        }

        private void pictureBox72_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), 1 * Dis(groupBox12));
        }

        private void pictureBox71_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), -1 * Dis(groupBox12));
        }

        private void pictureBox69_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_θ1), -1 * Dis(groupBox12));
        }

        private void pictureBox67_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_θ1), 1 * Dis(groupBox12));
        }

        private void pictureBox55_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Z), 1 * Dis(groupBox12));

        }

        private void pictureBox54_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Z), -1 * Dis(groupBox12));

        }

        private void pictureBox52_Click(object sender, EventArgs e)
        {
            if (Dis(groupBox12) > 2)
            {
                if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                {
                    double PosY2 = 0;
                    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                        PosY2 = GlobalTool.SysIni.Coupling_B_SafeYpos;//.RightOSASafeY;
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), PosY2);
                }
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), 1 * Dis(groupBox12));

        }

        private void pictureBox50_Click(object sender, EventArgs e)
        {
            if (Dis(groupBox12) > 2)
            {
                if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                {
                    double PosY2 = 0;
                    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
                        PosY2 = GlobalTool.SysIni.Coupling_B_SafeYpos;//.RightOSASafeY;
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), PosY2);
                }
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), -1 * Dis(groupBox12));

        }

        private void pictureBox48_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                MyMessageBox.Show("功能未启用！"); return;
            }
            try
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), 1 * Dis(groupBox12));

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        private void pictureBox49_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                MyMessageBox.Show("功能未启用！"); return;
            }
            try
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), -1 * Dis(groupBox12));
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox33_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_B_Z), -1 * Dis(groupBox12));
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox34_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_B_Z), 1 * Dis(groupBox12));
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox25_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), -1 * Dis(groupBox10));

        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (Dis(groupBox10) >= 5)
            {
                MyMessageBox.Show("位移过大，请重新选择位移量！");
                return;
            }
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            double ZMoveRatio = 1;
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                ZMoveRatio = GlobalTool.SysIni.ZLowSpeedRation;
                if (Dis(groupBox10) >= 1)
                {
                    //MyMessageBox.Show("位移过大，请重新选择位移量！");
                    //return;
                }

            }
            if (ZMoveRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), 1 * Dis(groupBox10), ZMoveRatio, true, ZMoveRatio / 2);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), 1 * Dis(groupBox10));
        }

        private void pictureBox27_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            double XMoveRatio = 1;
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                XMoveRatio = GlobalTool.SysIni.XLowSpeedRation;
                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos1);
                if (Math.Min(GlobalTool.SysIni.ToolCPickHight, GlobalTool.SysIni.ToolCRearPickHight) - Pos1 < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {

                    if (Dis(groupBox10) >= 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }
            }
            if (Pos < GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3)
            {
                XMoveRatio = GlobalTool.SysIni.XLowSpeedRation;
                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos1);
                if (Math.Min(GlobalTool.SysIni.ToolCPickHight, GlobalTool.SysIni.ToolCRearPickHight) - Pos1 < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {

                    if (Dis(groupBox10) > 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }
            }
            if (XMoveRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), 1 * Dis(groupBox10), XMoveRatio, true, XMoveRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), 1 * Dis(groupBox10));
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            double XMoveRatio = 1;
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;
            if (Math.Abs(Pos - PickPos) < GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                XMoveRatio = GlobalTool.SysIni.XLowSpeedRation;
                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos1);
                if (Math.Min(GlobalTool.SysIni.ToolCPickHight, GlobalTool.SysIni.ToolCRearPickHight) - Pos1 < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {

                    if (Dis(groupBox10) >= 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        return;
                    }
                }
            }
            if (Pos < GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3)
            {
                XMoveRatio = GlobalTool.SysIni.XLowSpeedRation;
                double Pos1 = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos1);
                if (Math.Min(GlobalTool.SysIni.ToolCPickHight, GlobalTool.SysIni.ToolCRearPickHight) - Pos1 < GlobalTool.SysIni.ZSwitchLowSpeedDisPos)
                {

                    if (Dis(groupBox10) > 0.1)
                    {
                        MyMessageBox.Show("位移过大，请重新选择位移量！");
                        //return;
                    }
                }
            }
            if (XMoveRatio != 1)
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1 * Dis(groupBox10), XMoveRatio, true, XMoveRatio * 0.5);
            else
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1 * Dis(groupBox10));
        }

        private void PbxMoveDown(object sender, MouseEventArgs e)
        {
            PictureBox pbx = (PictureBox)sender;
            pbx.BorderStyle = BorderStyle.Fixed3D;
        }
        private void PbxMoveUp(object sender, MouseEventArgs e)
        {
            PictureBox pbx = (PictureBox)sender;
            pbx.BorderStyle = BorderStyle.FixedSingle;
        }

        #endregion
        private void button142_Click(object sender, EventArgs e)
        {
            GlobalTool.SetOutPut(OutPutNameType.监控画面切换, false);
            Thread.Sleep(500);
            GlobalTool.SetOutPut(OutPutNameType.监控画面切换, true);
            Thread.Sleep(500);
            GlobalTool.SetOutPut(OutPutNameType.监控画面切换, false);
        }


        private void button53_Click_1(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("LoadAuxCamera," + txtRoughCameraEx.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        Thread OCRRunThread = null;
        private void button62_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            if (button62.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_StartOCRVerify))/*"开始OCR验证"*/)
            {
                if (GlobalTool.IsLoadProductConfig == false)
                {
                    MyMessageBox.Show("请选择产品后操作！");
                    return;
                }

                if (GlobalTool.RunStatus == MachineRunStatu.Running)
                {
                    MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
                    return;
                }

                GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);

                button62.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_EndOCRVerify))/*"结束OCR验证"*/;

                GlobalTool.LoadOcrCount = 0;
                int totoalcount = 0;
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
                {
                    for (int i = 0; i < FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                    {
                        if (FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GetFishBoneEnable())
                        {
                            totoalcount += FrmFixtureInfo.Instance.LoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors.Count(x => x.NeedTest);
                        }
                    }
                }
                else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
                {
                    for (int i = 0; i < FrmFixtureInfo.Instance.LoadWafflePackInfor.Count; i++)
                    {
                        if (FrmFixtureInfo.Instance.LoadWafflePackInfor[i].FixtureEnableUse)
                        {
                            totoalcount += FrmFixtureInfo.Instance.LoadWafflePackInfor[i].fixtureDieInfors.Count(x => x.NeedTest);
                        }
                    }
                }

                if (totoalcount < 1)
                {
                    MessageBox.Show("the number of ocr is 0!");
                    return;
                }

                string path = "D:\\OCR";
                if (Directory.Exists(path) == false) System.IO.Directory.CreateDirectory(path);
                string fileName = path + "\\OCR_" + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss_fff") + ".csv";
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(fileName, true))
                {
                    sw.WriteLine("TotoalCount" + "," + "CurrentLoadNo" + "," + "CurrentLoadRowIndex" + "," + "CurrentLoadColIndex" + "," + "OCR,");
                }

                GlobalTool.IsOcrVerify = true;
                WorkFlow.FinalPick = 0;
                OCRRunThread = new Thread(() =>
                {
                    while (true)
                    {
                        GlobalTool.LoadCameraWorkingStatus = LoadStationWorkingStatus.供给开始;
                        GlobalTool.LoadCameraStatus = LoadStationStatus.Ilde;
                        WorkFlow.LoadStationWorkingRun();
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(fileName, true))
                        {
                            sw.WriteLine(totoalcount + "," + WorkFlow.CurrentLoadNo + "," + WorkFlow.CurrentLoadRowIndex + "," + WorkFlow.CurrentLoadColIndex + "," + GlobalTool.LoadCameraInformation.OCRSN);
                        }

                        if (GlobalTool.LoadOcrCount == totoalcount) break;

                        if (GlobalTool.LoadCameraStatus == LoadStationStatus.人工确认)
                        {
                            button62.Invoke(new Action(() => { button62.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_StartOCRVerify))/*"开始OCR验证"*/; }));

                            GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);

                            break;
                        }
                        Thread.Sleep(500);
                    }

                    GlobalTool.IsOcrVerify = false;
                    this.Invoke(new Action(() => MessageBox.Show("done !")));

                });
                OCRRunThread.Start();
            }
            else
            {
                GlobalTool.IsOcrVerify = false;
                try
                {
                    if (OCRRunThread != null)
                        OCRRunThread.Abort();

                    GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);
                }
                catch
                { }
                button62.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_StartOCRVerify))/*"开始OCR验证"*/;
            }
        }

        private void button149_Click(object sender, EventArgs e)
        {
            button197_Click(null, null);
            return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!GlobalTool.GetEQAxisSafe()) return;

            if (GlobalTool.EQGoToSafePostion() == false) return;
            button17.Enabled = false;

            if (MyMessageBox.Show("左平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
            }


            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
            var task = Task.Run(() =>
            {
                double PickPos = 0;
                switch (GlobalTool.SysIni.UpCameraPostion)
                {
                    case eUpCameraPostion.下料轴:
                        {
                            PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                            break;
                        }
                    case eUpCameraPostion.中间轴:
                        {
                            PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                            break;
                        }
                    case eUpCameraPostion.上料轴:
                        {
                            PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                            break;
                        }
                }
                PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), PickPos);
                if (GlobalTool.ProductIni.LeftAngleOffsetBeforeTest != 0)
                    GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_θ), GlobalTool.ProductIni.LeftAngleOffsetBeforeTest);
                double PickHight = 0;
                PickHight = GlobalTool.SysIni.ToolCPickHight - GlobalTool.ProductIni.DieSizeThick;
                while (true)
                {
                    Application.DoEvents();
                    bool motionDown1 = false;
                    bool motionDown2 = false;
                    bool motionDown3 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), ref motionDown1);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), ref motionDown2);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_θ1), ref motionDown3);
                    if (motionDown1 && motionDown2 && motionDown3)
                        break;
                }


                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PickHight - GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PickHight, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed);

                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, true);
                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                GlobalTool.SetOutPut(OutPutNameType.Materiel_B_Vaccuum_1, false);
                System.Threading.Thread.Sleep(20);
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, true);

                System.Threading.Thread.Sleep((int)GlobalTool.SysIni.StationAirTime);
                System.Threading.Thread.Sleep((int)GlobalTool.SysIni.VaccuumWaitTime);
                GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);
                GlobalTool.LogView.LogInfor("左吸嘴回到安全点", "Return the left suction nozzle to a safe point", Color.Black);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
                if (GlobalTool.ProductIni.LeftAngleOffsetBeforeTest != 0)
                    GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_θ), -GlobalTool.ProductIni.LeftAngleOffsetBeforeTest);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3);

            });

            while (true)
            {
                Thread.Sleep(50);
                Application.DoEvents();
                if (task.IsCompleted)
                    break;
            }
            button17.Enabled = true;
        }


        private void pictureBox111_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            try
            {
               // GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_θ), 1 * Dis(groupBox6));

                WorkFlow.GetMidNozzleRAbsPos();
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox110_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            try
            {
              //  GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_θ), -1 * Dis(groupBox6));

                WorkFlow.GetMidNozzleRAbsPos();
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button65_Click_1(object sender, EventArgs e)
        {
            button65.Enabled = false;
            IsStopRightPressTest = false;
            StartPresstrueTest(DATAStation.RightStage, Convert.ToInt32(numericUpDown8.Value), Convert.ToInt32(numericUpDown11.Value), Convert.ToDouble(textBox31.Text));
        }
        private bool IsStopRightPressTest = false;
        private bool IsStopLeftPressTest = false;
        private void StartPresstrueTest(DATAStation wst, int WaitTime, int TestTimes, double TestZPos)
        {
            new Task(new Action(() =>
            {
                while (true)
                {
                    AxisNameType PressAxis = AxisNameType.Pin_A_Z;
                    switch (wst)
                    {
                        case DATAStation.RightStage:
                            {
                                PressAxis = AxisNameType.Pin_A_Z;
                                if (IsStopRightPressTest)
                                    return;
                                break;
                            }
                        case DATAStation.LeftStage:
                            {
                                PressAxis = AxisNameType.Pin_B_Z;
                                if (IsStopLeftPressTest)
                                    return;
                                break;
                            }
                    }
                    WorkFlow.PinGoSafekPos(wst, RotationType.A);
                    System.Threading.Thread.Sleep(1000);
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(PressAxis), TestZPos);
                    System.Threading.Thread.Sleep(WaitTime);
                    GlobalTool.PinMonitorJudge(wst, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    System.Threading.Thread.Sleep(1000);
                }
            })).Start();
        }

        private void button67_Click_2(object sender, EventArgs e)
        {
            button67.Enabled = false;
            IsStopLeftPressTest = false;
            StartPresstrueTest(DATAStation.LeftStage, Convert.ToInt32(numericUpDown9.Value), Convert.ToInt32(numericUpDown10.Value), Convert.ToDouble(textBox32.Text));
        }

        private void button64_Click_1(object sender, EventArgs e)
        {
            button67.Enabled = true;
            IsStopLeftPressTest = true;
        }

        private void button122_Click(object sender, EventArgs e)
        {
            button65.Enabled = true;
            IsStopRightPressTest = true;
        }
        private Thread WatchPressThread = null;
        private void RunWatchPressThread()
        {
            while (true)
            {
                System.Threading.Thread.Sleep(20);
                if (this.Visible)
                {
                    try
                    {
                        if (GlobalTool.EquipSetting.IsMonitorPress == false) return;
                        if (GlobalTool.RunStatus == MachineRunStatu.Stop)
                        {
                            GlobalTool.AutoPinMonitor(DATAStation.RightStage);
                            GlobalTool.AutoPinMonitor(DATAStation.LeftStage);

                            if (this.Enabled)
                            {
                                this.Invoke(new Action(() =>
                                {
                                    try
                                    {
                                        if (GlobalTool.ProductIni != null)
                                        {
                                            if (GlobalTool.EquipSetting.IsMonitorPress && GlobalTool.IsLoadProductConfig)
                                            {
                                                if (GlobalTool.SysIni.Pin1.MonitorEnable)
                                                    lblPin1.Text = string.Format("Probe1：{0}", new object[] { GlobalTool.SysIni.Pin1.RealVal });
                                                if (GlobalTool.SysIni.Pin2.MonitorEnable)
                                                    lblPin2.Text = string.Format("Probe2：{0}", new object[] { GlobalTool.SysIni.Pin2.RealVal });
                                                if (GlobalTool.SysIni.Pin3.MonitorEnable)
                                                    lblPin3.Text = string.Format("Probe3：{0}", new object[] { GlobalTool.SysIni.Pin3.RealVal });
                                                if (GlobalTool.SysIni.Pin4.MonitorEnable)
                                                    lblPin4.Text = string.Format("Probe4：{0}", new object[] { GlobalTool.SysIni.Pin4.RealVal });
                                                if (GlobalTool.SysIni.Pin5.MonitorEnable)
                                                    lblPin5.Text = string.Format("Probe5：{0}", new object[] { GlobalTool.SysIni.Pin5.RealVal });
                                                if (GlobalTool.SysIni.Pin6.MonitorEnable)
                                                    lblPin6.Text = string.Format("Probe6：{0}", new object[] { GlobalTool.SysIni.Pin6.RealVal });
                                            }
                                        }
                                    }
                                    catch (Exception e)
                                    {

                                    }
                                }));
                            }
                        }

                    }
                    catch (Exception exp)
                    {
                        //  GlobalTool.LogView.LogInfor(exp.ToString(), Color.Red);
                    }
                }
            }
        }

        //private void button44_Click_1(object sender, EventArgs e)
        //{
        //    GlobalTool.IsAutoRPinRun = false;
        //}

        //private void button48_Click(object sender, EventArgs e)
        //{
        //    if (!GlobalTool.GetEQAxisSafe()) return;
        //    if (GlobalTool.RunStatus == MachineRunStatu.Running)
        //    {
        //        GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
        //        return;
        //    }

        //    if (!GlobalTool.EquipSetting.IsMonitorPress)
        //    {
        //        MyMessageBox.Show("请先初始化启压力监测功能！");
        //        return;
        //    }

        //    if (GlobalTool.ProductIni == null)
        //    {
        //        MyMessageBox.Show("请先载入产品！");
        //        return;
        //    }
        //    Button btn = (Button)sender;
        //    btn.Enabled = false;

        //    try
        //    {
        //        double Pos = 0;
        //        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref Pos);
        //        if (Pos < GlobalTool.SysIni.RPinAutoNLimit)
        //        {
        //            if (MyMessageBox.Show("当前位置不在设定的检索区间，是否继续？", "", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
        //            {
        //                return;
        //            }
        //            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), GlobalTool.SysIni.RPinAutoNLimit);
        //        }

        //        if (Pos > GlobalTool.SysIni.RPinAutoPLimit)
        //        {
        //            if (MyMessageBox.Show("当前位置不在设定的检索区间，是否继续？", "", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
        //            {
        //                return;
        //            }
        //            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), GlobalTool.SysIni.RPinAutoPLimit);
        //        }

        //        Task.Run(() =>
        //        {
        //            GlobalTool.FindPressR();
        //            this.Invoke(new Action(() =>
        //            {
        //                button62.Enabled = true;
        //            }));
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        btn.Enabled = true;
        //    }
        //}

        //private void button150_Click(object sender, EventArgs e)
        //{
        //    GlobalTool.IsAutoLPinRun = false;
        //}

        //private void button151_Click(object sender, EventArgs e)
        //{
        //    if (!GlobalTool.GetEQAxisSafe()) return;
        //    if (GlobalTool.RunStatus == MachineRunStatu.Running)
        //    {
        //        GlobalTool.LogView.LogInfor("设备正在自动运行", "The device is running automatically", Color.Red);
        //        return;
        //    }

        //    if (!GlobalTool.EquipSetting.IsMonitorPress)
        //    {
        //        MyMessageBox.Show("请先初始化启压力监测功能！");
        //        return;
        //    }

        //    if (GlobalTool.ProductIni == null)
        //    {
        //        MyMessageBox.Show("请先载入产品！");
        //        return;
        //    }
        //    Button btn = (Button)sender;
        //    btn.Enabled = false;

        //    try
        //    {
        //        double Pos = 0;
        //        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref Pos);
        //        if (Pos < GlobalTool.SysIni.LPinAutoNLimit)
        //        {
        //            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), GlobalTool.SysIni.LPinAutoNLimit);
        //        }

        //        if (Pos > GlobalTool.SysIni.LPinAutoPLimit)
        //        {
        //            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), GlobalTool.SysIni.LPinAutoPLimit);
        //        }
        //        Task.Run(() =>
        //        {
        //            GlobalTool.FindPressL();
        //            this.Invoke(new Action(() =>
        //            {
        //                button151.Enabled = true;
        //            }));
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        btn.Enabled = true;
        //    }
        //}

        //private void tabPage3_Click(object sender, EventArgs e)
        //{

        //}



        private void button156_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Operator.ToString())
            {
                MyMessageBox.Show("该用户无权限");
                return;
            }

            GlobalTool.SetPID((double)nud_RightA_Tagert.Value + GlobalTool.Offset((double)nud_RightA_Tagert.Value, WorkStation.RightStageA), WorkStation.RightStageA);
            GlobalTool.Tcm1031[WorkStation.RightStageA].TargetTemp_Adjust((double)nud_RightA_Tagert.Value + GlobalTool.Offset((double)nud_RightA_Tagert.Value, WorkStation.RightStageA));
            bool FindMode = false;
            GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutPutMode_SET((int)GlobalTool.TECOutMode((double)nud_RightA_Tagert.Value, WorkStation.RightStageA, ref FindMode));
            if (FindMode == false)
            {
                MyMessageBox.Show("指定温度异常，无法控温！");
                return;
            }
            GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(1);
            GlobalTool.StartTecSafeWatch(WorkStation.RightStageA, (double)nud_RightA_Tagert.Value);

            //若开启控低温自动吹气
            if (GlobalTool.SysIni.IsPutAutoBlow)
            {
                if (nud_RightA_Tagert.Value < 0)
                {
                    DialogResult DiaRes = MyMessageBox.Show("当前控温温度低于0度，请确认是否开启吸嘴吹气？", "提示", MessageBoxButtons.YesNo);
                    if (DiaRes == DialogResult.Yes)
                    {
                        //吸嘴回到安全位置
                        if (GlobalTool.EQGoToSafePostion() == false) return;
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

                        GlobalTool.LogView.LogInfor("控温低于0度，开始进行吹气！", "the temperature control is below 0 degrees, start blowing air！", Color.Black);
                        倒计时界面 CountDownForm = new 倒计时界面();
                        CountDownForm.ShowDialog();
                    }
                    else
                    {
                        GlobalTool.LogView.LogInfor("控温低于0度，不进行自动吹气！", "the temperature control is below 0 degrees, not start blowing air", Color.Black);
                    }
                }
            }

            if (GlobalTool.IsNeedAirWork((double)nud_RightA_Tagert.Value, WorkStation.RightStageA))
            {
                GlobalTool.SetOutPut(OutPutNameType.Platform_A_Air, true);
            }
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

        private void button82_Click_1(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(0);
            if (GlobalTool.IsNeedAirWork((double)nud_RightA_Tagert.Value, WorkStation.RightStageA))
            {
                GlobalTool.SetOutPut(OutPutNameType.Platform_A_Air, false);
            }
        }


        private void button154_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Operator.ToString())
            {
                MyMessageBox.Show("该用户无权限");
                return;
            }

            GlobalTool.SetPID((double)nud_LeftA_Tagert.Value + GlobalTool.Offset((double)nud_LeftA_Tagert.Value, WorkStation.LeftStageA), WorkStation.LeftStageA);
            GlobalTool.Tcm1031[WorkStation.LeftStageA].TargetTemp_Adjust((double)nud_LeftA_Tagert.Value + GlobalTool.Offset((double)nud_LeftA_Tagert.Value, WorkStation.LeftStageA));
            bool FindMode = false;
            GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutPutMode_SET((int)GlobalTool.TECOutMode((double)nud_LeftA_Tagert.Value, WorkStation.LeftStageA, ref FindMode));
            if (FindMode == false)
            {
                MyMessageBox.Show("指定温度异常，无法控温！");
                return;
            }
            GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(1);
            GlobalTool.StartTecSafeWatch(WorkStation.LeftStageA, (double)nud_LeftA_Tagert.Value);

            //若开启控低温自动吹气
            if (GlobalTool.SysIni.IsPutAutoBlow)
            {
                if (nud_LeftA_Tagert.Value < 0)
                {
                    DialogResult DiaRes = MyMessageBox.Show("当前控温温度低于0度，请确认是否开启吸嘴吹气？", "提示", MessageBoxButtons.YesNo);
                    if (DiaRes == DialogResult.Yes)
                    {
                        //吸嘴回到安全位置
                        if (GlobalTool.EQGoToSafePostion() == false) return;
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

                        GlobalTool.LogView.LogInfor("控温低于0度，开始进行吹气！", "the temperature control is below 0 degrees, start blowing air", Color.Black);
                        倒计时界面 CountDownForm = new 倒计时界面();
                        CountDownForm.ShowDialog();
                    }
                    else
                    {
                        GlobalTool.LogView.LogInfor("控温低于0度，不进行自动吹气！", "the temperature control is below 0 degrees, not start blowing air", Color.Black);
                    }
                }
            }

            if (GlobalTool.IsNeedAirWork((double)nud_LeftA_Tagert.Value, WorkStation.LeftStageA))
            {
                GlobalTool.SetOutPut(OutPutNameType.Platform_B_Air, true);
            }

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

        private void button80_Click_1(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(0);
            if (GlobalTool.IsNeedAirWork((double)numericUpDown6.Value, WorkStation.LeftStageA))
            {
                GlobalTool.SetOutPut(OutPutNameType.Platform_B_Air, false);
            }
        }


        private void button141_Click_1(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[WorkStation.基准A].TargetValue = (double)numericUpDown8.Value;
            GlobalTool.Tcm1031[WorkStation.基准A].TargetTemp_Adjust((double)numericUpDown8.Value + GlobalTool.Offset((double)numericUpDown8.Value, WorkStation.基准A));

            GlobalTool.Tcm1031[WorkStation.基准A].TCM_OutputStatus_SET(1);
        }

        private void button51_Click_1(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[WorkStation.基准A].TCM_OutputStatus_SET(0);
        }

        private void button83_Click_1(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[WorkStation.基准B].TargetValue = (double)numericUpDown10.Value;
            GlobalTool.Tcm1031[WorkStation.基准B].TargetTemp_Adjust((double)numericUpDown10.Value + GlobalTool.Offset((double)numericUpDown10.Value, WorkStation.基准B));

            GlobalTool.Tcm1031[WorkStation.基准B].TCM_OutputStatus_SET(1);
        }

        private void button49_Click(object sender, EventArgs e)
        {
            GlobalTool.Tcm1031[WorkStation.基准B].TCM_OutputStatus_SET(0);
        }

        private void button158_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("MidDownCamera," + textBox34.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button157_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.SysIni.IsMidDownCameraByPass)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.CarryX2SafePostition, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.ProductIni.MidDownCameraViewPos, 1, true);
            }

        }

        private void button159_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            try
            {
                GlobalTool.OpenLight(LightControllerName.中下相机环形光源, GlobalTool.ProductIni.MidDownCameraRingLightValue);
                GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.ProductIni.MidDownCameraSpotLightValue);
                WorkFlow.MidDownCameraViewPart();
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }


        }

        private void pictureBox86_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeRAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeRAvoidCouplingX_R) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }
                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeR_X) != WorkFlow.SMCAxisState.Plimit)
                {
                    MyMessageBox.Show("发散角-X轴不在安全位置！"); return;
                }
                double step = Convert.ToDouble(-1 * Dis(groupBox7));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeR_Y), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox112_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeRAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeRAvoidCouplingX_R) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }
                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeR_X) != WorkFlow.SMCAxisState.Plimit)
                {
                    MyMessageBox.Show("发散角-X轴不在安全位置！"); return;
                }
                double step = Convert.ToDouble(1 * Dis(groupBox7));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeR_Y), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox113_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeRAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }

                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeR_Y) != WorkFlow.SMCAxisState.NLimit)
                {
                    MyMessageBox.Show("发散角-Y轴不在安全位置！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeRAvoidCouplingX_R) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }

                double step = Convert.ToDouble(1 * Dis(groupBox7));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeR_X), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void pictureBox85_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeRAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeRAvoidCouplingX_R) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }

                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeR_Y) != WorkFlow.SMCAxisState.NLimit)
                {
                    MyMessageBox.Show("发散角-Y轴不在安全位置！"); return;
                }
                double step = Convert.ToDouble(-1 * Dis(groupBox7));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeR_X), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button163_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            var btn = sender as Button;
            btn.Enabled = false;
            try
            {
                if (MyMessageBox.Show("发散角轴是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    WorkFlow.CupplingAxisMoveFFH();
                    double curPos = 0;
                    GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref curPos);
                    if (Math.Abs(curPos - GlobalTool.SysIni.DivergeRAvoidCouplingX_R) > 1)
                    {
                        GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check!", Color.Red);
                        MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                        return;
                    }

                    if (!WorkFlow.DivergeRMoveSafe(false))
                    {
                        MyMessageBox.Show("发散角轴避位失效，请检查！");
                        return;
                    }
                    MyMessageBox.Show("发散角轴避位完成！");
                }
            }
            catch (Exception ex)
            {
            }
            finally { btn.Enabled = true; }

        }

        private void button160_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            var btn = sender as Button;
            btn.Enabled = false;
            if (MyMessageBox.Show("请确认位置是否安全？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                WorkFlow.CupplingAxisMoveFFH();
            }
            btn.Enabled = true;
        }



        private void button164_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            WorkFlow.CupplingAxisMoveFFH();

            button164.Enabled = false;

            Task.Run(() =>
            {
                try
                {
                    WorkFlow.StartDivergeRSweep_Ex(DATAStation.RightStage, RotationType.A, "", Ith, RightCurrentlst, RightPowerlst);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
                finally
                {
                    this.Invoke(new Action(() => { button164.Enabled = true; }));
                }
            });
        }
        //private void button46_Click_1(object sender, EventArgs e)
        //{
        //    if (button46.BackColor == Color.Transparent)
        //    {
        //        GlobalTool.SetOutPut(OutPutNameType.Blue_Tape_Vaccuum, true);
        //        button46.BackColor = Color.GreenYellow;
        //    }
        //    else
        //    {
        //        GlobalTool.SetOutPut(OutPutNameType.Blue_Tape_Vaccuum, false);
        //        button46.BackColor = Color.Transparent;
        //    }
        //}
        private void button176_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), PickPos);

        }

        private void button177_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolCPickOffset + GlobalTool.ProductIni.ToolCPickOffset;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            if (Math.Abs(Pos - PickPos) > GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                MyMessageBox.Show("下料搬运轴不在取料侧！");
            }
            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
            double PlaceHight = 0;
            PlaceHight = GlobalTool.SysIni.ToolCPickHight - GlobalTool.ProductIni.DieSizeThick;

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PlaceHight - GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), PlaceHight, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed);
        }

        private void button180_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
            GlobalTool.LogView.LogInfor("中吸嘴移动到安全位置", "Move the Mid nozzle to  safe position", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));

                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));

                        break;
                    }
            }

            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos);
            GlobalTool.LogView.LogInfor("中吸嘴移动到取料位置", "Move the Mid nozzle to Pick position", System.Drawing.Color.Black);

        }

        private void button171_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }

            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            if (Math.Abs(Pos - PickPos) > GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                MyMessageBox.Show("中转搬运轴不在取料侧！");
                return;
            }

            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
            GlobalTool.LogView.LogInfor("中吸嘴移动到安全位置", "Move the Mid nozzle to  safe position", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);

            double ToolBPickH = 0;
            ToolBPickH = GlobalTool.SysIni.ToolBPickHight - GlobalTool.ProductIni.DieSizeThick;
            GlobalTool.LogView.LogInfor("中吸嘴下降到取料高度", "Move the Mid nozzle Z to  Pick position", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ToolBPickH - GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ToolBPickH, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed, false, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed);
        }

        private void button179_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);

            GlobalTool.LogView.LogInfor("中吸嘴移动到放置物料位置", "Move the Mid nozzle to  Put position",System.Drawing.Color.Black);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPlaceOffset + GlobalTool.ProductIni.ToolBPlaceOffset;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos);

        }

        private void button178_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolBPlaceOffset + GlobalTool.ProductIni.ToolBPlaceOffset;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            if (Math.Abs(Pos - PickPos) > GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                MyMessageBox.Show("中转搬运轴不在放料侧！");
                return;
            }


            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);

            double PlaceHight = 0;
            PlaceHight = GlobalTool.SysIni.ToolBPlaceHight - GlobalTool.ProductIni.DieSizeThick;


            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), PlaceHight - GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), PlaceHight, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed);
        }

        private void button182_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            GlobalTool.LogView.LogInfor("吸嘴A,X轴到取料位置：" + GlobalTool.SysIni.ToolAPickPartXPos,
                "nozzle A, X-axis to material pickup position：" + GlobalTool.SysIni.ToolAPickPartXPos, System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.ToolAPickPartXPos + GlobalTool.SysIni.ToolAPickOffset + GlobalTool.ProductIni.ToolAPickOffset);
        }

        private void button184_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            // if (GlobalTool.EQGoToSafePostion() == false) return;
            double PickPos = GlobalTool.SysIni.ToolAPickPartXPos + GlobalTool.SysIni.ToolAPickOffset + GlobalTool.ProductIni.ToolAPickOffset;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            if (Math.Abs(Pos - PickPos) > GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                MyMessageBox.Show("上料搬运轴不在取料侧！");
                return;
            }


            double targetZ = GlobalTool.SysIni.ToolAPickHight;
            int FixtureNo = (int)nud_FixtureNo.Value;

            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
            {
                //根据当前所选wafflepark来获取高度
                if (FrmFixtureInfo.Instance.LoadWafflePackInfor.Count >= FixtureNo)
                {
                    var tmpdie = FrmFixtureInfo.Instance.LoadWafflePackInfor[FixtureNo - 1].fixtureDieInfors;
                    targetZ = tmpdie[0].HieghtZ;
                }
            }
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
            {
                //根据当前所选fishbone来获取高度
                if (FrmFixtureInfo.Instance.LoadFishBoneInfor.Count >= FixtureNo)
                {
                    var tmpdie = FrmFixtureInfo.Instance.LoadFishBoneInfor[FixtureNo - 1].FishBoneInfor.fixtureDieInfors;
                    targetZ = tmpdie[0].HieghtZ;
                }
            }


            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            GlobalTool.LogView.LogInfor("吸嘴A,Z轴走到取料预压位置：" + (targetZ - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis),
                "nozzle A, X-axis moves to the material pre pressing position:" + (targetZ - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis), System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), targetZ - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), targetZ, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed);

        }

        private void button181_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            //if (!GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20))
            //{
            //    MyMessageBox.Show("废料气缸不在安全位置，请确认后在运动！");
            //    return;
            //}
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolAPlaceOffset + GlobalTool.ProductIni.ToolAPlaceOffset;
            GlobalTool.LogView.LogInfor("右吸嘴移动到放置物料到右平台的位置", "Move the right suction nozzle to the position where the material is placed on the right platform", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), PickPos);
        }

        private void button183_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;

            double PickPos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        PickPos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                        break;
                    }
            }
            PickPos = PickPos + GlobalTool.SysIni.ToolAPlaceOffset + GlobalTool.ProductIni.ToolAPlaceOffset;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            if (Math.Abs(Pos - PickPos) > GlobalTool.SysIni.XSwitchLowSpeedDisPos)
            {
                MyMessageBox.Show("上料搬运轴不在放料侧！");
                return;
            }

            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);

            double ToolAPalceHight = 0;
            ToolAPalceHight = GlobalTool.SysIni.ToolAPlaceHight - GlobalTool.ProductIni.DieSizeThick;
            GlobalTool.LogView.LogInfor(string.Format("右吸嘴放置物料高度为{0}", new object[] { ToolAPalceHight }),
                string.Format("The height of the material placed on the right suction nozzle is{0}", new object[] { ToolAPalceHight }), Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ToolAPalceHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ToolAPalceHight, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed);
        }

        //private void button175_Click(object sender, EventArgs e)
        //{
        //    if (GlobalTool.RunStatus == MachineRunStatu.Running)
        //    {
        //        MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
        //        return;
        //    }
        //    if (!GlobalTool.GetEQAxisSafe()) return;
        //    button175.Enabled = false;
        //   // GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_Z), GlobalTool.SysIni.BlueTapeZStandByPos, 1, true);
        //    //GlobalTool.LogView.LogInfor("顶针回准备位置", "Pin back to the preparation position", System.Drawing.Color.Black);
        //    button175.Enabled = true;
        //}

        //private void button94_Click_1(object sender, EventArgs e)
        //{
        //    if (GlobalTool.RunStatus == MachineRunStatu.Running)
        //    {
        //        MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
        //        return;
        //    }
        //    if (!GlobalTool.GetEQAxisSafe()) return;
        //    button94.Enabled = false;
        ////    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_Z), GlobalTool.SysIni.BlueTapeZStandByPos + GlobalTool.SysIni.ThimblePickVelDis, 1, true);
        // //   GlobalTool.LogView.LogInfor("顶针帽子下降", "Top pin hat down", System.Drawing.Color.Black);
        //  //  GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_Z), 1 * GlobalTool.SysIni.SyncUpDis, GlobalTool.SysIni.BlueTapeZSyncVel, true, GlobalTool.SysIni.BlueZSyncAcc);
        //    button94.Enabled = true;
        //}

        private void button29_Click(object sender, EventArgs e)
        {
            WorkFlow.IsDivergeStop = true;
        }

        //private void button186_Click(object sender, EventArgs e)
        //{
        //    var btn = sender as Button;
        //    if (btn.BackColor == Color.Transparent)
        //    {
        //        GlobalTool.SetOutPut(OutPutNameType.Scrap_Vaaccum_A, true);
        //        btn.BackColor = Color.GreenYellow;
        //    }
        //    else
        //    {
        //        GlobalTool.SetOutPut(OutPutNameType.Scrap_Vaaccum_A, false);
        //        btn.BackColor = Color.Transparent;
        //    }
        //}

        //private void button187_Click(object sender, EventArgs e)
        //{
        //    var btn = sender as Button;
        //    if (btn.BackColor == Color.Transparent)
        //    {
        //        GlobalTool.SetOutPut(OutPutNameType.Scrap_Vaaccum_B, true);
        //        btn.BackColor = Color.GreenYellow;
        //    }
        //    else
        //    {
        //        GlobalTool.SetOutPut(OutPutNameType.Scrap_Vaaccum_B, false);
        //        btn.BackColor = Color.Transparent;
        //    }
        //}
        private void button165_Click_1(object sender, EventArgs e)
        {
            try
            {
                groupBox33.Enabled = false;
                if (!GlobalTool.GetEQAxisSafe()) return;
                if (GlobalTool.EQGoToSafePostion() == false) return;
                var status1 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20);
                var status2 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20);
                if (!status1 || !status2)
                {
                    MyMessageBox.Show("清洁气缸不在安全位置！请排查");
                    GlobalTool.LogView.LogInfor("清洁气缸不在安全位置！请排查", "The cleaning cylinder is not in a safe position! Please investigate", Color.Red);
                    return;
                }

                var status3 = GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号, 3, 2, 20);
                var status4 = GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号, 3, 2, 20);

                if (status3 || status4)
                {
                    MyMessageBox.Show("探针组件不在安全位置！请排查安全信号");
                    GlobalTool.LogView.LogInfor("探针组件不在安全位置！请排查", "The probe component is not in a safe position! Please investigate", Color.Red);
                    return;
                }

                double startPos = Convert.ToDouble(textBox28.Text);
                double stopPos = Convert.ToDouble(textBox33.Text);
                double largeStep = Convert.ToDouble(textBox40.Text);
                double smallStep = Convert.ToDouble(textBox42.Text);
                double offset = Convert.ToDouble(textBox41.Text);

                Task.Run(() =>
                {
                    double PosA = 0;
                    try
                    {
                        GlobalTool.LogView.LogInfor("上料嘴打开吸真空", "Open the feeding nozzle and suction vacuum", System.Drawing.Color.Black);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, true);
                        System.Threading.Thread.Sleep(200);
                        if (!GlobalTool.ReadInPutStatus(InPutNameType.Tool_A_Sensor))
                        {
                            MyMessageBox.Show("上料吸嘴上没有物料，请检查！", "Alarm", MessageBoxButtons.OK);
                            return;
                        }

                        CheckStop = false;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
                        double PickPos = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X1, GlobalTool.eNozzleActType.PutDown, true, true);
                        GlobalTool.LogView.LogInfor("上料吸嘴移动到放置物料到右平台的位置", "Move the feeding nozzle to the position where the material is placed on the right platform", System.Drawing.Color.Black);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), PickPos, 1, false);
                        WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
                        PosA = CheckTouch(DATAStationAB.RightStageA, AxisNameType.Tool_A_Z, InPutNameType.NozzleR_Touch, startPos, stopPos, largeStep, smallStep);

                        if (GlobalTool.EQGoToSafePostion() == false) return;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        this.Invoke(new Action(() =>
                        {
                            txtRightToolAPlaceHight.Text = Math.Round(PosA + offset, 3).ToString();
                            groupBox33.Enabled = true;
                        }));

                        CheckRunning = false;
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private bool CheckStop = false;
        private bool CheckRunning = false;

        private double CheckTouch(DATAStationAB Dst, AxisNameType AxisZ, InPutNameType InPutName, double StartPos, double StopPos, double largeStep, double smallStep)
        {
            GlobalTool.LogView.LogInfor(string.Format("轴{0} 移动到起始位置：{1}mm", new object[] { AxisZ, StartPos }),
                string.Format("Axis{0} ：{1}mm", new object[] { AxisZ, StartPos }), System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisZ), StartPos, 1, false);
            AxisNameType AxisX = AxisNameType.Chip_A_X1;
            AxisNameType AxisY = AxisNameType.Chip_A_Y1;
            AxisNameType AxisU = AxisNameType.Chip_A_θ1;

            switch (Dst)
            {
                case DATAStationAB.RightStageA:
                    AxisX = AxisNameType.Chip_A_X1;
                    AxisY = AxisNameType.Chip_A_Y1;
                    AxisU = AxisNameType.Chip_A_θ1;
                    break;


                case DATAStationAB.LeftStageA:
                    AxisX = AxisNameType.Chip_A_X1;
                    AxisY = AxisNameType.Chip_A_Y1;
                    AxisU = AxisNameType.Chip_A_θ1;
                    break;
            }

            while (true)
            {
                bool MotionDown1 = false;
                bool MotionDown2 = false;
                bool MotionDown3 = false;
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisX), ref MotionDown1);
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisY), ref MotionDown2);
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisU), ref MotionDown3);
                if (MotionDown1 && MotionDown2 && MotionDown3)
                    break;
            }
            double Pos = 0;
            GlobalTool.LogView.LogInfor(string.Format("{0} 轴{1} 开始touch，寻找{2}，步距：{3}mm，步距：{4}mm", new object[] { Dst, AxisZ, InPutName, largeStep, smallStep }),
                string.Format("Start touch on axis {0}, search for {2}, step distance: {3}mm Step distance: {4}mm", new object[] { Dst, AxisZ, InPutName, largeStep, smallStep }), System.Drawing.Color.Black);
            while (true)
            {
                if (CheckStop) break;
                if (GlobalTool.RunStatus == MachineRunStatu.EStop) break;
                bool status = GlobalTool.ReadInPutStatus(InPutName, 3, 2, 2);
                if (!status) break;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisZ), ref Pos);
                if (Pos < StartPos || Pos > StopPos) break;
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisZ), largeStep);
            }
            GlobalTool.LogView.LogInfor(string.Format("{0} 轴{1} 开启小步距1，当前位置：{2}mm", new object[] { Dst, AxisZ, Pos }),
                string.Format("{0} axis {1} opens small step 1, current position: {2}mm", new object[] { Dst, AxisZ, Pos }), System.Drawing.Color.Black);

            while (true)
            {
                if (CheckStop) break;
                if (GlobalTool.RunStatus == MachineRunStatu.EStop) break;
                bool status = GlobalTool.ReadInPutStatus(InPutName, 3, 2, 10);
                if (status) break;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisZ), ref Pos);
                if (Pos < StartPos || Pos > StopPos) break;
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisZ), -smallStep);
            }

            GlobalTool.LogView.LogInfor(string.Format("{0} 轴{1} 开启小步距2，当前位置：{2}mm", new object[] { Dst, AxisZ, Pos }),
                string.Format("{0} axis {1} opens small step 2, current position: {2}mm", new object[] { Dst, AxisZ, Pos }), System.Drawing.Color.Black);
            while (true)
            {
                if (CheckStop) break;
                if (GlobalTool.RunStatus == MachineRunStatu.EStop) break;
                bool status = GlobalTool.ReadInPutStatus(InPutName, 3, 2, 10);
                if (!status) break;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisZ), ref Pos);
                if (Pos < StartPos || Pos > StopPos) break;
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisZ), smallStep);
            }
            GlobalTool.LogView.LogInfor(string.Format("{0} 轴{1} 结束Touch，当前位置：{2}mm", new object[] { Dst, AxisZ, Pos }),
                string.Format("{0} axis {1} ends Touch, current position: {2}mm", new object[] { Dst, AxisZ, Pos }), System.Drawing.Color.Black);
            return Pos;
        }

        private void button189_Click(object sender, EventArgs e)
        {
            try
            {
                groupBox33.Enabled = false;
                if (!GlobalTool.GetEQAxisSafe()) return;
                if (GlobalTool.EQGoToSafePostion() == false) return;

                var status1 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20);
                var status2 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20);
                if (!status1 || !status2)
                {
                    MyMessageBox.Show("清洁气缸不在安全位置！请排查");
                    GlobalTool.LogView.LogInfor("清洁气缸不在安全位置！请排查", "The cleaning cylinder is not in a safe position!Please investigate", Color.Red);
                    return;
                }

                var status3 = GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号, 3, 2, 20);
                var status4 = GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号, 3, 2, 20);

                if (status3 || status4)
                {
                    MyMessageBox.Show("探针组件不在安全位置！请排查安全信号");
                    GlobalTool.LogView.LogInfor("探针组件不在安全位置！请排查", "The probe component is not in a safe position! Please investigate", Color.Red);
                    return;
                }

                double startPos = Convert.ToDouble(textBox28.Text);
                double stopPos = Convert.ToDouble(textBox33.Text);
                double largeStep = Convert.ToDouble(textBox40.Text);
                double smallStep = Convert.ToDouble(textBox42.Text);
                double offset = Convert.ToDouble(textBox41.Text);

                Task.Run(() =>
                {
                    double PosA = 0;
                    double PosB = 0;
                    try
                    {
                        GlobalTool.LogView.LogInfor("上料嘴打开吸真空", "Open the feeding nozzle and suction vacuum", System.Drawing.Color.Black);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, true);
                        System.Threading.Thread.Sleep(200);
                        if (!GlobalTool.ReadInPutStatus(InPutNameType.Tool_C_Sensor))
                        {
                            MyMessageBox.Show("下料吸嘴上没有物料，请检查！", "Alarm", MessageBoxButtons.OK);
                            return;
                        }

                        CheckStop = false;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z),
                            GlobalTool.SysIni.CarryZ3SafePostition);
                        double PickPos = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X3, GlobalTool.eNozzleActType.PickUp, true, true);
                        GlobalTool.LogView.LogInfor("下料吸嘴移动到放置物料到右平台的位置", "Move the feeding nozzle to the position where the material is placed on the right platform", System.Drawing.Color.Black);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), PickPos, 1, false);
                        WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
                        PosA = CheckTouch(DATAStationAB.LeftStageA, AxisNameType.Tool_C_Z, InPutNameType.NozzleL_Touch, startPos, stopPos, largeStep, smallStep);
                        if (GlobalTool.EQGoToSafePostion() == false) return;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        this.Invoke(new Action(() =>
                        {
                            txtLeftToolCPickAHight.Text = Math.Round(PosA + offset, 3).ToString();
                            groupBox33.Enabled = true;
                        }));

                        CheckRunning = false;
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button190_Click(object sender, EventArgs e)
        {
            try
            {
                groupBox33.Enabled = false;
                if (!GlobalTool.GetEQAxisSafe()) return;
                if (GlobalTool.EQGoToSafePostion() == false) return;
                var status1 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20);
                var status2 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20);
                if (!status1 || !status2)
                {
                    MyMessageBox.Show("清洁气缸不在安全位置！请排查");
                    GlobalTool.LogView.LogInfor("清洁气缸不在安全位置！请排查", "The cleaning cylinder is not in a safe position! Please investigate", Color.Red);
                    return;
                }
                var status3 = GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号, 3, 2, 20);
                var status4 = GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号, 3, 2, 20);

                if (status3 || status4)
                {
                    MyMessageBox.Show("探针组件不在安全位置！请排查安全信号");
                    GlobalTool.LogView.LogInfor("探针组件不在安全位置！请排查", "The probe component is not in a safe position! Please investigate", Color.Red);
                    return;
                }

                double startPos = Convert.ToDouble(textBox28.Text);
                double stopPos = Convert.ToDouble(textBox33.Text);
                double largeStep = Convert.ToDouble(textBox40.Text);
                double smallStep = Convert.ToDouble(textBox42.Text);
                double offset = Convert.ToDouble(textBox41.Text);

                Task.Run(() =>
                {
                    double PickPosA = 0;
                    double PutPosA = 0;
                    try
                    {
                        GlobalTool.LogView.LogInfor("中转嘴打开吸真空", "Open the transfer nozzle to suction vacuum", System.Drawing.Color.Black);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, true);
                        System.Threading.Thread.Sleep(200);
                        if (!GlobalTool.ReadInPutStatus(InPutNameType.Tool_B_Sensor))
                        {
                            MyMessageBox.Show("中转吸嘴上没有物料，请检查！", "Alarm", MessageBoxButtons.OK);
                            return;
                        }

                        CheckStop = false;
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
                        GlobalTool.LogView.LogInfor("中转吸嘴移动到取料位置", "Transfer nozzle moved to the material collection position", System.Drawing.Color.Black);
                        double PickPos = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X2, GlobalTool.eNozzleActType.PickUp, true, true);

                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos, 1, false);
                        WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
                        PickPosA = CheckTouch(DATAStationAB.RightStageA, AxisNameType.Tool_B_Z, InPutNameType.NozzleM_Touch, startPos, stopPos, largeStep, smallStep);

                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
                        GlobalTool.LogView.LogInfor("中转吸嘴移动到放料位置", "Move the transfer nozzle to the discharge position", System.Drawing.Color.Black);
                        PickPos = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X2, GlobalTool.eNozzleActType.PutDown, true, true);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos, 1, false);
                        WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
                        PutPosA = CheckTouch(DATAStationAB.LeftStageA, AxisNameType.Tool_B_Z, InPutNameType.NozzleM_Touch, startPos, stopPos, largeStep, smallStep);

                        if (GlobalTool.EQGoToSafePostion() == false) return;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        this.Invoke(new Action(() =>
                        {
                            txtToolBPickAHight.Text = Math.Round(PickPosA + offset, 3).ToString();

                            txtToolBPlaceAHight.Text = Math.Round(PutPosA + offset, 3).ToString();

                            groupBox33.Enabled = true;
                        }));

                        CheckRunning = false;
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button192_Click(object sender, EventArgs e)
        {
            CheckStop = true;
        }

        private void button191_Click(object sender, EventArgs e)
        {
            if (STD_IFrameWork.cFrameWork.UserInforData.power == STD_IFrameWork.UserPermission.Operator.ToString())
            {
                MyMessageBox.Show("当前用户无权限操作！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
                return;
            }
            if (MyMessageBox.Show("是否更新数据至【当前产品档案】？", "Tip", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                try
                {
                    if (checkBox10.Checked)
                        GlobalTool.ProductIni.ToolR_PutPosZA = Convert.ToDouble(txtRightToolAPlaceHight.Text);

                    if (checkBox12.Checked)
                        GlobalTool.ProductIni.ToolM_PickPosZA = Convert.ToDouble(txtToolBPickAHight.Text);

                    if (checkBox14.Checked)
                        GlobalTool.ProductIni.ToolM_PutPosZA = Convert.ToDouble(txtToolBPlaceAHight.Text);

                    if (checkBox16.Checked)
                        GlobalTool.ProductIni.ToolL_PickPosZA = Convert.ToDouble(txtLeftToolCPickAHight.Text);


                    bool rec = IAutomationDevice.mGlobal.TryToSave<ProducConfiguration>(GlobalTool.ProductIni, GlobalTool.ProductFullName);
                    if (rec)
                    {
                        MyMessageBox.Show("保存成功！");
                        checkBox10.Checked = false;
                        checkBox12.Checked = false;
                        checkBox14.Checked = false;
                        checkBox16.Checked = false;
                    }
                    else
                    {
                        MyMessageBox.Show("保存失败！，请检查产品档载入是否正常！");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            bool status = checkBox5.Checked;
            checkBox10.Checked = status;
            checkBox12.Checked = status;
            checkBox14.Checked = status;
            checkBox16.Checked = status;
        }


        private void RadioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsRightMatSwitchEnable)
            {
                GlobalTool.SendMatSwitchCommand(DATAStation.RightStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                return;
            }
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.前光Pd通道, true);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFHPd通道, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFVPd通道, false);
        }

        private void RadioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsRightMatSwitchEnable)
            {
                GlobalTool.SendMatSwitchCommand(DATAStation.RightStage, eMatrixTestType.FFH, GlobalTool.CurrentTestPlanParameter);
                return;
            }
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.前光Pd通道, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFHPd通道, true);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFVPd通道, false);
        }

        private void RadioButton10_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsRightMatSwitchEnable)
            {
                GlobalTool.SendMatSwitchCommand(DATAStation.RightStage, eMatrixTestType.FFV, GlobalTool.CurrentTestPlanParameter);
                return;
            }
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.前光Pd通道, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFHPd通道, false);
            GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFVPd通道, true);
        }

        private void button57_Click_1(object sender, EventArgs e)
        {
            var tmp = GlobalTool.EquipSetting.OutPutList.Find(t => t.DoName == OutPutNameType.Ion_Bar_Control);
            if (tmp != null)
            {
                var status = GlobalTool.ReadOutPutStatus(OutPutNameType.Ion_Bar_Control);
                GlobalTool.SetOutPut(OutPutNameType.Ion_Bar_Control, !status);
            }
            else
            {
                MyMessageBox.Show("请配置离子风机IO点！");
            }
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("是否【打开插座开关】？", "", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
            DateTime StartTime = DateTime.Now;
            var tmp = GlobalTool.EquipSetting.OutPutList.Find(t => t.DoName == OutPutNameType.插座4开关);
            if (tmp != null)
            {
                GlobalTool.SetOutPut(OutPutNameType.插座4开关, true);
                while (true)
                {
                    Application.DoEvents();
                    if (DateTime.Now.Subtract(StartTime).TotalSeconds > 2)
                        break;
                }
                GlobalTool.SetOutPut(OutPutNameType.插座4开关, false);
            }
            else
            {
                MyMessageBox.Show("请配置插座4开关");
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("是否【关闭插座开关】？", "", MessageBoxButtons.OKCancel) != DialogResult.OK) return;

            DateTime StartTime = DateTime.Now;
            var tmp = GlobalTool.EquipSetting.OutPutList.Find(t => t.DoName == OutPutNameType.插座4开关_关);
            if (tmp != null)
            {
                GlobalTool.SetOutPut(OutPutNameType.插座4开关_关, true);
                while (true)
                {
                    Application.DoEvents();
                    if (DateTime.Now.Subtract(StartTime).TotalSeconds > 2)
                        break;
                }
                GlobalTool.SetOutPut(OutPutNameType.插座4开关_关, false);
            }
            else
            {
                MyMessageBox.Show("请配置插座4开关_关");
            }
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在复位！");
                return;
            }
            Button btn = (Button)sender;
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            btn.Enabled = false;
            WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);
            GlobalTool.HardWareCount.LeftRotationCurrentCount++;
        }

        /// <summary>
        /// 左平台测试位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button22_Click(object sender, EventArgs e)
        {
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在复位！");
                return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            WorkFlow.PinGoSafekPos(DATAStation.LeftStage);
            WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);
            GlobalTool.HardWareCount.LeftRotationCurrentCount++;
            btn.Enabled = true;
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            WorkFlow.PinGoSafekPos(DATAStation.RightStage);
            WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
            GlobalTool.HardWareCount.RightRotationCurrentCount++;
            btn.Enabled = true;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;

            WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.RightStage);
            GlobalTool.HardWareCount.RightRotationCurrentCount++;
        }

        private void groupBox33_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox27_Enter(object sender, EventArgs e)
        {

        }

        private void button45_Click_1(object sender, EventArgs e)
        {
            if (RotationFindEnable || GlobalTool.RunStatus == MachineRunStatu.Running || GlobalTool.RunStatus == MachineRunStatu.Alarm)
            {
                MyMessageBox.Show("请先等待系统停止后操作！"); return;
            }
            try
            {
                RotationFindEnable = true;
                Task.Run(() => { AutoFindRotationCenterFlow(DATAStation.RightStage); });
            }
            catch (Exception ex)
            {
                GlobalTool.RunStatus = MachineRunStatu.EStop;
                RotationFindEnable = false;
                MessageBox.Show(ex.Message);
            }
        }

        private void button74_Click(object sender, EventArgs e)
        {
            if (RotationFindEnable || GlobalTool.RunStatus == MachineRunStatu.Running || GlobalTool.RunStatus == MachineRunStatu.Alarm)
            {
                MyMessageBox.Show("请先等待系统停止后操作！"); return;
            }
            try
            {
                RotationFindEnable = true;
                Task.Run(() => { AutoFindRotationCenterFlow(DATAStation.LeftStage); });
            }
            catch (Exception ex)
            {
                GlobalTool.RunStatus = MachineRunStatu.EStop;
                RotationFindEnable = false;
                MessageBox.Show(ex.Message);
            }
        }

        private RotationCenterFlow RotationCenterStatus = RotationCenterFlow.结束;

        private bool RotationFindEnable = false;
        public enum RotationCenterFlow
        {
            开始,
            获取位置1,
            获取位置2,
            获取位置3,
            计算旋转中心,
            结束
        }

        private void AutoFindRotationCenterFlow(DATAStation Wst)
        {
            try
            {
                RotationFindEnable = true;
                AxisNameType carrierX = AxisNameType.Chip_A_X1;
                AxisNameType carrierY = AxisNameType.Chip_A_Y1;
                AxisNameType carrierR = AxisNameType.Chip_A_θ1;
                double posX = GlobalTool.SysIni.ChipAFrontLoadXPos;
                double posY = GlobalTool.SysIni.ChipAFrontViewYPos;
                double posR = GlobalTool.SysIni.ChipAFrontLoadθPos;

                switch (Wst)
                {
                    case DATAStation.RightStage:
                        {
                            carrierX = AxisNameType.Chip_A_X1;
                            carrierY = AxisNameType.Chip_A_Y1;
                            carrierR = AxisNameType.Chip_A_θ1;
                            posX = GlobalTool.SysIni.ChipAFrontLoadXPos;
                            posY = GlobalTool.SysIni.ChipAFrontViewYPos;
                            posR = GlobalTool.SysIni.ChipAFrontLoadθPos;
                            break;
                        }
                    case DATAStation.LeftStage:
                        {
                            carrierX = AxisNameType.Chip_B_X1;
                            carrierY = AxisNameType.Chip_B_Y1;
                            carrierR = AxisNameType.Chip_B_θ1;
                            posX = GlobalTool.SysIni.ChipBFrontLoadXPos;
                            posY = GlobalTool.SysIni.ChipBFrontViewYPos;
                            posR = GlobalTool.SysIni.ChipBFrontLoadθPos;
                            break;
                        }
                }

                double cameraX = 0;
                double cameraY = 0;
                var p1 = new PointF() { X = 0, Y = 0 };
                var p2 = new PointF() { X = 0, Y = 0 };
                var p3 = new PointF() { X = 0, Y = 0 };
                double Cx = 0;
                double Cy = 0;
                double R = 0;
                RotationCenterStatus = RotationCenterFlow.开始;
                GlobalTool.RunStatus = MachineRunStatu.Running;
                this.Invoke(new Action(() => { textBox11.Text = ""; }));
                var IsVisionOk = false;
                while (RotationFindEnable)
                {
                    Thread.Sleep(20);
                    if (RotationCenterStatus != RotationCenterFlow.开始)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm || GlobalTool.RunStatus == MachineRunStatu.Stop)
                            RotationCenterStatus = RotationCenterFlow.结束;
                    }
                    this.Invoke(new Action(() => { textBox11.AppendText(RotationCenterStatus.ToString() + "...\r\n"); }));
                    switch (RotationCenterStatus)
                    {
                        case RotationCenterFlow.开始:
                            GlobalTool.RunStatus = MachineRunStatu.Running;
                            WorkFlow.PinGoSafekPos(Wst);
                            switch (Wst)
                            {
                                case DATAStation.RightStage:
                                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_A_Z), GlobalTool.ProductIni.OcrCameraZAWorPos);
                                    GlobalTool.OpenLight(LightControllerName.ORC相机点光源, GlobalTool.ProductIni.OCRStationLightValue);
                                    break;
                                case DATAStation.LeftStage:
                                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_B_Z), GlobalTool.ProductIni.LowCamerWorkAHight);
                                    GlobalTool.OpenLight(LightControllerName.左相机点光源, GlobalTool.ProductIni.LeftStationALightValue);
                                    break;
                            }
                            RotationCenterStatus = RotationCenterFlow.获取位置1;
                            break;
                        case RotationCenterFlow.获取位置1:
                            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierX), posX);
                            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierY), posY);
                            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierR), posR);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierX, posX }),
                                string.Format("{0}-{1} MoveToPos： {2}", new object[] { Wst, carrierX, posX }), System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierY, posY }),
                                string.Format("{0}-{1} MoveToPos： {2}", new object[] { Wst, carrierY, posY }), System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierR, posR }),
                                string.Format("{0}-{1} MoveToPos： {2}", new object[] { Wst, carrierR, posR }), System.Drawing.Color.Black);
                            IsVisionOk = false;
                            Thread.Sleep(500);
                            switch (Wst)
                            {
                                case DATAStation.RightStage:
                                    IsVisionOk = WorkFlow.RightSecondLocation();
                                    break;
                                case DATAStation.LeftStage:
                                    IsVisionOk = WorkFlow.LeftSecondLocation();
                                    break;
                            }
                            Thread.Sleep(500);
                            if (IsVisionOk)
                            {
                                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(carrierX), ref cameraX);
                                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(carrierY), ref cameraY);
                                p1.X = Convert.ToSingle(cameraX);
                                p1.Y = Convert.ToSingle(cameraY);
                            }
                            RotationCenterStatus = RotationCenterFlow.获取位置2;
                            break;
                        case RotationCenterFlow.获取位置2:
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierX), posX);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierY), posY);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierR), posR - 12);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierX, posX }),
                                string.Format("{0}-{1} MoveToTargetPos： {2}", new object[] { Wst, carrierX, posX }), System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierY, posY }),
                                string.Format("{0}-{1} MoveToTargetPos： {2}", new object[] { Wst, carrierY, posY }), System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierR, posR - 12 }),
                                string.Format("{0}-{1} MoveToTargetPos： {2}", new object[] { Wst, carrierR, posR - 12 }), System.Drawing.Color.Black);
                            IsVisionOk = false;
                            Thread.Sleep(500);
                            switch (Wst)
                            {
                                case DATAStation.RightStage:
                                    IsVisionOk = WorkFlow.RightSecondLocation();
                                    break;
                                case DATAStation.LeftStage:
                                    IsVisionOk = WorkFlow.LeftSecondLocation();
                                    break;
                            }
                            Thread.Sleep(500);
                            if (IsVisionOk)
                            {
                                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(carrierX), ref cameraX);
                                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(carrierY), ref cameraY);
                                p2.X = Convert.ToSingle(cameraX);
                                p2.Y = Convert.ToSingle(cameraY);
                            }
                            RotationCenterStatus = RotationCenterFlow.获取位置3;
                            break;
                        case RotationCenterFlow.获取位置3:
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierX), posX);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierY), posY);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierR), posR + 12);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierX, posX }),
                                string.Format("{0}-{1} MoveToPos： {2}", new object[] { Wst, carrierX, posX }), System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierY, posY }),
                                string.Format("{0}-{1} MoveToPos： {2}", new object[] { Wst, carrierY, posY }), System.Drawing.Color.Black);
                            GlobalTool.LogView.LogInfor(string.Format("{0}-{1} 移动到位置为： {2}", new object[] { Wst, carrierR, posR + 12 }),
                                string.Format("{0}-{1} MoveToPos： {2}", new object[] { Wst, carrierR, posR + 12 }), System.Drawing.Color.Black);
                            IsVisionOk = false;
                            Thread.Sleep(500);
                            switch (Wst)
                            {
                                case DATAStation.RightStage:
                                    IsVisionOk = WorkFlow.RightSecondLocation();
                                    break;
                                case DATAStation.LeftStage:
                                    IsVisionOk = WorkFlow.LeftSecondLocation();
                                    break;
                            }
                            Thread.Sleep(500);
                            if (IsVisionOk)
                            {
                                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(carrierX), ref cameraX);
                                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(carrierY), ref cameraY);
                                p3.X = Convert.ToSingle(cameraX);
                                p3.Y = Convert.ToSingle(cameraY);
                            }
                            RotationCenterStatus = RotationCenterFlow.计算旋转中心;
                            break;
                        case RotationCenterFlow.计算旋转中心:
                            CalCircle(p1, p2, p3, out Cx, out Cy, out R);
                            RotationCenterStatus = RotationCenterFlow.结束;
                            break;
                        case RotationCenterFlow.结束:
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierX), posX);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierY), posY);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(carrierR), posR);
                            GlobalTool.RunStatus = MachineRunStatu.Stop;
                            RotationFindEnable = false;
                            break;
                    }
                }
                this.Invoke(new Action(() =>
                {
                    textBox11.AppendText(string.Format("Point1 X:{0} Y:{1}  \r\n", new object[] { p1.X, p1.Y }));
                    textBox11.AppendText(string.Format("Point2 X:{0} Y:{1}  \r\n", new object[] { p2.X, p2.Y }));
                    textBox11.AppendText(string.Format("Point3 X:{0} Y:{1}  \r\n", new object[] { p3.X, p3.Y }));
                    textBox11.AppendText(string.Format("\r\n旋转中心 X:{0} Y:{1}  \r\n", new object[] { Cx.ToString(), Cy.ToString() }));
                }));
            }
            catch (Exception e)
            {
                textBox11.AppendText(e.Message);
                RotationFindEnable = false;
            }
        }

        private void CalCircle(PointF P1, PointF P2, PointF P3, out double Cx, out double Cy, out double R)
        {
            float a = P1.X - P2.X;// X1-X2
            float b = P1.Y - P2.Y;//Y1-Y2
            float c = P1.X - P3.X;//X1-X3
            float d = P1.Y - P3.Y;//Y1-Y3
            double aa = Math.Pow(P1.X, 2) - Math.Pow(P2.X, 2);//X1^2-X2^2
            double bb = Math.Pow(P2.Y, 2) - Math.Pow(P1.Y, 2);//Y2^2-Y1^2
            double cc = Math.Pow(P1.X, 2) - Math.Pow(P3.X, 2);//X1^2-X3^2
            double dd = Math.Pow(P3.Y, 2) - Math.Pow(P1.Y, 2);//Y3^2-Y1^2
            double e = (aa - bb) / 2;
            double f = (cc - dd) / 2;
            Cy = Math.Round((a * f - c * e) / (a * d - b * c), 3);
            Cx = Math.Round((f * b - e * d) / (b * c - a * d), 3);
            R = Math.Round(Math.Sqrt((Math.Pow((P1.X - Cx), 2)) + (Math.Pow((P1.Y - Cy), 2))), 3);

        }

        /// <summary>
        /// 下料Y-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox43_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(3) == false) // zxf 20241128
            {
                if (MyMessageBox.Show("上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), -1 * Dis(groupBoxUnLoadUnit));
        }

        /// <summary>
        /// 下料Y+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox44_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(3) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), 1 * Dis(groupBoxUnLoadUnit));
        }

        /// <summary>
        /// 下料X+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox45_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(3) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), 1 * Dis(groupBoxUnLoadUnit));
        }

        /// <summary>
        /// 下料X-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox46_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(3) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), -1 * Dis(groupBoxUnLoadUnit));
        }

        private void pictureBox31_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Z), -1 * Dis(groupBoxUnLoadUnit));
        }

        private void pictureBox32_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Z), 1 * Dis(groupBoxUnLoadUnit));
        }

        /// <summary>
        /// 下料逆时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox41_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(3) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), 1 * Dis(groupBoxUnLoadUnit));
        }

        /// <summary>
        /// 下料顺时针旋转
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pictureBox42_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsNozzleSafe(3) == false) // zxf 20241128
            {
                if (MyMessageBox.Show( "上料吸嘴不在安全位置，是否继续？", "提示", MessageBoxButtons.YesNo) == DialogResult.No) return;
            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), -1 * Dis(groupBoxUnLoadUnit));
        }

        private void TxtUnLoadCameraSpotLight_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.下料相机点光源, Convert.ToInt16(textBox_TxtUnLoadCameraRingLight.Text));
            }
        }

        private void TxtUnLoadCameraRingLight_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text.Contains(".") == true)
            {
                MyMessageBox.Show("请输入整数！");
                return;
            }
            if (txt.Text.Contains("-") == true)
            {
                MyMessageBox.Show("请输入正整数！");
                return;
            }
            if (e.KeyChar == '\r')
            {
                GlobalTool.OpenLight(LightControllerName.收纳光源, Convert.ToInt16(TxtUnLoadCameraSpotLight.Text));
            }
        }

        private void button152_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.UnLoadCamera.ToString() + "," + TxtUnLoadCameraExpValue.Text);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void btnBurnPosSwitch_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), ref Pos);
            if (Math.Abs(Pos - GlobalTool.SysIni.UnLoadRotateθ) > 5)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadStageRotateSafeX);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadStageRotateSafeY);
            }


            bool MotionDone = false;
            while (true)
            {
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), ref MotionDone);
                if (MotionDone)
                    break;
            }
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), ref Pos);
            if (Math.Abs(Pos - GlobalTool.SysIni.UnLoadInitialθ) < 0.1)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);
            }
            else
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
            }
        }

        private void button58_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Z), 1 * GlobalTool.SysIni.UnLoadCameraInUnloadStageZ);
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UnLoadCameraInCalibrationLightValue);
            GlobalTool.ParmeterSever.Write(CameraType.UnLoadCamera.ToString() + "," + GlobalTool.SysIni.UnLoadCameraInCalibrationExpTime);
             if (!WorkFlow.SetUnLoadCamera())
                 return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadCameraInUnloadStageX, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadCameraInUnloadStageY, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UpCameraInUnloadStageθ);
        }

        private void button144_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }

            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

         
        }

        private void button143_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), ref Pos);
            if (Math.Abs(Pos - GlobalTool.SysIni.UnLoadInitialθ) > 5)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadStageRotateSafeX);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadStageRotateSafeY);
            }
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
        }

        private void button81_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UpCameraInUnloadStageX, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UpCameraInUnloadStageY, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UpCameraInUnloadStageθ);
        }

        private void button71_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadCameraInUnloadStageX, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadCameraInUnloadStageY, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UpCameraInUnloadStageθ);
        }

        ///// <summary>
        ///// 夹具圆孔位1
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void button132_Click(object sender, EventArgs e)
        //{
        //    if (GlobalTool.IsLoadProductConfig == false)
        //    {
        //        MyMessageBox.Show("请选择产品后操作！");
        //        return;
        //    }
        //    if (GlobalTool.ProductIni.unLoadLoactionType != UnLoadLoactionType.Fishbone)
        //    {
        //        MyMessageBox.Show("产品配置下料平台非夹具！");
        //        return;
        //    }

        //    if (GlobalTool.EQGoToSafePostion() == false) return;
        //    if (!GlobalTool.GetEQAxisSafe()) return;

        //    int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
        //    int CurRow = (int)nud_UnLoadRow.Value;
        //    int CurCol = (int)nud_UnLoadCol.Value;
        //    if ((CurRow > 2) || (CurCol > CurRow * GlobalTool.ProductIni.FixtureSlotCount))
        //    {
        //        MyMessageBox.Show("请输入正确夹具行列！");
        //        return;
        //    }

        //    double PosX = 0;
        //    double PosY = 0;
        //    WorkFlow.SetUnLoadCamera();
        //    //if ((CurRow - 1) == 0)
        //    {
        //        PosX = GlobalTool.ProductIni.UnLoadFixtureCircleX1;
        //        PosY = GlobalTool.ProductIni.UnLoadFixtureCircleY1 - (VehicleIndex - 1) * GlobalTool.ProductIni.FixtureUnLoadSpacing;
        //        WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
        //        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
        //    }
        //    //else
        //    //{
        //    //    PosX = GlobalTool.ProductIni.UnLoadFixtureCircleX1_Rotate;
        //    //    PosY = GlobalTool.ProductIni.UnLoadFixtureCircleY1_Rotate + (VehicleIndex - 1) * GlobalTool.ProductIni.FixtureUnLoadSpacing;

        //    //    WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadRotateθ);
        //    //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);
        //    //}
        //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), PosX);
        //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), PosY);
        //}

        ///// <summary>
        ///// 夹具圆孔位2
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void button73_Click(object sender, EventArgs e)
        //{
        //    if (GlobalTool.IsLoadProductConfig == false)
        //    {
        //        MyMessageBox.Show("请选择产品后操作！");
        //        return;
        //    }
        //    if (GlobalTool.ProductIni.unLoadLoactionType != UnLoadLoactionType.Fishbone)
        //    {
        //        MyMessageBox.Show("产品配置下料平台非夹具！");
        //        return;
        //    }

        //    if (GlobalTool.EQGoToSafePostion() == false) return;
        //    if (!GlobalTool.GetEQAxisSafe()) return;

        //    int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
        //    int CurRow = (int)nud_UnLoadRow.Value;
        //    int CurCol = (int)nud_UnLoadCol.Value;
        //    if ((CurRow > 2) || (CurCol > CurRow * GlobalTool.ProductIni.FixtureSlotCount))
        //    {
        //        MyMessageBox.Show("请输入正确夹具行列！");
        //        return;
        //    }
        //    double PosX = 0;
        //    double PosY = 0;
        //    WorkFlow.SetUnLoadCamera();
        //    //if ((CurRow - 1) == 0)
        //    {
        //        PosX = GlobalTool.ProductIni.UnLoadFixtureCircleX2;
        //        PosY = GlobalTool.ProductIni.UnLoadFixtureCircleY2 - (VehicleIndex - 1) * GlobalTool.ProductIni.FixtureUnLoadSpacing;
        //        WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
        //        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
        //    }
        //    //else
        //    //{
        //    //    PosX = GlobalTool.ProductIni.UnLoadFixtureCircleX2_Rotate;
        //    //    PosY = GlobalTool.ProductIni.UnLoadFixtureCircleY2_Rotate + (VehicleIndex - 1) * GlobalTool.ProductIni.FixtureUnLoadSpacing;

        //    //    WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadRotateθ);
        //    //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);
        //    //}
        //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), PosX);
        //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), PosY);
        //}

        /// <summary>
        /// 夹具圆孔位3  // zxf 20241128
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button211_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ProductIni.unLoadLoactionType != UnLoadLoactionType.Fishbone)
            {
                MyMessageBox.Show("产品配置下料平台非夹具！");
                return;
            }

            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            int CurRow = (int)nud_UnLoadRow.Value;
            int CurCol = (int)nud_UnLoadCol.Value;
            if ((CurRow > 2) || (CurCol > CurRow * GlobalTool.UnLoadFishBoneParam.FixtureSlotCount))
            {
                MyMessageBox.Show("请输入正确夹具行列！");
                return;
            }

            double PosX = 0;
            double PosY = 0;
            if (!WorkFlow.SetUnLoadCamera())
                return;
            //if ((CurRow - 1) == 0)
            //{
            //    PosX = GlobalTool.ProductIni.UnLoadFixtureCircleX1;
            //    PosY = GlobalTool.ProductIni.UnLoadFixtureCircleY1 - (VehicleIndex - 1) * GlobalTool.ProductIni.FixtureUnLoadSpacing;
            //    WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
            //}
            //else
            {
                PosX = GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleX1_Rotate;
                PosY = GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleY1_Rotate + (VehicleIndex - 1) * GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing;

                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadRotateθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);
            }
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), PosX);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), PosY);
        }

        /// <summary>
        /// 夹具圆孔位4  // zxf 20241128
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button212_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ProductIni.unLoadLoactionType != UnLoadLoactionType.Fishbone)
            {
                MyMessageBox.Show("产品配置下料平台非夹具！");
                return;
            }

            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            int CurRow = (int)nud_UnLoadRow.Value;
            int CurCol = (int)nud_UnLoadCol.Value;
            if ((CurRow > 2) || (CurCol > CurRow * GlobalTool.UnLoadFishBoneParam.FixtureSlotCount))
            {
                MyMessageBox.Show("请输入正确夹具行列！");
                return;
            }
            double PosX = 0;
            double PosY = 0;
            if (!WorkFlow.SetUnLoadCamera())
                return;
            //if ((CurRow - 1) == 0)
            //{
            //    PosX = GlobalTool.ProductIni.UnLoadFixtureCircleX2;
            //    PosY = GlobalTool.ProductIni.UnLoadFixtureCircleY2 - (VehicleIndex - 1) * GlobalTool.ProductIni.FixtureUnLoadSpacing;
            //    WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
            //}
            //else
            {
                PosX = GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleX2_Rotate;
                PosY = GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleY2_Rotate + (VehicleIndex - 1) * GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing;

                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadRotateθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);
            }
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), PosX);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), PosY);
        }

        /// <summary>
        /// 下料相机识别
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button130_Click(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            var location = GetManualUnloadLocation();
            if (location != null && TryLocateManualUnload(location))
            {
                manualUnloadLocation = location;
                button197.Enabled = true;
            }
        }

        private sealed class ManualUnloadLocation
        {
            internal int Revision, Fixture, Row, Column;
            internal bool IsNg;
            internal UnLoadLoactionType Destination;
            internal FixtureDieInfor Slot;
            internal double DieX, DieY, DieAngle, Height, CorrectedX, CorrectedY, CorrectedAngle;
        }

        private int manualUnloadRevision;
        private ManualUnloadLocation manualUnloadLocation;

        private void InvalidateManualUnloadLocation()
        {
            manualUnloadRevision++;
            manualUnloadLocation = null;
            button197.Enabled = false;
        }

        private bool IsCurrentManualUnloadLocation(ManualUnloadLocation location, bool checkPosition)
        {
            if (location == null || location.Revision != manualUnloadRevision || !GlobalTool.IsLoadProductConfig ||
                radioButtonNG.Checked != location.IsNg || radioButtonOK.Checked == location.IsNg ||
                location.Fixture != (int)nud_UnLoadTypeNo.Value || location.Row != (int)nud_UnLoadRow.Value ||
                location.Column != (int)nud_UnLoadCol.Value ||
                location.Destination != (location.IsNg ? UnLoadLoactionType.Waffle_Pack : GlobalTool.ProductIni.unLoadLoactionType)) return false;
            var slot = GetManualUnloadSlot(location);
            if (!ReferenceEquals(slot, location.Slot) || slot.DiePosX != location.DieX || slot.DiePosY != location.DieY ||
                slot.DiePosθ != location.DieAngle || slot.HieghtZ != location.Height) return false;
            if (!checkPosition) return true;
            double x = 0, y = 0, angle = 0;
            return ReadManualUnloadPosition(ref x, ref y, ref angle) && x == location.CorrectedX &&
                y == location.CorrectedY && angle == location.CorrectedAngle;
        }

        private static bool ReadManualUnloadPosition(ref double x, ref double y, ref double angle)
        {
            return GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref x) &&
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref y) &&
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), ref angle);
        }

        private bool TryLocateManualUnload(ManualUnloadLocation location)
        {
            try
            {
                if (!IsCurrentManualUnloadLocation(location, false) || !WorkFlow.SetUnLoadCamera(!location.IsNg) ||
                    !IsCurrentManualUnloadLocation(location, false)) return false;

                // 手动选择的实际落点决定本次光源及指令，不能沿用自动流程的 GoToNgBox。
                var camera = GlobalTool.UnLoadCameraInformation;
                camera.IsRecvieData = false;
                camera.IsVisionReslut = false;
                if (!GlobalTool.UnloadInspect(location.Destination)) return false;
                var wait = Stopwatch.StartNew();
                while (!camera.IsRecvieData)
                {
                    if (wait.ElapsedMilliseconds >= 30000)
                    {
                        GlobalTool.LogView.LogInfor("相机定位反馈超时！", "Camera positioning feedback timeout!", Color.Red);
                        return false;
                    }
                    Thread.Sleep(10);
                }
                if (!camera.IsVisionReslut)
                {
                    MyMessageBox.Show("视觉定位失败!");
                    return false;
                }
                camera.IsVisionReslut = false;
                double x = -camera.OffSetX, y = -camera.OffSetY;
                if (!IsCurrentManualUnloadLocation(location, false) ||
                    double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y) ||
                    !GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), x, 1, true) ||
                    !GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), y, 1, true))
                    return false;
                GlobalTool.LogView.LogInfor($"{x}  {y}", $"{x}  {y}", Color.Black);
                return ReadManualUnloadPosition(ref location.CorrectedX, ref location.CorrectedY, ref location.CorrectedAngle) &&
                    IsCurrentManualUnloadLocation(location, true);
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                return false;
            }
        }

        /// <summary>
        /// 载台到相机
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button128_Click(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            int CurRow = (int)nud_UnLoadRow.Value;
            int CurCol = (int)nud_UnLoadCol.Value;
            if (radioButtonOK.Checked) // OK
            {
                switch (GlobalTool.ProductIni.unLoadLoactionType)
                {
                    case UnLoadLoactionType.Fishbone:
                        {
                            if ((CurRow > 2))
                            {

                                MyMessageBox.Show("请输入正确夹具行列！");
                                return;
                            }
                            if ((CurCol > CurRow * GlobalTool.UnLoadFishBoneParam.FixtureSlotCount))
                            {
                                MyMessageBox.Show("请输入正确夹具行列！");
                                return;
                            }
                            var Tmp = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].FishBoneInfor.fixtureDieInfors.Find(t => t.RowIndex == CurRow - 1 && t.ColIndex == CurCol - 1);
                            if(Tmp==null)
                            {
                                MessageBox.Show($"Row={CurRow} && Col={CurCol} benot select! ");
                                return;
                            }
                            WorkFlow.UnLoadStageX = Tmp.DiePosX;
                            WorkFlow.UnLoadStageY = Tmp.DiePosY;
                            WorkFlow.UnLoadStageH = Tmp.HieghtZ;

                            WorkFlow.UnloadToRotateSafe(Tmp.DiePosθ);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), Tmp.DiePosθ, 1, true);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), WorkFlow.UnLoadStageX, 1, false);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), WorkFlow.UnLoadStageY);                         
                        }
                        break;
                    case UnLoadLoactionType.Waffle_Pack:
                        {
                            var Tmp = FrmFixtureInfo.Instance.UnLoadWafflePackInfor[VehicleIndex - 1].fixtureDieInfors.Find(t => t.RowIndex == CurRow - 1 && t.ColIndex == CurCol - 1);
                            WorkFlow.UnLoadStageX = Tmp.DiePosX;
                            WorkFlow.UnLoadStageY = Tmp.DiePosY;
                            WorkFlow.UnLoadStageH = Tmp.HieghtZ;

                            WorkFlow.UnloadToRotateSafe(Tmp.DiePosθ);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), Tmp.DiePosθ, 1, true);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), WorkFlow.UnLoadStageX, 1, false);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), WorkFlow.UnLoadStageY);
                            
                        }
                        break;
                }
            }
            else // NG
            {
                var Tmp =FrmFixtureInfo.Instance.UnLoadWafflePack_NG[VehicleIndex - 1].fixtureDieInfors.Find(t => t.RowIndex == CurRow - 1 && t.ColIndex == CurCol - 1);
                WorkFlow.UnLoadStageX = Tmp.DiePosX;
                WorkFlow.UnLoadStageY = Tmp.DiePosY;
                WorkFlow.UnLoadStageH = Tmp.HieghtZ;
                WorkFlow.UnloadToRotateSafe(Tmp.DiePosθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), Tmp.DiePosθ, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), WorkFlow.UnLoadStageX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), WorkFlow.UnLoadStageY);

            }
        }

        /// <summary>
        /// 载台到位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button134_Click(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            var location = GetManualUnloadLocation();
            if (location == null)
            {
                MyMessageBox.Show("请输入正确夹具行列！");
                return;
            }

            WorkFlow.UnloadToRotateSafe(location.DieAngle);
            if (!IsCurrentManualUnloadLocation(location, false) || !MoveManualUnloadStage(location.Slot)) return;

            if (MyMessageBox.Show("下料载台已到视觉位置，是否到放料位置？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (!IsCurrentManualUnloadLocation(location, false) || !MoveManualUnloadStage(location.Slot) || !TryLocateManualUnload(location)) return;

            // 下料吸嘴确认到位后才允许降 Z。
            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3),
                WorkFlow.GetUnLoadNoolzeXOffset() + GlobalTool.SysIni.ToolCPlaceOffset + GlobalTool.ProductIni.ToolCPlaceOffset, 1, true)) return;

            if (MyMessageBox.Show("是否将产品放到下料载台？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (!GlobalTool.GetEQAxisSafe() || !IsCurrentManualUnloadLocation(location, true)) return;
            int z = GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z);
            if (!GlobalTool.AxisContorl.MoveAbs(z, location.Height - GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis, 1, true)) return;
            if (!IsCurrentManualUnloadLocation(location, true) ||
                !GlobalTool.AxisContorl.MoveAbs(z, location.Height, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed)) return;

            if (MyMessageBox.Show("是否Z回到安全位置？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            GlobalTool.AxisContorl.MoveAbs(z, GlobalTool.SysIni.CarryZ3SafePostition, 1, false);
        }

        private ManualUnloadLocation GetManualUnloadLocation()
        {
            bool isNg = radioButtonNG.Checked;
            if (radioButtonOK.Checked == isNg) return null;
            var location = new ManualUnloadLocation
            {
                Revision = manualUnloadRevision, IsNg = isNg,
                Fixture = (int)nud_UnLoadTypeNo.Value, Row = (int)nud_UnLoadRow.Value, Column = (int)nud_UnLoadCol.Value,
                Destination = isNg ? UnLoadLoactionType.Waffle_Pack : GlobalTool.ProductIni.unLoadLoactionType
            };
            var slot = GetManualUnloadSlot(location);
            if (slot == null) return null;
            location.Slot = slot;
            location.DieX = slot.DiePosX;
            location.DieY = slot.DiePosY;
            location.DieAngle = slot.DiePosθ;
            location.Height = slot.HieghtZ;
            return location;
        }

        private static FixtureDieInfor GetManualUnloadSlot(ManualUnloadLocation location)
        {
            if (location.Fixture < 1 || location.Row < 1 || location.Column < 1) return null;
            var info = FrmFixtureInfo.Instance;
            if (location.Destination == UnLoadLoactionType.Fishbone)
            {
                int columns = GlobalTool.UnLoadFishBoneParam.FixtureSlotCount;
                if (location.Row > 2 || location.Column <= (location.Row - 1) * columns || location.Column > location.Row * columns) return null;
                return info.UnLoadFishBoneInfor.ElementAtOrDefault(location.Fixture - 1)?
                    .FishBoneInfor.fixtureDieInfors.Find(t => t.RowIndex == location.Row - 1 && t.ColIndex == location.Column - 1);
            }
            if (location.Destination != UnLoadLoactionType.Waffle_Pack) return null;
            var packs = location.IsNg ? info.UnLoadWafflePack_NG : info.UnLoadWafflePackInfor;
            return packs.ElementAtOrDefault(location.Fixture - 1)?
                .fixtureDieInfors.Find(t => t.RowIndex == location.Row - 1 && t.ColIndex == location.Column - 1);
        }

        private static bool MoveManualUnloadStage(FixtureDieInfor target)
        {
            WorkFlow.UnLoadStageX = target.DiePosX;
            WorkFlow.UnLoadStageY = target.DiePosY;
            WorkFlow.UnLoadStageH = target.HieghtZ;
            return GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), target.DiePosθ, 1, true)
                && GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), target.DiePosX, 1, true)
                && GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), target.DiePosY, 1, true);
        }

        private void button153_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);

            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UpCameraInUnloadStageθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UpCameraInUnloadStageθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UpCameraInUnloadStageX);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UpCameraInUnloadStageY);

            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.UpCameraInCalibrationX2, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.UpCameraInCalibrationZ2, 1, true);
            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraInCalibrationLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.UpCamera.ToString() + "," + GlobalTool.SysIni.UpCameraInCalibrationExpTime);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        /// <summary>
        /// 相机识别物料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button155_Click(object sender, EventArgs e)
        {           
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (!WorkFlow.SetLoadCamera())
            {
                btn.Enabled = true;
                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                WorkFlow.ActionTriggerPause("上料相机光源未就绪，禁止手动拍照", "Load camera light is not ready");
                return;
            }
            DateTime StartTime = DateTime.Now;
            GlobalTool.LoadCameraInformation.IsRecvieData = false;
            GlobalTool.LoadCameraInformation.IsVisionReslut = false;
            try
            {
                GlobalTool.LoadInspect();
            }
            catch { GlobalTool.LoadCameraInformation.IsRecvieData = true; }
            StartTime = DateTime.Now;
            while (true)
            {
                if (DateTime.Now.Subtract(StartTime).TotalSeconds > 30)
                {

                    GlobalTool.LogView.LogInfor("相机定位反馈超时！", "Camera positioning feedback timeout!", System.Drawing.Color.Red);
                    break;

                }
                if (GlobalTool.LoadCameraInformation.IsRecvieData == true)
                    break;
            }
            bool PresuionVisionIsOk = false;
            if (GlobalTool.LoadCameraInformation.IsVisionReslut == true)
            {
                PresuionVisionIsOk = true;
                GlobalTool.LoadCameraInformation.IsVisionReslut = false;
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), -1 * GlobalTool.LoadCameraInformation.OffSetX);
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), -1 * GlobalTool.LoadCameraInformation.OffSetY);
                GlobalTool.LogView.LogInfor(string.Format("{0}  {1}", new object[] { 1 * GlobalTool.LoadCameraInformation.OffSetX, 1 * GlobalTool.LoadCameraInformation.OffSetY }),
                    string.Format("{0}  {1}", new object[] { 1 * GlobalTool.LoadCameraInformation.OffSetX, 1 * GlobalTool.LoadCameraInformation.OffSetY }), System.Drawing.Color.Black);              
            }
            else
            {
                PresuionVisionIsOk = false;
            }
            if (PresuionVisionIsOk == false)
            {
                if (GlobalTool.LoadCameraInformation.IsHaveChip == true)
                {
                    btn.Enabled = true;
                    GlobalTool.LogView.LogInfor("模板匹配失败！", "Template matching failed", System.Drawing.Color.Red);
                    MyMessageBox.Show("模板匹配失败！");
                    return;

                }
                else
                {
                    btn.Enabled = true;
                    GlobalTool.LogView.LogInfor("无芯片！","No Chip", System.Drawing.Color.Red);
                    MyMessageBox.Show("无芯片！");
                    return;
                }

            }
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), 1 * GlobalTool.SysIni.PickOffSetX, 1, false);
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), 1 * GlobalTool.SysIni.PickOffSetY, 1, true);
            if (GlobalTool.LoadCameraInformation.OffSetAngle > GlobalTool.SysIni.LoadCameraAnlgeSpecUpper || GlobalTool.LoadCameraInformation.OffSetAngle < GlobalTool.SysIni.LoadCameraAnlgeSpecLower)
            {
                GlobalTool.LogView.LogInfor("物料角度过大，不进行补偿！", "The material angle is too large, no compensation will be provided!", System.Drawing.Color.Black);
                GlobalTool.LoadCameraInformation.OffSetAngle = 0;
            }
            btn.Enabled = true;
        }

        private void button54_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.RunStatus != MachineRunStatu.Stop)
            {
                MyMessageBox.Show("机台正在自动生产，请等待软件停止或者软件提示在操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            DateTime StartTime = DateTime.Now;          
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
            while (true)
            {
                bool MotionDone = false;
                bool MotionDone1 = false;
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                if (MotionDone && MotionDone1)
                    break;
            }

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.BlueTapLoadInitR, 1, true); // zxf 20241202
        }
        
        /// <summary>
        /// 相机到物料下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button47_Click_1(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value - 1;
            WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value - 1;
            WorkFlow.CurrentLoadNo = (int)nud_FixtureNo.Value - 1;          
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (!WorkFlow.SetLoadCamera())
            {
                (sender as Control).Enabled = true;
                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                WorkFlow.ActionTriggerPause("上料相机光源未就绪，禁止手动拍照", "Load camera light is not ready");
                return;
            }
            bool IsSafe = true;
            DateTime StartTime = DateTime.Now;
            if (WorkFlow.MoveLoadMatrixByFiture_Manual(ref IsSafe) == false)
            {
                (sender as Control).Enabled = true;
                GlobalTool.LoadRightGantryStatus = TransportStationStatus.移动到等待位置;
                MyMessageBox.Show("运行出错，请检查!");
                return;
            }
             (sender as Control).Enabled = true;
        }

        private UcFinshBone pendingScanFixture;
        private IDisposable pendingScanLight;

        private void CancelManualScan()
        {
            pendingScanFixture = null;
            Interlocked.Exchange(ref pendingScanLight, null)?.Dispose();
        }

        private void ManualScanStep(Control button, bool load, bool position)
        {
            button.Enabled = false;
            bool prepared = false;
            try
            {
                if (position) CancelManualScan();
                var output = load ? textBox43 : textBox39;
                output.Clear();
                int number = (int)(load ? nud_FixtureNo.Value : nud_UnLoadTypeNo.Value);
                var fixtures = load ? FrmFixtureInfo.Instance.LoadFishBoneInfor : FrmFixtureInfo.Instance.UnLoadFishBoneInfor;
                var fixture = fixtures.ElementAtOrDefault(number - 1);
                if (number < 1 || number > 4 || fixture == null || fixture.FishBoneIndex != number - 1 ||
                    fixture.FishBoneFunType != (load ? eFishBoneFunType.Load : eFishBoneFunType.UnLoad) ||
                    !GlobalTool.EquipSetting.EnableScanFun || !fixture.GetFishBoneEnable())
                {
                    MyMessageBox.Show("请确认扫码功能和夹具选择！");
                    return;
                }

                if (position)
                {
                    if (!GlobalTool.EQGoToSafePostion() || !GlobalTool.GetEQAxisSafe()) return;
                    if (load)
                    {
                        WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value;
                        WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value;
                        WorkFlow.CurrentLoadNo = number;
                    }
                    if (!fixture.GoToScanBarcodePos(out pendingScanLight))
                    {
                        MyMessageBox.Show("扫码光源或轴到位未确认，禁止读码！");
                        return;
                    }
                    pendingScanFixture = fixture;
                    prepared = true; // 持有本次租约，等操作者单独点击扫码。
                    return;
                }

                if (!ReferenceEquals(pendingScanFixture, fixture) || (!GlobalTool.IsOffLine && pendingScanLight == null))
                {
                    MyMessageBox.Show("请先到当前夹具扫码位置！");
                    return;
                }
                string code = fixture.ReadBarcode();
                CancelManualScan();
                if (string.IsNullOrWhiteSpace(code) || code.Contains("NoRead"))
                {
                    MyMessageBox.Show("扫码失败！");
                    return;
                }
                output.Text = code;
                if (load)
                {
                    if (!GlobalTool.EQGoToSafePostion() || !GlobalTool.GetEQAxisSafe()) return;
                    if (!GlobalTool.LoadScrewHandlerUp()) return;
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
            }
            finally
            {
                try { if (!prepared) CancelManualScan(); }
                finally { button.Enabled = true; }
            }
        }

        private void button161_Click(object sender, EventArgs e)
        {
            ManualScanStep((Control)sender, true, true);
        }

        private void button196_Click(object sender, EventArgs e)
        {
            ManualScanStep((Control)sender, true, false);
        }

        private void button172_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝气缸下位))
            {
                GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
                GlobalTool.LoadScrewHandlerUp();
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, true);
                GlobalTool.LoadScrewHandlerDown();
            }
        }

        /// <summary>
        /// 下料（下料单元）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button197_Click(object sender, EventArgs e)
        {
            // button149 也会直接调用此处理器；定位凭据限同一槽位和同一次操作。
            var location = manualUnloadLocation;
            manualUnloadLocation = null;
            button197.Enabled = false;
            if (!IsCurrentManualUnloadLocation(location, true)) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (!IsCurrentManualUnloadLocation(location, true)) return;

            WorkFlow.GoToNgBox = location.IsNg;
            WorkFlow.UnLoadStageX = location.CorrectedX;
            WorkFlow.UnLoadStageY = location.CorrectedY;
            WorkFlow.UnLoadStageH = location.Height;
            GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.手动去放料;
          
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                Application.DoEvents();
                if (!task.IsAlive)
                    break;
            }
        }

        private void button195_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            (sender as Control).Enabled = false;
            WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value;
            WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value;
            WorkFlow.CurrentLoadNo = (int)nud_FixtureNo.Value;
            if (WorkFlow.CurrentLoadNo > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].GoToScrewWorkPos();
            (sender as Control).Enabled = true;
        }

        private void button203_Click(object sender, EventArgs e)
        {
            ManualScanStep((Control)sender, false, true);
        }

        private void button199_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            if (VehicleIndex > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].GoToScrewWorkPos();
        }

        private void button202_Click(object sender, EventArgs e)
        {
            //if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝气缸下位))
            {
                GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
                GlobalTool.UnLoadScrewHandlerUp();
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, false);
                GlobalTool.UnLoadScrewHandlerDown();
            }          
        }

        private void button198_Click(object sender, EventArgs e)
        {
            ManualScanStep((Control)sender, false, false);
        }

        /// <summary>
        /// 上相机看顶针位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button204_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.EQGoToSafePostion() == false) return;

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.UpCamCalibLoad_LoadX, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.UpCamCalibLoad_LoadY, 1, true);
            if (MyMessageBox.Show( "请确认上料旋转轴可以旋转?", "提示", MessageBoxButtons.YesNo) == DialogResult.OK)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.UpCamCalibLoad_LoadR, 1, true);
            }

            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -1000000, GlobalTool.SysIni.AvoidSpeedRate, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.UpCameraViewThimble.X2, 1, true);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.UpCameraViewThimble.Z2, 1, true);

            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraViweThimbleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.UpCamera.ToString() + "," + GlobalTool.SysIni.UpCameraViewThrimbleExpTime);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button_Screw_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            (sender as Control).Enabled = false;
            WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value;
            WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value;
            WorkFlow.CurrentLoadNo = (int)nud_FixtureNo.Value;
            if (WorkFlow.CurrentLoadNo > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].GoToScrewWorkPos();
            if (sender.Equals(button_ScrewLoose))
            {
                FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].ScrewWorkUnscrew();
            }
            else if (sender.Equals(button_ScrewTight))
            {
                FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].ScrewWorkTighten();
            }
           (sender as Control).Enabled = true;

        }

        /// <summary>
        /// 螺丝松
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button205_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            if (VehicleIndex > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].GoToScrewWorkPos();
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].ScrewWorkUnscrew();
        }

        /// <summary>
        /// 螺丝紧
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button206_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            if (VehicleIndex > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].GoToScrewWorkPos();
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].ScrewWorkTighten();
        }

        private void nud_UnLoadRow_ValueChanged(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone && radioButtonOK.Checked)
            {
                nud_UnLoadCol.Maximum = nud_UnLoadRow.Value * GlobalTool.UnLoadFishBoneParam.FixtureSlotCount;
                nud_UnLoadCol.Minimum = 1 + (nud_UnLoadRow.Value - 1) * GlobalTool.UnLoadFishBoneParam.FixtureSlotCount;
            }
        }

        private void nud_UnLoadTypeNo_ValueChanged(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            CancelManualScan();
            //GlobalTool.UnLoadFixtrueInfor[Convert.ToInt32(nud_UnLoadTypeNo.Value) - 1].IsAllVisionOver = false;
        }

        /// <summary>
        /// 右平台拍照位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button207_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }

            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                GlobalTool.EQGoToSafePostion();
            }

            Button btn = (Button)sender;
            btn.Enabled = false;

            GlobalTool.HardWareCount.RightRotationCurrentCount++;
            WorkFlow.PinGoSafekPos(DATAStation.RightStage);
            WorkFlow.CarrierGoTestPos(DATAStation.RightStage);

            btn.Enabled = true;
        }

        /// <summary>
        /// 抓2圆水平对齐
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button209_Click(object sender, EventArgs e)
        {

        }

        private void tabPage6_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 上料平台扫码验证  // zxf 20241205
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button213_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

            var btn = (sender as Button);
            btn.Enabled = false;
            IssTOP = false;
            Task.Run(() =>
            {
                try
                {
                // 先回到初始位置
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
                while (true)
                {
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.BlueTapLoadInitR, 1, true);

                if (FrmFixtureInfo.Instance.LoadFishBoneInfor?.Count > 0)
                {                  
                    StringBuilder sb = new StringBuilder();
                    int num = (int)numericUpDown6.Value;
                    for (int j = 0; j < num; j++)
                    {
                        if (IssTOP) break;
                        for (int i = 0; i < FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                if (!FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GoToScanBarcodePos()
                                    || !FrmFixtureInfo.Instance.LoadFishBoneInfor[i].ScanFishBoneBarcode())
                                    return;
                                sb.Append($"{j + 1},{  FrmFixtureInfo.Instance.LoadFishBoneInfor[i].FishBoneBarcode},\n");
                            }
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            bool MotionDone = false;
                            bool MotionDone1 = false;
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                            if (MotionDone && MotionDone1)
                                break;
                        }
                    }

                    if (sb.Length > 0)
                    {
                        GlobalTool.RD_DataPath = @"d:\TestResult\" + GlobalTool.ProductName + "\\" + DateTime.Now.ToString("yyyyMMdd");
                        if (!Directory.Exists(GlobalTool.RD_DataPath)) Directory.CreateDirectory(GlobalTool.RD_DataPath);
                        string tmpPath = GlobalTool.RD_DataPath + "\\LoadFishBoneSN" + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss_fff") + ".csv";
                        using (StreamWriter sw = new StreamWriter(tmpPath))
                        {
                            sw.Write(sb.ToString());
                        }
                    }
                }
                // 回到初始位置
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.BlueTapLoadInitR, 1, true);
                }
                finally
                {
                    this.Invoke(new Action(() => { btn.Enabled = true; }));
                }
            });
        }

        /// <summary>
        /// 上料平台螺丝批验证  // zxf 20241205
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button214_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

            var btn = (sender as Button);
            btn.Enabled = false;
            Task.Run(() =>
            {
                // 先回到初始位置
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.BlueTapLoadInitR, 1, true);       
                if (FrmFixtureInfo.Instance.LoadFishBoneInfor?.Count > 0)
                {
                    int num = (int)numericUpDown6.Value;
                    for (int j = 0; j < num; j++)
                    {
                        if (IssTOP) break;
                        for (int i = 0; i < FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GoToScrewWorkPos();
                                FrmFixtureInfo.Instance.LoadFishBoneInfor[i].ScrewWorkUnscrew();
                            }
                        }

                        for (int i = 0; i < FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GoToScrewWorkPos();
                                FrmFixtureInfo.Instance.LoadFishBoneInfor[i].ScrewWorkTighten();
                            }
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            bool MotionDone = false;
                            bool MotionDone1 = false;
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                            if (MotionDone && MotionDone1)
                                break;
                        }
                    }
                }

                // 回到初始位置
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.SysIni.BlueTapLoadX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.SysIni.BlueTapLoadY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.SysIni.BlueTapLoadInitR, 1, true);

                this.Invoke(new Action(() =>
                {
                    btn.Enabled = true;
                    MessageBox.Show("done");
                }));
            });
        }

        /// <summary>
        /// 下料平台扫码验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button215_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

            var btn = (sender as Button);
            btn.Enabled = false;
            IssTOP = false;

            Task.Run(() =>
            {
                try
                {
                // 到初始位置
                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                if (FrmFixtureInfo.Instance.UnLoadFishBoneInfor?.Count > 0)
                {                 
                    StringBuilder sb = new StringBuilder();
                    int num = (int)numericUpDown6.Value;
                    for (int j = 0; j < num; j++)
                    {
                        if (IssTOP) break;
                        for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                if (!FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GoToScanBarcodePos()
                                    || !FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].ScanFishBoneBarcode())
                                    return;
                                sb.Append($"{j + 1},{ FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].FishBoneBarcode},\n");
                            }
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            bool MotionDone = false;
                            bool MotionDone1 = false;
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref MotionDone);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref MotionDone1);
                            if (MotionDone && MotionDone1)
                                break;
                        }
                    }
                    if (sb.Length > 0)
                    {
                        GlobalTool.RD_DataPath = @"d:\TestResult\" + GlobalTool.ProductName + "\\" + DateTime.Now.ToString("yyyyMMdd");
                        if (!Directory.Exists(GlobalTool.RD_DataPath)) Directory.CreateDirectory(GlobalTool.RD_DataPath);
                        using (StreamWriter sw = new StreamWriter(GlobalTool.RD_DataPath + "\\UnloadFinshBoneSN" + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss_fff") + ".csv"))
                        {
                            sw.Write(sb.ToString());
                        }
                    }
                }

                // 到初始位置
                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                }
                finally
                {
                    this.Invoke(new Action(() => { btn.Enabled = true; }));
                }
            });

        }

        /// <summary>
        /// 下料平台螺丝批验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button216_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;

            var btn = (sender as Button);
            btn.Enabled = false;
            IssTOP = false;

            Task.Run(() =>
            {
                try
                {
                // 到初始位置
                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                if (FrmFixtureInfo.Instance.UnLoadFishBoneInfor?.Count > 0)
                {
                    int num = (int)numericUpDown6.Value;
                    for (int j = 0; j < num; j++)
                    {
                        if (IssTOP) break;
                        for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GoToScrewWorkPos();
                                FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].ScrewWorkUnscrew();
                            }
                        }
                        for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GoToScrewWorkPos();
                                FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].ScrewWorkTighten();
                            }
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            bool MotionDone = false;
                            bool MotionDone1 = false;
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref MotionDone);
                            GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref MotionDone1);
                            if (MotionDone && MotionDone1)
                                break;
                        }
                    }

                }

                // 到初始位置
                WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.SysIni.UnLoadInitialX, 1, false);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.SysIni.UnLoadInitialY, 1, false);
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDone = false;
                    bool MotionDone1 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), ref MotionDone);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), ref MotionDone1);
                    if (MotionDone && MotionDone1)
                        break;
                }

                }
                finally
                {
                    this.Invoke(new Action(() => { btn.Enabled = true; }));
                }
            });
        }

        #region 焦点

        private bool _isActive = false;

        private void 手动操作_Activated(object sender, EventArgs e)
        {
            if (!_isActive)
            {
                label_LoadFixtureType.Text = GlobalTool.ProductIni.loadLoactionType.ToString();
                label_UnloadFixtureType.Text = GlobalTool.ProductIni.unLoadLoactionType.ToString();

                if (radioButtonOK.Checked) radioButtonOK.PerformClick();
                if (radioButtonNG.Checked) radioButtonNG.PerformClick();
            }
        }

        private void 手动操作_Deactivate(object sender, EventArgs e)
        {
            CancelManualScan();
            _isActive = false;
        }

        #endregion

        /// <summary>
        /// 下料OK
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void radioButtonOK_CheckedChanged(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
            {
                nud_UnLoadTypeNo.Maximum = 3;
                nud_UnLoadRow.Maximum = 2;
                nud_UnLoadCol.Maximum = 10;
            }
            else if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack)
            {
                nud_UnLoadTypeNo.Maximum = 4;
                nud_UnLoadRow.Maximum = 6;
                nud_UnLoadCol.Maximum = 6;
            }
        }

        /// <summary>
        /// 下料NG
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void radioButtonNG_CheckedChanged(object sender, EventArgs e)
        {
            InvalidateManualUnloadLocation();
            nud_UnLoadTypeNo.Maximum = 2;
            nud_UnLoadRow.Maximum = 6;
            nud_UnLoadCol.Maximum = 6;
        }

        #region 一键清料

        /// <summary>
        /// 一键清料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button217_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }

            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (FrmFixtureInfo.Instance.UnLoadWafflePack_NG.Count == 0)
            {
                MessageBox.Show(this, "NgBox isn't Checked, Please confirm!");
                return;
            }
            if (FrmFixtureInfo.Instance.UnLoadWafflePack_NG[0].FixtureEnableUse && !FrmFixtureInfo.Instance.UnLoadWafflePack_NG[1].FixtureEnableUse)
            {
                if (FrmFixtureInfo.Instance.UnLoadWafflePack_NG[0].fixtureDieInfors.Count(x => x.NeedTest) < 5)
                {
                    MessageBox.Show(this, "NgBox1 area isn't enough, Please confirm!");
                    return;
                }
            }
            if (!FrmFixtureInfo.Instance.UnLoadWafflePack_NG[0].FixtureEnableUse && FrmFixtureInfo.Instance.UnLoadWafflePack_NG[1].FixtureEnableUse)
            {
                if (FrmFixtureInfo.Instance.UnLoadWafflePack_NG[1].fixtureDieInfors.Count(x => x.NeedTest) < 5)
                {
                    MessageBox.Show(this, "NgBox2 area isn't enough, Please confirm!");
                    return;
                }
            }
            if (FrmFixtureInfo.Instance.UnLoadWafflePack_NG[0].FixtureEnableUse && FrmFixtureInfo.Instance.UnLoadWafflePack_NG[1].FixtureEnableUse)
            {
                if ((FrmFixtureInfo.Instance.UnLoadWafflePack_NG[1].fixtureDieInfors.Count(x => x.NeedTest)+ FrmFixtureInfo.Instance.UnLoadWafflePack_NG[0].fixtureDieInfors.Count(x => x.NeedTest)) < 5)
                {
                    MessageBox.Show(this, "NgBox area isn't enough, Please confirm!");
                    return;
                }
            }
            Button btn = sender as Button;
            btn.Enabled = false;
            GlobalTool.IsClearAllChips = true;

            try
            {
                // 下料吸嘴有料
                OpenNozzleVacuum(3);
                Thread.Sleep(1000);

                if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_C_Sensor))
                {
                    if (!Unload()) return;
                }

                #region 左载台有料

                // 到拍照位
                WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);

                // 拍照定位
                bool ret = WorkFlow.LeftLastLocation();
                if (!ret)
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.ActionTriggerPause("清料定位失败，保留当前物料并停止后续取放", "Clear-stage location failed; current material is retained");
                    return;
                }
                if (ret)
                {
                    // 移到送料位
                    WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);

                    GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去取料;
                    System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
                    task.IsBackground = true;
                    task.Start();
                    while (true)
                    {
                        System.Threading.Thread.Sleep(10);
                        Application.DoEvents();
                        if (task.ThreadState == System.Threading.ThreadState.Stopped)
                            break;
                    }

                    if (!Unload()) return;
                }

                #endregion

                // 中转吸嘴有料
                OpenNozzleVacuum(2);
                Thread.Sleep(1000);

                if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_B_Sensor))
                {
                    // 左载台到接料位置
                    WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);

                    // 中转吸嘴放料
                    GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
                    System.Threading.Thread task1 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                    task1.IsBackground = true;
                    task1.Start();
                    while (true)
                    {
                        System.Threading.Thread.Sleep(10);
                        Application.DoEvents();
                        if (task1.ThreadState == System.Threading.ThreadState.Stopped)
                            break;
                    }

                    // 到拍照位
                    WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);

                    // 拍照定位
                    bool ret1 = WorkFlow.LeftLastLocation();
                    if (!ret1)
                    {
                        GlobalTool.RunStatus = MachineRunStatu.Alarm;
                        WorkFlow.ActionTriggerPause("清料定位失败，保留当前物料并停止后续取放", "Clear-stage location failed; current material is retained");
                        return;
                    }
                    if (ret1)
                    {
                        // 移到送料位
                        WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);

                        GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去取料;
                        System.Threading.Thread task2 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
                        task2.IsBackground = true;
                        task2.Start();
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            Application.DoEvents();
                            if (task2.ThreadState == System.Threading.ThreadState.Stopped)
                                break;
                        }

                        Unload();
                    }
                }

                #region 右载台有料

                // 到拍照位
                WorkFlow.CarrierGoTestPos(DATAStation.RightStage);

                // 拍照定位
                ret = WorkFlow.RightLastLocation();
                if (!ret)
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.ActionTriggerPause("清料定位失败，保留当前物料并停止后续取放", "Clear-stage location failed; current material is retained");
                    return;
                }
                if (ret)
                {
                    // 移到送料位
                    WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.RightStage);

                    WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
                    GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去取料;
                    System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                    task.IsBackground = true;
                    task.Start();
                    while (true)
                    {
                        System.Threading.Thread.Sleep(10);
                        Application.DoEvents();
                        if (task.ThreadState == System.Threading.ThreadState.Stopped)
                            break;
                    }

                    // 中转吸嘴有料
                    if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_B_Sensor))
                    {
                        // 左载台到接料位置
                        WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);

                        // 中转吸嘴放料
                        GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
                        System.Threading.Thread task1 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                        task1.IsBackground = true;
                        task1.Start();
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            Application.DoEvents();
                            if (task1.ThreadState == System.Threading.ThreadState.Stopped)
                                break;
                        }

                        // 到拍照位
                        WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);

                        // 拍照定位
                        bool ret1 = WorkFlow.LeftLastLocation();
                        if (!ret1)
                        {
                            GlobalTool.RunStatus = MachineRunStatu.Alarm;
                            WorkFlow.ActionTriggerPause("清料定位失败，保留当前物料并停止后续取放", "Clear-stage location failed; current material is retained");
                            return;
                        }
                        if (ret1)
                        {
                            // 移到送料位
                            WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);

                            GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去取料;
                            System.Threading.Thread task2 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
                            task2.IsBackground = true;
                            task2.Start();
                            while (true)
                            {
                                System.Threading.Thread.Sleep(10);
                                Application.DoEvents();
                                if (task2.ThreadState == System.Threading.ThreadState.Stopped)
                                    break;
                            }

                            if (!Unload()) return;
                        }
                    }
                }

                #endregion

                // 上料吸嘴有料
                OpenNozzleVacuum(1);
                Thread.Sleep(1000);
                if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_A_Sensor))
                {
                    // 右载台到接料位
                    WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
                    GlobalTool.LoadRightGantryStatus = TransportStationStatus.半自动移动轴去放料;
                    System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
                    task.IsBackground = true;
                    task.Start();
                    while (true)
                    {
                        System.Threading.Thread.Sleep(10);
                        Application.DoEvents();
                        if (task.ThreadState == System.Threading.ThreadState.Stopped)
                            break;
                    }

                    #region 右载台有料

                    // 到拍照位
                    WorkFlow.CarrierGoTestPos(DATAStation.RightStage);

                    // 拍照定位
                    ret = WorkFlow.RightLastLocation();
                    if (!ret)
                    {
                        GlobalTool.RunStatus = MachineRunStatu.Alarm;
                        WorkFlow.ActionTriggerPause("清料定位失败，保留当前物料并停止后续取放", "Clear-stage location failed; current material is retained");
                        return;
                    }
                    if (ret)
                    {
                        // 移到送料位
                        WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.RightStage);

                        WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
                        GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去取料;
                        System.Threading.Thread task4 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                        task4.IsBackground = true;
                        task4.Start();
                        while (true)
                        {
                            System.Threading.Thread.Sleep(10);
                            Application.DoEvents();
                            if (task4.ThreadState == System.Threading.ThreadState.Stopped)
                                break;
                        }

                        // 中转吸嘴有料
                        if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_B_Sensor))
                        {
                            // 左载台到接料位置
                            WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);

                            // 中转吸嘴放料
                            GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
                            System.Threading.Thread task1 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                            task1.IsBackground = true;
                            task1.Start();
                            while (true)
                            {
                                System.Threading.Thread.Sleep(10);
                                Application.DoEvents();
                                if (task1.ThreadState == System.Threading.ThreadState.Stopped)
                                    break;
                            }

                            // 到拍照位
                            WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);

                            // 拍照定位
                            bool ret1 = WorkFlow.LeftLastLocation();
                            if (!ret1)
                            {
                                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                                WorkFlow.ActionTriggerPause("清料定位失败，保留当前物料并停止后续取放", "Clear-stage location failed; current material is retained");
                                return;
                            }
                            if (ret1)
                            {
                                // 移到送料位
                                WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);

                                GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去取料;
                                System.Threading.Thread task2 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
                                task2.IsBackground = true;
                                task2.Start();
                                while (true)
                                {
                                    System.Threading.Thread.Sleep(10);
                                    Application.DoEvents();
                                    if (task2.ThreadState == System.Threading.ThreadState.Stopped)
                                        break;
                                }

                                if (!Unload()) return;
                            }
                        }
                    }

                    #endregion

                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                GlobalTool.IsClearAllChips = false;
                btn.Enabled = true;
            }
            MessageBox.Show(this, "Already auto clear all chips, Please check by yourself again !", "Tips:");
        }

        private bool Unload()
        {
            try
            {
                if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_C_Sensor))
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.ActionTriggerPause("下料嘴仍持料，禁止继续清料", "Unload nozzle still holds material");
                    return false;
                }
                GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去放料;
                WorkFlow.UnLoadInfor.Clear();
                WorkFlow.UnLoadInfor.Enqueue(new cPartInformation());
                WorkFlow.UnLoadInfor.Peek().RightTestReslut = eTestReslut.Pass;
                WorkFlow.UnLoadInfor.Peek().LeftTestReslut = eTestReslut.Pass;
                WorkFlow.UnLoadInfor.Peek().TotalRank = "NG";
                WorkFlow.SaveEvent.Set();

                GlobalTool.ProductIni.fixtureUnLoadType = FixtureUnLoadType.Mixed_Placement;
                System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
                task.IsBackground = true;
                task.Start();
                DateTime start = DateTime.Now;
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    Application.DoEvents();
                    if (task.ThreadState == System.Threading.ThreadState.Stopped)
                        break;
                    if (DateTime.Now.Subtract(start).TotalSeconds > 60)
                    {
                        GlobalTool.RunStatus = MachineRunStatu.Alarm;
                        WorkFlow.ActionTriggerPause("清料放料流程超时，保留当前物料", "Clear-stage placement timed out");
                        return false;
                    }
                }
                if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_C_Sensor) || WorkFlow.UnLoadInfor.Count > 0)
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.ActionTriggerPause("清料放料结果无法确认，保留当前物料", "Clear-stage placement result is unconfirmed");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                WorkFlow.ActionTriggerPause("清料放料异常，保留当前物料", "Clear-stage placement failed");
                return false;
            }
        }
             
        /// <summary>
        /// 打开吸嘴真空：1-上料吸嘴，2-中转吸嘴，3-下料吸嘴
        /// </summary>
        /// <param name="nozzleType"></param>
        private void OpenNozzleVacuum(int nozzleType)
        {
            switch (nozzleType)
            {
                case 1:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                        Thread.Sleep(10);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, true);
                    }
                    break;
                case 2:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                        Thread.Sleep(10);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, true);
                    }
                    break;
                case 3:
                    {
                        GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);
                        Thread.Sleep(10);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, true);
                    }
                    break;
            }

            Thread.Sleep(50);
        }

        #endregion

        //private void button220_Click(object sender, EventArgs e)
        //{
            
        //   cLMTWebApi.GetPreTestPartInforsByFixtureIDAndLotNo(textBox35.Text,txt_MesLot.Text);
        //}

        //private void button221_Click(object sender, EventArgs e)
        //{
        //    //string file = "LMTSMSR.csv";
        //    //if (file != string.Empty)
        //    //{
        //    //    List<double> wl = new List<double>();
        //    //    List<double> iop1 = new List<double>();
        //    //    List<double> iop2 = new List<double>();
        //    //    List<double> iop3 = new List<double>();
        //    //    using (StreamReader sr = new StreamReader(file))
        //    //    {
        //    //        sr.ReadLine();
        //    //        while (!sr.EndOfStream)
        //    //        {
        //    //            string msg = sr.ReadLine();
        //    //            wl.Add(Convert.ToDouble(msg.Split(',')[0]));
        //    //            iop1.Add(Convert.ToDouble(msg.Split(',')[1]));
        //    //            iop2.Add(Convert.ToDouble(msg.Split(',')[2]));
        //    //            iop3.Add(Convert.ToDouble(msg.Split(',')[3]));
        //    //        }
        //    //    }

        //    //    double sidemode=-9999;
        //    //    double wL__64PeakMode = -9999;
        //    //    double wL__64Sidemode = -9999;
        //    //    float sidemode__32dBm = -9999;
        //    //    float peak__32dBm = -9999;

        //    //    GlobalTool.CalSMSR_LMT(wl.ToArray(), iop1.ToArray(),  ref wL__64PeakMode, ref peak__32dBm, ref wL__64Sidemode, ref sidemode__32dBm, ref sidemode);



        //    //    GlobalTool.CalSMSR_LMT(wl.ToArray(), iop2.ToArray(), ref wL__64PeakMode, ref peak__32dBm, ref wL__64Sidemode, ref sidemode__32dBm, ref sidemode);


        //    //    GlobalTool.CalSMSR_LMT(wl.ToArray(), iop3.ToArray(), ref wL__64PeakMode, ref peak__32dBm, ref wL__64Sidemode, ref sidemode__32dBm, ref sidemode);

        //    //}


        //    //string Cmd = "SELECT SERIALNUMBER,PARTNUMBER,ASSEMBLYLOT,OPERATIONNAME,STARTTIME, TESTSTATION,UNLOADFIXTURESN, UNLOADSLOT, [Field] FROM TDSDATA.TESTDATA_1310_V WHERE SERIALNUMBER = '[SN]'AND OPERATIONNAME = '[OPERATIONNAME]' ORDER BY STARTTIME DESC FETCH FIRST ROW ONLY";
        //    //string NewCmd = Cmd.Replace("[SN]", txt_OCR.Text).Replace("[Field]", txt_Field.Text).Replace("[OPERATIONNAME]", textBox37.Text);
        //    //GlobalTool.LogView.LogInfor($"Q Cmd={NewCmd}", $"Q Cmd={NewCmd}", Color.Black);
        //    string OPERATIONNAME1Value = "9999";
        //    cLMTWebApi.GetTargetValue(txt_OCR.Text, textBox37.Text, txt_Field.Text,ref OPERATIONNAME1Value);

        //    MessageBox.Show(OPERATIONNAME1Value);
        //}

        private void pb_LS_DivUp_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeLAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeLAvoidCouplingX_L) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }
                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeL_X) != WorkFlow.SMCAxisState.Plimit)
                {
                    MyMessageBox.Show("发散角-X轴不在安全位置！"); return;
                }
                double step = Convert.ToDouble(-1 * Dis(groupBox12));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeL_Y), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        private void pb_LS_DivDn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeLAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeLAvoidCouplingX_L) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }
                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeL_X) != WorkFlow.SMCAxisState.Plimit)
                {
                    MyMessageBox.Show("发散角-X轴不在安全位置！"); return;
                }
                double step = Convert.ToDouble(1 * Dis(groupBox12));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeL_Y), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        private void pb_LS_DivLeft_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeLAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }

                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeL_Y) != WorkFlow.SMCAxisState.NLimit)
                {
                    MyMessageBox.Show("发散角-Y轴不在安全位置！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeLAvoidCouplingX_L) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }

                double step = Convert.ToDouble(1 * Dis(groupBox12));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeL_X), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        private void pb_LS_DivRight_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GlobalTool.SysIni.IsDivergeLAxisEnable)
                {
                    MyMessageBox.Show("功能未启用！"); return;
                }
                double curPos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref curPos);
                if (Math.Abs(curPos - GlobalTool.SysIni.DivergeLAvoidCouplingX_L) > 1)
                {
                    GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check！", Color.Red);
                    MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                }

                if (WorkFlow.CheckSafeDiverge(AxisNameType.DivergeL_Y) != WorkFlow.SMCAxisState.NLimit)
                {
                    MyMessageBox.Show("发散角-Y轴不在安全位置！"); return;
                }
                double step = Convert.ToDouble(-1 * Dis(groupBox12));//移动步数
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.DivergeL_X), step);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        private void rb_LS_DivFFV_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsLeftMatSwitchEnable)
            {
                GlobalTool.SendMatSwitchCommand(DATAStation.LeftStage, eMatrixTestType.FFV, GlobalTool.CurrentTestPlanParameter);
                return;
            }
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.前光Pd通道_LS, false);
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.FFHPd通道_LS, false);
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.FFVPd通道_LS, true);
        }

        private void rb_LS_DivFFH_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsLeftMatSwitchEnable)
            {
                GlobalTool.SendMatSwitchCommand(DATAStation.LeftStage, eMatrixTestType.FFH, GlobalTool.CurrentTestPlanParameter);
                return;
            }
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.前光Pd通道_LS, false);
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.FFHPd通道_LS, true);
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.FFVPd通道_LS, false);
        }

        private void rb_LS_DivFrontPD_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsLeftMatSwitchEnable)
            {
                GlobalTool.SendMatSwitchCommand(DATAStation.LeftStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                return;
            }
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.前光Pd通道_LS, true);
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.FFHPd通道_LS, false);
            GlobalTool.EnableSwitchBox_LS(GlobalTool.EquipSetting.FFVPd通道_LS, false);
        }

        private void btn_LS_Test_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeL())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            WorkFlow.CupplingAxisMoveFFH_LS();

            btn_LS_Test.Enabled = false;

            Task.Run(() =>
            {
                try
                {
                    WorkFlow.StartDivergeRSweep_Ex(DATAStation.LeftStage, RotationType.A, "", Ith, LeftCurrentlst, LeftPowerlst);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
                finally
                {
                    this.Invoke(new Action(() => { btn_LS_Test.Enabled = true; }));
                }
            });
        }

        private void btn_LS_Stop_Click(object sender, EventArgs e)
        {
            WorkFlow.IsDivergeStop_LS = true;
        }

        private void btn_LS_AvoidPos_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (!WorkFlow.CheckSafeDivergeL())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            var btn = sender as Button;
            btn.Enabled = false;
            if (MyMessageBox.Show("请确认位置是否安全？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                WorkFlow.CupplingAxisMoveFFH_LS();
            }
            btn.Enabled = true;
        }

        private void btn_LS_SafePos_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            var btn = sender as Button;
            btn.Enabled = false;
            try
            {
                if (MyMessageBox.Show("发散角轴是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    WorkFlow.CupplingAxisMoveFFH_LS();
                    double curPos = 0;
                    GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref curPos);
                    if (Math.Abs(curPos - GlobalTool.SysIni.DivergeLAvoidCouplingX_L) > 1)
                    {
                        GlobalTool.LogView.LogInfor("耦合轴X 避位异常，请检查！", "Abnormal avoidance of coupling axis X, please check!", Color.Red);
                        MyMessageBox.Show("耦合轴X 避位异常，请检查！");
                        return;
                    }

                    if (!WorkFlow.DivergeLMoveSafe(false))
                    {
                        MyMessageBox.Show("发散角轴避位失效，请检查！");
                        return;
                    }
                    MyMessageBox.Show("发散角轴避位完成！");
                }
            }
            catch (Exception ex)
            {
            }
            finally { btn.Enabled = true; }

        }

        private void button_LoadLaserHight_L_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value;
            WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value;
            WorkFlow.CurrentLoadNo = (int)nud_FixtureNo.Value;
            if (WorkFlow.CurrentLoadNo > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].MoveLaserToLeft();
        }

        private void button_LoadLaserHight_R_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value;
            WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value;
            WorkFlow.CurrentLoadNo = (int)nud_FixtureNo.Value;
            if (WorkFlow.CurrentLoadNo > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].MoveLaserToRight();
        }

        private void button_UnLoadLaserHight_L_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            if (VehicleIndex > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].MoveLaserToLeft();
        }

        private void button_UnLoadLaserHight_R_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            if (VehicleIndex > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].MoveLaserToRight();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!GlobalTool.SysIni.CleanScrapEnable)
                return;

            Button btn = (Button)sender;
            if (GlobalTool.EQGoToSafePostion() == false) return;
            Task.Run(() =>
            {
                btn.Invoke(new Action(() => { btn.Enabled = false; }));
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.CleanScrapLoadXPos);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CleanScrapLoadZPos);
                btn.Invoke(new Action(() => { btn.Enabled = true; }));
            });


        }

        private void button_ExecuteUnLoadLaser_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            int VehicleIndex = (int)nud_UnLoadTypeNo.Value;
            if (VehicleIndex > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].ExecuteLaser(UcFinshBone.eMeasFishBoneHeightType.Idle);
            double L = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].FishBoneHeight_L;
            double R = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[VehicleIndex - 1].FishBoneHeight_R;

            MessageBox.Show($"L:{L}  R:{R}");
        }

        private void button_ExecuteLoadLaser_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //if (!GlobalTool.LoadScrewHandlerUp()) return;
            WorkFlow.CurrentLoadRowIndex = (int)nud_FixtureRow.Value;
            WorkFlow.CurrentLoadColIndex = (int)nud_FixtureCol.Value;
            WorkFlow.CurrentLoadNo = (int)nud_FixtureNo.Value;
            if (WorkFlow.CurrentLoadNo > 4)
            {
                (sender as Control).Enabled = true;
                MyMessageBox.Show("输入错误");
                return;
            }
            FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].ExecuteLaser(UcFinshBone.eMeasFishBoneHeightType.Idle);
            double L = FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].FishBoneHeight_L;
            double R = FrmFixtureInfo.Instance.LoadFishBoneInfor[WorkFlow.CurrentLoadNo - 1].FishBoneHeight_R;

            MessageBox.Show($"L:{L}  R:{R}");
        }

        private void nud_FixtureRow_ValueChanged_1(object sender, EventArgs e)
        {
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
            {
                nud_FixtureCol.Maximum = nud_FixtureRow.Value * GlobalTool.LoadFishBoneParam.FixtureSlotCount;
                nud_FixtureCol.Minimum = 1 + (nud_FixtureRow.Value - 1) * GlobalTool.LoadFishBoneParam.FixtureSlotCount;
            }
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)//add_by_yxg_20250611
            {
                nud_FixtureCol.Maximum = GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Load[0].ColMaxCount;
                nud_FixtureCol.Minimum = 1 ;
            }
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在运动！");
                return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            if (MyMessageBox.Show("是否需要回安全位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (GlobalTool.EQGoToSafePostion() == false) return;
            }
            GlobalTool.HardWareCount.LeftRotationCurrentCount++;
            WorkFlow.PinGoSafekPos(DATAStation.LeftStage);
            WorkFlow.CarrierGoWorkPos(DATAStation.LeftStage);
            btn.Enabled = true;
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            button18.Enabled = checkBox6.Checked;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            button18.Enabled = false;
            if (!GlobalTool.GetEQAxisSafe()) return;
            bool IsOnlyTestMpdVoltage = checkBox6.Checked;
            double AdcTime = (double)numericUpDown16.Value;
            IsStartRecordTempture = false;
            IsStartRecordVolt = false;
            Task SmeiAuto = new Task(new Action(() => {
                if (IsOnlyTestMpdVoltage == true)
                {
                    GlobalTool.RightSMU.MeasureVolt("Dev7", "0", 0.01, 3, 100, 6);
                    GlobalTool.RightSMU.SetOutputStatus("Dev7", 0);
                    StartTecAutoRunWatch();
                }
                GlobalTool.LoadRightGantryStatus = TransportStationStatus.半自动移动轴去放料;
                WorkFlow.LoadRightGantryRun();
                IsStartRecordTempture = true;
                WorkFlow.RightCameraZMoveToWorkPos();
                WorkFlow.CarrierGoTestPos(DATAStation.RightStage);
                WorkFlow.WaitRightCameraZDone();
                bool retLocate = WorkFlow.RightLastLocation();

                if (retLocate == false || GlobalTool.RunStatus == MachineRunStatu.Alarm)
                {
                    button18.Enabled = true; return;
                }
                if (IssTOP == true)
                {
                    button18.Enabled = true;
                    AbortTecAutoRunWatch();
                    return;
                }
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDown1 = false;
                    bool MotionDown2 = false;
                    bool MotionDown3 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), ref MotionDown1);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), ref MotionDown2);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_θ1), ref MotionDown3);
                    if (MotionDown1 && MotionDown2 && MotionDown3)
                        break;
                }
                WorkFlow.PinGoWorkPos(DATAStation.RightStage, RotationType.A);
                GlobalTool.RightSMU.SetOutputStatus("Dev7", 1);
                GlobalTool.RightSMU.StartLd("Dev7", "", 0.1, 3);
                IsStartRecordVolt = true;
                Thread.Sleep(Convert.ToInt32(AdcTime * 1000));
                IsStartRecordTempture = false;
                IsStartRecordVolt = false;
                GlobalTool.RightSMU.EndLd("Dev7");
                AbortTecAutoRunWatch();
                WorkFlow.PinGoSafekPos(DATAStation.RightStage);
                WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.RightStage);
                if (!GlobalTool.GetEQAxisSafe()) return;
                GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去取料;
                System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                task.IsBackground = true;
                task.Start();
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    Application.DoEvents();
                    if (task.ThreadState == System.Threading.ThreadState.Stopped)
                        break;
                }
                IsStartRecordTempture_L = false;
                IsStartRecordVolt_L = false;
                GlobalTool.RightSMU.MeasureVolt("Dev8", "0", 0.01, 3, 100, 6);
                GlobalTool.RightSMU.SetOutputStatus("Dev8", 0);
                StartTecAutoRunWatch_L();
                if (GlobalTool.EQGoToSafePostion() == false)
                { AbortTecAutoRunWatch_L(); return; }
                WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
                WorkFlow.IsMidCameraAdjusted = false;
                WorkFlow.MidTransportRun();
                IsStartRecordTempture_L = true;
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.CarryX2SafePostition);
                WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);
                WorkFlow.LeftCameraZMoveToWorkPos();
                WorkFlow.WaitLeftCameraZDone();
                retLocate = WorkFlow.LeftLastLocation();
                if (retLocate == false || GlobalTool.RunStatus == MachineRunStatu.Alarm)
                { button18.Enabled = true; return; }
                if (IssTOP == true)
                {
                    button18.Enabled = true;
                    AbortTecAutoRunWatch_L();
                    return;
                }

                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    bool MotionDown1 = false;
                    bool MotionDown2 = false;
                    bool MotionDown3 = false;
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), ref MotionDown1);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), ref MotionDown2);
                    GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_θ1), ref MotionDown3);
                    if (MotionDown1 && MotionDown2 && MotionDown3)
                        break;
                }
                WorkFlow.PinGoWorkPos(DATAStation.LeftStage, RotationType.A);
                GlobalTool.LeftSMU.SetOutputStatus("Dev8", 1);

                if (IsOnlyTestMpdVoltage == true)
                {
                    GlobalTool.LeftSMU.StartLd("Dev8", "", 0.1, 3);
                    IsStartRecordVolt_L = true;
                    Thread.Sleep(Convert.ToInt32(AdcTime * 1000));
                    IsStartRecordTempture_L = false;
                    IsStartRecordVolt_L = false;
                    GlobalTool.LeftSMU.EndLd("Dev8");
                    AbortTecAutoRunWatch_L();
                }
                WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);

                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
                if (!GlobalTool.GetEQAxisSafe()) return;
                GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动轴去取料;
                task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LeftTransportGantryRun));
                task.IsBackground = true;
                task.Start();
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    Application.DoEvents();
                    if (task.ThreadState == System.Threading.ThreadState.Stopped)
                        break;
                }
                button18.Enabled = true;
            }));
            SmeiAuto.Start();
         
        }

        private void btn_Left_NozzleToPutXPos_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;

            if (GlobalTool.SysIni.IsDownCameraByPass)//移动下相机补偿
            {
                //x
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), -GlobalTool.DownCameraInformation.OffSetX);
                //y
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.DownCameraInformation.OffSetY);
            }

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), WorkFlow. GetUnLoadNoolzeXOffset() + GlobalTool.SysIni.ToolCPlaceOffset + GlobalTool.ProductIni.ToolCPlaceOffset, 1, false);


        }

        private void btn_Left_NozzleToPutZPos_Click(object sender, EventArgs e)
        {

            try
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), WorkFlow.UnLoadStageH - GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), WorkFlow.UnLoadStageH, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed);
            }
            catch (Exception)
            {

            }



        }

        private void btn_DoorLock_Click(object sender, EventArgs e)
        {
            GlobalTool.LogView.LogInfor($"{(sender as Button).Text} Click.", $"{(sender as Button).Text} Click.", Color.Black);
            if (!GlobalTool.EquipSetting.IsCheckDoorAlarm)
            {
                MessageBox.Show("Please enable the door monitoring function first.");
                return;
            }

            GlobalTool.SetDoorStatus(true);
            GlobalTool.LogView.LogInfor("Lock the door!", "Lock the door!", System.Drawing.Color.Black);

        }

        private void btn_DoorUnloack_Click(object sender, EventArgs e)
        {
            GlobalTool.LogView.LogInfor($"{(sender as Button).Text} Click.", $"{(sender as Button).Text} Click.", Color.Black);

            if (cFrameWork.UserInforData.power != "Administrators")
            {
                MyMessageBox.Show("该用户无权限");
                return;
            }
            if (!GlobalTool.EquipSetting.IsCheckDoorAlarm)
            {
                MessageBox.Show("Please enable the door monitoring function first.");
                return;
            }
            GlobalTool.SetDoorStatus(false);

            GlobalTool.LogView.LogInfor("Unlock the door!", "Unlock the door!", System.Drawing.Color.Black);
        }

        private void button210_Click(object sender, EventArgs e)
        {

        }
    }
}
