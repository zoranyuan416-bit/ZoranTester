using Smart_Die_Test.SubForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class UcFinshBone : UserControl
    {
        [DllImport("winmm")]
        static extern uint timeGetTime(); // 单位：ms
        public enum eScrewType
        {
            /**枚举值重新排序，按照实际状态，从紧到松完整顺序排位，后面执行判断int就好**/
            Idle=0,

            TightenHeightNG = 1,  //解锁前测高
            TightenHeightOK = 2,

            TightenNG =3,     //锁住螺丝
            TightenOK=4,

            ScanBarCodeNG=5, //先扫码
            ScanBarCodeOK=6,
            TypeNG=7,        //混料

            CyOperationNG=8, //再下气缸
            CyOperationOK=9, 

            PreTightenNG=10,  //再预紧
            PreTightenOK=11,

            UnscrewNG=12,     //解锁螺丝
            UnscrewOK=13,

            UnscrewHeightNG = 14,  //解锁后测高
            UnscrewHeightOK = 15,

        }
        public enum eMeasFishBoneHeightType
        {
            Idle,
            BeforeUnScrewMeas,//松前测高判断是否处于锁紧状态
            AfterUnScrewMeas,//松后测高判断是否被松开
            TightScrewMeas,//锁紧后测高判断是否处于锁紧状态
        }
        public UcFinshBone()
        {
            InitializeComponent();
        }
        public int FishBoneIndex = 0;
        public void SetFishBoneIndex(int _FishBoneIndex)
        {
            try
            {
                FishBoneIndex = _FishBoneIndex;
                for (int i = 0; i < FishBoneInfor.fixtureDieInfors.Count; i++)
                {
                    var tmp = FishBoneInfor.fixtureDieInfors[i];
                    tmp.FixtureIndex = _FishBoneIndex;
                }
            }
            catch (Exception)
            {

            }  

        }
        public string FishBoneBarcode { set; get; } = "OK";
        public double FishBoneHeight_L { set; get; } = 0.00;
        public double FishBoneHeight_R { set; get; } = 0.00;
        public eScrewType ScrewType { set; get; } = eScrewType.Idle;
        public int SideCount { set; get; } = 5;
        public eFishBoneFunType FishBoneFunType = eFishBoneFunType.Load;    
        public void InitialUI()
        {
            try
            {
                ResetUI();
                FishBoneInfor.InitialUI(SideCount == 0 ? 5 : SideCount);
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"InitialUI: {ex.ToString()}", $"InitialUI: {ex.ToString()}", Color.Red);
            }

        }
        public void ResetUI()
        {
            try
            {
                FishBoneBarcode = "OK";
                // FishBoneHeight = 0.00;
                ScrewType = eScrewType.Idle;
                //FishBoneInfor.UndateSate("Gray");
                FishBoneHeight_L = 0.00;
                FishBoneHeight_R = 0.00;
                this.groupBox1.Text = $"S.:{ScrewType} SN:{FishBoneBarcode} H:{FishBoneHeight_L}/{FishBoneHeight_R}";
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"鱼骨界面显示异常ResetUI: {ex.ToString()}", $"Fishbone interface displays abnormal ResetUI: {ex.ToString()}", Color.Red);
            }

        }
        private void SetFishBoneStatus(eScrewType eScrewType)
        {
            try
            {
                ScrewType = eScrewType;
                this.groupBox1.ForeColor = Color.Black;
                if (ScrewType == eScrewType.TightenNG ||
                    ScrewType == eScrewType.CyOperationNG ||
                    ScrewType == eScrewType.UnscrewNG ||
                    ScrewType == eScrewType.ScanBarCodeNG ||
                    ScrewType == eScrewType.TightenHeightNG ||
                    ScrewType == eScrewType.UnscrewHeightNG ||
                    ScrewType == eScrewType.TypeNG)
                {
                    FishBoneInfor.FixtureEnableUse = false;
                    this.groupBox1.ForeColor = Color.Red;
                    //FishBoneInfor.UndateSate("Red");
                }
                else if (ScrewType == eScrewType.Idle)
                {
                    //FishBoneInfor.UndateSate("Gray");
                }
                else
                {
                    //////FishBoneInfor.UndateSate("Green");
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"SetFishBoneStatus：SetFishBoneStatus异常{ex.ToString()}",
$"SetFishBoneStatus：SetFishBoneStatus异常{ex.ToString()}", Color.Red);
            }
        

            this.groupBox1.Text = $"S.:{ScrewType} SN:{FishBoneBarcode} H:{FishBoneHeight_L}/{FishBoneHeight_R}";
        }

        #region 0.读码器
        private IDisposable _barcodeLightLease;

        private bool BeginBarcodeLightScene(out IDisposable lease)
        {
            lease = null;
            if (GlobalTool.IsOffLine) return true;
            LightControllerName[] lights = FishBoneFunType == eFishBoneFunType.Load
                ? new[] { LightControllerName.上料相机点光源, LightControllerName.蓝魔条形光源 }
                : new[] { LightControllerName.下料相机点光源, LightControllerName.收纳光源 };
            var requests = lights.Select(light =>
                new Smart_Die_Test.Hardware.Composition.LightSceneRequest(light.ToString(), 0)).ToList();
            Smart_Die_Test.Hardware.Composition.LightSceneOperation operation =
                GlobalTool.LightScenes.TryOpenScene("BarcodeTemporaryOff-" + FishBoneFunType, requests);
            if (!operation.Succeeded || operation.Lease == null) return false;
            lease = operation.Lease;
            return true;
        }

        public bool GoToScanBarcodePos()
        {
            if (!GlobalTool.EquipSetting.EnableScanFun || !GetFishBoneEnable()) return true;
            if (_barcodeLightLease != null) return false;
            return GoToScanBarcodePos(out _barcodeLightLease);
        }

        // 分步手动扫码由调用者保管本次租约，不能覆盖或归还自动流程的租约。
        internal bool GoToScanBarcodePos(out IDisposable lease)
        {
            lease = null;
            if (!GlobalTool.EquipSetting.EnableScanFun || !GetFishBoneEnable()) return false;
            IDisposable borrowed;
            if (!BeginBarcodeLightScene(out borrowed)) return false;
            try
            {
                if (!MoveToScanBarcodePos()) return false;
                lease = borrowed;
                borrowed = null;
                return true;
            }
            finally
            {
                borrowed?.Dispose();
            }
        }

        private static bool WaitForFixtureAxes(AxisNameType x, AxisNameType y, AxisNameType z)
        {
            var wait = Stopwatch.StartNew();
            while (wait.ElapsedMilliseconds < 30000)
            {
                bool xDone = false, yDone = false, zDone = false;
                if (!GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(x), ref xDone) ||
                    !GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(y), ref yDone) ||
                    !GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(z), ref zDone)) return false;
                if (xDone && yDone && zDone) return true;
                Thread.Sleep(10);
            }
            return false;
        }

        private bool MoveToScanBarcodePos()
        {
            string StartTimeCT = timeGetTime().ToString();
            int FixtureIndex = FishBoneIndex;
            switch (FishBoneFunType)
            {
                case eFishBoneFunType.Load:
                    {
                        WorkFlow.LoadToRotateSafe(GlobalTool.LoadFishBoneParam.LoadθScanBarcodePos);//add_by_yxg_20250606：增加上料旋转安全X位置
                        GlobalTool.LogView.LogInfor($"旋转轴运动记录：{AxisNameType.BlueTape_θ} 移动到 {GlobalTool.LoadFishBoneParam.LoadθScanBarcodePos}", $"Rotate Axis Record：{AxisNameType.BlueTape_θ} move to {GlobalTool.LoadFishBoneParam.LoadθScanBarcodePos}",Color.Black);
                        if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.LoadFishBoneParam.LoadθScanBarcodePos, 1, true) ||
                            !GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.LoadFishBoneParam.LoadXScanBarcodePos, 1, false) ||
                            !GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.LoadFishBoneParam.LoadYScanBarcodePos - GlobalTool.LoadFishBoneParam.FixtureLoadSpacing * FixtureIndex, 1, false) ||
                            !GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Material_Z), GlobalTool.LoadFishBoneParam.LoadZScanBarcodePos, 1, false) ||
                            !WaitForFixtureAxes(AxisNameType.Load_X, AxisNameType.Load_Y, AxisNameType.Material_Z)) return false;
                        GlobalTool.LogView.LogInfor($"上料区到达夹具 {FixtureIndex + 1} 扫码位置 ！", $"Load Scaner Move to Fixture {FixtureIndex + 1} Pos！", Color.Black);
                        break;
                    }
                case eFishBoneFunType.UnLoad:
                    {
                        WorkFlow.UnloadToRotateSafe(GlobalTool.UnLoadFishBoneParam.UnLoadθScanBarcodePos);
                        GlobalTool.LogView.LogInfor($"旋转轴运动记录：{AxisNameType.UnLoad_θ} 移动到 {GlobalTool.UnLoadFishBoneParam.UnLoadθScanBarcodePos}",
                            $"Rotate Axis Record：{AxisNameType.UnLoad_θ} move to {GlobalTool.UnLoadFishBoneParam.UnLoadθScanBarcodePos}", Color.Black);
                        if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.UnLoadFishBoneParam.UnLoadθScanBarcodePos, 1, true) ||
                            !GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.UnLoadFishBoneParam.UnLoadXScanBarcodePos, 1, false) ||
                            !GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.UnLoadFishBoneParam.UnLoadYScanBarcodePos - GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing * FixtureIndex, 1, false) ||
                            !GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Z), GlobalTool.UnLoadFishBoneParam.UnLoadZScanBarcodePos, 1, false) ||
                            !WaitForFixtureAxes(AxisNameType.UnLoad_X, AxisNameType.UnLoad_Y, AxisNameType.UnLoad_Z)) return false;
                        GlobalTool.LogView.LogInfor($"下料区到达夹具 {FixtureIndex + 1} 扫码位置 ！", $"UnLoad Scaner Move to Fixture {FixtureIndex + 1} Pos！", Color.Black);
                        break;
                    }
                default:
                    return false;
            }
            string EndTimeCT = timeGetTime().ToString();
            try
            {
                //string StageMoveToScaneBarcodePos = FishBoneFunType == eFishBoneFunType.Load ? "LoadStageMoveToScaneBarcodePos" : "UnLoadStageMoveToScaneBarcodePos" + (FishBoneIndex + 1);
                //CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StageMoveToScaneBarcodePos);
                CTAnalysisStep cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScaneBarcodePos1;
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScaneBarcodePos1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScaneBarcodePos2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScaneBarcodePos3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScaneBarcodePos4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"GoToScanBarcodePos CT Enume error {FishBoneFunType} {FishBoneIndex}", $"GoToScanBarcodePos CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }
                else
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScaneBarcode1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScaneBarcode2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScaneBarcode3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScaneBarcode4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"GoToScanBarcodePos CT Enume error {FishBoneFunType} {FishBoneIndex}", $"GoToScanBarcodePos CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }

                FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, StartTimeCT, EndTimeCT);
            }
            catch
            { }
            return true;
        }
        internal string ReadBarcode()
        {
            Honywell reader = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadHonyWellHandler : GlobalTool.UnLoadHonyWellHandler;
            if (reader == null) return null;
            try
            {
                string code = reader.StartRead(FishBoneFunType == eFishBoneFunType.Load ? "LX_LOAD" : "LX_UNLOAD");
                Thread.Sleep(1000);
                return code;
            }
            finally
            {
                reader.StopRead();
            }
        }

        public bool ScanFishBoneBarcode()
        {
            string StartTimeCT = timeGetTime().ToString();
            string ReadSN;
            try
            {
                if (!GetFishBoneEnable()) return true;
                ReadSN = ReadBarcode() ?? string.Empty;
            }
            finally
            {
                Interlocked.Exchange(ref _barcodeLightLease, null)?.Dispose();
            }
            GlobalTool.LogView.LogInfor($"Station={FishBoneFunType} FixtureIndex={FishBoneIndex+1} ReadSN={ReadSN}", 
                $"StationIndex={FishBoneFunType} FixtureIndex={FishBoneIndex+1} ReadSN={ReadSN}", Color.Black);
            GlobalTool.LogView.LogInfor($"{FishBoneFunType}  夹具 FixtureIndex={FishBoneIndex + 1} 读取条码为 {ReadSN} ！",
               $"{FishBoneFunType}  夹具 FixtureIndex={FishBoneIndex + 1} 读取条码为 {ReadSN} ！", System.Drawing.Color.Black);
            bool lret = string.IsNullOrWhiteSpace(ReadSN) || ReadSN.Contains("NoRead");
            FishBoneBarcode = ReadSN;

            ////16槽和10槽  防呆判断。
            //if (!lret)
            //{
            //    if ((FishBoneInfor.SideCount == 5 && ReadSN.EndsWith("L")) ||
            //        (FishBoneInfor.SideCount == 8 && !ReadSN.EndsWith("L")))
            //    {
            //        lret = true;
            //        SetFishBoneStatus(eScrewType.TypeNG);
            //        return false;
            //    }
            //}

            
            for (int i=0; i < FishBoneInfor.fixtureDieInfors.Count; i++)
            {
                FishBoneInfor.fixtureDieInfors[i].FishBoneBarcode = FishBoneBarcode;
                FishBoneInfor.fixtureDieInfors[i].IsPick_Place = FishBoneInfor.fixtureDieInfors[i].NeedTest?false:true;
                ScrewType = eScrewType.Idle;
            }
            if (lret == false)
            {

                if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID && GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone&& FishBoneFunType== eFishBoneFunType.Load)
                {
                    cLMTWebApi.GetPreTestPartInforsByFixtureIDAndLotNo(FishBoneBarcode, GlobalTool.LotNo);
                    var Tmp = cLMTWebApi.PreTestPartCOSSNInfors.FindAll(e => e.UNLOADFIXTURESN.ToString().Replace("\r", "").Replace("\r\n", "") == FishBoneBarcode && e.LOTNUMBER == GlobalTool.LotNo);
                    GlobalTool.LogView.LogInfor($"FishBone={FishBoneBarcode} LOTNUMBER={ GlobalTool.LotNo}", $"FishBone={FishBoneBarcode} LOTNUMBER={ GlobalTool.LotNo}", Color.Black);
                    if (Tmp.Count == 0)
                    {
                        GlobalTool.LogView.LogInfor($"BI Data Empty FishBone={FishBoneBarcode} Donot Production", $"BI Data Empty FishBone={FishBoneBarcode} Donot Production", Color.Black);
                        SetFishBoneStatus(eScrewType.ScanBarCodeNG);
                    }
                }
                else
                {
                    SetFishBoneStatus(eScrewType.ScanBarCodeOK);
                }
                
            }
            else
            {
                SetFishBoneStatus(eScrewType.ScanBarCodeNG);
            }
            string EndTimeCT = timeGetTime().ToString();
            try
            {

                //string StageMoveToScaneBarcode = FishBoneFunType == eFishBoneFunType.Load ? "LoadStageScaneBarcode" : "UnLoadStageScaneBarcode" + (FishBoneIndex + 1);
                CTAnalysisStep cTAnalysisStep = CTAnalysisStep.LoadStageScaneBarcode1;
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep= CTAnalysisStep.LoadStageScaneBarcode1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScaneBarcode2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScaneBarcode3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScaneBarcode4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"ScanFishBoneBarcode CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ScanFishBoneBarcode CT Enume error {FishBoneFunType} {FishBoneIndex}",Color.Black);
                            break;
                    }
                }
                else
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScaneBarcodePos1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScaneBarcodePos2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScaneBarcodePos3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScaneBarcodePos4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"ScanFishBoneBarcode CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ScanFishBoneBarcode CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }
                
                FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, StartTimeCT, EndTimeCT);
            }
            catch
            { }
            return !lret;
        }
        #endregion

        #region 1.螺丝批
        public bool GoToScrewWorkPos()
        {
            string StartTimeCT = timeGetTime().ToString();
            if (!GlobalTool.EquipSetting.EnableSrcew)
                return true;
            if (!GetFishBoneEnable()) return false;
            try
            {
                int FixtureIndex = FishBoneIndex;
                switch (FishBoneFunType)
                {
                    case eFishBoneFunType.Load:
                        {
                            if (GlobalTool.LoadScrewHandlerUp() == false)
                            {
                                SetFishBoneStatus(eScrewType.CyOperationNG);
                              //  FrmMain.Instance.WorkFlow_TriggerPause("螺丝批不在安全位置无法自动运行！", "The screwdriver cannot run automatically if it is not in a safe position");
                                return false;
                            }

                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true)) return false;
                            WorkFlow.LoadToRotateSafe(GlobalTool.LoadFishBoneParam.LoadθScrewPos);//add_by_yxg_20250606：增加上料旋转安全X位置
                            GlobalTool.LogView.LogInfor($"旋转轴运动记录：{AxisNameType.BlueTape_θ} 移动到 {GlobalTool.LoadFishBoneParam.LoadθScrewPos}", $"Rotate Axis Record：{AxisNameType.BlueTape_θ} move to {GlobalTool.LoadFishBoneParam.LoadθScrewPos}", Color.Black);
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), GlobalTool.LoadFishBoneParam.LoadθScrewPos, 1, true)) return false;
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), GlobalTool.LoadFishBoneParam.LoadXScrewPos, 1, false)) return false;
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), GlobalTool.LoadFishBoneParam.LoadYScrewPos - GlobalTool.LoadFishBoneParam.FixtureLoadSpacing * FixtureIndex, 1, false)) return false;
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.LoadFishBoneParam.CarryXScrewPos, 1, false)) return false;

                            if (!WaitForFixtureAxes(AxisNameType.Load_X, AxisNameType.Load_Y, AxisNameType.Carry_X1)) return false;
                            break;
                        }
                    case eFishBoneFunType.UnLoad:
                        {
                            WorkFlow.UnloadToRotateSafe(GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos);
                            if (GlobalTool.UnLoadScrewHandlerUp() == false)
                            {
                                SetFishBoneStatus(eScrewType.CyOperationNG);
                                FrmMain.Instance.WorkFlow_TriggerPause("螺丝批不在安全位置无法自动运行！", "The screwdriver cannot run automatically if it is not in a safe position");
                                return false;
                            }

                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true)) return false;
                            GlobalTool.LogView.LogInfor($"旋转轴运动记录：{AxisNameType.UnLoad_θ} 移动到 {GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos}",
    $"Rotate Axis Record：{AxisNameType.UnLoad_θ} move to {GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos}", Color.Black);
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos, 1, true)) return false;
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), GlobalTool.UnLoadFishBoneParam.UnLoadXScrewPos, 1, false)) return false;
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), GlobalTool.UnLoadFishBoneParam.UnLoadYScrewPos - GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing * FixtureIndex, 1, false)) return false;
                            if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), GlobalTool.UnLoadFishBoneParam.CarryX3ScrewPos, 1, false)) return false;

                            if (!WaitForFixtureAxes(AxisNameType.UnLoad_X, AxisNameType.UnLoad_Y, AxisNameType.Carry_X3)) return false;
                            break;
                        }
                    default: return false;
                }
                string EndTimeCT = timeGetTime().ToString();
                try
                {
                    //string StageMoveToScrewPos = FishBoneFunType == eFishBoneFunType.Load ? "LoadStageMoveToScrewPos" : "UnLoadStageMoveToScrewPos" + (FishBoneIndex + 1);
                    //CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StageMoveToScrewPos);
                    CTAnalysisStep cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScrewPos1;
                    if (FishBoneFunType == eFishBoneFunType.Load)
                    {
                        switch (FishBoneIndex)
                        {
                            case 0:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScrewPos1;
                                break;
                            case 1:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScrewPos2;
                                break;
                            case 2:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScrewPos3;
                                break;
                            case 3:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToScrewPos4;
                                break;
                            default:
                                GlobalTool.LogView.LogInfor($"GoToScrewWorkPos CT Enume error {FishBoneFunType} {FishBoneIndex}", $"GoToScrewWorkPos CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                                break;
                        }
                    }
                    else
                    {
                        switch (FishBoneIndex)
                        {
                            case 0:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScrewPos1;
                                break;
                            case 1:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScrewPos2;
                                break;
                            case 2:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScrewPos3;
                                break;
                            case 3:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToScrewPos4;
                                break;
                            default:
                                GlobalTool.LogView.LogInfor($"GoToScrewWorkPos CT Enume error {FishBoneFunType} {FishBoneIndex}", $"GoToScrewWorkPos CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                                break;
                        }
                    }

                    FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, StartTimeCT, EndTimeCT);
                }
                catch
                { }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 松螺丝
        /// </summary>
        /// <param name="StationIndex">上料 1 下料 2</param>
        /// <param name="FixtureIndex">0,1,2,3</param>
        /// <returns></returns>
        public bool ScrewWorkUnscrew(int taskId = 1)
        {
            string StartTimeCT = timeGetTime().ToString();
            bool lret = false;
            if (!GlobalTool.EquipSetting.EnableSrcew)
                return false;         
            if(!GetFishBoneEnable()) return true;
           
            //GlobalTool.SetOutPut(FishBoneFunType==eFishBoneFunType.Load?  OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, true);

            if (FishBoneFunType == eFishBoneFunType.Load)
            {
                GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀 , true);
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, false);
            }



            bool downState = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandlerDown() : GlobalTool.UnLoadScrewHandlerDown();
            if (downState== false)
            {
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
                }
                Thread.Sleep(500);
                SetFishBoneStatus(eScrewType.CyOperationNG);
                if (FishBoneFunType == eFishBoneFunType.Load)
                    GlobalTool.LoadScrewHandlerUp();
                else
                    GlobalTool.UnLoadScrewHandlerUp();

                //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                FrmMain.Instance.WorkFlow_TriggerPause($"{FishBoneFunType}螺丝批不在下位无法自动运行！", $"The {FishBoneFunType} screwdriver cannot run automatically if it is not in the lower position");
                FishBoneInfor.FixtureEnableUse = false;
                return false;
            }
            if (ScrewWorkTightenExt() == false)
            {
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
                }
                Thread.Sleep(500);
                if (FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandlerUp() : GlobalTool.UnLoadScrewHandlerUp() == false)
                {
                    SetFishBoneStatus(eScrewType.CyOperationNG);
                    //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                    FrmMain.Instance.WorkFlow_TriggerPause($"{FishBoneFunType}螺丝批不在下位无法自动运行！", $"The {FishBoneFunType} screwdriver cannot run automatically if it is not in the lower position");
                    return false;
                }
                SetFishBoneStatus(eScrewType.PreTightenNG);
                //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                return false;
            }
            SetFishBoneStatus(eScrewType.PreTightenOK);
            ScrewDriver_CH100 tmp1 = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandler : GlobalTool.UnLoadScrewHandler;
            ScrewDriver_CH100 tmp2 = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandler2 : GlobalTool.UnLoadScrewHandler2;

            bool switch1 = true;
            bool switch2 = true;
            bool unscrew1 = true;
            bool unscrew2 = true;

            switch1 = tmp1.SwitchTask(taskId);
            switch2 = tmp2.SwitchTask(taskId);
            unscrew1 = tmp1.Unscrew();
            unscrew2 = tmp2.Unscrew();

            if (switch1==false|| switch2==false||unscrew1==false||unscrew2==false)//出现螺丝批执行失败
            {
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
                }
                Thread.Sleep(500);
                if (FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandlerUp() : GlobalTool.UnLoadScrewHandlerUp() == false)
                {
                    SetFishBoneStatus(eScrewType.CyOperationNG);

                    //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                    FrmMain.Instance.WorkFlow_TriggerPause($"{FishBoneFunType}螺丝批不在下位无法自动运行！", $"The {FishBoneFunType} screwdriver cannot run automatically if it is not in the lower position");
                    return false;
                }
                SetFishBoneStatus(eScrewType.UnscrewNG);
                // GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                return false;
            }

            lret = GlobalTool.WaitScrewDone(FishBoneFunType == eFishBoneFunType.Load?1:2);
            if (FishBoneFunType == eFishBoneFunType.Load)
            {
                GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
            }
            Thread.Sleep(500);
            bool upState = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandlerUp() : GlobalTool.UnLoadScrewHandlerUp();

            if (upState== false)
            {
                FishBoneInfor.FixtureEnableUse = false;
                SetFishBoneStatus(eScrewType.CyOperationNG);

                //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                FrmMain.Instance.WorkFlow_TriggerPause($"{FishBoneFunType}螺丝批不在下位无法自动运行！", $"The {FishBoneFunType} screwdriver cannot run automatically if it is not in the lower position");
                return false;
            }
            // GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
            if (lret == false)
            {
                SetFishBoneStatus(eScrewType.UnscrewNG);
            }
            else
            {
                SetFishBoneStatus(eScrewType.UnscrewOK);
            }
            string EndTimeCT = timeGetTime().ToString();
            try
            {
                //string StageMoveToScrewLoss = FishBoneFunType == eFishBoneFunType.Load ? "LoadStageScrewLoss" : "UnLoadStageScrewLoss" + (FishBoneIndex + 1);
                //CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StageMoveToScrewLoss);
                CTAnalysisStep cTAnalysisStep = CTAnalysisStep.LoadStageScrewLoss1;
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewLoss1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewLoss2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewLoss3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewLoss4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"ScrewWorkUnscrew CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ScrewWorkUnscrew CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }
                else
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewLoss1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewLoss2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewLoss3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewLoss4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"ScrewWorkUnscrew CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ScrewWorkUnscrew CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }
                FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, StartTimeCT, EndTimeCT);
            }
            catch
            { }
            return true;

        }
        /// <summary>
        /// 紧螺丝
        /// </summary>
        /// <param name="StationIndex">上料 1 下料 2</param>
        /// <param name="FixtureIndex">0,1,2,3</param>
        /// <returns></returns>
        public bool ScrewWorkTighten(int taskId = 1)
        {
            string StartTimeCT = timeGetTime().ToString();
            if (!GlobalTool.EquipSetting.EnableSrcew || !GetFishBoneEnable()) return false;
            ScrewDriver_CH100 tmp1 = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandler : GlobalTool.UnLoadScrewHandler;
            ScrewDriver_CH100 tmp2 = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandler2 : GlobalTool.UnLoadScrewHandler2;
            if (FishBoneFunType == eFishBoneFunType.Load)
            {
                GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, true);
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, false);
            }
           // GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, true);
            bool downState = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandlerDown() : GlobalTool.UnLoadScrewHandlerDown();
            if (downState == false)
            {
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
                }
                Thread.Sleep(500);

                SetFishBoneStatus(eScrewType.CyOperationNG);
                if (FishBoneFunType == eFishBoneFunType.Load)
                    GlobalTool.LoadScrewHandlerUp();
                else
                    GlobalTool.UnLoadScrewHandlerUp();

                //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                //FrmMain.Instance.WorkFlow_TriggerPause("螺丝批不在下位无法自动运行！", "The load screwdriver cannot run automatically if it is not in the lower position");
                return false;
            }

            bool switckOK1 = true;
            bool switckOK2 = true;
            bool tighten1 = true;
            bool tighten2 = true;

            bool load = FishBoneFunType == eFishBoneFunType.Load;
            var firstBusy = load ? InPutNameType.上料锁螺丝右电机1BUSY : InPutNameType.下料锁螺丝右电机3BUSY;
            var secondBusy = load ? InPutNameType.上料锁螺丝左电机2BUSY : InPutNameType.下料锁螺丝左电机4BUSY;
            var firstOk = load ? InPutNameType.上料锁螺丝右电机1OK : InPutNameType.下料锁螺丝右电机3OK;
            var secondOk = load ? InPutNameType.上料锁螺丝左电机2OK : InPutNameType.下料锁螺丝左电机4OK;
            bool initiallyIdle = ReadScrewInput(firstBusy) == false && ReadScrewInput(secondBusy) == false;
            if (initiallyIdle)
            {
                switckOK1 = tmp1.SwitchTask(taskId);
                switckOK2 = tmp2.SwitchTask(taskId);
                if (switckOK1 && switckOK2)
                {
                    tighten1 = tmp1.Tighten();
                    tighten2 = tmp2.Tighten();
                }
            }
            if (!initiallyIdle || !switckOK1 || !switckOK2 || !tighten1 || !tighten2)
            {
                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
                }
                else
                {
                    GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
                }
                Thread.Sleep(500);
                SetFishBoneStatus(eScrewType.CyOperationNG);
                if (FishBoneFunType == eFishBoneFunType.Load)
                    GlobalTool.LoadScrewHandlerUp();
                else
                    GlobalTool.UnLoadScrewHandlerUp();
 
                //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                GlobalTool.LogView.LogInfor($"ScrewWorkTighten SwitchTask or Tighten execute error switckOK1={switckOK1} switckOK2={switckOK2} tighten1={tighten1} tighten2={tighten2}",
    $"ScrewWorkTighten SwitchTask or Tighten execute error switckOK1={switckOK1} switckOK2={switckOK2} tighten1={tighten1} tighten2={tighten2}", Color.Red);
                return false;
            }
            // 只有观察到本次命令后的 BUSY 且旧 OK 已清除，才接受后续完成。
            bool firstStarted = ReadScrewInput(firstBusy) == true && ReadScrewInput(firstOk) == false;
            bool secondStarted = ReadScrewInput(secondBusy) == true && ReadScrewInput(secondOk) == false;
            if (FishBoneFunType == eFishBoneFunType.Load)
            {
                GlobalTool.SetOutPut(OutPutNameType.右平台除尘电磁阀, false);
            }
            else
            {
                GlobalTool.SetOutPut(OutPutNameType.左平台除尘电磁阀, true);
            }
            Thread.Sleep(500);

            bool lret = WaitForTightening() && firstStarted && secondStarted;
            bool upState =  FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandlerUp() : GlobalTool.UnLoadScrewHandlerUp();

            if (upState== false)
            {
                SetFishBoneStatus(eScrewType.CyOperationNG);
                //GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
                GlobalTool.LogView.LogInfor($"ScrewWorkTighten Up execute error upState={upState}",
    $"ScrewWorkTighten Up execute error upState={upState}", Color.Red);
                return false;
            }
            // GlobalTool.SetOutPut(FishBoneFunType == eFishBoneFunType.Load ? OutPutNameType.右平台除尘电磁阀 : OutPutNameType.左平台除尘电磁阀, false);
            if (lret == false)
            {
                SetFishBoneStatus(eScrewType.TightenNG);
            }
            else
            {
                SetFishBoneStatus(eScrewType.TightenOK);
            }
            string EndTimeCT = timeGetTime().ToString();
            try
            {
                //string StageMoveToScrewTight = FishBoneFunType == eFishBoneFunType.Load ? "LoadStageMoveToScrewTight" : "UnLoadStageMoveToScrewTight" + (FishBoneIndex + 1);
                //CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StageMoveToScrewTight);
                CTAnalysisStep cTAnalysisStep = CTAnalysisStep.LoadStageScrewTight1;

                if (FishBoneFunType == eFishBoneFunType.Load)
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewTight1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewTight2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewTight3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.LoadStageScrewTight4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"ScrewWorkTight CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ScrewWorkTight CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }
                else
                {
                    switch (FishBoneIndex)
                    {
                        case 0:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewTight1;
                            break;
                        case 1:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewTight2;
                            break;
                        case 2:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewTight3;
                            break;
                        case 3:
                            cTAnalysisStep = CTAnalysisStep.UnLoadStageScrewTight4;
                            break;
                        default:
                            GlobalTool.LogView.LogInfor($"ScrewWorkTight CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ScrewWorkTight CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                            break;
                    }
                }
                FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, StartTimeCT, EndTimeCT);
            }
            catch
            { }
            return lret;
        }

        private bool WaitForTightening()
        {
            // 保持原信号、电机顺序和计数；BUSY 等待失败时旧 OK 不足以确认本次紧固。
            bool load = FishBoneFunType == eFishBoneFunType.Load;
            Thread.Sleep(100);
            if (load) GlobalTool.HardWareCount.LoadSrewCount++;
            else GlobalTool.HardWareCount.UnLoadSrewCount++;
            bool first = WaitForScrewIdle(load ? InPutNameType.上料锁螺丝右电机1BUSY : InPutNameType.下料锁螺丝右电机3BUSY);
            bool second = WaitForScrewIdle(load ? InPutNameType.上料锁螺丝左电机2BUSY : InPutNameType.下料锁螺丝左电机4BUSY);
            Thread.Sleep(100);
            bool firstOk = ReadScrewInput(load ? InPutNameType.上料锁螺丝右电机1OK : InPutNameType.下料锁螺丝右电机3OK) == true;
            bool secondOk = ReadScrewInput(load ? InPutNameType.上料锁螺丝左电机2OK : InPutNameType.下料锁螺丝左电机4OK) == true;
            GlobalTool.LogView.LogInfor($"Fixture tightening BUSY cleared: {first}/{second}, OK: {firstOk}/{secondOk}",
                $"Fixture tightening BUSY cleared: {first}/{second}, OK: {firstOk}/{secondOk}", Color.Black);
            return first && second && firstOk && secondOk;
        }

        private static bool WaitForScrewIdle(InPutNameType sensor)
        {
            var wait = Stopwatch.StartNew();
            while (wait.ElapsedMilliseconds < 60000)
            {
                Thread.Sleep(100);
                bool? busy = ReadScrewInput(sensor);
                if (busy != true) return busy == false;
            }
            return false;
        }

        private static bool? ReadScrewInput(InPutNameType sensor)
        {
            try
            {
                var input = GlobalTool.EquipSetting.InPutList.Find(entry => entry.DiName == sensor);
                if (input == null) return null;
                if (input.CanNode > 0)
                {
                    ushort state = 0;
                    if (CanIO.nmc_read_inbit((ushort)input.CardNo, (ushort)input.CanNode, (ushort)input.InPutNo, ref state) == 0 && state <= 1)
                        return state == 1;
                }
                else if (input.InPutNo > 15)
                {
                    short state = CanIO.dmc_read_inbit_append((ushort)input.CardNo, (ushort)input.InPutNo);
                    if (state == 0 || state == 1) return state == 1;
                }
                else
                {
                    bool state = false;
                    if (GlobalTool.AxisContorl.GetIOValue(input.CardNo, input.InPutNo, ref state)) return state;
                }
            }
            catch (Exception ex) { GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red); }
            return null;
        }
        /// <summary>
        /// 预紧螺丝
        /// </summary>
        /// <param name="StationIndex">上料 1 下料 2</param>
        /// <param name="FixtureIndex">0,1,2,3</param>
        /// <returns></returns>
        private bool ScrewWorkTightenExt(int taskId = 0)
        {
            try
            {
                ScrewDriver_CH100 tmp1 = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandler : GlobalTool.UnLoadScrewHandler;
                ScrewDriver_CH100 tmp2 = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadScrewHandler2 : GlobalTool.UnLoadScrewHandler2;
                tmp1.SwitchTask(taskId);
                
                tmp2.SwitchTask(taskId);
                bool executeOK = tmp1.Tighten();
                if (!executeOK)
                    return false;
                executeOK = tmp2.Tighten();
                if (!executeOK)
                    return false;

                bool lret = GlobalTool.WaitScrewDone(FishBoneFunType == eFishBoneFunType.Load ? 1 : 2);
                return lret;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"Execute ScrewWorkTightenExt error:{ex.Message}", $"Execute ScrewWorkTightenExt error:{ex.Message}", Color.Red);
                return false;
            }

        }
        #endregion

        #region 2.测高仪
        public double MoveLaserToBase()
        {
        
            int FixtureIndex = FishBoneIndex;
            double x = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadXLoactionBase : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadXLoactionBase;
            double y = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadYLoactionBase-GlobalTool.LoadFishBoneParam.FixtureLoadSpacing * FixtureIndex : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadYLoactionBase- GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing * FixtureIndex;
            double θ = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LoadθScrewPos : GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos;
            var axis_x = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.Load_X : AxisNameType.UnLoad_X;
            var axis_y = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.Load_Y : AxisNameType.UnLoad_Y;
            var axis_θ = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.BlueTape_θ : AxisNameType.UnLoad_θ;
            try
            {
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_x), x, 1, false)) return double.NaN;
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_y), y, 1, false)) return double.NaN;
                GlobalTool.LogView.LogInfor($"旋转轴运动记录：{axis_θ} 移动到 {θ}",
                    $"Rotate Axis Record：{axis_θ} move to {θ}", Color.Black);
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_θ), θ, 1, false)) return double.NaN;

                HLG2 hl = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.EquipSetting.HLG_LoadSensor : GlobalTool.EquipSetting.HLG_UnloadSensor;
                if (!WaitForFixtureAxes(axis_x, axis_y, axis_θ)) return double.NaN;

                Thread.Sleep(300);
                if (!IsValidHeight(hl.MeasureHigh())) return double.NaN;
                Thread.Sleep(300);
                double height = hl.MeasureHigh();
                return IsValidHeight(height) ? height : double.NaN;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
                return double.NaN;
            }
        }
        public double MoveLaserToLeft()
        {
            int FixtureIndex = FishBoneIndex;
            double x = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadXLoaction1 : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadXLoaction1;
            double y = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadYLoaction1 - GlobalTool.LoadFishBoneParam.FixtureLoadSpacing * FixtureIndex : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadYLoaction1- GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing * FixtureIndex;
            double θ = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LoadθScrewPos : GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos;
            var axis_x = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.Load_X : AxisNameType.UnLoad_X;
            var axis_y = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.Load_Y : AxisNameType.UnLoad_Y;
            var axis_θ = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.BlueTape_θ : AxisNameType.UnLoad_θ;
            try
            {
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_x), x, 1, false)) return double.NaN;
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_y), y, 1, false)) return double.NaN;
                GlobalTool.LogView.LogInfor($"旋转轴运动记录：{axis_θ} 移动到 {θ}",
    $"Rotate Axis Record：{axis_θ} move to {θ}", Color.Black);
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_θ), θ, 1, false)) return double.NaN;

                HLG2 hl = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.EquipSetting.HLG_LoadSensor : GlobalTool.EquipSetting.HLG_UnloadSensor;
                if (!WaitForFixtureAxes(axis_x, axis_y, axis_θ)) return double.NaN;
                Thread.Sleep(300);
                if (!IsValidHeight(hl.MeasureHigh())) return double.NaN;
                Thread.Sleep(300);
                double height = hl.MeasureHigh();
                return IsValidHeight(height) ? height : double.NaN;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
                return double.NaN;
            }
        }
        public double MoveLaserToRight()
        {
            int FixtureIndex = FishBoneIndex;
            double x = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadXLoaction2 : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadXLoaction2;
            double y = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadYLoaction2 - GlobalTool.LoadFishBoneParam.FixtureLoadSpacing * FixtureIndex : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadYLoaction2 - GlobalTool.UnLoadFishBoneParam.FixtureUnLoadSpacing * FixtureIndex;
            double θ = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LoadθScrewPos : GlobalTool.UnLoadFishBoneParam.UnLoadθScrewPos;
            var axis_x = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.Load_X : AxisNameType.UnLoad_X;
            var axis_y = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.Load_Y : AxisNameType.UnLoad_Y;
            var axis_θ = FishBoneFunType == eFishBoneFunType.Load ? AxisNameType.BlueTape_θ : AxisNameType.UnLoad_θ;
            try
            {
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_x), x, 1, false)) return double.NaN;
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_y), y, 1, false)) return double.NaN;
                GlobalTool.LogView.LogInfor($"旋转轴运动记录：{axis_θ} 移动到 {θ}",
    $"Rotate Axis Record：{axis_θ} move to {θ}", Color.Black);
                if (!GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axis_θ), θ, 1, false)) return double.NaN;

                HLG2 hl = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.EquipSetting.HLG_LoadSensor : GlobalTool.EquipSetting.HLG_UnloadSensor;
                if (!WaitForFixtureAxes(axis_x, axis_y, axis_θ)) return double.NaN;
                Thread.Sleep(300);
                if (!IsValidHeight(hl.MeasureHigh())) return double.NaN;
                Thread.Sleep(300);
                double height = hl.MeasureHigh();
                return IsValidHeight(height) ? height : double.NaN;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"{ex.Message}", $"{ex.Message}", System.Drawing.Color.Red);
                return double.NaN;
            }
        }

        /// <summary>
        /// 执行测高
        /// </summary>
        /// <param name="index">1：判断松状态，2：判断紧状态</param>
        /// <returns></returns>
        public bool ExecuteLaser(eMeasFishBoneHeightType MeasFishBoneHeightType)
        {
            string StartTimeCT = timeGetTime().ToString();
            bool diagnostic = MeasFishBoneHeightType == eMeasFishBoneHeightType.Idle;
            if (diagnostic)
            {
                FishBoneHeight_L = double.NaN;
                FishBoneHeight_R = double.NaN;
            }
            var sensor = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.EquipSetting.HLG_LoadSensor : GlobalTool.EquipSetting.HLG_UnloadSensor;
            if (sensor == null || !GetFishBoneEnable()) return false;
            // 测高明确未配置时保留原旁路。
            if (!sensor.Enable)
                return !diagnostic;
            switch (MeasFishBoneHeightType)
            {
                case eMeasFishBoneHeightType.BeforeUnScrewMeas:
                    {
                        if (!sensor.PreUnscrewEnable)
                            return true;
                        break;
                    }
                case eMeasFishBoneHeightType.AfterUnScrewMeas:
                    {
                        if (!sensor.UnscrewEnable)
                            return true;
                        break;
                    }
                case eMeasFishBoneHeightType.TightScrewMeas:
                    {
                        if (!sensor.TightEnable)
                            return true;
                        break;
                    }
            }


            Tuple<double, double> deltaHight = new Tuple<double, double>(0, 0);
            try
            {
                //2.左螺丝测量
                double hightLeftScrew = MoveLaserToLeft();
                if (!IsValidHeight(hightLeftScrew)) return false;
                //3.右螺丝测量
                double hightRightScrew = MoveLaserToRight();
                if (!IsValidHeight(hightRightScrew)) return false;
                //1.基准面测量
                double hightBase = MoveLaserToBase();
                if (!IsValidHeight(hightBase)) return false;
                //计算
                double deltaHightLeft = hightBase - hightLeftScrew;
                double deltaHightRight = hightBase - hightRightScrew;
                if (!IsValidHeight(deltaHightLeft) || !IsValidHeight(deltaHightRight)) return false;
                if (diagnostic)
                {
                    FishBoneHeight_L = Math.Round(deltaHightLeft, 3);
                    FishBoneHeight_R = Math.Round(deltaHightRight, 3);
                    return true;
                }
                deltaHight = new Tuple<double, double>(deltaHightLeft, deltaHightRight);
                try
                {
                    FishBoneHeight_L =Math.Round( deltaHight.Item1,3);
                    FishBoneHeight_R = Math.Round(deltaHight.Item2,3);
                    Refresh();
                }
                catch (Exception ex)
                {

                }
                //Limit
                double upper = 0;
                double lower = 0;
                switch (MeasFishBoneHeightType)
                {
                    case eMeasFishBoneHeightType.BeforeUnScrewMeas:
                        {
                            upper = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadUpperLimit_Tight : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadUpperLimit_Tight;
                            lower = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadLowerLimit_Tight : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadLowerLimit_Tight;
                            //记录
                            for (int i = 0; i < FishBoneInfor.fixtureDieInfors.Count; i++)
                            {
                                FishBoneInfor.fixtureDieInfors[i].HightMeasure1 = $"[{FishBoneHeight_L},{FishBoneHeight_R}]";
                            }
                            GlobalTool.LogView.LogInfor(
    $"松{FishBoneBarcode}鱼骨前测高结果:左:{FishBoneHeight_L}右:{FishBoneHeight_R}",
    $"Before unscrew {FishBoneBarcode} fishBone measure:left:{FishBoneHeight_L}right:{FishBoneHeight_R}"
    , Color.Black);
                            break;
                        }
                    case eMeasFishBoneHeightType.AfterUnScrewMeas:
                        {
                            upper = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadUpperLimit : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadUpperLimit;
                            lower = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadLowerLimit : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadLowerLimit;
                            //记录
                            for (int i = 0; i < FishBoneInfor.fixtureDieInfors.Count; i++)
                            {
                                FishBoneInfor.fixtureDieInfors[i].HightMeasure2 = $"[{FishBoneHeight_L},{FishBoneHeight_R}]";
                            }
                            GlobalTool.LogView.LogInfor(
    $"松{FishBoneBarcode}鱼骨后测高结果:左:{FishBoneHeight_L}右:{FishBoneHeight_R}",
    $"After unscrew {FishBoneBarcode} fishBone measure:left:{FishBoneHeight_L}right:{FishBoneHeight_R}"
    , Color.Black);
                            break;
                        }
                    case eMeasFishBoneHeightType.TightScrewMeas:
                        {
                            upper = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadUpperLimit_Tight : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadUpperLimit_Tight;
                            lower = FishBoneFunType == eFishBoneFunType.Load ? GlobalTool.LoadFishBoneParam.LaserAltimeterLoadLowerLimit_Tight : GlobalTool.UnLoadFishBoneParam.LaserAltimeterUnLoadLowerLimit_Tight;
                            GlobalTool.LogView.LogInfor(
$"紧{FishBoneBarcode}鱼骨后测高结果:左:{FishBoneHeight_L}右:{FishBoneHeight_R}",
$"After tight screw {FishBoneBarcode} fishBone measure:left:{FishBoneHeight_L}right:{FishBoneHeight_R}"
, Color.Black);
                            break;
                        }
                    default:
                        return false;
                }
                string EndTimeCT = timeGetTime().ToString();
                try
                {
                    //string StageMoveToTestHeight = FishBoneFunType == eFishBoneFunType.Load ? "LoadStageMoveToTestHeight" : "UnLoadStageMoveToTestHeight" + (FishBoneIndex + 1);
                    //CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StageMoveToTestHeight);

                    CTAnalysisStep cTAnalysisStep = CTAnalysisStep.LoadStageMoveToTestHeight1;

                    if (FishBoneFunType == eFishBoneFunType.Load)
                    {
                        switch (FishBoneIndex)
                        {
                            case 0:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToTestHeight1;
                                break;
                            case 1:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToTestHeight2;
                                break;
                            case 2:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToTestHeight3;
                                break;
                            case 3:
                                cTAnalysisStep = CTAnalysisStep.LoadStageMoveToTestHeight4;
                                break;
                            default:
                                GlobalTool.LogView.LogInfor($"ExecuteLaser CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ExecuteLaser CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                                break;
                        }
                    }
                    else
                    {
                        switch (FishBoneIndex)
                        {
                            case 0:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToTestHeight1;
                                break;
                            case 1:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToTestHeight2;
                                break;
                            case 2:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToTestHeight3;
                                break;
                            case 3:
                                cTAnalysisStep = CTAnalysisStep.UnLoadStageMoveToTestHeight4;
                                break;
                            default:
                                GlobalTool.LogView.LogInfor($"ExecuteLaser CT Enume error {FishBoneFunType} {FishBoneIndex}", $"ExecuteLaser CT Enume error {FishBoneFunType} {FishBoneIndex}", Color.Black);
                                break;
                        }
                    }
                    FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, StartTimeCT, EndTimeCT);
                }
                catch
                { }
           
                if (!IsValidHeight(deltaHightLeft) || !IsValidHeight(deltaHightRight) ||
                    !IsValidHeight(upper) || !IsValidHeight(lower) || lower > upper ||
                    deltaHightLeft > upper || deltaHightRight < lower)
                {
                    switch (MeasFishBoneHeightType)
                    {
                        case eMeasFishBoneHeightType.BeforeUnScrewMeas:
                            SetFishBoneStatus(eScrewType.TightenHeightNG);
                            break;
                        case eMeasFishBoneHeightType.AfterUnScrewMeas:
                            SetFishBoneStatus(eScrewType.UnscrewHeightNG);
                            break;
                        case eMeasFishBoneHeightType.TightScrewMeas:
                            SetFishBoneStatus(eScrewType.TightenHeightNG);
                            break;
                    }
                    return false;
                }
                else
                {
                    switch (MeasFishBoneHeightType)
                    {
                        case eMeasFishBoneHeightType.BeforeUnScrewMeas:
                            SetFishBoneStatus(eScrewType.TightenHeightOK);
                            break;
                        case eMeasFishBoneHeightType.AfterUnScrewMeas:
                            SetFishBoneStatus(eScrewType.UnscrewHeightOK);
                            break;
                        case eMeasFishBoneHeightType.TightScrewMeas:
                            SetFishBoneStatus(eScrewType.TightenHeightOK);
                            break;
                    }
                    return true;
                }

            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                return false;
            }

        }


        private static bool IsValidHeight(double value)
        {
            return value != -9999 && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        #endregion

        public bool GetFishBoneEnable()
        {
            return FishBoneInfor.FixtureEnableUse;
        }
        public int GetFishBoneRemindCount()
        {
            for (int i = 0; i < FishBoneInfor.fixtureDieInfors.Count; i++)
            {
                if (FishBoneInfor.fixtureDieInfors[i].IsPick_Place==false)
                {
                    return 1;
                }
            }
            return 0;
             
        }
        public void SetFishBoneEnable(bool Status)
        {
            FishBoneInfor.FixtureEnableUse = Status;
            FishBoneInfor.UpdateFixChooseStatus(Status);
        }
        /// <summary>
        /// 根据2圆的圆心计算槽的位置
        /// </summary>
        /// <param name="circle1"></param>
        /// <param name="r1"></param>
        /// <param name="circle2"></param>
        /// <param name="r2"></param>
        /// <returns></returns>
        public bool SetFishBoneDiePos(double LoadHieghtZ=0,double UnLoadHieghtZ=0)//by_yxg_20250603鱼骨更新位置的同时更新取料和下料高度
        {
            if (GlobalTool.ProductIni == null) return false;
            if (GetFishBoneEnable() == false) return false;
          
            switch (FishBoneFunType)
            {
                case eFishBoneFunType.UnLoad:
                    {
                        int idxFix = FishBoneIndex;
                        for (int i = 0; i < SideCount; i++)
                        {
                            var fix = FishBoneInfor.fixtureDieInfors[i];
                            fix.DiePosX = 9999;
                            fix.DiePosY = 9999;
                            double CenterY = (GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleY1 + GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleY2) / 2 - GlobalTool.UnLoadFishBoneParam.Circle3CentertoSlot5YDis;
                            double FristX = GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleX1 - GlobalTool.UnLoadFishBoneParam.Circle3CentertoSlot5XDis;
                            fix.DiePosX = FristX -(SideCount-(i+1)) * GlobalTool.UnLoadFishBoneParam.FixtureSlotColumnDistance;
                            fix.DiePosY = CenterY - FishBoneIndex * GlobalTool.UnLoadFishBoneParam.FixtureLoadSpacing;
                            fix.DiePosθ = GlobalTool.SysIni.UnLoadInitialθ;
                            fix.HieghtZ = UnLoadHieghtZ;

                        }
                        for (int i = SideCount; i < SideCount * 2; i++)
                        {
                            var fix = FishBoneInfor.fixtureDieInfors[i];
                            double CenterY = (GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleY1_Rotate + GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleY2_Rotate) / 2 - GlobalTool.UnLoadFishBoneParam.Circle3CentertoSlot5YDis;
                            double FristX = GlobalTool.UnLoadFishBoneParam.UnLoadFixtureCircleX1_Rotate + GlobalTool.UnLoadFishBoneParam.FixtureBevelCenterToSlotDistanceX;
                            fix.DiePosX = FristX +  (i - SideCount) * GlobalTool.UnLoadFishBoneParam.FixtureSlotColumnDistance;
                            fix.DiePosY = CenterY + FishBoneIndex * GlobalTool.UnLoadFishBoneParam.FixtureLoadSpacing;
                            fix.DiePosθ = GlobalTool.SysIni.UnLoadRotateθ;
                            fix.HieghtZ = UnLoadHieghtZ;
                        }
                        break;
                    }
                case eFishBoneFunType.Load:
                    {

                        for (int i = 0; i < SideCount; i++)
                        {
                            var fix = FishBoneInfor.fixtureDieInfors[i];
                            fix.DiePosX = 9999;
                            fix.DiePosY = 9999;
                            fix.DiePosX = GlobalTool.LoadFishBoneParam.FirstFitureSolt1LoadXLoaction + (i) * GlobalTool.LoadFishBoneParam.FixtureSlotColumnDistance;
                            fix.DiePosY = GlobalTool.LoadFishBoneParam.FirstFitureSolt1LoadYLoaction - FishBoneIndex * GlobalTool.LoadFishBoneParam.FixtureLoadSpacing;
                            fix.DiePosθ = GlobalTool.LoadFishBoneParam.FirstFitureSolt1LoadθLoaction;
                            fix.HieghtZ = LoadHieghtZ;
                        }
                        for (int i = SideCount; i < SideCount * 2; i++)
                        {
                            var fix = FishBoneInfor.fixtureDieInfors[i];
                            fix.DiePosX = GlobalTool.LoadFishBoneParam.FirstFitureSolt6LoadXLoaction + (i - SideCount)  * GlobalTool.LoadFishBoneParam.FixtureSlotColumnDistance;
                            fix.DiePosY = GlobalTool.LoadFishBoneParam.FirstFitureSolt6LoadYLoaction + FishBoneIndex * GlobalTool.LoadFishBoneParam.FixtureLoadSpacing;
                            fix.DiePosθ = GlobalTool.LoadFishBoneParam.FirstFitureSolt6LoadθLoaction;
                            fix.HieghtZ = LoadHieghtZ;
                        }
                        break;
                    }
            }
            return true;
        }
    }
}
