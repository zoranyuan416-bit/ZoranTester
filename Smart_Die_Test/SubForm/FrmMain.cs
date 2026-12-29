using Newtonsoft.Json;
using ProductionDatabase;
using STD_IFrameWork;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestPlanConfiguration;

namespace Smart_Die_Test.SubForm
{
    public partial class FrmMain :WeifenLuo.WinFormsUI.Docking.DockContent
    {
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);
        [DllImport("user32")]//导入user32类库
        public static extern int SetParent(int children, int parent);
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        private FileInfo TestPlanFile = null;
        private FileInfo MotionPlanFile = null;
        private System.Threading.ManualResetEvent MainThreadManualResetEvent = new ManualResetEvent(true);
        public  int ClearCount = 5;
        public  bool IsMainFromClosing = false;
        public  bool AxisAlarm = false;
        public  bool IsClearStop = false;
        public  object Obj = new object();

        private static FrmMain _instance;
        public static FrmMain Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new FrmMain();
                return _instance;
            }
        }
        public FrmMain()
        {
            InitializeComponent();
        }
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
        private void AbortAutoRunThread()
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
                if (GlobalTool.UnLoadLeftGantry != null)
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

        string LogCSVPath = "C:\\LIV\\Log\\LogCSV\\";
        public void SetLogCSV(string Message)
        {
            try
            {
                if (!Directory.Exists(LogCSVPath))
                    Directory.CreateDirectory(LogCSVPath);
                string fileName = string.Format("{0}{1}_log_{2}.csv", new object[] { LogCSVPath, DateTime.Now.ToString("yyyyMM"), STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigName });
                lock (Obj)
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
        private static List<FileInfo> GetFile(string path)
        {
            List<FileInfo> list = new List<FileInfo>();
            if (Directory.Exists(path))
            {
                string[] dirs = Directory.GetDirectories(path);
                foreach (string dir in dirs)
                {
                    list.AddRange(GetFile(dir));
                }
                var files = new DirectoryInfo(path).GetFiles().ToList();
                list.AddRange(files);
            }
            return list;
        }
        public void LoadingTestPlanConfig(FileInfo fileInfo)
        {
            try
            {
                GlobalTool.IsLoadProductConfig2 = false;
                GlobalTool.TestPlanFullName = fileInfo.FullName;
                this.cbbTestPlanProductList.Text = fileInfo.Name.Substring(0, fileInfo.Name.Length - 4);
                if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref GlobalTool.CurrentTestPlanParameter, fileInfo.FullName) == false)
                {
                    label11.Text = "NULL";
                    MyMessageBox.Show("测试条件选择错误，请检查！");
                    return;
                }

                try
                {
                    if (GlobalTool.CurrentTestPlanParameter == null)
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("产品档案配置错误，请检查产品里面的计划配置！", "Tips");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }
                    if (GlobalTool.CurrentTestPlanParameter.TestItemList == null || GlobalTool.CurrentTestPlanParameter.TestItemList.Count <= 0)
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的测试项目文件", "Tips");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.RankSpecTable == null || GlobalTool.CurrentTestPlanParameter.RankSpecTable.Rows.Count <= 0)
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的测试分选项目", "Tips");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.RankTypeTable == null || GlobalTool.CurrentTestPlanParameter.RankTypeTable.Rows.Count <= 0)
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的分Bin项目", "Tips");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.SheetAreaCollectIni == null)
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的收纳配置文件", "Tips");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }
                }
                catch
                { }

                try
                {
                    if (!GlobalTool.CheckOptics(DATAStation.LeftStage))
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("左平台衰减片异常，请核对后继续！");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }

                    if (!GlobalTool.CheckOptics(DATAStation.RightStage))
                    {
                        label11.Text = "NULL";
                        MyMessageBox.Show("右平台衰减片异常，请核对后继续！");
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }

                }
                catch (Exception ex)
                {
                }
                try
                {
                    GlobalTool.SheetAreaCollectIni = GlobalTool.CurrentTestPlanParameter.SheetAreaCollectIni;
                    List<string> SheetNeedUsd = new List<string>();
                    for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                    {
                        if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName != "NoUsed")
                        {
                            if (SheetNeedUsd.Contains(GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName) == false)
                            {
                                SheetNeedUsd.Add(GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName);
                            }
                        }
                    }
                    ck1.Enabled = true;
                    ck2.Enabled = true;
                    ck3.Enabled = true;
                    ck4.Enabled = true;

                    ck1.Checked = false;
                    ck2.Checked = false;
                    ck3.Checked = false;
                    ck4.Checked = false;
                    if (SheetNeedUsd.Contains("Sheet1"))
                    {
                        ck1.Checked = true;
                        ck1.Enabled = false;
                    }
                    if (SheetNeedUsd.Contains("Sheet2"))
                    {
                        ck2.Checked = true;
                        ck2.Enabled = false;
                    }
                    if (SheetNeedUsd.Contains("Sheet3"))
                    {
                        ck3.Checked = true;
                        ck3.Enabled = false;
                    }
                    if (SheetNeedUsd.Contains("Sheet4"))
                    {
                        ck4.Checked = true;
                        ck4.Enabled = false;
                    }
                }
                catch
                { }

                try
                {
                    FrmDataShow.Instance.Close();
                    Screen[] sc = Screen.AllScreens;
                    for (int i = 0; i < Screen.AllScreens.Length; i++)
                    {
                        if (sc[i].Primary == false)
                        {
                            FrmDataShow.Instance.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                        }
                    }
                    FrmDataShow.Instance.RightTestQueue = GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence;
                    FrmDataShow.Instance.LeftTestQueue = GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence;

                    FrmDataShow.Instance.Show();
                    if (GlobalTool.CurrentTestPlanParameter.IsAutoChangeLayOut)
                    {
                        FrmDataShow.Instance.UpdateLayOut(GlobalTool.CurrentTestPlanParameter.LayoutFilePath);
                    }
                    else
                    {
                        FrmDataShow.Instance.UpdateLayOut("");
                    }
                    FrmDataShow.Instance.GraphPath = System.IO.Path.GetDirectoryName(GlobalTool.CurrentTestPlanParameter.LayoutFilePath);

                    GlobalTool.InitialLstView();
                    GlobalTool.UpdateGlobleCorrelations();

                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }

                if (string.IsNullOrWhiteSpace(GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile) == true)
                {
                    label11.Text = "NULL";
                    MyMessageBox.Show("相关补偿系数文件路径为空！", "Tips");
                    GlobalTool.IsLoadProductConfig2 = false;
                    return;
                }

                RelativeCorrelationCfg Corretmp1 = new RelativeCorrelationCfg();
                if (IAutomationDevice.mGlobal.ToTryLoad<RelativeCorrelationCfg>(ref Corretmp1, GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile))
                {
                    GlobalTool.CurrentTestPlanParameter.RelativeCorrelation = Corretmp1;
                    try
                    {
                        GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(T => T.Station == DATAStationAB.RightStageA).CenterWl = GlobalTool.CurrentTestPlanParameter.RightStationAWL.ToString();

                    }
                    catch
                    { }
                    try
                    {
                        GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(T => T.Station == DATAStationAB.LeftStageA).CenterWl = GlobalTool.CurrentTestPlanParameter.LeftStationAWL.ToString();
                    }
                    catch
                    { }
                }
                else
                {
                    label11.Text = "NULL";
                    MyMessageBox.Show("测试系数文件导入失败！", "Tips");
                    GlobalTool.IsLoadProductConfig2 = false;
                    return;
                }

                try
                {
                    GlobalTool.RightAlgorithm.InitialDataFormat(GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray());

                    GlobalTool.RightAlgorithm.AllGlobleCorrelation = GlobalTool.GlobleCorrelations;
                    GlobalTool.LeftAlgorithm.AllGlobleCorrelation = GlobalTool.GlobleCorrelations;
                    GlobalTool.RightAlgorithm.AllCorrelation = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation;
                    GlobalTool.LeftAlgorithm.AllCorrelation = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation;
                }
                catch
                { }

                TecControl();

                try
                {
                    if (!GlobalTool.IsOffLine)
                    {
                        GlobalTool.RightSMU.SMUCommonSetting();
                        if (!GlobalTool.RightSMU.IsInitial)
                        {
                            string eNmsg = "测试源表初始化异常！请联系工程师检查！";
                            string Enmsg = "SMU initialization error";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? eNmsg : Enmsg, STD_IFrameWork.eTitleType.NoError);
                            GlobalTool.LogView.LogInfor(eNmsg, Enmsg, Color.Red);
                            WorkFlow_TriggerPause(eNmsg, Enmsg);
                            GlobalTool.RunStatus = MachineRunStatu.Stop;
                            GlobalTool.IsLoadProductConfig2 = false;
                            label11.Text = "NULL";
                            return; // TODO:ZXF
                        }
                    }

                    if (GlobalTool.EquipSetting.UsePLimitMonitor)
                    {
                        double CurLimit1 = WorkFlow.GetPlimitCur(DATAStation.RightStage, GlobalTool.CurrentTestPlanParameter);
                        GlobalTool.SendCmdPLimitWatch(DATAStation.RightStage, true, CurLimit1);

                        double CurLimit2 = WorkFlow.GetPlimitCur(DATAStation.LeftStage, GlobalTool.CurrentTestPlanParameter);
                        GlobalTool.SendCmdPLimitWatch(DATAStation.LeftStage, true, CurLimit2);
                    }
                }
                catch { }

                try
                {
                    numericUpDown3.Value = 1;
                    WorkFlow.IsMonitor = GlobalTool.CurrentTestPlanParameter.IsEnableJudg;
                    checkBox2.Checked = GlobalTool.CurrentTestPlanParameter.IsEnableJudg;
                    checkBox3.Checked = GlobalTool.CurrentTestPlanParameter.OCRByDataBase;
                    checkBox5.Checked = GlobalTool.CurrentTestPlanParameter.IsNeedForceOCRManualCheck;

                    checkBox4.Checked = GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID;
                    FrmStorage.Instance.sheetRank1.SetEnable(true);
                    FrmStorage.Instance.sheetRank2.SetEnable(true);
                    FrmStorage.Instance.sheetRank3.SetEnable(true);
                    FrmStorage.Instance.sheetRank4.SetEnable(true);
                    FrmStorage.Instance.sheetRank5.SetEnable(true);

                    ResetNGCountContiuns();
                    label2.Focus();
                    UpdateUnLoadUI();

                    FrmDataShow.Instance.lbParameter.Text = fileInfo.Name;
                    GlobalTool.IsLoadProductConfig2 = true;
                    GlobalTool.IsLoadProductConfig = (GlobalTool.IsLoadProductConfig1 && GlobalTool.IsLoadProductConfig2);
                }
                catch
                { }  
                GlobalTool.SetOutPut(OutPutNameType.Platform_A_Air, true);
                WorkFlow.RightCameraZMoveToWorkPos();
                WorkFlow.LeftCameraZMoveToWorkPos();
                if (GlobalTool.IsOffLine == false) WorkFlow.SetBias_3022F();
                GlobalTool.LogView.LogInfor($"测试条件载入成功 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, WorkOrder:{txt_WO.Text}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User} ！", $"Test Plan loaded successfully WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);
                txt_Pn.Text = GlobalTool.CurrentTestPlanParameter.PartNumber;
                GlobalTool.TestPlanName = cbbTestPlanProductList.Text;
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage==""?"测试条件载入成功！": "Test Plan loaded successfully!", STD_IFrameWork.eTitleType.NoError);
                GlobalTool.RightSMU.SMUCommonSetting();
                GlobalTool.LeftSMU.SMUCommonSetting();

                MyMessageBox.Show("测试条件载入成功！", "Tips");
                try
                {
                    GlobalTool.MatSwitchInitial(DATAStation.RightStage);
                    GlobalTool.MatSwitchInitial(DATAStation.LeftStage);
                    GlobalTool.SendMatSwitchCommand(DATAStation.RightStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                    GlobalTool.SendMatSwitchCommand(DATAStation.LeftStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                }
                catch (Exception e)
                {
                }
            }
            catch (Exception e)
            {
                label11.Text = "NULL";
                 MyMessageBox.Show("测试条件载入失败！" + e.Message, "Tips");
            }
        }
        public bool LoadingTestPlanConfig(FileInfo fileInfo,ref string errorMsg)
        {
            try
            {
                GlobalTool.IsLoadProductConfig2 = false;
                GlobalTool.TestPlanFullName = fileInfo.FullName;
                this.cbbTestPlanProductList.Text = fileInfo.Name.Substring(0, fileInfo.Name.Length - 4);
                if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref GlobalTool.CurrentTestPlanParameter, fileInfo.FullName) == false)
                {
                    label11.Text = "NULL";
                    errorMsg = "Test condition selection error, please check!";
                    return false;
                }

                try
                {
                    if (GlobalTool.CurrentTestPlanParameter == null)
                    {
                        label11.Text = "NULL";
                        GlobalTool.IsLoadProductConfig2 = false;
                        errorMsg = "Product file configuration error, please check the internal plan configuration of the product!";
                        return false;
                    }
                    if (GlobalTool.CurrentTestPlanParameter.TestItemList == null || GlobalTool.CurrentTestPlanParameter.TestItemList.Count <= 0)
                    {
                        label11.Text = "NULL";
                        GlobalTool.IsLoadProductConfig2 = false;
                        errorMsg = "Test condition configuration error! Please check the test project file inside the test plan!";
                        return false;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.RankSpecTable == null || GlobalTool.CurrentTestPlanParameter.RankSpecTable.Rows.Count <= 0)
                    {
                        label11.Text = "NULL";
                        GlobalTool.IsLoadProductConfig2 = false;
                        errorMsg = "Testing condition configuration error! Please test the test plan of the test selection project inside!";
                        return false;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.RankTypeTable == null || GlobalTool.CurrentTestPlanParameter.RankTypeTable.Rows.Count <= 0)
                    {
                        label11.Text = "NULL";
                        GlobalTool.IsLoadProductConfig2 = false;
                        errorMsg = "Testing condition configuration error! Please test the test plan inside the partial bin project!";
                        return false;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.SheetAreaCollectIni == null)
                    {
                        label11.Text = "NULL";
                        GlobalTool.IsLoadProductConfig2 = false;
                        errorMsg = "Testing condition configuration error! Please test the acceptance configuration of the test plan inside!";
                        return false;
                    }
                }
                catch
                { }

                //try
                //{
                //    if (!GlobalTool.CheckOptics(DATAStation.LeftStage))
                //    {
                //        label11.Text = "NULL";
                //        MyMessageBox.Show("左平台衰减片异常，请核对后继续！");
                //        GlobalTool.IsLoadProductConfig2 = false;
                //        return;
                //    }

                //    if (!GlobalTool.CheckOptics(DATAStation.RightStage))
                //    {
                //        label11.Text = "NULL";
                //        MyMessageBox.Show("右平台衰减片异常，请核对后继续！");
                //        GlobalTool.IsLoadProductConfig2 = false;
                //        return;
                //    }

                //}
                //catch (Exception ex)
                //{
                //}
                try
                {
                    GlobalTool.SheetAreaCollectIni = GlobalTool.CurrentTestPlanParameter.SheetAreaCollectIni;
                    List<string> SheetNeedUsd = new List<string>();
                    for (int i = 0; i < GlobalTool.SheetAreaCollectIni.StotageSetting.Count; i++)
                    {
                        if (GlobalTool.SheetAreaCollectIni.StotageSetting[i].RankName != "NoUsed")
                        {
                            if (SheetNeedUsd.Contains(GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName) == false)
                            {
                                SheetNeedUsd.Add(GlobalTool.SheetAreaCollectIni.StotageSetting[i].SheetName);
                            }
                        }
                    }
                    ck1.Enabled = true;
                    ck2.Enabled = true;
                    ck3.Enabled = true;
                    ck4.Enabled = true;

                    ck1.Checked = false;
                    ck2.Checked = false;
                    ck3.Checked = false;
                    ck4.Checked = false;
                    if (SheetNeedUsd.Contains("Sheet1"))
                    {
                        ck1.Checked = true;
                        ck1.Enabled = false;
                    }
                    if (SheetNeedUsd.Contains("Sheet2"))
                    {
                        ck2.Checked = true;
                        ck2.Enabled = false;
                    }
                    if (SheetNeedUsd.Contains("Sheet3"))
                    {
                        ck3.Checked = true;
                        ck3.Enabled = false;
                    }
                    if (SheetNeedUsd.Contains("Sheet4"))
                    {
                        ck4.Checked = true;
                        ck4.Enabled = false;
                    }
                }
                catch
                { }

                try
                {
                    FrmDataShow.Instance.Close();
                    Screen[] sc = Screen.AllScreens;
                    for (int i = 0; i < Screen.AllScreens.Length; i++)
                    {
                        if (sc[i].Primary == false)
                        {
                            FrmDataShow.Instance.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                        }
                    }
                    FrmDataShow.Instance.RightTestQueue = GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence;
                    FrmDataShow.Instance.LeftTestQueue = GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence;

                    FrmDataShow.Instance.Show();
                    if (GlobalTool.CurrentTestPlanParameter.IsAutoChangeLayOut)
                    {
                        FrmDataShow.Instance.UpdateLayOut(GlobalTool.CurrentTestPlanParameter.LayoutFilePath);
                    }
                    else
                    {
                        FrmDataShow.Instance.UpdateLayOut("");
                    }
                    FrmDataShow.Instance.GraphPath = System.IO.Path.GetDirectoryName(GlobalTool.CurrentTestPlanParameter.LayoutFilePath);

                    GlobalTool.InitialLstView();
                    GlobalTool.UpdateGlobleCorrelations();

                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }

                if (string.IsNullOrWhiteSpace(GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile) == true)
                {
                    label11.Text = "NULL";
                    GlobalTool.IsLoadProductConfig2 = false;
                    errorMsg = "Related compensation coefficients!";
                    return false;
                }

                RelativeCorrelationCfg Corretmp1 = new RelativeCorrelationCfg();
                if (IAutomationDevice.mGlobal.ToTryLoad<RelativeCorrelationCfg>(ref Corretmp1, GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile))
                {
                    GlobalTool.CurrentTestPlanParameter.RelativeCorrelation = Corretmp1;
                    try
                    {
                        GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(T => T.Station == DATAStationAB.RightStageA).CenterWl = GlobalTool.CurrentTestPlanParameter.RightStationAWL.ToString();

                    }
                    catch
                    { }
                    try
                    {
                        GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(T => T.Station == DATAStationAB.LeftStageA).CenterWl = GlobalTool.CurrentTestPlanParameter.LeftStationAWL.ToString();
                    }
                    catch
                    { }
                }
                else
                {
                    label11.Text = "NULL";
                    GlobalTool.IsLoadProductConfig2 = false;
                    errorMsg = "Test coefficient file import failed!";
                    return false;
                }

                try
                {
                    GlobalTool.RightAlgorithm.InitialDataFormat(GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray());

                    GlobalTool.RightAlgorithm.AllGlobleCorrelation = GlobalTool.GlobleCorrelations;
                    GlobalTool.LeftAlgorithm.AllGlobleCorrelation = GlobalTool.GlobleCorrelations;
                    GlobalTool.RightAlgorithm.AllCorrelation = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation;
                    GlobalTool.LeftAlgorithm.AllCorrelation = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation;
                }
                catch
                { }

                TecControl();

                try
                {
                    if (!GlobalTool.IsOffLine)
                    {
                        GlobalTool.RightSMU.SMUCommonSetting();
                        if (!GlobalTool.RightSMU.IsInitial)
                        {
                            string eNmsg = "测试源表初始化异常！请联系工程师检查！";
                            string Enmsg = "SMU initialization error";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? eNmsg : Enmsg, STD_IFrameWork.eTitleType.NoError);
                            GlobalTool.LogView.LogInfor(eNmsg, Enmsg, Color.Red);
                            WorkFlow_TriggerPause(eNmsg, Enmsg);
                            GlobalTool.RunStatus = MachineRunStatu.Stop;
                            GlobalTool.IsLoadProductConfig2 = false;
                            label11.Text = "NULL";
                            return false; // TODO:ZXF
                        }
                    }

                    if (GlobalTool.EquipSetting.UsePLimitMonitor)
                    {
                        double CurLimit1 = WorkFlow.GetPlimitCur(DATAStation.RightStage, GlobalTool.CurrentTestPlanParameter);
                        GlobalTool.SendCmdPLimitWatch(DATAStation.RightStage, true, CurLimit1);

                        double CurLimit2 = WorkFlow.GetPlimitCur(DATAStation.LeftStage, GlobalTool.CurrentTestPlanParameter);
                        GlobalTool.SendCmdPLimitWatch(DATAStation.LeftStage, true, CurLimit2);
                    }
                }
                catch { }

                try
                {
                    numericUpDown3.Value = 1;
                    WorkFlow.IsMonitor = GlobalTool.CurrentTestPlanParameter.IsEnableJudg;
                    checkBox2.Checked = GlobalTool.CurrentTestPlanParameter.IsEnableJudg;
                    checkBox3.Checked = GlobalTool.CurrentTestPlanParameter.OCRByDataBase;
                    checkBox5.Checked = GlobalTool.CurrentTestPlanParameter.IsNeedForceOCRManualCheck;

                    checkBox4.Checked = GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID;
                    FrmStorage.Instance.sheetRank1.SetEnable(true);
                    FrmStorage.Instance.sheetRank2.SetEnable(true);
                    FrmStorage.Instance.sheetRank3.SetEnable(true);
                    FrmStorage.Instance.sheetRank4.SetEnable(true);
                    FrmStorage.Instance.sheetRank5.SetEnable(true);

                    ResetNGCountContiuns();
                    label2.Focus();
                    UpdateUnLoadUI();

                    FrmDataShow.Instance.lbParameter.Text = fileInfo.Name;
                    GlobalTool.IsLoadProductConfig2 = true;
                    GlobalTool.IsLoadProductConfig = (GlobalTool.IsLoadProductConfig1 && GlobalTool.IsLoadProductConfig2);
                }
                catch
                { }
                GlobalTool.SetOutPut(OutPutNameType.Platform_A_Air, true);
                WorkFlow.RightCameraZMoveToWorkPos();
                WorkFlow.LeftCameraZMoveToWorkPos();
                if (GlobalTool.IsOffLine == false) WorkFlow.SetBias_3022F();
                GlobalTool.LogView.LogInfor($"测试条件载入成功 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, WorkOrder:{txt_WO.Text}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User} ！", $"Test Plan loaded successfully WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);
                txt_Pn.Text = GlobalTool.CurrentTestPlanParameter.PartNumber;
                GlobalTool.TestPlanName = cbbTestPlanProductList.Text;
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "测试条件载入成功！" : "Test Plan loaded successfully!", STD_IFrameWork.eTitleType.NoError);
                GlobalTool.RightSMU.SMUCommonSetting();
                GlobalTool.LeftSMU.SMUCommonSetting();

                //MyMessageBox.Show("测试条件载入成功！", "Tips");
                try
                {
                    GlobalTool.MatSwitchInitial(DATAStation.RightStage);
                    GlobalTool.MatSwitchInitial(DATAStation.LeftStage);
                    GlobalTool.SendMatSwitchCommand(DATAStation.RightStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                    GlobalTool.SendMatSwitchCommand(DATAStation.LeftStage, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                }
                catch (Exception e)
                {
                }
                return true;
            }
            catch (Exception e)
            {
                label11.Text = "NULL";
                errorMsg = "Test condition loading failed!" + e.Message;
                return false;
            }
        }

        private void TecControl()
        {
            try
            {
                if (GlobalTool.CurrentTestPlanParameter.IsAutoSwitchTemptrue == false) return;

                Action<double, WorkStation> action = new Action<double, WorkStation>((TargetValue, workStation) =>
                {
                    if (GlobalTool.Tcm1031.ContainsKey(workStation) == false) return; // zxf 20241130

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

                                GlobalTool.LogView.LogInfor(workStation + "控温低于0度，开始进行吹气！", workStation + "Temperature control below 0 degrees, start blowing!", Color.Black);
                                倒计时界面 CountDownForm = new 倒计时界面();
                                CountDownForm.ShowDialog();
                            }
                            else
                            {
                                GlobalTool.LogView.LogInfor(workStation + "控温低于0度，不进行自动吹气！", workStation + "Temperature control below 0 degrees,not Need blowing!", Color.Black);
                            }
                        }
                    }
                });

                action.Invoke(GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA, WorkStation.LeftStageA);
                System.Threading.Thread.Sleep(200);
                action.Invoke(GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA, WorkStation.RightStageA);

                this.Invoke(new Action(() =>
                {
                    numericUpDown4.Value = (decimal)GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA;
                    numericUpDown6.Value = (decimal)GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA;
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
            catch (Exception ex)
            {
                MyMessageBox.Show("温度控制异常");
            }

        }

        private bool ReJugdgCountiunNG()
        {
            if (GlobalTool.SysIni.IsJudgSigleStationContiunsNGCount)
            {
                if (GlobalTool.RightANGCountContiuns > GlobalTool.SysIni.SigleStationContiunsNGCount)
                {
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == ""?
                        String.Format("{0}测试结果连续 {1} 个数NG超标！", new object[] { DATAStationAB.RightStageA, GlobalTool.RightANGCountContiuns }):
                       String.Format("{0}Test results show {1} consecutive NG exceeding the standard！", new object[] { DATAStationAB.RightStageA, GlobalTool.RightANGCountContiuns }), eTitleType.AlrmError);
                    MyMessageBox.Show(String.Format("{0}测试结果连续 {1} 个数NG超标！", new object[] { DATAStationAB.RightStageA, GlobalTool.RightANGCountContiuns }));
                    return false;
                }

                if (GlobalTool.LeftANGCountContiuns > GlobalTool.SysIni.SigleStationContiunsNGCount)
                {
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? 
                        String.Format("{0}测试结果连续 {1} 个数NG超标！", new object[] { DATAStationAB.LeftStageA, GlobalTool.LeftANGCountContiuns }):
                           String.Format("{0}Test results show {1} consecutive NG exceeding the standard！", new object[] { DATAStationAB.LeftStageA, GlobalTool.LeftANGCountContiuns }), eTitleType.AlrmError);
                    MyMessageBox.Show(String.Format("{0}测试结果连续 {1} 个数NG超标！", new object[] { DATAStationAB.LeftStageA, GlobalTool.LeftANGCountContiuns }));
                    return false;
                }

            }
            if (GlobalTool.SysIni.IsJudgContiunsNGCount)
            {
                if (GlobalTool.NGCountContiuns > GlobalTool.SysIni.ContiunsNGCount)
                {
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ?
                        "测试结果连续 NG 个数超标！":"The number of consecutive NG test results exceeds the standard", eTitleType.AlrmError);
                    MyMessageBox.Show("测试结果连续 NG 个数超标！");
                    return false;
                }
            }
            return true;
        }

        private void ResetNGCountContiuns()
        {
            GlobalTool.NGCountContiuns = 0;
            GlobalTool.RightANGCountContiuns = 0;
            GlobalTool.RightBNGCountContiuns = 0; ;
            GlobalTool.LeftANGCountContiuns = 0;
            GlobalTool.LeftBNGCountContiuns = 0; ;
        }
        private void UpdateUnLoadUI()
        {
            List<cSingleAreaRankSetting> tmp =FrmStorage.Instance.sheetRank1.GetParmeter();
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

        public void WorkFlow_TriggerPause(string Msg, string EnMsg)
        {
            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? Msg : EnMsg, STD_IFrameWork.eTitleType.AlrmError);

            Task.Run(new Action(() =>
            {
                SetLogCSV(Properties.Settings.Default.DefaultLanguage == "" ? Msg : EnMsg);
            }));

            FrmMsg.Instance.ucLog2.Invoke(new Action(() => { FrmMsg.Instance.ucLog2.LogInfor(Msg, EnMsg, Color.Red); }));

            btnStart.Invoke(new Action(() =>
            {
                if (btnStart.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Pause))/*btnStart.Tag.ToString() == "暂   停"*/)
                {
                    btnStart.PerformClick();
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? Msg : EnMsg, STD_IFrameWork.eTitleType.AlrmError);                  
                   FrmAlarm.Instance.UpdateAlarmInfor(string.Format("{0},{1}", new object[] { DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), EnMsg }));                  
                    
                    FrmAlarm.Instance.Show();
                }
            }));
            GlobalTool.OutsideAlarm = true;
            GlobalTool.RunStatus = MachineRunStatu.Alarm;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int Row = (int)this.numericUpDown1.Value;
            int Col = (int)numericUpDown2.Value;
            WorkFlow.CurrentLoadColIndex = Col;
            WorkFlow.CurrentLoadRowIndex = Row;
            WorkFlow.FinalPick = 0;
           
        }

        private void InPutMsgValidating(object sender, CancelEventArgs e)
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

        private void button21_Click(object sender, EventArgs e)
        {
            //Auto load test recipe and motion recipe by barcode
            string lotNo = tbx_LotSnBarcode.Text.Trim().Replace("\r", "").Replace("\n", "");
            LotResponse lotinfo = new LotResponse();
            //检查字符长度是否符合要求
            if (!GlobalTool.IsOffLine)
            {
                lotinfo = cLMTWebApi.GetLotInfo(lotNo);
            }
            else
            {
                switch (lotNo)
                {
                    case "1":
                        {
                            lotinfo.Data.LotId = "LOT131028FEB001";
                            lotinfo.Status = "success";
                            lotinfo.Data.Recipe.Name = "A22225127_50C";
                            lotinfo.Data.Product = "1111112";
                            lotinfo.Data.Operation = "PreBITest-50C";
                            lotinfo.Data.WaferId = "WAFER001";
                        }
                        break;
                    case "2":
                        {
                            lotinfo.Data.LotId = "LOT131028FEB001";
                            lotinfo.Status = "success";
                            lotinfo.Data.Recipe.Name = "P22225127_50C";
                            lotinfo.Data.Product = "1111112";
                            lotinfo.Data.Operation = "PostBITest-50C";
                            lotinfo.Data.WaferId = "WAFER001";
                        }
                        break;
                    case "3":
                        {
                            lotinfo.Data.LotId = "LOT131028FEB001";
                            lotinfo.Status = "success";
                            lotinfo.Data.Recipe.Name = "P22225127_R70CL25C";
                            lotinfo.Data.Product = "1111112";
                            lotinfo.Data.Operation = "PostBITest-70C";
                            lotinfo.Data.WaferId = "WAFER001";
                        }
                        break;
                    case "4":
                        {
                            lotinfo.Data.LotId = "LOT131028FEB001";
                            lotinfo.Status = "success";
                            lotinfo.Data.Recipe.Name = "P22225127_R70CL25C";
                            lotinfo.Data.Product = "1111112";
                            lotinfo.Data.Operation = "PostBITest-25C";
                            lotinfo.Data.WaferId = "WAFER001";
                        }
                        break;
                    case "5":
                        {
                            lotinfo.Data.LotId = "LOT131028FEB001";
                            lotinfo.Status = "success";
                            lotinfo.Data.Recipe.Name = "ReTest-P22225127_50C";
                            lotinfo.Data.Product = "1111112";
                            lotinfo.Data.Operation = "PostBITest-50C";
                            lotinfo.Data.WaferId = "WAFER001";
                        }
                        break;
                    default:
                        {
                            lotinfo.Data.LotId = "LOT131028FEB001";
                            lotinfo.Status = "failed";
                            lotinfo.Data.Recipe.Name = "ReTest-P22225127_50C";
                            lotinfo.Data.Product = "1111112";
                            lotinfo.Data.Operation = "PostBITest-50C";
                            lotinfo.Data.WaferId = "WAFER001";
                            lotinfo.Data.Message = "Can not be production";
                        }
                        break;
                }
            }
            string errorMsg = string.Empty;
            if (lotinfo.Status== "success")
            {
                bool isMetal = false;   
                //检查当前operation
                if (lotinfo.Data.Operation== "PreBITest-50C")//是否为老化前测试
                {
                    FrmSelectLoadType frmSelectLoadType=new FrmSelectLoadType();
                    var result = frmSelectLoadType.ShowDialog();
                    if (result ==  DialogResult.Yes)//WAFFLE
                    {
                        isMetal = false;
                    }
                    else if (result == DialogResult.OK)//METAL
                    {
                        isMetal = true;
                    }
                    else
                    {
                        MessageBox.Show("Invalid input. Please scan \"METAL\" or \"WAFFLE\".");
                        return;
                    }
                }

                bool isok = AutoLoadRecipe.LoadRecipe(lotinfo.Data.Operation, lotinfo.Data.Recipe.Name, ref errorMsg, isMetal);
                if (isok)
                {
                    ////先切换到上料的显示，要不然软件开启第一次执行全选的话上料不会全选
                    //if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
                    //{
                    //    FrmFixtureInfo.Instance.tabControlEx5.SelectedIndex = 1;
                    //}
                    //else
                    //{
                    //    
                    //}
                    FrmFixtureInfo.Instance.tabControlEx5.SelectedIndex = 1;
                    //默认全选
                    AutoLoadRecipe.SetAllSelect();
                    MyMessageBox.Show("测试条件载入成功！", "Tips");
                }
                else
                {
                    MessageBox.Show(errorMsg);
                }
                txtLotNo.Text = lotinfo.Data.LotId;
                txt_Pn.Text = lotinfo.Data.Product;
                txtWaferNo.Text = lotinfo.Data.WaferId;
            }
            else
            {
                MessageBox.Show($"Lot No. is invalid, please check!Error message:{lotinfo.Data.Message}");
            }

        }

        private void textBox_BarCode_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            textBox_BarCode.ImeMode = ImeMode.Disable;
        }

        private void textBox_BarCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                button21.PerformClick();
            }
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            // Pause is a different action on the same button; never gate it.
            bool startsOrResumesProduction = btnStart.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start)) ||
                btnStart.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Resume));
            string unloadBlock = WorkFlow.GetAutomaticUnloadAdmissionBlock(startsOrResumesProduction);
            if (unloadBlock != null)
            {
                MyMessageBox.Show(unloadBlock);
                return;
            }
            new Task(() => { WorkFlow.MpsDgv.DELETEiNOR(); }).Start();

            new Task(() => {
                string executablePath = GlobalTool.EquipSetting.ExecutablePath;
                System.Diagnostics.Process[] processes = System.Diagnostics.Process.GetProcessesByName("XmlUpdataSerivceForLMT");

                if (processes.Length <= 0)
                {
                    // 如果提供了可执行文件路径，则重新启动
                    if (!string.IsNullOrEmpty(executablePath))
                    {
                        GlobalTool.LogView.LogInfor($"正在重新启动 {executablePath}...", $"Now Resatart {executablePath}...", Color.Black);
                        try
                        {
                            System.Diagnostics.Process.Start(executablePath);
                            GlobalTool.LogView.LogInfor($"已经重新启动 {executablePath}...", $"Now Already Resatart {executablePath}...", Color.Black);
                        }
                        catch (Exception ex)
                        {
                            GlobalTool.LogView.LogInfor($"重新启动发生错误 {executablePath} {ex.ToString()}", $"Now  Resatart {executablePath} error {ex.ToString()}", Color.Black);
                        }
                    }
                }
                else
                {
                    GlobalTool.LogView.LogInfor($"Process Exit XmlUpdataSerivceForLMT", $"Process Exit XmlUpdataSerivceForLMT", Color.Black);
                }
            }).Start();
            try
            {
                GlobalTool.SetOutPut(OutPutNameType.Ion_Bar_Control, true);
                GlobalTool.SetOutPut(OutPutNameType.Platform_Air_Switch, false);
            }
            catch
            { }
            GlobalTool.IsOcrVerify = false;
            GlobalTool.IsMunualOp = false;
            GlobalTool.IsClearAllChips = false;
            btnStart.Enabled = false;
            try
            {
                try
                {
                    if (GlobalTool.SysIni.DataSavePath != string.Empty) GlobalTool.DataSavePathString = GlobalTool.SysIni.DataSavePath;
                    Directory.CreateDirectory(GlobalTool.DataSavePathString);
                }
                catch
                { }

                if (GlobalTool.RunStatus == MachineRunStatu.Homing)
                {
                    MyMessageBox.Show("设备正在归零，请归零后在操作！");
                    return;
                }
                if (GlobalTool.IsLoadProductConfig1 == false)
                {
                    MyMessageBox.Show("请先选择产品，在运行设备！");
                    return;

                }
                if (GlobalTool.IsLoadProductConfig2 == false)
                {
                    MyMessageBox.Show("请先选择测试条件，在运行设备！");
                    return;
                }

                if (GlobalTool.EquipSetting.IsRDTestMode)
                {
                    if (GlobalTool.CurrentRdTestPlan == null || GlobalTool.CurrentRdTestPlan.TestQueues.Count <= 0)
                    {
                        MyMessageBox.Show("研发测试条件载入失败，请检查！");
                        return;
                    }
                }

                FrmDataShow.Instance.lbOpID.Text = txtOpID.Text;
                FrmDataShow.Instance.lbLot.Text = txtLotNo.Text;
                FrmDataShow.Instance.lbType.Text = txt_WO.Text;
                FrmDataShow.Instance.lbWafter.Text = txtWaferNo.Text;
                GlobalTool.RightTec = (double)numericUpDown4.Value;
                GlobalTool.LeftTec = (double)numericUpDown6.Value;
                GlobalTool.EnableLeftTest = GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.SkipTestEnable.ToUpper() != "ON";//add_by_yxg_20250606:增加左工位控温等待

                WorkFlow.MonitorRank = "";
                WorkFlow.IsMonitor = GlobalTool.CurrentTestPlanParameter.IsEnableJudg;


                if (btnStart.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Start))/*btnStart.Tag.ToString() == "开   始"*/)
                {
                    if (!GlobalTool.SetDoorStatus(true))
                    {
                        return;
                    }  

                    //获取FailureCode
                    if (GlobalTool.GetFailureCode() == false)
                    {
                        if (!GlobalTool.IsOffLine)
                        {
                            MessageBox.Show("Failure code table download ng!");
                            return;
                        }
                    }
                    //操作员的权限检查LotSN是否有输入后再进行开始
                    if (cFrameWork.UserInforData.power == UserPermission.Operator.ToString())
                    {
                        if (string.IsNullOrEmpty( tbx_LotSnBarcode.Text))
                        {
                            MessageBox.Show("Please enter the lotSN!");
                            return;
                        }
                    }

                    #region 上下料数量检查

                    int ngNum = 0;
                    for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadWafflePack_NG.Count; i++)
                    {
                        if (FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].FixtureEnableUse)
                        {
                            ngNum += FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors.Count(x => x.NeedTest);
                        }
                    }

                    if (ngNum < 1)
                    {
                        MessageBox.Show(this, $"Unload Ng chips not select, Please confirm!", "Tips:");
                        return;
                    }

                    int totalNumLoad = 0;
                    if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
                    {
                        for (int i = 0; i < FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.LoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                totalNumLoad += FrmFixtureInfo.Instance.LoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors.Count(x => x.NeedTest);
                            }
                        }
                        if (totalNumLoad < 1)
                        {
                            MessageBox.Show(this, $"load  Supply not select, Please confirm!", "Tips:");
                            return;
                        }
                    }
                    else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
                    {
                        for (int i = 0; i < FrmFixtureInfo.Instance.LoadWafflePackInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.LoadWafflePackInfor[i].FixtureEnableUse)
                            {
                                totalNumLoad += FrmFixtureInfo.Instance.LoadWafflePackInfor[i].fixtureDieInfors.Count(x => x.NeedTest);
                            }
                        }
                        if (totalNumLoad < 1)
                        {
                            MessageBox.Show(this, $"Unload  Supply not select, Please confirm!", "Tips:");
                            return;
                        }
                    }

                    int totalNumUnload = 0;
                    if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
                    {
                        for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadFishBoneInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].GetFishBoneEnable())
                            {
                                totalNumUnload += FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors.Count(x => x.NeedTest);
                            }
                        }
                        if (totalNumUnload < 1)
                        {
                            MessageBox.Show(this, $"Unload  Storage not select, Please confirm!", "Tips:");
                            return;
                        }
                    }
                    else if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack)
                    {
                        for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadWafflePackInfor.Count; i++)
                        {
                            if (FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].FixtureEnableUse)
                            {
                                totalNumUnload += FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].fixtureDieInfors.Count(x => x.NeedTest);
                            }
                        }
                        if (totalNumUnload < 1)
                        {
                            MessageBox.Show(this, $"Unload  Storage not select, Please confirm!", "Tips:");
                            return;
                        }
                    }

                    if ((totalNumLoad <= totalNumUnload) == false/* && GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone*/ && GlobalTool.ProductIni.IsNeetContinuousProctuction==false)
                    {
                        MessageBox.Show(this, $"Load chips aren't equal unload chips, Please confirm!", "Tips:");
                        return;
                    }

                    #endregion

                    GlobalTool.LoadOcrCount = 0;
                    if (MessageBox.Show(this, $"Please confirm {label11.Text}, continue?", "Tips:", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    {
                        return;
                    }

                    if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID )
                    {
                        if (GlobalTool.ProductIni.loadLoactionType != LoadLoactionType.Fishbone)
                        {
                            MessageBox.Show(this, $"Load fixture isn't Fishbone, Please confirm!", "Tips:");
                            return;
                        }
                    }

                    //if (GlobalTool.SysIni.EnableDoor)
                    //{
                    //    // 门是开启状态，直接返回不做处理
                    //    if (GlobalTool.DoorOpenState())
                    //    {
                    //        MessageBox.Show(this, "Door is open,Please check!", "Tips:");
                    //        return;
                    //    }
                    //}

                    #region 检测温度

                    if (TemperatureDisplay.IsCanAutoRun == TempratureType.TimeOut)
                    {
                        MessageBox.Show("Temprature Control TimeOut ,Make Sure Enable Contiun? Yes(Click Ok) NO(Click No):", "Tip", MessageBoxButtons.OKCancel);
                        return;
                    }

                    if (GlobalTool.EnableLeftTest)//add_by_yxg_20250606:增加左工位控温等待
                    {
                        TempCheck(GlobalTool.RightTec, GlobalTool.EquipSetting.TECRange, 60 * 60 * 1000, true,  TecWatchType.All, GlobalTool.LeftTec); // 1小时
                    }
                    else
                    {
                        TempCheck(GlobalTool.RightTec, GlobalTool.EquipSetting.TECRange, 60 * 60 * 1000, true, TecWatchType.Right, GlobalTool.LeftTec); // 1小时
                    }

                    #endregion

                    //if (GlobalTool.SysIni.EnableDoor)
                    //{
                    //    // 门是开启状态，直接返回不做处理
                    //    if (GlobalTool.DoorOpenState())
                    //    {
                    //        MessageBox.Show(this, "Door is open,Please check!", "Tips:");
                    //        return;
                    //    }
                    //}

                    if (!GlobalTool.GetEQAxisSafe())
                    {
                        MyMessageBox.Show("请等待轴运动完成停止后再进行操作！");
                        return;
                    }
                    if (!WorkFlow.CheckSafeDivergeR())
                    {
                        MyMessageBox.Show("发散角位置不安全，请检查！");
                        return;
                    }    
                    WorkFlow.IsRRearCamAlarm = false;
                    WorkFlow.IsLRearCamAlarm = false;

                    WorkFlow.IsPauseRecordR = false;
                    WorkFlow.IsPauseRecordL = false;

                    FrmStorage.Instance.sheetRank1.SetEnable(false);
                    FrmStorage.Instance.sheetRank2.SetEnable(false);
                    FrmStorage.Instance.sheetRank3.SetEnable(false);
                    FrmStorage.Instance.sheetRank4.SetEnable(false);

                    if (!WorkFlow.TryAcquireStartupUnloadClear(out var unloadStartupProbe, out string unloadResetReason))
                    {
                        MyMessageBox.Show(unloadResetReason);
                        return;
                    }
                    WorkFlow.ReleaseStartupUnloadClear(unloadStartupProbe);
                    AbortAutoRunThread();
                    button1.PerformClick();
                    if (AxisAlarm == true)
                    {
                        MyMessageBox.Show("机台轴异常无法自动生产！");
                        return;
                    }
                    if (WorkFlow.IsHomeDown == false)
                    {
                        MyMessageBox.Show("请先复位在进行全自动生产！");
                        return;
                    }

                    if (GlobalTool.IsLoadProductConfig1 == false)
                    {
                        MyMessageBox.Show("请先选择产品，在运行设备！");
                        return;

                    }
                    if (GlobalTool.IsLoadProductConfig2 == false)
                    {
                        MyMessageBox.Show("请先选择测试条件，在运行设备！");
                        return;

                    }
                    IsClearStop = false;
                    if (GlobalTool.RunStatus == MachineRunStatu.Homing)
                    {
                        MyMessageBox.Show("设备正在归零，请归零后在操作！");
                        GlobalTool.LogView.LogInfor("设备正在归零，请归零后在操作！", "The device is zeroing, please reset before operating！", Color.Red);
                        return;
                    }
                    if (GlobalTool.RunStatus == MachineRunStatu.Running)
                    {
                        MyMessageBox.Show("设备已经进入全自动运行中，请停止后后在操作！");
                        GlobalTool.LogView.LogInfor("设备已经进入全自动运行中，请停止后后在操作！", "The device has entered fully automatic operation. Please stop before operating！", Color.Red);
                        return;
                    }
                    GlobalTool.RunStatus = MachineRunStatu.Running;
                    if (GlobalTool.RightRoationThread != null && GlobalTool.LeftRoationThread != null)
                    {
                        if (GlobalTool.RightRoationThread.ThreadState == ThreadState.Running && GlobalTool.LeftRoationThread.ThreadState == ThreadState.Running)
                        {
                            MyMessageBox.Show("设备已经进入全自动运行中，请停止后后在操作！");
                            GlobalTool.LogView.LogInfor("设备已经进入全自动运行中，请停止后在操作！", "The device has entered fully automatic operation. Please stop before operating!", Color.Red);
                            return;
                        }
                    }
                    GlobalTool.Sheet1Use = ck1.Checked;
                    GlobalTool.Sheet2Use = ck2.Checked;
                    GlobalTool.Sheet3Use = ck3.Checked;
                    GlobalTool.Sheet4Use = ck4.Checked;
                    GlobalTool.SetOutPut(OutPutNameType.Tool_A_Air, false);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);

                    //System.Threading.Thread.Sleep(200);

                    if (GlobalTool.IsDryRunMode == false)
                    {                       
                        GlobalTool.LogView.LogInfor("上料嘴打开吸真空", "Open the feeding nozzle and suction vacuum", System.Drawing.Color.Black);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, true);
                        System.Threading.Thread.Sleep(200);
                        if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_A_Sensor) == true)
                        {

                            GlobalTool.LogView.LogInfor("上料吸嘴上有物料！", "There is material on the feeding nozzle！", Color.Red);
                            GlobalTool.RunStatus = MachineRunStatu.Alarm;
                            MyMessageBox.Show("上料吸嘴上有物料，请检查！", "Alarm", MessageBoxButtons.OK);

                            return;
                        }
                        GlobalTool.LogView.LogInfor("中吸嘴打开吸真空", "Mid nozzle Open the suction  vacuum", System.Drawing.Color.Black);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, true);
                        System.Threading.Thread.Sleep(200);
                        if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_B_Sensor) == true)
                        {

                            GlobalTool.LogView.LogInfor("中间吸嘴上有物料！", "There is material on the middle suction nozzle！", Color.Red);
                            GlobalTool.RunStatus = MachineRunStatu.Alarm;
                            MyMessageBox.Show("中间吸嘴上有物料，请检查！", "Alarm", MessageBoxButtons.OK);

                            return;
                        }

                        GlobalTool.LogView.LogInfor("下料嘴打开吸真空", "UnLoad nozzle Open the suction  vacuum", System.Drawing.Color.Black);
                        GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, true);
                        System.Threading.Thread.Sleep(200);
                        if (GlobalTool.ReadInPutStatus(InPutNameType.Tool_C_Sensor) == true)
                        {

                            GlobalTool.LogView.LogInfor("下料吸嘴上有物料！", "There is material on the UnLoad suction nozzle！", Color.Red);
                            GlobalTool.RunStatus = MachineRunStatu.Alarm;
                            MyMessageBox.Show("下料吸嘴上有物料，请检查！", "Alarm", MessageBoxButtons.OK);

                            return;
                        }

                        //检查左右平台是否有物料
                        GlobalTool.LogView.LogInfor("检查右平台是否有物料", "Right Station Open the suction  vacuum", System.Drawing.Color.Black);
                        bool chipExist = WorkFlow.CheckRightStationFlow();
                        if (chipExist)
                        {
                            GlobalTool.LogView.LogInfor("右平台有料未被吸取！", "The right station has a chip！", Color.Red);
                            MyMessageBox.Show("右平台上有物料，请检查！", "Alarm", MessageBoxButtons.OK);
                            return;
                        }
                        GlobalTool.LogView.LogInfor("检查左平台是否有物料", "Left Station Open the suction  vacuum", System.Drawing.Color.Black);
                        chipExist = WorkFlow.CheckLeftStationFlow();
                        if (chipExist)
                        {
                            GlobalTool.LogView.LogInfor("左平台有料未被吸取！", "The left station has a chip！", Color.Red);
                            MyMessageBox.Show("左平台上有物料，请检查！", "Alarm", MessageBoxButtons.OK);
                            return;
                        }
                    }
                    GlobalTool.SetOutPut(OutPutNameType.Tool_A_Vaccuum, false);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, false);
                    GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);                  
                    if (GlobalTool.ProductIni.LoadProductType == LoadLoactionType.Fishbone && GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
                    {
                        FrmFixtureInfo.Instance.btn_Update.PerformClick();
                        if (GlobalTool.ProductIni.fixtureUnLoadType == FixtureUnLoadType.CorrespondLoad)
                        {
                            if (!WorkFlow.CheckLoadUnloadRankInformation())
                            {
                                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                                MyMessageBox.Show("上、下料区配置不匹配，请确认！", "Alarm", MessageBoxButtons.OK);
                                return;
                            }
                        }
                    }

                    GlobalTool.LogView.LogInfor($"设备正在开始 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, W/O:{txt_WO.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", $"The device is starting WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, W/0:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);
                    GlobalTool.LoadLocationSever.Write("IsCheckCellExitAfterMatch," + (GlobalTool.SysIni.IsJudgFindExit ? "1" : "0"));
                    WorkFlow.LoadCameraWorkPosition();
                    GlobalTool.ParmeterSever.Write("LoadCamera," + GlobalTool.ProductIni.PreLoadCameraExpTime);
                    GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.ProductIni.DownCameraViewPartExpValue);
                    WorkFlow.SetUnLoadCamera();
                    WorkFlow.RightCameraZMoveToWorkPos();
                    WorkFlow.LeftCameraZMoveToWorkPos();
                     if (!WorkFlow.LightValue())
                     {
                         GlobalTool.RunStatus = MachineRunStatu.Alarm;
                         MyMessageBox.Show("必要光源未就绪，禁止开始拍照！", "Alarm", MessageBoxButtons.OK);
                         return;
                     }
                    GlobalTool.IsHigTestAStableEnd = false;
                    GlobalTool.IsHigTestBStableEnd = false;
                    GlobalTool.IsLowTestAStableEnd = false;
                    GlobalTool.IsLowTestAStableEnd = false;

                    try
                    {
                        int Row = (int)this.numericUpDown1.Value;
                        int Col = (int)numericUpDown2.Value;
                        WorkFlow.CurrentLoadColIndex = Col;
                        WorkFlow.CurrentLoadRowIndex = Row;
                        WorkFlow.FinalPick = 0;
                        numericUpDown3.Value = 1;
                    }
                    catch
                    { }
                    if (!WorkFlow.TryAcquireStartupUnloadClear(out var unloadResetLease, out unloadResetReason))
                    {
                        MyMessageBox.Show(unloadResetReason);
                        return;
                    }
                    try
                    {
                        GlobalTool.SNIndex = 0;
                        WorkFlow.IDIndex = 1;
                        WorkFlow.ImageIDIndex = WorkFlow.IDIndex;
                        WorkFlow.IsNeedClear = false;
                        WorkFlow.StartPartIndex = 1;
                        GlobalTool.LoadCameraWorkingStatus = LoadStationWorkingStatus.供给等待;
                        GlobalTool.LoadCameraStatus = LoadStationStatus.Ilde;
                        GlobalTool.RightRoationStatus = RoationSatationSatatus.等待位置;
                        GlobalTool.LeftRoationStatus = RoationSatationSatatus.等待位置;
                        GlobalTool.RightTestStationStatus = TestStation.等待通知测试;
                        GlobalTool.LeftTestStationStatus = TestStation.等待通知测试;
                        GlobalTool.LoadRightGantryStatus = TransportStationStatus.移动到等待位置;

                        GlobalTool.RightRoationFront.IsBackVision = false;
                        GlobalTool.RightRoationRear.IsBackVision = false;
                        GlobalTool.MidGantryStatus = TransportStationStatus.等待上一站通知取料;
                        GlobalTool.LeftRoationFront.IsBackVision = false;
                        GlobalTool.LeftRoationRear.IsBackVision = false;
                        GlobalTool.UnLoadLeftGantryStatus = TransportStationStatus.移动到等待位置;
                        GlobalTool.SetOutPut(OutPutNameType.Thimble_Cylinder, false);
                        GlobalTool.IsHigTestAStableEnd = false;
                        GlobalTool.IsHigTestBStableEnd = false;
                        GlobalTool.IsLowTestAStableEnd = false;
                        GlobalTool.IsLowTestBStableEnd = false;
                        GlobalTool.RightLoadToolAStatus.IsInCurrentStation = false;
                        GlobalTool.RightLoadToolAStatus.IsTestOver = TestOverStaus.Ilde;
                        GlobalTool.RightRoationFront.IsInCurrentStation = false;
                        GlobalTool.RightRoationFront.IsTestOver = TestOverStaus.Ilde;
                        GlobalTool.RightRoationRear.IsInCurrentStation = false;
                        GlobalTool.RightRoationRear.IsTestOver = TestOverStaus.Ilde;
                        WorkFlow.IsMaunalLoadViewInspection = true;
                        GlobalTool.LeftRoationFront.IsInCurrentStation = false;
                        GlobalTool.LeftRoationFront.IsTestOver = TestOverStaus.Ilde;
                        GlobalTool.LeftRoationRear.IsInCurrentStation = false;
                        GlobalTool.LeftRoationRear.IsTestOver = TestOverStaus.Ilde;
                        WorkFlow.IsMaunalOperation = false;
                        GlobalTool.MidLoadToolBStatus.IsInCurrentStation = false;
                        GlobalTool.MidLoadToolBStatus.IsTestOver = TestOverStaus.Ilde;

                        GlobalTool.LeftUnLoadToolCStatus.IsInCurrentStation = false;
                        GlobalTool.LeftUnLoadToolCStatus.IsTestOver = TestOverStaus.Ilde;

                        WorkFlow.LeftATestInfor.Clear();
                        WorkFlow.LeftBTestInfor.Clear();
                        WorkFlow.RightATestInfor.Clear();
                        WorkFlow.RightBTestInfor.Clear();
                        WorkFlow.LoadInfor.Clear();
                        WorkFlow.MidUnLoad_LoadInfor.Clear();
                    }
                    finally { WorkFlow.ReleaseStartupUnloadClear(unloadResetLease); }

                    if (txtWaferNo.Text == "")
                    {
                        MessageBox.Show("Pls Input Correct Wafer ID,Illegal Wafer ID or Wafer ID is Empty,This System Cantnot Start AutoRun");
                        return;
                    }
                    if (txtLotNo.Text == "")
                    {
                        MessageBox.Show("Pls Input Correct MES Lot,Illegal MES Lot or MES Lot is Empty,This System Cantnot Start AutoRun");
                        return;
                    }
                    if (txtOpID.Text == "")
                    {
                        MessageBox.Show("Pls Input Correct Op ID,Illegal Op ID or Op ID is Empty,This System Cantnot Start AutoRun");
                        return;
                    }
                    if (txt_WO.Text == "")
                    {
                        MessageBox.Show("Pls Input Correct Work Order,Illegal Work Order or Work Order is Empty,This System Cantnot Start AutoRun");
                        return;
                    }
                    if (txt_Pn.Text == "")
                    {
                        MessageBox.Show("Pls Input Correct PartNumber,Illegal PartNumber or PartNumber is Empty,This System Cantnot Start AutoRun");
                        return;
                    }
                    if (txt_BarID.Text == "")
                    {
                        //MessageBox.Show("Pls Input Correct Bar ID,Illegal Bar ID or Bar ID is Empty,This System Cantnot Start AutoRun");
                        //return;
                    }
                    EnableUI(false); // zxf 20241202
                    GlobalTool.DataSavePathString2 = string.Format("{0}\\{1}", new object[] { GlobalTool.ProductName, txtWaferNo.Text.Trim() });

                    WorkFlow.TotoalTestItemValue.Clear();
                    for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                    {
                        try
                        {
                            WorkFlow.TotoalTestItemValue.Add(Enum.GetNames(typeof(TestItemName))[i], new List<string>());
                            WorkFlow.TotoalTestItemValue.Add(Enum.GetNames(typeof(TestItemName))[i] + "_2", new List<string>());
                        }
                        catch
                        { }
                    }

                    GlobalTool.DeviceInfor = STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo;
                    GlobalTool.LotNo = txtLotNo.Text;
                    GlobalTool.Wafer = txtWaferNo.Text;
                    GlobalTool.OpName = txtOpID.Text;
                    GlobalTool.TypeString = txt_WO.Text;
                    GlobalTool.BarID = txt_BarID.Text;
                    GlobalTool.Pn = txt_Pn.Text;
                    FrmDataShow.Instance.lbOpID.Text = txtOpID.Text;
                    FrmDataShow.Instance.lbLot.Text = txtLotNo.Text;
                    FrmDataShow.Instance.lbType.Text = txt_WO.Text;
                    FrmDataShow.Instance.lbWafter.Text = txtWaferNo.Text;

                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), GlobalTool.SysIni.LeftPinZSafePostition, 1, true);
                    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), GlobalTool.SysIni.RightPinZSafePostition, 1, true);                  
                    WorkFlow.MidToolAlarmMsg = "";
                    WorkFlow.LeftToolAlarmMsg = "";
                    if (MyMessageBox.Show("确认设备已准备好？系统即将自动运行", "", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    {

                        GlobalTool.RunStatus = MachineRunStatu.Stop;
                        GlobalTool.IsAutoRun = false;
                       
                        return;
                    }
                    if ( GlobalTool.EquipSetting.SMUType != eSMUType.None)
                    {
                        GlobalTool.RightSMU.SMUCommonSetting();
                        if (!GlobalTool.RightSMU.IsInitial)
                        {
                            string msg1 = "源表初始化异常！请联系工程师检查！";
                            string Enmsg1 = "Source table initialization exception! Please contact the engineer to check";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg1 : Enmsg1, STD_IFrameWork.eTitleType.NoError);
                            GlobalTool.LogView.LogInfor(msg1, Enmsg1, Color.Red);
                            GlobalTool.RunStatus = MachineRunStatu.Stop;
                            GlobalTool.IsAutoRun = false;
                            return; // TODO:ZXF
                        }
                    }

                     if (GlobalTool.EQGoToSafePostion() == false) return;
                    GlobalTool.CouppingAxisToSafe();
                    try
                    {
                        if (手动操作.Instance.IsHandleCreated)
                        {
                            if (手动操作.Instance.IsDisposed == false)
                            {
                                手动操作.Instance.Dispose();
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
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

                    try
                    {
                        if (MatrixSwitchConfig.Instance.IsHandleCreated)
                        {
                            if (MatrixSwitchConfig.Instance.IsDisposed == false)
                            {
                                MatrixSwitchConfig.Instance.Dispose();
                            }
                        }
                    }
                    catch
                    { }
                    string msg = "设备自动复位中.........";
                    string Enmsg = "The device is automatically resetting.........";
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.NoError);
                    GlobalTool.IsAutoRun = true;                  
                    WorkFlow.IsZAxisHomeDown = false;
                    if (WorkFlow.IsNeedResetAll)
                    {
                        WorkFlow.AllReset();
                    }
                    else
                    {
                        WorkFlow.AllResetAxisZ();
                    }

                    DateTime dt = DateTime.Now;
                    while (true)
                    {
                        Thread.Sleep(500);
                        if (DateTime.Now.Subtract(dt).TotalMinutes > 3)
                        {
                            msg = "系统自动归位超时！";
                            Enmsg = "The system's automatic reset timed out!";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.NoError);
                            btnStart.Enabled = true;
                            return;
                        }
                        if (WorkFlow.IsZAxisHomeDown) break;
                        if (!GlobalTool.IsAutoRun)
                        {
                            msg = "设备已停止！";
                            Enmsg = "The device has stopped!";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.NoError);
                            btnStart.Enabled = true;
                            return;
                        }
                        Application.DoEvents();
                    }
                    //Brain 20241124
                    if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
                    {
                        for (int i = 0; i <FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                        {
                            FrmFixtureInfo.Instance.LoadFishBoneInfor[i].ResetUI();
                        }
                    }
                    if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
                    {
                        for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadFishBoneInfor.Count; i++)
                        {
                            FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].ResetUI();
                        }
                    }
                    cLMTWebApi.PreTestPartCOSDataInfors.Clear();
                    cLMTWebApi.PreTestPartCOSSNInfors.Clear();

                    // 开始生产前上下料载台进行扫码和松螺丝
                    //var result = await Prepare();
                    //if (result == false)
                    //{
                    //    GlobalTool.IsAutoRun = false;
                    //    return;
                    //}

                    // 老化后测试要检查上料鱼骨夹具的条码是否老化前已经测试过

                    GlobalTool.RunStatus = MachineRunStatu.Running;
                    GlobalTool.OutsideAlarm = false;

                    WorkFlow.TotalDataDBSavePath = "";
                    if (!WorkFlow.TryEnableAutomaticUnloadDispatch())
                    {
                        WorkFlow.ActionTriggerPause("下料状态未确认，禁止启动", "Cannot start with unresolved unload ownership");
                        return;
                    }
                    MainThreadManualResetEvent.Set();
                    GlobalTool.TecAutoRunWatchResetEvent_RS.Set();
                    GlobalTool.TecAutoRunWatchResetEvent_LS.Set();

                    msg = "设备自动生产中.........";
                    Enmsg = "In the automatic production of equipment";
                    STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.NoError);
                    GlobalTool.LogView.LogInfor("设备自动生产开始", "Automatic production of equipment begins", Color.Black);
                    GlobalTool.SystemFileStarTime = GlobalTool.SystemStarTime;
                    #region Semight Production For AAVS
                    ProductionInfo productionInfo = new ProductionInfo();
                    productionInfo.BatchNo = GlobalTool.LotNo;
                    productionInfo.WaferNo = GlobalTool.Wafer;
                    productionInfo.ProductType = GlobalTool.TypeString;
                    productionInfo.DeviceId = STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo;
                    productionInfo.OperatorId = GlobalTool.OpName;
                    if (GlobalTool.productionService != null)
                    {
                        if (GlobalTool.EquipSetting.EnableAAVS)
                        {
                            GlobalTool.productionService.InitializeCurrentMonthDatabase();
                            GlobalTool.productionService.StartProduction(productionInfo);
                        }
                    }
                    #endregion
                    GlobalTool.RD_DataPath = string.Format("D:\\生产数据\\{0}\\{1}_{2}_L{3}R{4}\\{5}",
                        new object[] { GlobalTool.LotNo, GlobalTool.Wafer, GlobalTool.TypeString, GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA, GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA, GlobalTool.SystemFileStarTime });

                    GlobalTool.IsAutoRun = true;   
                    GlobalTool.LoadCameraThread = new Thread(new ThreadStart(RunLoadCameraThread));
                    GlobalTool.LoadRightGantryThread = new Thread(new ThreadStart(RunLoadThread));
                    GlobalTool.MidGantryThread = new Thread(new ThreadStart(RunMidTransThread));
                    GlobalTool.RightRoationThread = new Thread(new ThreadStart(RunRightRotationThread));
                    GlobalTool.UnLoadLeftGantry = new Thread(new ThreadStart(RunUnLoadThread));
                    GlobalTool.LeftRoationThread = new Thread(new ThreadStart(RunLeftRoationThread));

                    WorkFlow.CyTimeCount.Restart();

                    GlobalTool.LoadCameraThread.IsBackground = true;
                    GlobalTool.LoadCameraThread.Start();

                    GlobalTool.LoadRightGantryThread.IsBackground = true;
                    GlobalTool.LoadRightGantryThread.Start();

                    WorkFlow.LocationEvent.Set();
                    WorkFlow.SaveEvent.Set();

                    GlobalTool.MidGantryThread.IsBackground = true;
                    GlobalTool.MidGantryThread.Start();

                    GlobalTool.UnLoadLeftGantry.IsBackground = true;
                    GlobalTool.UnLoadLeftGantry.Start();

                    GlobalTool.RightRoationThread.IsBackground = true;
                    GlobalTool.RightRoationThread.Start();

                    GlobalTool.LeftRoationThread.IsBackground = true;
                    GlobalTool.LeftRoationThread.Start();



                    //GlobalTool.StartTecAutoRunWatch();


                    GlobalTool.RunStatus = MachineRunStatu.Running;
                    btnStart.BackColor = Color.Yellow;

                    GlobalTool.DownCameraInformation.IsRecvieData = false;
                    GlobalTool.DownCameraInformation.OffSetAngle = 0;
                    GlobalTool.DownCameraInformation.OffSetX = 0;
                    GlobalTool.DownCameraInformation.OffSetY = 0;

                    GlobalTool.LoadCameraInformation.IsRecvieData = false;
                    GlobalTool.LoadCameraInformation.OffSetAngle = 0;
                    GlobalTool.LoadCameraInformation.OffSetX = 0;
                    GlobalTool.LoadCameraInformation.OffSetY = 0;

                    GlobalTool.RightForntCameraInformation.IsRecvieData = false;
                    GlobalTool.RightForntCameraInformation.OffSetAngle = 0;
                    GlobalTool.RightForntCameraInformation.OffSetX = 0;
                    GlobalTool.RightForntCameraInformation.OffSetY = 0;

                    GlobalTool.RightRearCameraInformation.IsRecvieData = false;
                    GlobalTool.RightRearCameraInformation.OffSetAngle = 0;
                    GlobalTool.RightRearCameraInformation.OffSetX = 0;
                    GlobalTool.RightRearCameraInformation.OffSetY = 0;


                    GlobalTool.LeftForntCameraInformation.IsRecvieData = false;
                    GlobalTool.LeftForntCameraInformation.OffSetAngle = 0;
                    GlobalTool.LeftForntCameraInformation.OffSetX = 0;
                    GlobalTool.LeftForntCameraInformation.OffSetY = 0;

                    GlobalTool.LeftRearCameraInformation.IsRecvieData = false;
                    GlobalTool.LeftRearCameraInformation.OffSetAngle = 0;
                    GlobalTool.LeftRearCameraInformation.OffSetX = 0;
                    GlobalTool.LeftRearCameraInformation.OffSetY = 0;

                    WorkFlow.ToolAPickErrorCount = 0;
                    WorkFlow.RightStationRearViewErrorCount = 0;
                    WorkFlow.RightStationForntViewErrorCount = 0;
                    WorkFlow.ToolBPickErrorCount = 0;
                    WorkFlow.LeftStationRearViewErrorCount = 0;
                    WorkFlow.LeftStationForntViewErrorCount = 0;
                    WorkFlow.ToolCPickErrorCount = 0;
                    WorkFlow.DownCamerViewErrorCount = 0;
                    WorkFlow.RWstAngleLargeCount = 0;
                    WorkFlow.LWstAngleLargeCount = 0;
                    WorkFlow.RightStationFlowErrorCount = 0;
                    WorkFlow.LeftStationFlowErrorCount = 0;

                    WorkFlow.LoadLocationFailCount = 0;
                    //btnStart.Tag = "暂   停";
                    //if (MultiLanguage.DefaultLanguage == "en")
                    //{
                    btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Pause))/*"Pause"*/;
                    //}
                    //else
                    //{
                    //    btnStart.Text = "暂   停";
                    //}
                  

                }
                else
                {
                    if (btnStart.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Pause))/*btnStart.Tag.ToString() == "暂   停"*/)
                    {
                        GlobalTool.TecAutoRunWatchResetEvent_RS.Reset();
                        GlobalTool.TecAutoRunWatchResetEvent_LS.Reset();

                        WorkFlow.PauseAutomaticUnloadDispatch();
                        MainThreadManualResetEvent.Reset();
                        GlobalTool.RunStatus = MachineRunStatu.Pause;
                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "设备暂停中.........": "The device is temporarily suspended", STD_IFrameWork.eTitleType.NoError);
                        GlobalTool.LogView.LogInfor($"设备自动生产被暂停 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ", $"The automatic production of the equipment has been suspended  starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ", Color.Black);
                        //btnStart.Tag = "继   续";
                        //if (MultiLanguage.DefaultLanguage == "en")
                        //{
                        btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Resume))/*"Continue"*/;
                        //}
                        //else
                        //{
                        //    btnStart.Text = "继   续";
                        //}
                        btnStart.BackColor = Color.Green;

                        WorkFlow.IsPauseRecordR = false;
                        WorkFlow.IsPauseRecordL = false;
                    }
                    else
                    {
                        if (!GlobalTool.SetDoorStatus(true))
                        {
                            return;
                        }
                        if (btnStart.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Resume))/*btnStart.Tag.ToString() == "继   续"*/)
                        {
                            if (GlobalTool.SysIni.EnableDoor)
                            {
                                // 门是开启状态，直接返回不做处理
                                if (GlobalTool.DoorOpenState())
                                {
                                    MessageBox.Show(this, "Door is open,Please check!", "Tips:");
                                    return;
                                }
                            }                          

                            GlobalTool.LogView.LogInfor($"设备继续 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", $"The device is resuming WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);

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

                                if (MatrixSwitchConfig.Instance.IsHandleCreated)
                                {
                                    if (MatrixSwitchConfig.Instance.IsDisposed == false)
                                    {
                                        MatrixSwitchConfig.Instance.Dispose();
                                    }
                                }
                            }
                            catch
                            { }

                            GlobalTool.RD_DataPath = string.Format("D:\\生产数据\\{0}\\{1}_{2}_L{3}R{4}\\{5}",
                                new object[] { GlobalTool.LotNo, GlobalTool.Wafer, GlobalTool.TypeString, GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA, GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA, GlobalTool.SystemFileStarTime });

                            if (!GlobalTool.GetEQAxisSafe()) return;

                            if (!WorkFlow.CheckSafeDivergeR())
                            {
                                MyMessageBox.Show("发散角位置不安全，请检查！"); return;
                            }
                            if (cbbProductList.Text == "")
                            {
                                MyMessageBox.Show("请先选择产品，在运行设备！");
                                return;
                            }

                            if (!GlobalTool.CheckOptics(DATAStation.LeftStage))
                            {
                                MyMessageBox.Show("左平台衰减片异常，请核对后继续！");
                                GlobalTool.IsLoadProductConfig2 = false;
                                return;
                            }

                            if (!GlobalTool.CheckOptics(DATAStation.RightStage))
                            {
                                MyMessageBox.Show("右平台衰减片异常，请核对后继续！");
                                GlobalTool.IsLoadProductConfig2 = false;
                                return;
                            }


                            if (GlobalTool.LeftTestStationStatus == TestStation.数据测试中 || GlobalTool.RightTestStationStatus == TestStation.数据测试中)
                            {
                                MyMessageBox.Show("请等待当前测试完成后，再继续!");
                                return;
                            }

                            STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "继续全自动测试！检查状态中": "Continue with fully automated testing! Checking status", STD_IFrameWork.eTitleType.NoError);

                             if (!WorkFlow.LightValue())
                             {
                                 GlobalTool.RunStatus = MachineRunStatu.Alarm;
                                 MyMessageBox.Show("必要光源未就绪，禁止继续拍照！", "Alarm", MessageBoxButtons.OK);
                                 return;
                             }

                            GlobalTool.ParmeterSever.Write("LoadCamera," + GlobalTool.ProductIni.PreLoadCameraExpTime);
                            GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.ProductIni.DownCameraViewPartExpValue);
                           

                            if (ReJugdgCountiunNG() == false)
                            {
                                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                                return;
                            }
                            if (AxisAlarm == true)
                            {
                                MyMessageBox.Show("机台轴异常无法自动生产！");
                                return;
                            }
                            if (WorkFlow.IsHomeDown == false)
                            {
                                MyMessageBox.Show("请先复位在进行全自动生产！");
                                return;
                            }

                            #region 系统恢复安全位置

                            GlobalTool.LogView.LogInfor("系统Z轴回到安全位置", "The Z-axis of the system returns to the safe position", Color.Black);
                            bool MotionDonePinA = false;
                            bool MotionDonePinB = false;
                            bool MotionDoneToolA = false;
                            bool MotionDoneToolC = false;
                            bool MotionDoneToolB = false;
                            while (true)
                            {
                                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref MotionDonePinA);
                                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref MotionDonePinB);
                                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref MotionDoneToolA);
                                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref MotionDoneToolB);
                                GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref MotionDoneToolC);
                                if (MotionDoneToolB && MotionDoneToolA && MotionDoneToolC && MotionDonePinA && MotionDonePinB)
                                    break;
                            }

                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition);
                            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition);
                            GlobalTool.LogView.LogInfor("吸嘴轴回安全位置", "Return the suction nozzle shaft to the safe position", Color.Black);
                            WorkFlow.PinGoSafekPos(DATAStation.LeftStage, RotationType.A);
                            WorkFlow.PinGoSafekPos(DATAStation.RightStage, RotationType.A);
                            GlobalTool.LogView.LogInfor("探针轴回安全位置", "Probe axis returns to safe position", Color.Black);
                            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
                            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);
                            GlobalTool.LogView.LogInfor("清洁气缸回安全位置", "Clean the cylinder and return it to a safe position", Color.Black);

                      

                            var status4 = GlobalTool.ReadInPutStatus(InPutNameType.右平台探针安全信号, 3, 2, 20);
                            var status5 = GlobalTool.ReadInPutStatus(InPutNameType.左平台探针安全信号, 3, 2, 20);

                            if ((status4 || status5))
                            {
                                MyMessageBox.Show("探针组件不在安全位置！请排查安全信号");
                                GlobalTool.LogView.LogInfor("探针组件不在安全位置！请排查", "The probe component is not in a safe position! Please investigate", Color.Red);
                                return;
                            }

                             if (GlobalTool.EQGoToSafePostion() == false) return;

                            #endregion

                            string msg= Properties.Settings.Default.DefaultLanguage == "" ? "耦合模组回安全位置！请稍等..." :"The coupling module has returned to its safe position! Please wait...";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(msg, STD_IFrameWork.eTitleType.NoError);
                            WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.LIV);
                            WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.LIV);
                            msg = Properties.Settings.Default.DefaultLanguage == "" ? "系统状态恢复完成，继续全自动测试！" : "System state recovery completed, continue with fully automated testing";
                            STD_IFrameWork.cFrameWork.SetTitleInfo(msg, STD_IFrameWork.eTitleType.NoError);
                            GlobalTool.LogView.LogInfor("系统状态恢复完成，继续全自动测试", "System state recovery completed, continue with fully automated testing", Color.Black);
                            if (WorkFlow.MidToolAlarmMsg != "")
                            {
                                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Vaccuum, false);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, true);
                                System.Threading.Thread.Sleep(100);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_B_Air, false);

                                GlobalTool.RightRoationFront.IsInCurrentStation = false;
                                GlobalTool.RightRoationRear.IsInCurrentStation = false;
                                GlobalTool.RightRoationStatus = RoationSatationSatatus.等待位置;

                                WorkFlow.MidToolAlarmMsg = "";
                            }
                            if (WorkFlow.LeftToolAlarmMsg != "")
                            {
                                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Vaccuum, false);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, true);
                                Thread.Sleep(100);
                                GlobalTool.SetOutPut(OutPutNameType.Tool_C_Air, false);

                                GlobalTool.LeftRoationFront.IsInCurrentStation = false;
                                GlobalTool.LeftRoationRear.IsInCurrentStation = false;
                                GlobalTool.LeftRoationStatus = RoationSatationSatatus.等待位置;

                                WorkFlow.LeftToolAlarmMsg = "";
                            }
                            if (WorkFlow.IsNeedClear == true)
                            {
                                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "系统进行清料......" : "The system performs material cleaning", STD_IFrameWork.eTitleType.AlrmError);
                                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition);
                                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.CarryX1SafePostition, 1, false);
                            }

                            if (WorkFlow.IsNeedOperationDoubleConfrim == true)
                            {
                                GlobalTool.LoadCameraStatus = LoadStationStatus.Ilde;
                                WorkFlow.IsNeedOperationDoubleConfrim = false;
                                WorkFlow.LocationEvent.Set();
                            }
                            GlobalTool.TecAutoRunWatchResetEvent_RS.Set();
                            GlobalTool.TecAutoRunWatchResetEvent_LS.Set();

                             if (!WorkFlow.TryEnableAutomaticUnloadDispatch())
                             {
                                 WorkFlow.ActionTriggerPause("下料状态未确认，禁止恢复", "Cannot resume with unresolved unload ownership");
                                 return;
                             }
                             MainThreadManualResetEvent.Set();

                            GlobalTool.RunStatus = MachineRunStatu.Running;
                            GlobalTool.OutsideAlarm = false;
                            if (GlobalTool.LoadCameraStatus == LoadStationStatus.Ilde)
                            {
                                WorkFlow.LocationEvent.Set();
                            }

                            if (GlobalTool.LoadRightGantryStatus == TransportStationStatus.等待上一站通知取料)
                            {
                                System.Threading.Thread.Sleep(10);
                                if (GlobalTool.LoadRightGantryStatus == TransportStationStatus.等待上一站通知取料)
                                {
                                    GlobalTool.LoadCameraStatus = LoadStationStatus.Ilde;
                                    WorkFlow.LocationEvent.Set();
                                }
                            }

                            GlobalTool.IsContinue = true;
                            btnStart.Text = MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_Pause));
                            //btnStart.Tag = "暂   停";
                            //if (MultiLanguage.DefaultLanguage == "en")
                            //{
                            //    btnStart.Text = "Pause";
                            //}
                            //else
                            //{
                            //    btnStart.Text = "暂   停";
                            //}
                            btnStart.BackColor = Color.Yellow;
                            #region Semight AAVS
                            //恢复生产时进行ErrorCode的复位
                            if (GlobalTool.productionService != null)
                            {
                                if (GlobalTool.EquipSetting.EnableAAVS)
                                {
                                    if (string.IsNullOrEmpty(GlobalTool.CurrentAlarmInfo.ErrorDescription) == false)
                                        if (string.IsNullOrEmpty(GlobalTool.CurrentAlarmInfo.ErrorCode) == false)
                                            GlobalTool.productionService.ResumeAlarm(GlobalTool.CurrentAlarmInfo.ErrorCode, GlobalTool.CurrentAlarmInfo.ErrorDescription);
                                    GlobalTool.CurrentAlarmInfo.ErrorCode = "";
                                    GlobalTool.CurrentAlarmInfo.ErrorDescription = "";
                                }
                            }
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
            finally
            {
                btnStart.Enabled = true;
            }
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            this.CloseButton = false;

        }

        private void btnMute_Click(object sender, EventArgs e)
        {
            try
            {
                ClearCount = 5;
                GlobalTool.RunStatus = MachineRunStatu.Alarm;
                WorkFlow.ActionTriggerPause("提示是否结束档案！", "Confirm whether to end production!");
                var dialog = MyMessageBox.Show("是否【结束】当前档案？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                switch (dialog)
                {
                    case DialogResult.Cancel:
                        GlobalTool.RunStatus = MachineRunStatu.Running;
                        GlobalTool.IsJudgkillCurrentProduct = false;
                        break;
                    case DialogResult.Yes:
                        GlobalTool.RunStatus = MachineRunStatu.Running;
                        GlobalTool.IsJudgkillCurrentProduct = true;
                        WorkFlow.IsNeedClear = true;
                        //EnableUI(true); // zxf 20241202
                        break;
                    case DialogResult.No:
                        GlobalTool.RunStatus = MachineRunStatu.Running;
                        GlobalTool.IsJudgkillCurrentProduct = false;
                        WorkFlow.IsNeedClear = true;
                        break;
                }
                #region Semight AAVS
                //函数结束后增加 设备结束处理
                if (GlobalTool.productionService != null)
                {
                    if (GlobalTool.EquipSetting.EnableAAVS)
                    {
                        if (string.IsNullOrEmpty(GlobalTool.CurrentAlarmInfo.ErrorDescription) == false)
                            if (string.IsNullOrEmpty(GlobalTool.CurrentAlarmInfo.ErrorCode) == false)
                                GlobalTool.productionService.ResumeAlarm(GlobalTool.CurrentAlarmInfo.ErrorCode, GlobalTool.CurrentAlarmInfo.ErrorDescription);
                        GlobalTool.CurrentAlarmInfo.ErrorDescription = "";
                        GlobalTool.productionService.EndProduction();
                        if (GlobalTool.productionService != null)
                            GlobalTool.productionService.EndProduction();
                    }
                }
                #endregion
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            //GlobalTool.RightAlgorithm.LIVTestCalIthFine(1);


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
            if (cFrameWork.UserInforData.power!= "Administrators")
            {
                if (GlobalTool.SetDoorStatus(true)==false)
                {
                    return;
                }
            }
            手动操作.Instance.Show();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsRDTestMode)
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "file|*.xml";
                dialog.InitialDirectory = @"C:\TestPlanConfig\TestPlan";
                Directory.CreateDirectory(@"C:\TestPlanConfig\TestPlan");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textBox8.Text = dialog.SafeFileName.Split('.')[0];
                    if (cbbProductList.Text == "") return;
                    GlobalTool.CurrentRdTestPlan = SteXmlSerializer.EntityFromXmlFile<TestPlanMode>(dialog.FileName);
                    if (GlobalTool.CurrentRdTestPlan == null || GlobalTool.CurrentRdTestPlan.TestQueues.Count <= 0)
                    {
                        MyMessageBox.Show("研发测试条件载入失败，请检查！");
                        return;
                    }

                    Screen[] sc = Screen.AllScreens;
                    for (int i = 0; i < Screen.AllScreens.Length; i++)
                    {
                        if (sc[i].Primary == false)
                        {
                            RDFrmDataShow.Instance.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                        }
                    }

                    RDFrmDataShow.Instance.Show();
                    RDFrmDataShow.Instance.RightLIVChart.RD_InitialPanel();
                    RDFrmDataShow.Instance.LeftLIVChart.RD_InitialPanel();

                    RDFrmDataShow.Instance.LeftEA_PDChart.RD_InitialEA_PDPanel();
                    RDFrmDataShow.Instance.RightEA_PDChart.RD_InitialEA_PDPanel();

                    RDFrmDataShow.Instance.RightOSAChart.RD_InitialPanel1();
                    RDFrmDataShow.Instance.LeftOSAChart.RD_InitialPanel1();
                    //SOA
                    RDFrmDataShow.Instance.RightSOAChart.RD_InitialSOAPanel();
                    RDFrmDataShow.Instance.LeftSOAChart.RD_InitialSOAPanel();
                    //LR 
                    RDFrmDataShow.Instance.ucChart1.RD_InitialIRPanel();
                    RDFrmDataShow.Instance.ucChart1.RD_InitialIRPanel();


                    GlobalTool.ReslutView.Clear();
                    GlobalTool.ReslutView.Add(DATAStation.RightStage, RDFrmDataShow.Instance.dataGridView2);
                    GlobalTool.ReslutView.Add(DATAStation.LeftStage, RDFrmDataShow.Instance.dataGridView3);

                    RDFrmDataShow.Instance.dataGridView2.Rows.Clear();
                    RDFrmDataShow.Instance.dataGridView3.Rows.Clear();
                    RDFrmDataShow.Instance.dataGridView1.Columns.Clear();
                    RDFrmDataShow.Instance.dataGridView4.Columns.Clear();

                    RDFrmDataShow.Instance.dataGridView2.Rows.Add(new object[] { "Index", "", "" });
                    RDFrmDataShow.Instance.dataGridView3.Rows.Add(new object[] { "Index", "", "" });
                    RDFrmDataShow.Instance.dataGridView2.Rows.Add(new object[] { "Station", "", "" });
                    RDFrmDataShow.Instance.dataGridView3.Rows.Add(new object[] { "Station", "", "" });
                    RDFrmDataShow.Instance.dataGridView2.Rows.Add(new object[] { "SN", "", "" });
                    RDFrmDataShow.Instance.dataGridView3.Rows.Add(new object[] { "SN", "", "" });
                    RDFrmDataShow.Instance.dataGridView2.Rows.Add(new object[] { "StartTime", "", "" });
                    RDFrmDataShow.Instance.dataGridView3.Rows.Add(new object[] { "StartTime", "", "" });
                    RDFrmDataShow.Instance.dataGridView2.Rows.Add(new object[] { "EndTime", "", "" });
                    RDFrmDataShow.Instance.dataGridView3.Rows.Add(new object[] { "EndTime", "", "" });

                    RDFrmDataShow.Instance.dataGridView1.Columns.Add("序列", "Index");
                    RDFrmDataShow.Instance.dataGridView4.Columns.Add("序列", "Index");
                    RDFrmDataShow.Instance.dataGridView1.Columns.Add("工位", "Station");
                    RDFrmDataShow.Instance.dataGridView4.Columns.Add("工位", "Station");
                    RDFrmDataShow.Instance.dataGridView1.Columns.Add("SN", "SN");
                    RDFrmDataShow.Instance.dataGridView4.Columns.Add("SN", "SN");
                    RDFrmDataShow.Instance.dataGridView1.Columns.Add("StartTime", "StartTime");
                    RDFrmDataShow.Instance.dataGridView4.Columns.Add("StartTime", "StartTime");
                    RDFrmDataShow.Instance.dataGridView1.Columns.Add("EndTime", "EndTime");
                    RDFrmDataShow.Instance.dataGridView4.Columns.Add("EndTime", "EndTime");

                    GlobalTool.RightTestItem.Clear();
                    GlobalTool.LeftTestItem.Clear();

                    for (int i = 0; i < GlobalTool.CurrentRdTestPlan.TestItemList.Count; i++)
                    {
                        var item = GlobalTool.CurrentRdTestPlan.TestItemList[i];
                        switch (item.TestStation)
                        {
                            case Global.eWorkStation.Right:
                                RDFrmDataShow.Instance.dataGridView2.Rows.Add(new object[] { item.ItemName, "", "" });
                                RDFrmDataShow.Instance.dataGridView1.Columns.Add(item.ItemName, item.ItemName);
                                if (!GlobalTool.RightTestItem.ContainsKey(item.ItemName))
                                {
                                    GlobalTool.RightTestItem.Add(item.ItemName, -9999);
                                }
                                break;
                            case Global.eWorkStation.Left:
                                RDFrmDataShow.Instance.dataGridView3.Rows.Add(new object[] { item.ItemName, "", "" });
                                RDFrmDataShow.Instance.dataGridView4.Columns.Add(item.ItemName, item.ItemName);
                                if (!GlobalTool.LeftTestItem.ContainsKey(item.ItemName))
                                {
                                    GlobalTool.LeftTestItem.Add(item.ItemName, -9999);
                                }
                                break;
                        }
                    }

                    GlobalTool.RightSMU.SMUCommonSetting();
                    if (!GlobalTool.RightSMU.IsInitial)
                    {
                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? "源表初始化异常！请联系工程师检查！": "Source table initialization exception! Please contact the engineer for inspection！", STD_IFrameWork.eTitleType.NoError);
                        GlobalTool.LogView.LogInfor("源表初始化异常！请联系工程师检查！", "Source table initialization exception! Please contact the engineer for inspection！", Color.Red);
                        GlobalTool.RunStatus = MachineRunStatu.Stop;
                        GlobalTool.IsLoadProductConfig2 = false;
                        return;
                    }

                    label2.Focus();
                    MyMessageBox.Show("研发测试条件载入成功！");
                }
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (GlobalTool.EquipSetting.IsRDTestMode)
            {
                TestPlanConfiguration.FrmTestPlan frm = new TestPlanConfiguration.FrmTestPlan();
                Screen[] sc = Screen.AllScreens;
                for (int i = 0; i < Screen.AllScreens.Length; i++)
                {
                    if (sc[i].Primary == false)
                    {
                        frm.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                    }
                }
                frm.Show();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            GlobalTool.EquipSetting.IsCheckDoorAlarm = checkBox1.Checked;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位后再载入产品！");
                return;
            }
            if (button6.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_SelectFile)))
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.InitialDirectory = GlobalTool.ProductionCofigDir.ToString();
                dialog.Filter = "file|*.xml";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GlobalTool.ProductIni = null;
                    this.cbbProductList.Text = dialog.SafeFileName.Replace("xml", "").Trim('.').Trim();
                    if (cbbProductList.Text == "") return;
                    IAutomationDevice.mGlobal.ToTryLoad<ProducConfiguration>(ref GlobalTool.ProductIni, dialog.FileName);
                    GlobalTool.ProductFullName = dialog.FileName;
                    GlobalTool.ProductName = cbbProductList.Text;

                    if (string.IsNullOrEmpty(txtWaferNo.Text.Trim()))
                    {
                        GlobalTool.DataSavePathString2 = string.Format("{0}\\{1}", new object[] { GlobalTool.ProductName, "Test" });
                    }
                    else
                    {
                        GlobalTool.DataSavePathString2 = string.Format("{0}\\{1}", new object[] { GlobalTool.ProductName, txtWaferNo.Text.Trim() });
                    }

                    GlobalTool.ProductFilePath = dialog.FileName;
                    cbbProductList.Enabled = false;

                    try
                    {
                        if (GlobalTool.SysIni.DataSavePath != string.Empty) GlobalTool.DataSavePathString = GlobalTool.SysIni.DataSavePath;
                        Directory.CreateDirectory(GlobalTool.DataSavePathString);
                    }
                    catch
                    { }
                    if (GlobalTool.ProductIni.IsAutoChangeVisionProject && !string.IsNullOrEmpty(GlobalTool.ProductIni.CurrentVisionProjectName))
                    {
                        GlobalTool.IsVisionProjectChangeOk = false;
                        GlobalTool.IsVisionProjectChangeRevice = false;
                        GlobalTool.ParmeterSever.Write("LoadProject," + GlobalTool.ProductIni.CurrentVisionProjectName);
                        DateTime StartTime = DateTime.Now;
                        while (true)
                        {
                            // Application.DoEvents();
                            if (GlobalTool.IsVisionProjectChangeRevice)
                            {
                                if (GlobalTool.IsVisionProjectChangeOk == true)
                                {
                                    MyMessageBox.Show("视觉方案切换成功！");
                                    break;
                                }
                            }

                            if (DateTime.Now.Subtract(StartTime).TotalSeconds > 10)
                            {
                                MyMessageBox.Show("视觉方案切换失败！");
                                break;
                            }
                        }
                        Thread.Sleep(10);
                    }

                    try
                    {
                        if (!GlobalTool.IsOffLine)
                        {
                            Task.Run(() =>
                            {
                                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.ProductIni.DownCameraViewPartExpValue);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("LoadCamera," + GlobalTool.ProductIni.PreLoadCameraExpTime);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("RightFrontCamera," + GlobalTool.ProductIni.RightFrontCameraExpTime);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("RightRearCamera," + GlobalTool.ProductIni.RightRearCameraExpTime);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("LeftFrontCamera," + GlobalTool.ProductIni.LeftFrontCameraExpTime);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("LeftRearCamera," + GlobalTool.ProductIni.LeftRearCameraExpTime);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("LoadAuxCamera," + GlobalTool.ProductIni.RoughLoadCameraExpTime);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("DieSizeH," + GlobalTool.ProductIni.DieSizeHeight);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.ParmeterSever.Write("DieSizeW," + GlobalTool.ProductIni.DieSizeWidth);
                                System.Threading.Thread.Sleep(500);
                                GlobalTool.LoadLocationSever.Write("IsCheckCellExitAfterMatch," + (GlobalTool.SysIni.IsJudgFindExit ? "1" : "0"));

                            });
                        }
                    }
                    catch (Exception exp)
                    {
                        GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                    }

                    WorkFlow.GetMidNozzleRAbsPos();

                    if (GlobalTool.FindFishBoneParameterByFishBoneTypeName() == false)
                    {
                        MyMessageBox.Show("Product Load FishBone Parameter UnSucessfully！");
                        GlobalTool.IsLoadProductConfig1 = false;
                        return;
                    }
                    if (GlobalTool.FindWaffleParamterByWaffleName()==false)
                    {
                        MyMessageBox.Show("Product Load WafflePack Parameter UnSucessfully！");
                        GlobalTool.IsLoadProductConfig1 = false;
                        return;
                    }

                    GlobalTool.SysIni.ToolAPickHight = GlobalTool.ProductIni.ToolR_PickPosZ;
                    GlobalTool.SysIni.ToolAPlaceHight = GlobalTool.ProductIni.ToolR_PutPosZA;
                    GlobalTool.SysIni.ToolAPlaceBHight = GlobalTool.ProductIni.ToolR_PutPosZB;

                    GlobalTool.SysIni.ToolBPickHight = GlobalTool.ProductIni.ToolM_PickPosZA;
                    GlobalTool.SysIni.ToolBPickBHight = GlobalTool.ProductIni.ToolM_PickPosZB;
                    GlobalTool.SysIni.ToolBPlaceHight = GlobalTool.ProductIni.ToolM_PutPosZA;
                    GlobalTool.SysIni.ToolBRearPlaceHight = GlobalTool.ProductIni.ToolM_PutPosZB;

                    GlobalTool.SysIni.ToolCPickHight = GlobalTool.ProductIni.ToolL_PickPosZA;
                    GlobalTool.SysIni.ToolCRearPickHight = GlobalTool.ProductIni.ToolL_PickPosZB;
                    GlobalTool.SysIni.ToolCPlaceHight = GlobalTool.ProductIni.UnLoadPutDieZPos;/*GlobalTool.SysIni.ToolCPlaceHight1*/; // 下料高度

                    FrmFixtureInfo.Instance.tabControlEx5.SelectedIndex = 1;

                    FrmFixtureInfo.Instance.InitialFixTureInfor();
                    FrmFixtureInfo.Instance.SetUI();
                    FrmFixtureInfo.Instance.btn_Update.PerformClick();

                    WorkFlow.LoadCameraWorkPosition();
                    WorkFlow.UnLoadCameraWorkPosition();
                    WorkFlow.RightCameraZMoveToWorkPos();
                    WorkFlow.LeftCameraZMoveToWorkPos();
                     if (!WorkFlow.LightValue())
                     {
                         GlobalTool.IsLoadProductConfig1 = false;
                         GlobalTool.IsLoadProductConfig = false;
                         MyMessageBox.Show("必要光源未就绪，产品切换失败！", "Alarm", MessageBoxButtons.OK);
                         return;
                     }
                    GlobalTool.LogView.LogInfor($"产品切换成功 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", $"Product switch successfully WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);

                    MyMessageBox.Show("产品切换成功！");

                    GlobalTool.IsLoadProductConfig1 = true;
                    GlobalTool.IsLoadProductConfig = (GlobalTool.IsLoadProductConfig1 && GlobalTool.IsLoadProductConfig2);

                    try
                    {
                        if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
                        {
                            GlobalTool.SetOutPut(OutPutNameType.Blue_Tape_Vaccuum, true);
                        }
                        else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
                        {
                            GlobalTool.SetOutPut(OutPutNameType.Blue_Tape_Vaccuum, false);
                        }

                    }
                    catch
                    {

                    }
                    return;
                }

            }
            else if (button6.Text == MultiLanguangeButtonText.Instance.GetBtnText(nameof(MultiLanguangeButtonText.MBT_AdjustPos))/*"调整位置"*/)
            {
                if (STD_IFrameWork.cFrameWork.UserInforData.power != STD_IFrameWork.UserPermission.Operator.ToString())
                {
                    if (GlobalTool.ProductIni != null && GlobalTool.IsAutoRun == true)
                    {
                        产品配置 frm = new 产品配置(GlobalTool.IsAutoRun, GlobalTool.ProductFullName);
                        frm.currentProduct = GlobalTool.ProductIni;
                        frm.ShowDialog();
                        GlobalTool.ProductIni = frm.currentProduct;

                        #region 同步更新waffle park 和 fishbone参数----YXG 20250807
                        if (GlobalTool.FindFishBoneParameterByFishBoneTypeName() == false)
                        {
                            MyMessageBox.Show("Product Load FishBone Parameter UnSucessfully！");
                            return;
                        }
                        if (GlobalTool.FindWaffleParamterByWaffleName() == false)
                        {
                            MyMessageBox.Show("Product Load WafflePack Parameter UnSucessfully！");
                            return;
                        }

                        GlobalTool.SysIni.ToolAPickHight = GlobalTool.ProductIni.ToolR_PickPosZ;
                        GlobalTool.SysIni.ToolAPlaceHight = GlobalTool.ProductIni.ToolR_PutPosZA;
                        GlobalTool.SysIni.ToolAPlaceBHight = GlobalTool.ProductIni.ToolR_PutPosZB;

                        GlobalTool.SysIni.ToolBPickHight = GlobalTool.ProductIni.ToolM_PickPosZA;
                        GlobalTool.SysIni.ToolBPickBHight = GlobalTool.ProductIni.ToolM_PickPosZB;
                        GlobalTool.SysIni.ToolBPlaceHight = GlobalTool.ProductIni.ToolM_PutPosZA;
                        GlobalTool.SysIni.ToolBRearPlaceHight = GlobalTool.ProductIni.ToolM_PutPosZB;

                        GlobalTool.SysIni.ToolCPickHight = GlobalTool.ProductIni.ToolL_PickPosZA;
                        GlobalTool.SysIni.ToolCRearPickHight = GlobalTool.ProductIni.ToolL_PickPosZB;
                        GlobalTool.SysIni.ToolCPlaceHight = GlobalTool.ProductIni.UnLoadPutDieZPos;/*GlobalTool.SysIni.ToolCPlaceHight1*/; // 下料高度

                        #endregion

                        GlobalTool.LogView.LogInfor($"调整位置完成 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", $"adjust pos finish WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);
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
        }

        /// <summary>
        /// 选择测试文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button18_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位后再载入条件！");
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "file|*.xml";
            dialog.InitialDirectory = "C:\\LIV\\Config\\TestPlan";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                TestPlanFile = new FileInfo(dialog.FileName);
                LoadingTestPlanConfig(TestPlanFile);
                try
                {
                   
                    if (GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.SkipTestEnable == "ON")
                    {
                        label11.Text = GlobalTool.CurrentTestPlanParameter.TestStep;
                    }
                    else
                    {
                        if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.SkipTestEnable == "ON")
                        {
                            label11.Text = GlobalTool.CurrentTestPlanParameter.TestStep_L;
                        }
                        else
                        {
                            label11.Text =$"R:{GlobalTool.CurrentTestPlanParameter.TestStep} L:{GlobalTool.CurrentTestPlanParameter.TestStep_L}";
                        }
                    }
                    //GlobalTool.SysIni.EnableOCR = GlobalTool.CurrentTestPlanParameter.IsNeedForceOCRManualCheck;                 
                }
                catch
                { }
            }
        }
        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                using (System.IO.StreamWriter sw = new StreamWriter("C:\\LIV\\Config\\TECConfig.dat"))
                {
                    sw.Write(string.Format("{0},{1},{2},{3},{4},{5}", new object[] { FrmMain.Instance.numericUpDown4.Value, 25, FrmMain.Instance.numericUpDown6.Value, 25, FrmMain.Instance.numericUpDown8.Value, FrmMain.Instance.numericUpDown10.Value }));
                }
            }
            catch
            { }
        }

        /// <summary>
        /// 清除日志
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click_1(object sender, EventArgs e)
        {
            Test();
        }

        object _formLock = new object();
        public bool TempCheck(double TagertValue, double Rang, int TimeOut, bool IsAutoDetect = true, TecWatchType _WatchType = TecWatchType.Right, double _TagertValueLS = 0)
        {
            lock (_formLock)
            {
                TemperatureDisplay.Instance.ShowTempratureTip(TagertValue, Rang, TimeOut, IsAutoDetect, _WatchType, _TagertValueLS);
                TemperatureDisplay.Instance.TopLevel = false;
                TemperatureDisplay.Instance.Parent = this;
                TemperatureDisplay.Instance.Show();
                SetParent((int)TemperatureDisplay.Instance.Handle, (int)this.Handle);
                MoveWindow(TemperatureDisplay.Instance.Handle, (this.Width / 2 - TemperatureDisplay.Instance.Width / 2), -10 + (this.Height / 2 - TemperatureDisplay.Instance.Height / 2), TemperatureDisplay.Instance.Width, TemperatureDisplay.Instance.Height, true);

                while (true)
                {
                    Thread.Sleep(100);
                    Application.DoEvents();
                    if (TemperatureDisplay.IsCanAutoRun == TempratureType.AutoRun)
                    {
                        return true;
                    }
                    if (TemperatureDisplay.IsCanAutoRun == TempratureType.TimeOut)
                    {
                        return false;
                    }
                }
            }
        }
        public void EnableUI(bool enable)
        {
            groupBox4.Enabled = enable;          
            FrmFixtureInfo.Instance.FixtureEnable(enable);
        }
        public void ClearLotsnBarCode()
        {
            tbx_LotSnBarcode.Invoke(new Action(() => 
            {
                tbx_LotSnBarcode.Text=string.Empty;
            }));
        }

        #region test

        private void Test()
        {
            FrmMain.Instance.ClearLotsnBarCode();

            //GlobalTool.SetOsaZero(DATAStation.RightStage);
            //MessageBox.Show("done");
            return;
        }

        #endregion


        private void cb_DoorLock_Click(object sender, EventArgs e)
        {
            string unlockMsg = "Unlock the door?";
            string lockMsg = "Lock the door?";
            string msg = cb_DoorLock.Checked ? lockMsg : unlockMsg;
            if (MyMessageBox.Show(msg, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                GlobalTool.SetDoorStatus(cb_DoorLock.Checked);
                if (cFrameWork.UserInforData.power != "Administrators")
                {
                    if (cb_DoorLock.Checked)
                    {
                        try
                        {
                            if (手动操作.Instance.IsHandleCreated)
                            {
                                if (手动操作.Instance.IsDisposed == false)
                                {
                                    手动操作.Instance.Dispose();
                                }
                            }
                        }
                        catch
                        { }
                        try
                        {
                            UserAccessManagement.ActionCloseSMU?.Invoke();

                        }
                        catch (Exception)
                        {

                        }
                        try
                        {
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

                        try
                        {
                            if (MatrixSwitchConfig.Instance.IsHandleCreated)
                            {
                                if (MatrixSwitchConfig.Instance.IsDisposed == false)
                                {
                                    MatrixSwitchConfig.Instance.Dispose();
                                }
                            }
                        }
                        catch
                        { }
                    }
                }
            }
            else
            {
                cb_DoorLock.Checked = !cb_DoorLock.Checked;
            }

        }

        private void tbx_LotSnBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
              var aa=  button21.Visible;
                button21_Click(null,null);
            }
        }

        private void cb_DoorLock_MouseCaptureChanged(object sender, EventArgs e)
        {

        }
    }
}
