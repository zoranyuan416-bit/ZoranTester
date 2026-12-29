using ADODB;
using HZH_Controls;
using Smart_Die_Test.SubForm;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Smart_Die_Test
{
    public class AutoLoadRecipe
    {
       
        public static bool LoadRecipe(string Operation, string TestRecipeName,ref string errorMsg,bool IsMetal= false)
        {
            errorMsg=string.Empty;
            string motionRecipeName = string.Empty;
            bool isGetName = GetMotionRecipeName(Operation, TestRecipeName, IsMetal, ref errorMsg, ref motionRecipeName);
            bool isLoad = LoadMotionRecipe(motionRecipeName, ref errorMsg);
            if (!isLoad)
            {
                return false;
            }
            AutoLoadRecipe.SetAllSelect();
            string testRecipeName = string.Empty;   
            isGetName = GetTestRecipeName(TestRecipeName, ref testRecipeName);
            isLoad = LoadTestRecipe(testRecipeName, ref errorMsg);
            if (!isLoad)
            {
                return false;
            }
            return true;
        }
        static bool GetMotionRecipeName(string Operation, string TestRecipeName, bool IsMetal,ref string errorMsg,ref string targetPath)
        {
            //获取MotionRecipe组合
            Dictionary<string, string> recipes = new Dictionary<string, string>();
            //
            string recipePath = "C:\\LIV\\Config\\MotionRecipe.csv";
            if (!System.IO.File.Exists(recipePath))
            {
                errorMsg = "MotionRecipe.csv is not exist.";
                return false;
            }
            try
            {
                using (var reader = new System.IO.StreamReader(recipePath))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        if (values.Length >= 3)
                        {
                            string key = values[1].Trim();
                            string value = values[2].Trim();
                            recipes[key] = value;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMsg= $"Failed to read MotionRecipe.csv. Exception: {ex.Message}";
                return false;
            }
            TestRecipeName = string.Empty;
            //复测
            if (TestRecipeName.Contains("ReTest"))
            {
                if (recipes.ContainsKey("ReTest"))
                {
                    targetPath= recipes["ReTest"];
                    return true;
                }
                else
                {
                    errorMsg= "Motion recipe for ReTest is not defined in MotionRecipe.csv.";
                    return false;
                }
            }
            //正常生产
            else
            {
                string _Operation = Operation;
                if (IsMetal)
                {
                    _Operation = $"METAL_{_Operation}";
                }
                if (recipes.ContainsKey(_Operation))
                {
                    targetPath = recipes[_Operation];
                    return true;
                }
                else
                {
                    errorMsg = $"Motion recipe for {_Operation} is not defined in MotionRecipe.csv.";
                    return false;
                }
            }
        }
        static bool GetTestRecipeName(string TestRecipeName, ref string targetPath)
        {
            string RootPath = "C:\\LIV\\Config\\TestPlan\\ProjectJudgment\\ProductionRecipe";
            var fileIndex = BuildFileIndex(RootPath);
            if (fileIndex.TryGetValue(TestRecipeName+".xml", out string fullPath))
            {
                targetPath = fullPath;
                return true;
            }
            else
            {
                return false;
            }
        }
        static bool LoadMotionRecipe(string recipePath, ref string errorMsg)
        {
            //检查路径是否存在
            if (!File.Exists(recipePath))
            {
                errorMsg = $"{recipePath} not exist!";
                return false;
            }

            GlobalTool.ProductIni = null;
            FrmMain.Instance.cbbProductList.Text = Path.GetFileNameWithoutExtension(recipePath);
            IAutomationDevice.mGlobal.ToTryLoad<ProducConfiguration>(ref GlobalTool.ProductIni, recipePath);
            GlobalTool.ProductFullName = recipePath;
            GlobalTool.ProductName = FrmMain.Instance.Text;

            string waferNo = DateTime.Now.ToString("yyyyMMddHHmm");
            GlobalTool.DataSavePathString2 = string.Format("{0}\\{1}", new object[] { GlobalTool.ProductName, waferNo });


            GlobalTool.ProductFilePath = recipePath;
            FrmMain.Instance.cbbProductList.Enabled = false;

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
                errorMsg = "Product Load FishBone Parameter UnSucessfully！";
                GlobalTool.IsLoadProductConfig1 = false;
                return false;
            }
            if (GlobalTool.FindWaffleParamterByWaffleName() == false)
            {
                errorMsg = "Product Load WafflePack Parameter UnSucessfully！";
                GlobalTool.IsLoadProductConfig1 = false;
                return false;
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

            FrmFixtureInfo.Instance.tabControlEx5.SelectedIndex = 2;
            FrmFixtureInfo.Instance.tabControlEx5.SelectedIndex = 3;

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
                return false;
            }
            //GlobalTool.LogView.LogInfor($"产品切换成功 starfID:{txtOpID.Text}, WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, 用户:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", $"Product switch successfully WafferSN:{txtWaferNo.Text}, LotSN:{txtLotNo.Text}, TypeSN:{txt_WO.Text}, User:{STD_IFrameWork.cFrameWork.UserInforData.User}, testPlan:{cbbTestPlanProductList.Text}, product:{cbbProductList.Text} ！", Color.Black);

            //MyMessageBox.Show("产品切换成功！");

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
            catch (Exception ex)
            {

            }
            return true;
        }
        static bool LoadTestRecipe(string recipePath, ref string errorMsg)
        {
            var TestPlanFile = new FileInfo(recipePath);
            bool isloda = FrmMain.Instance.LoadingTestPlanConfig(TestPlanFile, ref errorMsg);
            if (!isloda)
                return false;
            try
            {
                if (GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.SkipTestEnable == "ON")
                {
                    FrmMain.Instance.label11.Text = GlobalTool.CurrentTestPlanParameter.TestStep;
                }
                else
                {
                    if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.SkipTestEnable == "ON")
                    {
                        FrmMain.Instance.label11.Text = GlobalTool.CurrentTestPlanParameter.TestStep_L;
                    }
                    else
                    {
                        FrmMain.Instance.label11.Text = $"R:{GlobalTool.CurrentTestPlanParameter.TestStep} L:{GlobalTool.CurrentTestPlanParameter.TestStep_L}";
                    }
                }
            }
            catch
            { }
            return true;
        }
        static Dictionary<string, string> BuildFileIndex(string rootPath)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in Directory.EnumerateFiles(rootPath, "*", SearchOption.AllDirectories))
            {
                string name = Path.GetFileName(file);

                if (!dict.ContainsKey(name))
                {
                    dict.Add(name, file);
                }
            }

            return dict;
        }
        public static void SetAllSelect()
        {
            //ng
            foreach (var NgWaffle in FrmFixtureInfo.Instance.UnLoadWafflePack_NG)
            {
                NgWaffle.cbx_Select.Checked = false;
                NgWaffle.chkbtn_StatusChange.Checked = false;
                Thread.Sleep(200);
                NgWaffle.cbx_Select.Checked = true;
                NgWaffle.chkbtn_StatusChange.Checked = true;
            }
            //load
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
            {
                foreach (var NgWaffle in FrmFixtureInfo.Instance.LoadWafflePackInfor)
                {
                    NgWaffle.cbx_Select.Checked = false;
                    NgWaffle.chkbtn_StatusChange.Checked = false;
                    Thread.Sleep(200);
                    NgWaffle.cbx_Select.Checked = true;
                    NgWaffle.chkbtn_StatusChange.Checked = true;
                }
            }
            else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
            {
                foreach (var NgWaffle in FrmFixtureInfo.Instance.LoadFishBoneInfor)
                {
                    NgWaffle.FishBoneInfor.cbx_Select.Checked = false;
                    NgWaffle.FishBoneInfor.chkbtn_StatusChange.Checked = false;
                    Thread.Sleep(200);
                    NgWaffle.FishBoneInfor.cbx_Select.Checked = true;
                    NgWaffle.FishBoneInfor.chkbtn_StatusChange.Checked = true;
                }
            }
            //unload
            if (GlobalTool.ProductIni.unLoadLoactionType ==  UnLoadLoactionType.Waffle_Pack)
            {
                foreach (var NgWaffle in FrmFixtureInfo.Instance.UnLoadWafflePackInfor)
                {
                    NgWaffle.cbx_Select.Checked = false;
                    NgWaffle.chkbtn_StatusChange.Checked = false;
                    Thread.Sleep(200);
                    NgWaffle.cbx_Select.Checked = true;
                    NgWaffle.chkbtn_StatusChange.Checked = true;
                }
            }
            else if (GlobalTool.ProductIni.unLoadLoactionType ==  UnLoadLoactionType.Fishbone)
            {
                foreach (var NgWaffle in FrmFixtureInfo.Instance.UnLoadFishBoneInfor)
                {
                    NgWaffle.FishBoneInfor.cbx_Select.Checked = false;
                    NgWaffle.FishBoneInfor.chkbtn_StatusChange.Checked = false;
                    Thread.Sleep(200);
                    NgWaffle.FishBoneInfor.cbx_Select.Checked = true;
                    NgWaffle.FishBoneInfor.chkbtn_StatusChange.Checked = true;
                }
            }

            //Update
            FrmFixtureInfo.Instance.btn_Update.PerformClick();

        }

    }

    public class CheckSNList
    {
        public static bool SN_IN_LIST(string Lotsn,string OperationName,string SN)
        {
            if (!GlobalTool.CurrentTestPlanParameter.IsCheckSNList)
                return true;
            try
            {
                return cLMTWebApi.GetSNList_New(Lotsn, OperationName).Contains(SN);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
