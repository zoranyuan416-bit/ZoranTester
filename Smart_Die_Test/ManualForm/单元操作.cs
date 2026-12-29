using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Smart_Die_Test.Hardware.Composition;

namespace Smart_Die_Test
{
    public partial class 单元操作 : Form
    {
        public 单元操作()
        {
            InitializeComponent();
            comboBox1.SelectedIndexChanged += UnitUnloadSelectionChanged;
            FormClosing += (sender, args) => InvalidateCurrentUnitUnload();
        }
        private static 单元操作 _instance;
        public static 单元操作 Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new 单元操作();
                return _instance;
            }
        }

        public static event OnSheetCountChange SheetChange;

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 前定位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在复位！");
                return;
            }

            Button btn = sender as Button;
            btn.Enabled = false;

            WorkFlow.CarrierGoTestPos(DATAStation.RightStage);
            WorkFlow.RightCameraZMoveToWorkPos();
            WorkFlow.WaitRightCameraZDone();
            WorkFlow.RightLastLocation();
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
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }
            try
            {
                WorkFlow.CupplingAxisMoveWatch(DATAStation.RightStage);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            Button btn = sender as Button;
            btn.Enabled = false;

            double Pos = 0;
            bool MotionDone = false;
            while (true)
            {
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref MotionDone);
                if (MotionDone)
                    break;
            }
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref Pos);
            if (Math.Abs(Pos - GlobalTool.SysIni.RightPinZSafePostition) < 0.01 && GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == false)
            {
                WorkFlow.PinGoWorkPos(DATAStation.RightStage, RotationType.A);
            }
            else
            {
                if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
                {
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), GlobalTool.SysIni.RightPinZSafePostition, 1, true);
                }
            }
            btn.Enabled = true;
        }


        List<double> LeftPowerlst = new List<double>();
        List<double> LeftCurrentlst = new List<double>();
        List<double> RightPowerlst = new List<double>();
        List<double> RightCurrentlst = new List<double>();
        private void button7_Click(object sender, EventArgs e)
        {
            if (GlobalTool.ProductIni == null)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }

            Button btn = sender as Button;
            btn.Enabled = false;

            GlobalTool.RD_DataPath = @"d:\生产数据\" + GlobalTool.ProductName + "\\" + DateTime.Now.ToString("yyyyMMdd");

            WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.LIV);

            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "SN", "");
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            WorkFlow.RightATestInfor.Enqueue(new cPartInformation());
            RotationType tmp = RotationType.A;
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Station", "RightStageA");
            GlobalTool.UpdateReslutToView(DATAStation.RightStage, "温度", GlobalTool.TcmTempture[WorkStation.RightStageA].ToString());

            string JudgPlan = "";
            if (GlobalTool.EquipSetting.IsRDTestMode)
            {
                var SNNo = DateTime.Now.ToString("HHmmss");
                GlobalTool.TestQueueExe(DateTime.Now, 0, SNNo, DATAStation.RightStage, tmp);
                GlobalTool.UpdateReslutToView(DATAStation.RightStage, "EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                GlobalTool.SaveSummaryData(DATAStation.RightStage, 0, tmp, GlobalTool.JudgReslt(DATAStation.RightStage, ref JudgPlan));
                return;
            }

            double Ith = WorkFlow.ExeLIVTest(DATAStation.RightStage, "", tmp, ref RightPowerlst, ref RightCurrentlst);
          
                WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.OSA);

                GlobalTool.ExeSpectrumTest(DATAStation.RightStage, tmp == RotationType.A ? WorkStation.RightStageA : WorkStation.RightStageB, "", Ith, RightCurrentlst, RightPowerlst);

                // 发散角
                // if (Wst == DATAStation.RightStage)  // zxf 20241211
                {
                    var CurListTemp = RightCurrentlst.ToList();
                    var PowerlstTemp = RightPowerlst.ToList();
                    WorkFlow.StartDivergeRSweep_Ex(DATAStation.RightStage, tmp, "", Ith, CurListTemp, PowerlstTemp);
                }
            try
            {  cPartInformation tt = WorkFlow.RightATestInfor.Peek();
                GlobalTool.CalVector(ref tt);
                List<int> vectors = new List<int>();
                vectors.Add(tt.VectorValue1);
                vectors.Add(tt.VectorValue2);
                vectors.Add(tt.VectorValue3);
                vectors.Add(tt.VectorValue4);
                for (int n = 0; n < vectors.Count(); n++)
                {
                    GlobalTool.UpdateReslutToView(DATAStation.RightStage, "Vector" + (n + 1).ToString(), vectors[n].ToString());
                }
            }
            catch(Exception exp)
            { }
            GlobalTool.RunStatus = MachineRunStatu.Stop;
            GlobalTool.SaveSummaryData(DATAStation.RightStage, 0, tmp, GlobalTool.JudgReslt(DATAStation.RightStage, ref JudgPlan));

            btn.Enabled = true;
        }

        /// <summary>
        /// 前定位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button13_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("左探针轴不在安全位置，请确认后在复位！");
                return;
            }
            Button btn = sender as Button;
            btn.Enabled = false;
            WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);
            WorkFlow.LeftCameraZMoveToWorkPos();
            WorkFlow.WaitLeftCameraZDone();
            WorkFlow.LeftLastLocation();
            btn.Enabled = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            Button btn = sender as Button;
            btn.Enabled = false;
            double Pos = 0;
            bool MotionDone = false;
            while (true)
            {
                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref MotionDone);
                if (MotionDone)
                    break;
            }
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref Pos);
            if (Math.Abs(Pos - GlobalTool.SysIni.LeftPinZSafePostition) < 0.01 && GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == false)
            {
                WorkFlow.PinGoWorkPos(DATAStation.LeftStage, RotationType.A);
            }
            else
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), GlobalTool.SysIni.LeftPinZSafePostition, 1, true);
            }
            btn.Enabled = true;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (!WorkFlow.CheckSafeDivergeR())
            {
                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
            }

            Button btn = sender as Button;
            btn.Enabled = false;

            GlobalTool.RD_DataPath = @"d:\Product\" + GlobalTool.ProductName + "\\" + DateTime.Now.ToString("yyyyMMdd");

            WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.LIV);

            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "SN", "");
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "StartTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            RotationType tmp = RotationType.A;
            WorkFlow.LeftATestInfor.Clear();
            WorkFlow.LeftATestInfor.Enqueue(new cPartInformation());
            tmp = RotationType.A;
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Station", "LeftStageA");
            GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Tec", GlobalTool.TcmTempture[WorkStation.LeftStageA].ToString());

            string JudgPlan = "";
            if (GlobalTool.EquipSetting.IsRDTestMode)
            {
                var SNNo = DateTime.Now.ToString("HHmmss");
                GlobalTool.TestQueueExe(DateTime.Now, 0, SNNo, DATAStation.LeftStage, tmp);
                GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                GlobalTool.SaveSummaryData(DATAStation.LeftStage, 0, tmp, GlobalTool.JudgReslt(DATAStation.LeftStage, ref JudgPlan));
                return;
            }

            double Ith = WorkFlow.ExeLIVTest(DATAStation.LeftStage, "", tmp, ref LeftPowerlst, ref LeftCurrentlst);
            WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.OSA);
            GlobalTool.ExeSpectrumTest(DATAStation.LeftStage, tmp == RotationType.A ? WorkStation.LeftStageB : WorkStation.LeftStageB, "", Ith, LeftCurrentlst, LeftPowerlst);

            var CurListTemp = LeftCurrentlst.ToList();
            var PowerlstTemp = LeftPowerlst.ToList();
            WorkFlow.StartDivergeRSweep_Ex(DATAStation.LeftStage, tmp, "", Ith, CurListTemp, PowerlstTemp);

            try
            {
                cPartInformation tt = WorkFlow.LeftATestInfor.Peek();
                GlobalTool.CalVector(ref tt);
                GlobalTool.CalVector(ref tt);
                List<int> vectors = new List<int>();
                vectors.Add(tt.VectorValue1_L);
                vectors.Add(tt.VectorValue2_L);
                vectors.Add(tt.VectorValue3_L);
                vectors.Add(tt.VectorValue4_L);
                for (int n = 0; n < vectors.Count(); n++)
                {
                    GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "Vector" + (n + 1).ToString(), vectors.ToString());
                }
            }
            catch (Exception exp)
            { }

            GlobalTool.RunStatus = MachineRunStatu.Stop;
            GlobalTool.SaveSummaryData(DATAStation.LeftStage, 0, tmp, GlobalTool.JudgReslt(DATAStation.LeftStage, ref JudgPlan));
            btn.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            (sender as Control).Enabled = false;
            if (!GlobalTool.GetEQAxisSafe()) return;
             if (GlobalTool.EQGoToSafePostion() == false) return;
            GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去取料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
            if (MyMessageBox.Show("是否继续？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                WorkFlow.IsMidCameraAdjusted = false;
                GlobalTool.MidGantryStatus = TransportStationStatus.移动轴去放料;
                System.Threading.Thread task1 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
                task1.IsBackground = true;
                task1.Start();
                while (true)
                {
                    Application.DoEvents();
                    if (task1.ThreadState == System.Threading.ThreadState.Stopped)
                        break;
                }
            }
            (sender as Control).Enabled = true;

        }

        private long unitSelectionRevision = 1;
        private UnloadControlLease unitUnloadLease;
        private bool unitUnloadInProgress;

        private void UnitUnloadSelectionChanged(object sender, EventArgs e)
        {
            InvalidateCurrentUnitUnload();
        }

        private void InvalidateCurrentUnitUnload()
        {
            long revision = ++unitSelectionRevision;
            var lease = unitUnloadLease;
            if (lease != null && !WorkFlow.InvalidateUnitUnloadSelection(lease, revision))
                lease.RequestStop();
        }

        private UnitUnloadTarget GetUnitUnloadSelection()
        {
            string bin = comboBox1.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(bin) || bin == "NG" ||
                GlobalTool.StotageName.Count(name => name == bin) != 1) return null;

            // 旧界面用同一个所选 Bin 作为上下 Rank；只在它唯一对应一个配置 Rank 时转换，不改实物测试记录。
            var ranks = GlobalTool.SheetAreaCollectIni?.LstRankBinBingInfor
                .Where(row => row != null && row.BinCode == bin).Take(2).ToArray();
            if (ranks == null || ranks.Length != 1 || string.IsNullOrWhiteSpace(ranks[0]._RankName)) return null;
            string rank = ranks[0]._RankName;
            return new UnitUnloadTarget(bin, rank, rank, -1, -1, -1, -1, unitSelectionRevision, true);
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            if (unitUnloadInProgress) return;
            if (!GlobalTool.IsLoadProductConfig)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            var requested = GetUnitUnloadSelection();
            if (requested == null || GlobalTool.ProductIni.unLoadLoactionType != UnLoadLoactionType.Waffle_Pack)
            {
                MyMessageBox.Show("单元下料未执行：所选等级没有唯一的 GLPAK 目标，禁止取料或改写记录。");
                return;
            }
            unitUnloadInProgress = true;
            var button = (Control)sender;
            button.Enabled = false;
            UnloadControlLease lease = null;
            string message = null;
            bool completed = false;
            using (var stop = new CancellationTokenSource())
            {
                try
                {
                    var expected = WorkFlow.GetManualClearCandidate();
                    bool acquired = expected == null
                        ? WorkFlow.TryBindManualClearCandidate(requested, out expected, out lease, out message)
                        : WorkFlow.TryAcquireUnitUnload(expected, requested, out lease, out message);
                    unitUnloadLease = lease;
                    if (!acquired) return;
                    if (expected == null || lease == null || lease.ReservationId == Guid.Empty ||
                        !lease.Matches(expected, expected.Index, expected.SN, expected.SlotNo) ||
                        string.IsNullOrWhiteSpace(lease.PartKey) || requested.SelectionRevision != unitSelectionRevision ||
                        lease.UnitTarget == null || !lease.UnitTarget.MatchesRequest(requested))
                    {
                        InvalidateCurrentUnitUnload();
                        message = "本次物料、槽位或等级选择已失效。";
                        return;
                    }
                    stop.CancelAfter(TimeSpan.FromSeconds(60));
                    message = await 手动操作.ExecuteManualClearAsync(lease, expected, stop.Token);
                    completed = message == null && !stop.IsCancellationRequested && !lease.StopRequested && requested.SelectionRevision == unitSelectionRevision;
                    if (!completed && message == null) message = "操作已取消或等级选择已改变。";
                }
                catch (Exception ex) { message = ex.Message; }
                finally
                {
                    bool released = lease == null || WorkFlow.TryReleaseManualClear(lease);
                    if (released) unitUnloadLease = null;
                    unitUnloadInProgress = !released;
                    if (!IsDisposed)
                    {
                        button.Enabled = released;
                        if (!released) message = "下料所有权未安全解除，禁止重取。" + message;
                        MyMessageBox.Show(completed && released ? "本次单元下料已确认。" : "单元下料未完成，请保留物料并核对。" + message);
                    }
                }
            }
        }

        /// <summary>
        /// 上料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            (sender as Control).Enabled = false;
            try
            {
                WorkFlow.IsMaunalLoadViewInspection = true;
                WorkFlow.IsNeedClear = false;
                WorkFlow.IsMaunalOperation = true;
                WorkFlow.FinalPick = 0;
            if (!GlobalTool.GetEQAxisSafe()) return;
             if (GlobalTool.EQGoToSafePostion() == false) return;
            //GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);
            DateTime StartTime = DateTime.Now;
            //while (true)
            //{
            //    if (DateTime.Now.Subtract(StartTime).TotalSeconds > GlobalTool.SysIni.CylineAlarmTime)
            //    {
            //        GlobalTool.RunStatus = MachineRunStatu.Alarm;
            //        GlobalTool.LogView.LogInfor("蓝膜顶针气缸运动逾时，请检查！", "The blue film top needle cylinder has exceeded the time limit for movement, please check," ,System.Drawing.Color.Red);


            //        return;
            //    }
            //    Application.DoEvents();
            //    if (GlobalTool.ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down))
            //        break;
            //}
            WorkFlow.CurrentLoadRowIndex = (int)numericUpDown1.Value;
            WorkFlow.CurrentLoadColIndex = (int)numericUpDown2.Value;
            WorkFlow.CurrentLoadNo = (int)numericUpDown3.Value;           
            switch (GlobalTool.ProductIni.LoadProductType)
            {
                case LoadLoactionType.Fishbone:
                    {
                        if (WorkFlow.CurrentLoadColIndex > GlobalTool.LoadFishBoneParam.FixtureSlotCount)
                        {
                            (sender as Control).Enabled = true;
                            MyMessageBox.Show("输入错误");
                            return;
                        }
                        if (WorkFlow.CurrentLoadRowIndex > 4)
                        {
                            (sender as Control).Enabled = true;
                            MyMessageBox.Show("输入错误");
                            return;
                        }

                        break;
                    }
                case LoadLoactionType.Waffle_Pack:
                    {
                        if (WorkFlow.CurrentLoadColIndex == GlobalTool.ProductIni.GelPakColCount || WorkFlow.CurrentLoadRowIndex == GlobalTool.ProductIni.GelPakRowCount || WorkFlow.CurrentLoadNo > 4)
                        {
                            (sender as Control).Enabled = true;
                            MyMessageBox.Show("输入错误");
                            return;
                        }
                        break;
                    }
            }
             if (GlobalTool.EQGoToSafePostion() == false) return;

            try
            {
                System.Diagnostics.Stopwatch wt = new System.Diagnostics.Stopwatch();
                wt.Restart();
                if (!WorkFlow.SetLoadCamera())
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.ActionTriggerPause("上料相机光源未就绪，禁止手动拍照", "Load camera light is not ready");
                    return;
                }
                GlobalTool.LoadCameraStatus = LoadStationStatus.Ilde;
                StartTime = DateTime.Now;

                GlobalTool.LoadCameraInformation.IsRecvieData = false;
                bool IsSafe = true;
                if (WorkFlow.MoveLoadMatrixByFiture(ref IsSafe) == false)
                {
                    GlobalTool.LoadRightGantryStatus = TransportStationStatus.移动到等待位置;
                    return;
                }
                GlobalTool.LoadCameraInformation.IsRecvieData = false;
                GlobalTool.LoadCameraInformation.IsRecvieData = false;
                GlobalTool.LoadCameraInformation.IsVisionReslut = false;
                try
                {
                    GlobalTool.LoadInspect();
                }
                catch
                {
                    GlobalTool.RunStatus = MachineRunStatu.Alarm;
                    WorkFlow.ActionTriggerPause("上料相机触发异常，禁止继续动作", "Load camera trigger failed");
                    return;
                }
                StartTime = DateTime.Now;
                while (true)
                {
                    if (DateTime.Now.Subtract(StartTime).TotalSeconds > 30)
                    {

                        GlobalTool.LogView.LogInfor("相机定位反馈超时！", "Camera positioning feedback timeout！", System.Drawing.Color.Red);
                        GlobalTool.RunStatus = MachineRunStatu.Alarm;
                        WorkFlow.ActionTriggerPause("上料相机反馈超时，禁止继续动作", "Load camera timeout");
                        return;
                    }
                    if (GlobalTool.LoadCameraInformation.IsRecvieData == true)
                        break;
                }
                bool PresuionVisionIsOk = false;
                if (GlobalTool.LoadCameraInformation.IsVisionReslut == true)
                {
                    PresuionVisionIsOk = true;
                    GlobalTool.LoadCameraInformation.IsVisionReslut = false;
                    GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), 1 * GlobalTool.LoadCameraInformation.OffSetX);
                    GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), 1 * GlobalTool.LoadCameraInformation.OffSetY);
                    GlobalTool.LogView.LogInfor(string.Format("{0}  {1}", new object[] { 1 * GlobalTool.LoadCameraInformation.OffSetX, 1 * GlobalTool.LoadCameraInformation.OffSetY }), 
                        string.Format("{0}  {1}", new object[] { 1 * GlobalTool.LoadCameraInformation.OffSetX, 1 * GlobalTool.LoadCameraInformation.OffSetY }), System.Drawing.Color.Black);                   
                }
                else
                {
                    PresuionVisionIsOk = false;
                }
                if (PresuionVisionIsOk == false)
                {
                    GlobalTool.LoadCameraStatus = LoadStationStatus.Ilde;

                }
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), 1 * GlobalTool.SysIni.PickOffSetX, 1, false);
                GlobalTool.AxisContorl.MoveRel(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), 1 * GlobalTool.SysIni.PickOffSetY, 1, true);
                if (GlobalTool.LoadCameraInformation.OffSetAngle > GlobalTool.SysIni.LoadCameraAnlgeSpecUpper || GlobalTool.LoadCameraInformation.OffSetAngle < GlobalTool.SysIni.LoadCameraAnlgeSpecLower)
                {
                    GlobalTool.LogView.LogInfor("物料角度过大，不进行补偿！", "The material angle is too large, no compensation will be provided！", System.Drawing.Color.Black);
                    GlobalTool.LoadCameraInformation.OffSetAngle = 0;
                }

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            if (MyMessageBox.Show("是否继续？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                 if (GlobalTool.EQGoToSafePostion() == false) return;
                GlobalTool.LoadRightGantryStatus = TransportStationStatus.移动轴去取料;
                System.Threading.Thread task1 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
                task1.IsBackground = true;
                task1.Start();
                while (true)
                {
                    Application.DoEvents();
                    if (task1.ThreadState == System.Threading.ThreadState.Stopped)
                        break;
                }
                if (MyMessageBox.Show("是否继续？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    WorkFlow.IsMaunalLoadViewInspection = false;

                     if (GlobalTool.EQGoToSafePostion() == false) return;
                    WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);
                    GlobalTool.LoadRightGantryStatus = TransportStationStatus.半自动移动轴去放料;
                    System.Threading.Thread task2 = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
                    task2.IsBackground = true;
                    task2.Start();
                    while (true)
                    {
                        Application.DoEvents();
                        if (task2.ThreadState == System.Threading.ThreadState.Stopped)
                            break;
                    }
                }
            }

            }
            finally
            {
                WorkFlow.IsMaunalOperation = false;
                (sender as Control).Enabled = true;
            }

        }

        private void 单元操作_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            for (int i = 0; i < GlobalTool.StotageName.Count; i++)
                comboBox1.Items.Add(GlobalTool.StotageName[i]);
            comboBox1.SelectedIndex = 0;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.RunStatus == MachineRunStatu.Running)
            {
                MyMessageBox.Show("设备正在自动运行，请停止后在操作！");
                return;
            }

             if (GlobalTool.EQGoToSafePostion() == false) return;
        }



        private void button11_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            (sender as Control).Enabled = false;

            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            WorkFlow.CupplingAxisMoveWatch(DATAStation.LeftStage);
            (sender as Control).Enabled = true;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            //var status1 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_A_Back, 3, 2, 20);
            //var status2 = GlobalTool.ReadInPutStatus(InPutNameType.Scrap_Cylinder_B_Back, 3, 2, 20);
            //if (!status1 || !status2)
            //{
            //    MyMessageBox.Show("清洁气缸不在安全位置！请排查");
            //    GlobalTool.LogView.LogInfor("清洁气缸不在安全位置！请排查", "The cleaning cylinder is not in a safe position!Please investigate", Color.Red);
            //    return;
            //}


            if (!GlobalTool.GetEQAxisSafe()) return;
            var btn = sender as Button;
            btn.Enabled = false;
            Task.Run(() =>
            {
                try
                {
                     if (GlobalTool.EQGoToSafePostion() == false) return;

                    if (MyMessageBox.Show("左平台是否需要去接料位置？", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        WorkFlow.CarrierGoLoadPos(DATAStation.LeftStage);
                    }

                    MidPickUpLeftMaterial();
                     if (GlobalTool.EQGoToSafePostion() == false) return;
                    if (MyMessageBox.Show("是否继续？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        WorkFlow.CarrierGoLoadPos(DATAStation.RightStage);

                        MidPickoffRightMaterial();
                         if (GlobalTool.EQGoToSafePostion() == false) return;
                    }
                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
                btn.Enabled = true;

            });
        }

        private void MidPickUpLeftMaterial()
        {
            GlobalTool.MidGantryStatus = TransportStationStatus.重复取料放料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.MidTransportRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }

        }

        private void MidPickoffRightMaterial()
        {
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

            //if (GlobalTool.SysIni.IsMidAxisREnable)
            //{
            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_θ), WorkFlow.MidNozzleR_PosR);
            //}

            PickPos = PickPos + GlobalTool.SysIni.ToolBPickOffset + GlobalTool.ProductIni.ToolBPickOffset;
            GlobalTool.LogView.LogInfor("中吸嘴移动到取料位置",
                "Move the suction nozzle to the feeding position", System.Drawing.Color.Black);

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), PickPos);

            double ToolBPickH = 0;

            ToolBPickH = GlobalTool.SysIni.ToolBPickHight - GlobalTool.ProductIni.DieSizeThick;

            GlobalTool.LogView.LogInfor("中吸嘴下降到取料高度",
                "Lower the suction nozzle to the material collection height", System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ToolBPickH - GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ToolBPickH, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed);

            GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
            // GlobalTool.SetOutPut(OutPutNameType.Platform_Air_Switch, false);
            GlobalTool.SetOutPut(OutPutNameType.Materiel_A_Vaccuum_1, true);
            System.Threading.Thread.Sleep(100);

            GlobalTool.LogView.LogInfor("中吸嘴关闭吸真空",
                "Close the suction nozzle and suction vacuum", System.Drawing.Color.Black);
            GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);
            GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, true);
            GlobalTool.LogView.LogInfor(string.Format("右平台工位关闭吸真空", new object[] { }),
                string.Format("Close the vacuum suction at the right platform workstation", new object[] { }), System.Drawing.Color.Black);
            System.Threading.Thread.Sleep((int)GlobalTool.SysIni.StationAirTime);
            System.Threading.Thread.Sleep((int)GlobalTool.SysIni.VaccuumWaitTime);
            GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);

            if (GlobalTool.SysIni.IsMidAxisREnable)
            {
               // GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_θ), WorkFlow.MidNozzleR_PosOrig, 1, true);
            }

            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), GlobalTool.SysIni.CarryX2SafePostition);
        }



        void RightPickUpMeterial()
        {
            GlobalTool.LoadRightGantryStatus = TransportStationStatus.重复取料放料;
            System.Threading.Thread task = new System.Threading.Thread(new System.Threading.ThreadStart(WorkFlow.LoadRightGantryRun));
            task.IsBackground = true;
            task.Start();
            while (true)
            {
                Application.DoEvents();
                if (task.ThreadState == System.Threading.ThreadState.Stopped)
                    break;
            }
        }
        void RightPickoffMeterial()
        {
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
            GlobalTool.LogView.LogInfor("吸嘴A,X轴到取料位置：" + GlobalTool.SysIni.ToolAPickPartXPos,
                "Suction nozzle A, X-axis to material pickup position：" + GlobalTool.SysIni.ToolAPickPartXPos, System.Drawing.Color.Black);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.ToolAPickPartXPos + GlobalTool.SysIni.ToolAPickOffset + GlobalTool.ProductIni.ToolAPickOffset);
          
            GlobalTool.LogView.LogInfor("吸嘴A,X轴走到取料预压位置：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis),
                "Suction nozzle A, X - axis moves to the material pre pressing position：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis), System.Drawing.Color.Black);

            switch (GlobalTool.ProductIni.loadLoactionType)
            {
                case LoadLoactionType.Fishbone:
                    {
                        GlobalTool.LogView.LogInfor("吸嘴A,Z轴走到取料预压位置：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis),
                            "Suction nozzle A, Z-axis move to the material pre pressing position：" + (GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis), System.Drawing.Color.Black);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.ToolAPickHight - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.ToolAPickHight, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed);
                    }
                    break;
                case LoadLoactionType.Waffle_Pack:
                    {
                        GlobalTool.LogView.LogInfor("吸嘴A,Z轴走到取料预压位置：" + (WorkFlow. LoadWafflePackZ - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis),
                            "Suction nozzle A, Z-axis move to the material pre pressing position：" + (WorkFlow.LoadWafflePackZ - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis), System.Drawing.Color.Black);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), WorkFlow.LoadWafflePackZ - GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis);
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), WorkFlow.LoadWafflePackZ, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed, true, GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed);
                        //GlobalTool.LogView.LogInfor(string.Format("轴名称:{0} 移动到 {1}", new object[] { AxisNameType.BlueTape_Z.ToString(), GlobalTool.SysIni.BlueTapeZStandByPos }),
                        //    string.Format("Axis name: {0} moved to {1}", new object[] { AxisNameType.BlueTape_Z.ToString(), GlobalTool.SysIni.BlueTapeZStandByPos }), System.Drawing.Color.Black);

                    }
                    break;
            }
            GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, false);
            GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, true);
            System.Threading.Thread.Sleep(500);
            GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
        }

        private void button18_Click_1(object sender, EventArgs e)
        {           
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("Please Select the product and proceed with the operation！");
                return;
            }
            (sender as Control).Enabled = false;
             if (GlobalTool.EQGoToSafePostion() == false) return;
            RightPickUpMeterial();
             if (GlobalTool.EQGoToSafePostion() == false) return;
            if (MyMessageBox.Show("Please confirm if the current position of the blue film can accommodate the material and if it should continue？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                RightPickoffMeterial();
            }
             if (GlobalTool.EQGoToSafePostion() == false) return;
            (sender as Control).Enabled = true; ;
        }

        /// <summary>
        /// 前往测试位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button14_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("左探针轴不在安全位置，请确认后在复位！");
                return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            WorkFlow.CarrierGoTestPos(DATAStation.LeftStage);
            GlobalTool.HardWareCount.LeftRotationCurrentCount++;
            btn.Enabled = true;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号) == true)
            {
                MyMessageBox.Show("左探针轴不在安全位置，请确认后在复位！");
                return;
            }
            Button btn = (Button)sender;
            btn.Enabled = false;
            WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.LeftStage);
            GlobalTool.HardWareCount.LeftRotationCurrentCount++;
            btn.Enabled = true;
        }

        /// <summary>
        /// 前往测试位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }
            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在复位！");
                return;
            }

            Button btn = (Button)sender;
            btn.Enabled = false;
            WorkFlow.CarrierGoTestPos(DATAStation.RightStage);
            GlobalTool.HardWareCount.RightRotationCurrentCount++;
            btn.Enabled = true;
        }

        private void button17_Click_1(object sender, EventArgs e)
        {
            if (!GlobalTool.GetEQAxisSafe()) return;
            if (GlobalTool.IsLoadProductConfig == false)
            {
                MyMessageBox.Show("请选择产品后操作！");
                return;
            }

            if (GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号) == true)
            {
                MyMessageBox.Show("探针轴不在安全位置，请确认后在复位！");
                return;
            }

            Button btn = (Button)sender;
            btn.Enabled = false;
            WorkFlow.CarrierBackToLoadPosOnlyY(DATAStation.RightStage);
            GlobalTool.HardWareCount.RightRotationCurrentCount++;
            btn.Enabled = true;
        }
    }
}
