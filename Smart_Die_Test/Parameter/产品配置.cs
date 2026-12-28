
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Microsoft.WindowsAPICodePack.Dialogs;
namespace Smart_Die_Test
{
    public partial class 产品配置 : Form
    {
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        public ProducConfiguration currentProduct = null;
        System.Windows.Forms.ToolStripMenuItem DelSelect = new ToolStripMenuItem();
        System.Windows.Forms.ToolStripMenuItem ModifiySelect = new ToolStripMenuItem();
        System.Windows.Forms.ToolStripMenuItem AddNewItem = new ToolStripMenuItem();
        System.Windows.Forms.ToolStripMenuItem DelSelect1 = new ToolStripMenuItem();
        System.Windows.Forms.ToolStripMenuItem ModifiySelect1 = new ToolStripMenuItem();
        System.Windows.Forms.ToolStripMenuItem AddNewItem1 = new ToolStripMenuItem();
        System.Windows.Forms.ToolStripMenuItem CheckedItem = new ToolStripMenuItem();
        private bool IsAutoRunSettingMode = false;
        GrenralFishboneParameter grenralFishboneParameter = new GrenralFishboneParameter();
        GrenralWafflePackParameter grenralWafflePackParameter = new GrenralWafflePackParameter();

        private string ProductFullName = "";
        public 产品配置(bool _IsAutoRunSettingMode = false, string _ProductFullName = "")
        {
            IsAutoRunSettingMode = _IsAutoRunSettingMode;
            ProductFullName = _ProductFullName;
            InitializeComponent();
            this.CriteriaMenuStrip.ImageScalingSize = new global::System.Drawing.Size(20, 20);
            this.CriteriaMenuStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
            {
                 this.AddNewItem,
                 this.CheckedItem,

            });

            this.AddNewItem.Name = "恢复默认配置";
            this.AddNewItem.Size = new global::System.Drawing.Size(185, 26);
            this.AddNewItem.Text = "恢复默认配置";
            this.AddNewItem.Click += new global::System.EventHandler(this.AddNew_Click);

            if (收纳配置.Instance.IsHandleCreated) // zxf 20241206
            {
                if (收纳配置.Instance.IsDisposed == false)
                {
                    收纳配置.Instance.Dispose();
                }
            }

            收纳配置.Instance.TopLevel = false;
            收纳配置.Instance.FormBorderStyle = FormBorderStyle.None;
            收纳配置.Instance.Height = 450;
            收纳配置.Instance.Dock = DockStyle.Bottom;
            收纳配置.Instance.Show();
            收纳配置.Instance.Initial();
            tpg_WaffleParam.Controls.Add((Control)收纳配置.Instance);
        }


        private void AddNew_Click(object sender, EventArgs e)
        {
            DefultSetting();

        }
        private void UpdateUIToConfig()
        {
            if (currentProduct == null) return;

            收纳配置.Instance.UpDateUIToConfig();
            currentProduct.SheetAreaCollectIni = 收纳配置.Instance._SheetAreaCollectIni;
            currentProduct.FishBoneTypeName = cbFishBoneTypeName_Load.Text;
            currentProduct.FishBoneTypeName_UnLoad = cbFishBoneTypeName_UnLoad.Text;

            currentProduct.LoadWaffleTypeName = cbLoadWaffleParkName.Text;
            currentProduct.UnLoadWaffleTypeName = cbUnLoadWaffleParkName.Text;
            currentProduct.NGWaffleTypeName = cbNGWaffleParkName.Text;

            //try
            //{
            //    currentProduct.IsLeftSafeYEnable = checkBox2.Checked;
            //    currentProduct.IsRightSafeYEnable = checkBox3.Checked;
            //    currentProduct.LeftOSASafeY = Convert.ToDouble(textBox34.Text);
            //    currentProduct.RightOSASafeY = Convert.ToDouble(textBox33.Text);
            //}
            //catch (Exception e)
            //{
            //}

            try
            {
                currentProduct.ToolR_PickPosZ = Convert.ToDouble(txtRightToolAPickHight.Text);
                currentProduct.ToolR_PutPosZA = Convert.ToDouble(txtRightToolAPlaceHight.Text);

                currentProduct.ToolM_PickPosZA = Convert.ToDouble(txtToolBPickAHight.Text);
                currentProduct.ToolM_PutPosZA = Convert.ToDouble(txtToolBPlaceAHight.Text);

                currentProduct.ToolL_PickPosZA = Convert.ToDouble(txtLeftToolCPickAHight.Text);

            }
            catch (Exception e)
            {

            }
            #region 治具参数
            try
            {
                currentProduct.FixtureBevelCenterToSlotDistanceX = Convert.ToDouble(txt_CircleCentertoSlotXDis_Load.Text);
                currentProduct.FixtureBevelCenterToSlotDistanceY = Convert.ToDouble(txt_CircleCentertoSlotYDis_Load.Text);
                currentProduct.Circle3CentertoSlot5XDis = Convert.ToDouble(txt_Circle3CentertoSlot5XDis_Load.Text);
                currentProduct.Circle3CentertoSlot5YDis = Convert.ToDouble(txt_Circle3CentertoSlot5YDis_Load.Text);
                currentProduct.FixtureSlotWieth = Convert.ToDouble(txt_Slot_Width_Load.Text);
                currentProduct.FixtureSlotHeight = Convert.ToDouble(txt_Slot_Height_Load.Text);
                currentProduct.FixtureLoadSpacing = Convert.ToDouble(txt_LoadFixture_Pitch_Load.Text);
                currentProduct.FixtureUnLoadSpacing = Convert.ToDouble(txt_UnLoadFixture_Pitch_Load.Text);
                currentProduct.FixtureSlotColumnDistance = Convert.ToDouble(txt_Slot_ColumPitch_Load.Text);
                currentProduct.FixtureSlotCount = Convert.ToInt32(txt_FixtureSideCount_Load.Text);
            }
            catch
            {

            }
            #endregion

            #region 上料参数

            currentProduct.MaterialCameraPreciousZWorkPos = Convert.ToDouble(this.txtLoadCameraPreciousZHigh.Text);
            currentProduct.FristLocationLightValue = Convert.ToInt32(txtAssistantLightValue.Text);
            currentProduct.SecondLocationLightValue = Convert.ToInt32(txt_LocationSpotLightValue.Text);
            try
            {
                currentProduct.UnLoadAirTime = Convert.ToInt32(txt_PutChipAirTime.Text);               
                currentProduct.FirstFitureSolt1LoadXLoaction = Convert.ToDouble(txt_FirstFitureSolt1LoadXLoaction.Text);
                currentProduct.FirstFitureSolt1LoadYLoaction = Convert.ToDouble(txt_FirstFitureSolt1LoadYLoaction.Text);
                currentProduct.FirstFitureSolt1LoadθLoaction = Convert.ToDouble(txt_FirstFitureSolt1LoadθLoaction.Text);

                currentProduct.FirstFitureSolt6LoadXLoaction = Convert.ToDouble(txt_FirstFitureSolt6LoadXLoaction.Text);
                currentProduct.FirstFitureSolt6LoadYLoaction = Convert.ToDouble(txt_FirstFitureSolt6LoadYLoaction.Text);
                currentProduct.FirstFitureSolt6LoadθLoaction = Convert.ToDouble(txt_FirstFitureSolt6LoadθLoaction.Text);
             
              
                //测高仪
                currentProduct.LaserAltimeterLoadXLoaction1 = Convert.ToDouble(txt_LoadLaserAltimeterPosX1.Text);
                currentProduct.LaserAltimeterLoadYLoaction1 = Convert.ToDouble(txt_LoadLaserAltimeterPosY1.Text);
                currentProduct.LaserAltimeterUnLoadXLoaction1 = Convert.ToDouble(txt_UnLoadLaserAltimeterPosX1.Text);
                currentProduct.LaserAltimeterUnLoadYLoaction1 = Convert.ToDouble(txt_UnLoadLaserAltimeterPosY1.Text);
                currentProduct.LaserAltimeterLoadXLoaction2 = Convert.ToDouble(txt_LoadLaserAltimeterPosX2.Text);
                currentProduct.LaserAltimeterLoadYLoaction2 = Convert.ToDouble(txt_LoadLaserAltimeterPosY2.Text);
                currentProduct.LaserAltimeterUnLoadXLoaction2 = Convert.ToDouble(txt_UnLoadLaserAltimeterPosX2.Text);
                currentProduct.LaserAltimeterUnLoadYLoaction2 = Convert.ToDouble(txt_UnLoadLaserAltimeterPosY2.Text);
                currentProduct.LaserAltimeterLoadXLoactionBase = Convert.ToDouble(txt_LoadLaserAltimeterPosXBase.Text);
                currentProduct.LaserAltimeterLoadYLoactionBase = Convert.ToDouble(txt_LoadLaserAltimeterPosYBase.Text);
                currentProduct.LaserAltimeterUnLoadXLoactionBase = Convert.ToDouble(txt_UnLoadLaserAltimeterPosXBase.Text);
                currentProduct.LaserAltimeterUnLoadYLoactionBase = Convert.ToDouble(txt_UnLoadLaserAltimeterPosYBase.Text);
                currentProduct.LaserAltimeterLoadUpperLimit = Convert.ToDouble(txt_LoadLaserAltimeterUpperLimit.Text);
                currentProduct.LaserAltimeterLoadLowerLimit = Convert.ToDouble(txt_LoadLaserAltimeterLowerLimit.Text);
                currentProduct.LaserAltimeterUnLoadUpperLimit = Convert.ToDouble(txt_UnLoadLaserAltimeterUpperLimit.Text);
                currentProduct.LaserAltimeterUnLoadLowerLimit = Convert.ToDouble(txt_UnLoadLaserAltimeterLowerLimit.Text);

                currentProduct.LaserAltimeterLoadUpperLimit_Tight = Convert.ToDouble(txt_LoadLaserAltimeterUpperLimit_Tight.Text);
                currentProduct.LaserAltimeterLoadLowerLimit_Tight = Convert.ToDouble(txt_LoadLaserAltimeterLowerLimit_Tight.Text);
                currentProduct.LaserAltimeterUnLoadUpperLimit_Tight = Convert.ToDouble(txt_UnLoadLaserAltimeterUpperLimit_Tight.Text);
                currentProduct.LaserAltimeterUnLoadLowerLimit_Tight = Convert.ToDouble(txt_UnLoadLaserAltimeterLowerLimit_Tight.Text);

                // currentProduct.ToolRPickHight = Convert.ToDouble(txtToolRPickPartHight.Text);
                currentProduct.loadLoactionType = (LoadLoactionType)Enum.Parse(typeof(LoadLoactionType), cbLoadModeType.Text);
                currentProduct.EnableFishboneUnspecified_Load = cbxFishboneUnspecified_Load.Checked;
                currentProduct.LoadProductType = currentProduct.loadLoactionType;

                currentProduct.unLoadLoactionType = (UnLoadLoactionType)Enum.Parse(typeof(UnLoadLoactionType), cbUnLoadModeType.Text); // zxf 20241205
                currentProduct.fixtureUnLoadType = FixtureUnLoadType.Mixed_Placement;  // (FixtureUnLoadType)Enum.Parse(typeof(FixtureUnLoadType), cbFixtureUnLoadType.Text); // zxf 20241205
                currentProduct.EnableFishboneUnspecified_UnLoad = cbxFishboneUnspecified_UnLoad.Checked;
                currentProduct.LoadθScanBarcodePos= Convert.ToDouble(txt_LoadθScanBarcodePos.Text);
                currentProduct.LoadZScanBarcodePos= Convert.ToDouble(txt_LoadZScanBarcodePos.Text );
                currentProduct.LoadYScanBarcodePos= Convert.ToDouble(txt_LoadYScanBarcodePos.Text );
                currentProduct.LoadXScanBarcodePos= Convert.ToDouble(txt_LoadXScanBarcodePos.Text );

                currentProduct.LoadXScrewPos = Convert.ToDouble(txt_LoadXScrewPos.Text);
                currentProduct.LoadYScrewPos = Convert.ToDouble(txt_LoadYScrewPos.Text);
                currentProduct.LoadθScrewPos = Convert.ToDouble(txt_LoadθScrewPos.Text);
                currentProduct.CarryXScrewPos = Convert.ToDouble(txt_CarryXScrewPos.Text);

                currentProduct.UnLoadθScanBarcodePos = Convert.ToDouble(txt_UnLoadθScanBarcodePos.Text);
                currentProduct.UnLoadZScanBarcodePos = Convert.ToDouble(txt_UnLoadZScanBarcodePos.Text);
                currentProduct.UnLoadYScanBarcodePos = Convert.ToDouble(txt_UnLoadYScanBarcodePos.Text);
                currentProduct.UnLoadXScanBarcodePos = Convert.ToDouble(txt_UnLoadXScanBarcodePos.Text);

                currentProduct.UnLoadFixtureCircleX1 = Convert.ToDouble(txtUnLoadSnapCircleXPos1.Text);
                currentProduct.UnLoadFixtureCircleY1 = Convert.ToDouble(txtUnLoadSnapCircleYPos1.Text);
                currentProduct.UnLoadFixtureCircleX2 = Convert.ToDouble(txtUnLoadSnapCircleXPos2.Text);
                currentProduct.UnLoadFixtureCircleY2 = Convert.ToDouble(txtUnLoadSnapCircleYPos2.Text);

                currentProduct.UnLoadFixtureCircleX1_Rotate = Convert.ToDouble(txtUnLoadSnapCircleXPos1_Rotate.Text);
                currentProduct.UnLoadFixtureCircleY1_Rotate = Convert.ToDouble(txtUnLoadSnapCircleYPos1_Rotate.Text);
                currentProduct.UnLoadFixtureCircleX2_Rotate = Convert.ToDouble(txtUnLoadSnapCircleXPos2_Rotate.Text);
                currentProduct.UnLoadFixtureCircleY2_Rotate = Convert.ToDouble(txtUnLoadSnapCircleYPos2_Rotate.Text);

            
                currentProduct.SnapCameraZPos = Convert.ToDouble(txtSnapCameraZPos2.Text);
                currentProduct.SnapCameraZPos_WafflePack = Convert.ToDouble(txtSnapCameraZPos_WafflePack.Text);
                currentProduct.UnLoadPutDieZPos = Convert.ToDouble(txtUnLoadPutDieZPos.Text);
              

                currentProduct.UnLoadXScrewPos = Convert.ToDouble(txt_UnLoadXScrewPos.Text);
                currentProduct.UnLoadYScrewPos = Convert.ToDouble(txt_UnLoadYScrewPos.Text);
                currentProduct.UnLoadθScrewPos = Convert.ToDouble(txt_UnLoadθScrewPos.Text);
                currentProduct.CarryX3ScrewPos = Convert.ToDouble(txt_CarryX3ScrewPos.Text);


            }
            catch { }


            #endregion

            #region 右旋转平台

            currentProduct.PinAWorkFrontPos = Convert.ToDouble(txtRightPinFrontWorkZPos.Text);

            currentProduct.RightFrontCouplingXWorkPos = Convert.ToDouble(txtRightFrontCouplingWorkXPos.Text);
            currentProduct.RightFrontCouplingYWorkPos = Convert.ToDouble(txtRightFrontCouplingWorkYPos.Text);
            currentProduct.RightFrontCouplingZWorkPos = Convert.ToDouble(txtRightFrontCouplingWorkZPos.Text);

            currentProduct.OcrCameraZAWorPos = Convert.ToDouble(txtRightStationAViewOCRPartZPos.Text);
            #endregion

            #region 左旋转平台

            currentProduct.PinBWorkFrontPos = Convert.ToDouble(txtLeftPinFrontWorkZPos.Text);
            currentProduct.LeftFrontCouplingXWorkPos = Convert.ToDouble(txtLeftFrontCouplingWorkXPos.Text);
            currentProduct.LeftFrontCouplingYWorkPos = Convert.ToDouble(txtLeftFrontCouplingWorkYPos.Text);
            currentProduct.LeftFrontCouplingZWorkPos = Convert.ToDouble(txtLeftFrontCouplingWorkZPos.Text);


            currentProduct.LowCamerWorkAHight = Convert.ToDouble(txtLowCameraAWorlPos.Text);

            #endregion


            currentProduct.LeftAOSAX = Convert.ToDouble(txtLeftFrontOSAWorkXPos.Text);
            currentProduct.LeftAOSAY = Convert.ToDouble(txtLeftFrontOSAWorkYPos.Text);
            currentProduct.LeftAOSAZ = Convert.ToDouble(txtLeftFrontOSAWorkZPos.Text);

            currentProduct.RightAOSAX = Convert.ToDouble(txtRightFrontOSAWorkXPos.Text);
            currentProduct.RightAOSAY = Convert.ToDouble(txtRightFrontOSAWorkYPos.Text);
            currentProduct.RightAOSAZ = Convert.ToDouble(txtRightFrontOSAWorkZPos.Text);

            currentProduct.OCRStationLightValue = Convert.ToInt16(txtOCRStationALightValue.Text);

            currentProduct.LeftStationALightValue = Convert.ToInt16(txtLeftStationALightValue.Text);


            currentProduct.Left_WorkPosOffsetX = Convert.ToDouble(textBox_L_WorkPosOffsetX.Text);
            currentProduct.Left_WorkPosOffsetY = Convert.ToDouble(textBox_L_WorkPosOffsetY.Text);
            currentProduct.Right_WorkPosOffsetX = Convert.ToDouble(textBox_R_WorkPosOffsetX.Text);
            currentProduct.Right_WorkPosOffsetY = Convert.ToDouble(textBox_R_WorkPosOffsetY.Text);


            try
            {
                currentProduct.DownCameraViewToolCPos = Convert.ToDouble(textBox12.Text);
                currentProduct.CurrentVisionProjectName = comboBox1.Text;
                currentProduct.IsAutoChangeVisionProject = checkBox1.Checked;
            }
            catch
            { }

            // 下料相机
            currentProduct.UnLoadCameraExpTime = Convert.ToInt32(txt_DownCameraViewPartExpValue.Text);
            currentProduct.UnLoadCameraLightValue = Convert.ToInt32(txt_DownCameraViewPartSpotLightValue.Text);
            currentProduct.UnLoadCameraRingLightValue = Convert.ToInt32(txt_DownCameraViewPartRingLightValue.Text);
            currentProduct.UnLoadCameraExpTime_WafflePack = Convert.ToInt32(txt_DownCameraViewPartExpValue2.Text);
            currentProduct.UnLoadCameraLightValue_WafflePack = Convert.ToInt32(txt_DownCameraViewPartSpotLightValue2.Text);
            currentProduct.UnLoadCameraRingLightValue_WafflePack = Convert.ToInt32(txt_DownCameraViewPartRingLightValue2.Text);

            // 下相机
            currentProduct.DownCameraViewPartRingLightValue = Convert.ToInt32(textBox_DownCameraRingLight.Text);
            currentProduct.DownCameraViewPartSpotLightValue = Convert.ToInt32(textBox_DownCameraPointLight.Text);
            currentProduct.DownCameraViewPartExpValue = Convert.ToInt32(textBox_DownCameraEv.Text);

            currentProduct.RightFrontCameraExpTime = Convert.ToInt32(txt_RightFront_Exp.Text);
            currentProduct.LeftFrontCameraExpTime = Convert.ToInt32(txt_LeftFront_Exp.Text);
            currentProduct.RoughLoadCameraExpTime = Convert.ToInt32(txt_AssistantCamera_Exp.Text);
            currentProduct.PreLoadCameraExpTime = Convert.ToInt32(txt_LocationCameraExpValue.Text);
            currentProduct.PreLoadCameraBuleRingLightValue = Convert.ToInt32(txt_LocationBuleRingLightValue.Text);
            currentProduct.DieSizeWidth = Convert.ToDouble(txt_ProductWidth.Text);
            currentProduct.DieSizeHeight = Convert.ToDouble(txt_ProductLenght.Text);
            currentProduct.DieSizeThick = 0;
            currentProduct.IsNeetContinuousProctuction = checkBox13.Checked;

            try
            {
                currentProduct.ToolAPickOffset = Convert.ToDouble(txtToolAPickOffset.Text);
                currentProduct.ToolBPickOffset = Convert.ToDouble(txtToolBPickOffset.Text);
                currentProduct.ToolCPickOffset = Convert.ToDouble(txtToolCPickOffset.Text);

                currentProduct.ToolAPlaceOffset = Convert.ToDouble(txtToolAPlaceOffset.Text);
                currentProduct.ToolBPlaceOffset = Convert.ToDouble(txtToolBPlaceOffset.Text);
                currentProduct.ToolCPlaceOffset = Convert.ToDouble(txtToolCPlaceOffset.Text);

                currentProduct.UnloadCarrierOffsetX = Convert.ToDouble(textBox_UnloadCarrierOffsetX.Text);
                currentProduct.UnloadCarrierOffsetY = Convert.ToDouble(textBox_UnloadCarrierOffsetY.Text);
                currentProduct.UnloadCarrierOffsetX6_10 = Convert.ToDouble(textBox_UnloadCarrierOffsetX6_10.Text);
                currentProduct.UnloadCarrierOffsetY6_10 = Convert.ToDouble(textBox_UnloadCarrierOffsetY6_10.Text);
            }
            catch
            { }
            try
            {
                currentProduct.ocrstation = (OCRStation)Enum.Parse(typeof(OCRStation), comboBox2.Text);
            }
            catch { }

            currentProduct.LeftAngleOffsetBeforeTest = (double)this.nud_LeftAngleOffsetBeforeTest.Value;
            currentProduct.LeftHoleOffsetBeforePutDown = (double)this.nud_LeftHoleOffsetBeforePutDown.Value;
            currentProduct.RightAngleOffsetBeforeTest = (double)this.nud_RightAngleOffsetBeforeTest.Value;
            currentProduct.RightHoleOffsetBeforePutDown = (double)this.nud_RightHoleOffsetBeforePutDown.Value;
            currentProduct.LeftBackToLoadOffsetY = (double)this.nud_LeftBackToLoadOffsetY.Value;
            currentProduct.RightBackToLoadOffsetY = (double)this.nud_RightBackToLoadOffsetY.Value;



            try
            {
                currentProduct.IsSaveAutoPdSeedILRawData = false;
                currentProduct.IsSaveILRawData = chkRawDataIL.Checked;
                currentProduct.IsSaveEARawData = chkRawDataEA.Checked;
                currentProduct.IsSaveSOARawData = chkRawDataSOA.Checked;
                currentProduct.IsSaveSingleTotalRawData = chkRawDataSingle.Checked;
                currentProduct.IsSaveTotalRawData = false;
                currentProduct.IsSaveWLRawData = chkRawDataWL.Checked;

            }
            catch
            { }

            #region 中转参数

            try
            {
                currentProduct.MidDownCameraViewPos = Convert.ToDouble(txtToolBMidDownViewPosZ.Text);
                currentProduct.MidDownCameraRingLightValue = Convert.ToInt32(textBox5.Text);
                currentProduct.MidDownCameraSpotLightValue = Convert.ToInt32(textBox9.Text);
                currentProduct.MidDownCameraExpValue = Convert.ToInt32(textBox10.Text);
            }
            catch
            { }
            #endregion

            try
            {
                currentProduct.DivergeR_X = new DivergeRModel()
                {
                    DivergeStartOffset = Convert.ToDouble(txtDivergeStartOffsetX.Text),
                    SearchRange = Convert.ToDouble(txtDivergeSearchRangeX.Text),
                    SpeedRatio = Convert.ToDouble(txtDivergeSearchSpeedX.Text),
                    Pos = Convert.ToDouble(textBox_H_ScanPos.Text),
                };

                currentProduct.DivergeR_Y = new DivergeRModel()
                {
                    DivergeStartOffset = Convert.ToDouble(txtDivergeStartOffsetY.Text),
                    SearchRange = Convert.ToDouble(txtDivergeSearchRangeY.Text),
                    SpeedRatio = Convert.ToDouble(txtDivergeSearchSpeedY.Text),

                };
                currentProduct.DivergeL_X = new DivergeRModel()
                {
                    DivergeStartOffset = Convert.ToDouble(txt_LS_DivergeStartOffsetX.Text),
                    SearchRange = Convert.ToDouble(txt_LS_DivergeSearchRangeX.Text),
                    SpeedRatio = Convert.ToDouble(txt_LS_DivergeSearchSpeedX.Text),
                    Pos = Convert.ToDouble(txt_LS_H_ScanPos.Text),
                };

                currentProduct.DivergeL_Y = new DivergeRModel()
                {
                    DivergeStartOffset = Convert.ToDouble(txt_LS_DivergeStartOffsetY.Text),
                    SearchRange = Convert.ToDouble(txt_LS_DivergeSearchRangeY.Text),
                    SpeedRatio = Convert.ToDouble(txt_LS_DivergeSearchSpeedY.Text),

                };
            }
            catch (Exception e)
            {

            }
        }

        public void UpdateConfigToUI()
        {
            if (currentProduct == null) return;

            try
            {

                cbFishBoneTypeName_Load.Text = currentProduct.FishBoneTypeName;
                cbFishBoneTypeName_UnLoad.Text = currentProduct.FishBoneTypeName_UnLoad;
                cbLoadWaffleParkName.Text = currentProduct.LoadWaffleTypeName;
                cbUnLoadWaffleParkName.Text = currentProduct.UnLoadWaffleTypeName;
                cbNGWaffleParkName.Text = currentProduct.NGWaffleTypeName;
                checkBox13.Checked = currentProduct.IsNeetContinuousProctuction;
                if (currentProduct.SheetAreaCollectIni == null)
                    收纳配置.Instance._SheetAreaCollectIni = new cAearSettingCollection();
                else
                    收纳配置.Instance._SheetAreaCollectIni = currentProduct.SheetAreaCollectIni;
                收纳配置.Instance.UpDateConfigToUI();

             
            }
            catch
            { }

            //try
            //{
            //    checkBox2.Checked = currentProduct.IsLeftSafeYEnable;
            //    checkBox3.Checked = currentProduct.IsRightSafeYEnable;
            //    textBox34.Text = currentProduct.LeftOSASafeY.ToString();
            //    textBox33.Text = currentProduct.RightOSASafeY.ToString();
            //}
            //catch (Exception e)
            //{
            //}

            try
            {              
                txtToolAPickPartHight.Text = GlobalTool.SysIni.ToolAPickHight.ToString();
            }
            catch (Exception e)
            {
            }

            try
            {

                if (currentProduct.ToolR_PickPosZ < -999)
                    currentProduct.ToolR_PickPosZ = GlobalTool.SysIni.ToolAPickHight;
                if (currentProduct.ToolR_PutPosZA < -999)
                    currentProduct.ToolR_PutPosZA = GlobalTool.SysIni.ToolAPlaceHight;
                if (currentProduct.ToolR_PutPosZB < -999)
                    currentProduct.ToolR_PutPosZB = GlobalTool.SysIni.ToolAPlaceBHight;
                if (currentProduct.ToolM_PickPosZA < -999)
                    currentProduct.ToolM_PickPosZA = GlobalTool.SysIni.ToolBPickHight;
                if (currentProduct.ToolM_PickPosZB < -999)
                    currentProduct.ToolM_PickPosZB = GlobalTool.SysIni.ToolBPickBHight;

                if (currentProduct.ToolM_PutPosZA < -999)
                    currentProduct.ToolM_PutPosZA = GlobalTool.SysIni.ToolBPlaceHight;
                if (currentProduct.ToolM_PutPosZB < -999)
                    currentProduct.ToolM_PutPosZB = GlobalTool.SysIni.ToolBRearPlaceHight;
                if (currentProduct.ToolL_PickPosZA < -999)
                    currentProduct.ToolL_PickPosZA = GlobalTool.SysIni.ToolCPickHight;
                if (currentProduct.ToolL_PickPosZB < -999)
                    currentProduct.ToolL_PickPosZB = GlobalTool.SysIni.ToolCRearPickHight;


                txtRightToolAPickHight.Text = currentProduct.ToolR_PickPosZ.ToString();
                txtRightToolAPlaceHight.Text = currentProduct.ToolR_PutPosZA.ToString();

                txtToolBPickAHight.Text = currentProduct.ToolM_PickPosZA.ToString();
                txtToolBPlaceAHight.Text = currentProduct.ToolM_PutPosZA.ToString();

                txtLeftToolCPickAHight.Text = currentProduct.ToolL_PickPosZA.ToString();

            }
            catch (Exception e)
            {

            }

            try
            {
                chkRawDataIL.Checked = currentProduct.IsSaveILRawData;
                chkRawDataEA.Checked = currentProduct.IsSaveEARawData;
                chkRawDataSOA.Checked = currentProduct.IsSaveSOARawData;
                chkRawDataSingle.Checked = currentProduct.IsSaveSingleTotalRawData;
                chkRawDataWL.Checked = currentProduct.IsSaveWLRawData;

                textBox12.Text = currentProduct.DownCameraViewToolCPos.ToString();
            }
            catch
            { }


            this.txtLoadCameraPreciousZHigh.Text = currentProduct.MaterialCameraPreciousZWorkPos.ToString();

            txtAssistantLightValue.Text = currentProduct.FristLocationLightValue.ToString();
            txt_LocationSpotLightValue.Text = currentProduct.SecondLocationLightValue.ToString();
            try
            {
                comboBox1.Text = currentProduct.CurrentVisionProjectName;
                checkBox1.Checked = currentProduct.IsAutoChangeVisionProject;
            }
            catch
            { }
            try
            {

                txt_PutChipAirTime.Text = currentProduct.UnLoadAirTime.ToString();
               
                txt_FirstFitureSolt1LoadXLoaction.Text = currentProduct.FirstFitureSolt1LoadXLoaction.ToString();
                txt_FirstFitureSolt1LoadYLoaction.Text = currentProduct.FirstFitureSolt1LoadYLoaction.ToString();
                txt_FirstFitureSolt1LoadθLoaction.Text = currentProduct.FirstFitureSolt1LoadθLoaction.ToString();

                txt_FirstFitureSolt6LoadXLoaction.Text = currentProduct.FirstFitureSolt6LoadXLoaction.ToString();
                txt_FirstFitureSolt6LoadYLoaction.Text = currentProduct.FirstFitureSolt6LoadYLoaction.ToString();
                txt_FirstFitureSolt6LoadθLoaction.Text = currentProduct.FirstFitureSolt6LoadθLoaction.ToString();


                //测高仪
                txt_LoadLaserAltimeterPosX1.Text = currentProduct.LaserAltimeterLoadXLoaction1.ToString();
                txt_LoadLaserAltimeterPosY1.Text = currentProduct.LaserAltimeterLoadYLoaction1.ToString();
                txt_UnLoadLaserAltimeterPosX1.Text = currentProduct.LaserAltimeterUnLoadXLoaction1.ToString();
                txt_UnLoadLaserAltimeterPosY1.Text = currentProduct.LaserAltimeterUnLoadYLoaction1.ToString();
                txt_LoadLaserAltimeterPosX2.Text = currentProduct.LaserAltimeterLoadXLoaction2.ToString();
                txt_LoadLaserAltimeterPosY2.Text = currentProduct.LaserAltimeterLoadYLoaction2.ToString();
                txt_UnLoadLaserAltimeterPosX2.Text = currentProduct.LaserAltimeterUnLoadXLoaction2.ToString();
                txt_UnLoadLaserAltimeterPosY2.Text = currentProduct.LaserAltimeterUnLoadYLoaction2.ToString();
                txt_LoadLaserAltimeterPosXBase.Text = currentProduct.LaserAltimeterLoadXLoactionBase.ToString();
                txt_LoadLaserAltimeterPosYBase.Text = currentProduct.LaserAltimeterLoadYLoactionBase.ToString();
                txt_UnLoadLaserAltimeterPosXBase.Text = currentProduct.LaserAltimeterUnLoadXLoactionBase.ToString();
                txt_UnLoadLaserAltimeterPosYBase.Text = currentProduct.LaserAltimeterUnLoadYLoactionBase.ToString();
                txt_LoadLaserAltimeterUpperLimit.Text= currentProduct.LaserAltimeterLoadUpperLimit.ToString();
                txt_LoadLaserAltimeterLowerLimit.Text = currentProduct.LaserAltimeterLoadLowerLimit.ToString();
                txt_UnLoadLaserAltimeterUpperLimit.Text = currentProduct.LaserAltimeterUnLoadUpperLimit.ToString();
                txt_UnLoadLaserAltimeterLowerLimit.Text = currentProduct.LaserAltimeterUnLoadLowerLimit.ToString();

                txt_LoadLaserAltimeterUpperLimit_Tight.Text = currentProduct.LaserAltimeterLoadUpperLimit_Tight.ToString();
                txt_LoadLaserAltimeterLowerLimit_Tight.Text = currentProduct.LaserAltimeterLoadLowerLimit_Tight.ToString();
                txt_UnLoadLaserAltimeterUpperLimit_Tight.Text = currentProduct.LaserAltimeterUnLoadUpperLimit_Tight.ToString();
                txt_UnLoadLaserAltimeterLowerLimit_Tight.Text = currentProduct.LaserAltimeterUnLoadLowerLimit_Tight.ToString();
                //txtToolRPickPartHight.Text = currentProduct.ToolRPickHight.ToString();
                cbLoadModeType.Text = currentProduct.loadLoactionType.ToString();
                cbUnLoadModeType.Text = currentProduct.unLoadLoactionType.ToString(); // zxf 20241205
                cbxFishboneUnspecified_UnLoad.Checked=currentProduct.EnableFishboneUnspecified_UnLoad;

                cbFixtureUnLoadType.Text = currentProduct.fixtureUnLoadType.ToString(); // zxf 20241205



                txt_LoadθScanBarcodePos.Text = currentProduct.LoadθScanBarcodePos.ToString();
                txt_LoadZScanBarcodePos.Text = currentProduct.LoadZScanBarcodePos.ToString();
                txt_LoadYScanBarcodePos.Text = currentProduct.LoadYScanBarcodePos.ToString();
                txt_LoadXScanBarcodePos.Text = currentProduct.LoadXScanBarcodePos.ToString();

                txt_LoadXScrewPos.Text= currentProduct.LoadXScrewPos.ToString();
                txt_LoadYScrewPos.Text= currentProduct.LoadYScrewPos.ToString();
                txt_LoadθScrewPos.Text=currentProduct.LoadθScrewPos.ToString();
                txt_CarryXScrewPos.Text=currentProduct.CarryXScrewPos.ToString();

                txt_UnLoadθScanBarcodePos.Text = currentProduct.UnLoadθScanBarcodePos.ToString();
                txt_UnLoadZScanBarcodePos.Text = currentProduct.UnLoadZScanBarcodePos.ToString();
                txt_UnLoadYScanBarcodePos.Text = currentProduct.UnLoadYScanBarcodePos.ToString();
                txt_UnLoadXScanBarcodePos.Text = currentProduct.UnLoadXScanBarcodePos.ToString();

                txtUnLoadSnapCircleXPos1.Text = currentProduct.UnLoadFixtureCircleX1.ToString();
                txtUnLoadSnapCircleYPos1.Text = currentProduct.UnLoadFixtureCircleY1.ToString();
                txtUnLoadSnapCircleXPos2.Text = currentProduct.UnLoadFixtureCircleX2.ToString();
                txtUnLoadSnapCircleYPos2.Text = currentProduct.UnLoadFixtureCircleY2.ToString();

                txtUnLoadSnapCircleXPos1_Rotate.Text = currentProduct.UnLoadFixtureCircleX1_Rotate.ToString();
                txtUnLoadSnapCircleYPos1_Rotate.Text = currentProduct.UnLoadFixtureCircleY1_Rotate.ToString();
                txtUnLoadSnapCircleXPos2_Rotate.Text = currentProduct.UnLoadFixtureCircleX2_Rotate.ToString();
                txtUnLoadSnapCircleYPos2_Rotate.Text = currentProduct.UnLoadFixtureCircleY2_Rotate.ToString();               
                txtSnapCameraZPos2.Text = currentProduct.SnapCameraZPos.ToString();
                txtSnapCameraZPos_WafflePack.Text = currentProduct.SnapCameraZPos_WafflePack.ToString();
                txtUnLoadPutDieZPos.Text = currentProduct.UnLoadPutDieZPos.ToString();    
                txt_UnLoadXScrewPos.Text = currentProduct.UnLoadXScrewPos.ToString();
                txt_UnLoadYScrewPos.Text = currentProduct.UnLoadYScrewPos.ToString();
                txt_UnLoadθScrewPos.Text = currentProduct.UnLoadθScrewPos.ToString();
                txt_CarryX3ScrewPos.Text = currentProduct.CarryX3ScrewPos.ToString();
            }
            catch { }
            try
            {
                txt_CircleCentertoSlotXDis_Load.Text = currentProduct.FixtureBevelCenterToSlotDistanceX.ToString();
                txt_CircleCentertoSlotYDis_Load.Text = currentProduct.FixtureBevelCenterToSlotDistanceY.ToString();
                txt_Circle3CentertoSlot5XDis_Load.Text = currentProduct.Circle3CentertoSlot5XDis.ToString();
                txt_Circle3CentertoSlot5YDis_Load.Text = currentProduct.Circle3CentertoSlot5YDis.ToString();
                txt_Slot_Width_Load.Text = currentProduct.FixtureSlotWieth.ToString();
                txt_Slot_Height_Load.Text = currentProduct.FixtureSlotHeight.ToString();
                txt_LoadFixture_Pitch_Load.Text = currentProduct.FixtureLoadSpacing.ToString();
                txt_UnLoadFixture_Pitch_Load.Text = currentProduct.FixtureUnLoadSpacing.ToString();
                txt_FixtureSideCount_Load.Text = currentProduct.FixtureSlotCount.ToString();
                txt_Slot_ColumPitch_Load.Text = currentProduct.FixtureSlotColumnDistance.ToString();
                cbLoadModeType.Text = currentProduct.loadLoactionType.ToString();
                cbxFishboneUnspecified_Load.Checked = currentProduct.EnableFishboneUnspecified_Load;
            }
            catch
            {

            }

            #region 下料参数
            // txtToolCPlaceHight.Text = currentProduct.ToolCPlaceHight.ToString();
            try
            {



            }
            catch
            { }
            #endregion

            #region 右旋转平台
            txtRightPinFrontWorkZPos.Text = currentProduct.PinAWorkFrontPos.ToString();


            txtRightFrontCouplingWorkXPos.Text = currentProduct.RightFrontCouplingXWorkPos.ToString();
            txtRightFrontCouplingWorkYPos.Text = currentProduct.RightFrontCouplingYWorkPos.ToString();
            txtRightFrontCouplingWorkZPos.Text = currentProduct.RightFrontCouplingZWorkPos.ToString();

            txtRightStationAViewOCRPartZPos.Text = currentProduct.OcrCameraZAWorPos.ToString();


            txtRightFrontOSAWorkXPos.Text = currentProduct.RightAOSAX.ToString();
            txtRightFrontOSAWorkYPos.Text = currentProduct.RightAOSAY.ToString();
            txtRightFrontOSAWorkZPos.Text = currentProduct.RightAOSAZ.ToString();

            #endregion

            #region 左旋转平台

            txtLeftPinFrontWorkZPos.Text = currentProduct.PinBWorkFrontPos.ToString();
            txtLeftFrontCouplingWorkXPos.Text = currentProduct.LeftFrontCouplingXWorkPos.ToString();
            txtLeftFrontCouplingWorkYPos.Text = currentProduct.LeftFrontCouplingYWorkPos.ToString();
            txtLeftFrontCouplingWorkZPos.Text = currentProduct.LeftFrontCouplingZWorkPos.ToString();

            txtLowCameraAWorlPos.Text = currentProduct.LowCamerWorkAHight.ToString();

            #endregion

            nud_LeftAngleOffsetBeforeTest.Value = (decimal)currentProduct.LeftAngleOffsetBeforeTest;
            nud_LeftHoleOffsetBeforePutDown.Value = (decimal)currentProduct.LeftHoleOffsetBeforePutDown;

            nud_RightAngleOffsetBeforeTest.Value = (decimal)currentProduct.RightAngleOffsetBeforeTest;
            nud_RightHoleOffsetBeforePutDown.Value = (decimal)currentProduct.RightHoleOffsetBeforePutDown;

            this.nud_LeftBackToLoadOffsetY.Value = (decimal)currentProduct.LeftBackToLoadOffsetY;
            this.nud_RightBackToLoadOffsetY.Value = (decimal)currentProduct.RightBackToLoadOffsetY;

            txtLeftFrontOSAWorkXPos.Text = currentProduct.LeftAOSAX.ToString();
            txtLeftFrontOSAWorkYPos.Text = currentProduct.LeftAOSAY.ToString();
            txtLeftFrontOSAWorkZPos.Text = currentProduct.LeftAOSAZ.ToString();

            txtLeftStationALightValue.Text = currentProduct.LeftStationALightValue.ToString();

            txtOCRStationALightValue.Text = currentProduct.OCRStationLightValue.ToString();


            textBox_L_WorkPosOffsetX.Text = currentProduct.Left_WorkPosOffsetX.ToString();
            textBox_L_WorkPosOffsetY.Text = currentProduct.Left_WorkPosOffsetY.ToString();
            textBox_R_WorkPosOffsetX.Text = currentProduct.Right_WorkPosOffsetX.ToString();
            textBox_R_WorkPosOffsetY.Text = currentProduct.Right_WorkPosOffsetY.ToString();

            // 下料相机
            txt_DownCameraViewPartExpValue.Text = currentProduct.UnLoadCameraExpTime.ToString();
            txt_DownCameraViewPartSpotLightValue.Text = currentProduct.UnLoadCameraLightValue.ToString();
            txt_DownCameraViewPartRingLightValue.Text = currentProduct.UnLoadCameraRingLightValue.ToString();
            txt_DownCameraViewPartExpValue2.Text = currentProduct.UnLoadCameraExpTime_WafflePack.ToString();
            txt_DownCameraViewPartSpotLightValue2.Text = currentProduct.UnLoadCameraLightValue_WafflePack.ToString();
            txt_DownCameraViewPartRingLightValue2.Text = currentProduct.UnLoadCameraRingLightValue_WafflePack.ToString();

            // 下相机 zxf
            textBox_DownCameraRingLight.Text = currentProduct.DownCameraViewPartRingLightValue.ToString();
            textBox_DownCameraPointLight.Text = currentProduct.DownCameraViewPartSpotLightValue.ToString();
            textBox_DownCameraEv.Text = currentProduct.DownCameraViewPartExpValue.ToString();

            txt_RightFront_Exp.Text = currentProduct.RightFrontCameraExpTime.ToString();
            txt_LeftFront_Exp.Text = currentProduct.LeftFrontCameraExpTime.ToString();
            txt_AssistantCamera_Exp.Text = currentProduct.RoughLoadCameraExpTime.ToString();
            txt_LocationCameraExpValue.Text = currentProduct.PreLoadCameraExpTime.ToString();
            txt_LocationBuleRingLightValue.Text = currentProduct.PreLoadCameraBuleRingLightValue.ToString();

            try
            {
                txtToolAPickOffset.Text = currentProduct.ToolAPickOffset.ToString();
                txtToolBPickOffset.Text = currentProduct.ToolBPickOffset.ToString();
                txtToolCPickOffset.Text = currentProduct.ToolCPickOffset.ToString();

                txtToolAPlaceOffset.Text = currentProduct.ToolAPlaceOffset.ToString();
                txtToolBPlaceOffset.Text = currentProduct.ToolBPlaceOffset.ToString();
                txtToolCPlaceOffset.Text = currentProduct.ToolCPlaceOffset.ToString();

                textBox_UnloadCarrierOffsetX.Text = currentProduct.UnloadCarrierOffsetX.ToString();
                textBox_UnloadCarrierOffsetY.Text = currentProduct.UnloadCarrierOffsetY.ToString();
                textBox_UnloadCarrierOffsetX6_10.Text = currentProduct.UnloadCarrierOffsetX6_10.ToString();
                textBox_UnloadCarrierOffsetY6_10.Text = currentProduct.UnloadCarrierOffsetY6_10.ToString();

                txtToolAPickPosX.Text = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X1, GlobalTool.eNozzleActType.PickUp, true, false).ToString();
                txtToolBPickPosX.Text = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X2, GlobalTool.eNozzleActType.PickUp, true, false).ToString();
                txtToolCPickPosX.Text = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X3, GlobalTool.eNozzleActType.PickUp, true, false).ToString();
                txtToolAPutPosX.Text = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X1, GlobalTool.eNozzleActType.PutDown, true, false).ToString();
                txtToolBPutPosX.Text = GlobalTool.GetNozzlePosByAxis(AxisNameType.Carry_X2, GlobalTool.eNozzleActType.PutDown, true, false).ToString();

            }
            catch
            { }

            txt_ProductWidth.Text = currentProduct.DieSizeWidth.ToString();
            txt_ProductLenght.Text = currentProduct.DieSizeHeight.ToString();

            txt_DieSizeThick.Text = currentProduct.DieSizeThick.ToString();

            try
            {
                comboBox2.Text = currentProduct.ocrstation.ToString();
            }
            catch { }


            try
            {
                txtToolBMidDownViewPosZ.Text = currentProduct.MidDownCameraViewPos.ToString();
                textBox5.Text = currentProduct.MidDownCameraRingLightValue.ToString();
                textBox9.Text = currentProduct.MidDownCameraSpotLightValue.ToString();
                textBox10.Text = currentProduct.MidDownCameraExpValue.ToString();

            }
            catch
            { }

            try
            {
                if (currentProduct.DivergeR_X != null)
                {
                    txtDivergeStartOffsetX.Text = currentProduct.DivergeR_X.DivergeStartOffset.ToString();
                    txtDivergeSearchRangeX.Text = currentProduct.DivergeR_X.SearchRange.ToString();
                    txtDivergeSearchSpeedX.Text = currentProduct.DivergeR_X.SpeedRatio.ToString();
                    textBox_H_ScanPos.Text = currentProduct.DivergeR_X.Pos.ToString();
                }

                if (currentProduct.DivergeR_Y != null)
                {
                    txtDivergeStartOffsetY.Text = currentProduct.DivergeR_Y.DivergeStartOffset.ToString();
                    txtDivergeSearchRangeY.Text = currentProduct.DivergeR_Y.SearchRange.ToString();
                    txtDivergeSearchSpeedY.Text = currentProduct.DivergeR_Y.SpeedRatio.ToString();

                }
                if (currentProduct.DivergeL_X != null)
                {
                    txt_LS_DivergeStartOffsetX.Text = currentProduct.DivergeL_X.DivergeStartOffset.ToString();
                    txt_LS_DivergeSearchRangeX.Text = currentProduct.DivergeL_X.SearchRange.ToString();
                    txt_LS_DivergeSearchSpeedX.Text = currentProduct.DivergeL_X.SpeedRatio.ToString();
                    txt_LS_H_ScanPos.Text = currentProduct.DivergeL_X.Pos.ToString();
                }

                if (currentProduct.DivergeL_Y != null)
                {
                    txt_LS_DivergeStartOffsetY.Text = currentProduct.DivergeL_Y.DivergeStartOffset.ToString();
                    txt_LS_DivergeSearchRangeY.Text = currentProduct.DivergeL_Y.SearchRange.ToString();
                    txt_LS_DivergeSearchSpeedY.Text = currentProduct.DivergeL_Y.SpeedRatio.ToString();

                }
            }
            catch (Exception e)
            {
            }

        }
        List<TextBox> Ba1 = new List<TextBox>();
        List<TextBox> Ba2 = new List<TextBox>();
        List<TextBox> Ba3 = new List<TextBox>();
        List<TextBox> Ba4 = new List<TextBox>();

        List<TextBox> PassBlue = new List<TextBox>();
        List<TextBox> OCRBlue = new List<TextBox>();
        List<TextBox> TestBlue = new List<TextBox>();
        List<TextBox> ConnectionBlue = new List<TextBox>();


        private void 产品配置_Load(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsMidDownCameraByPass)
            {
                groupBox17.Enabled = false;
                txtToolBMidDownViewPosZ.Enabled = false;
                checkBox17.Enabled = false;
                button9.Enabled = false;
            }

            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                txtLeftFrontCouplingWorkYPos.Enabled = false;
                txtLeftFrontOSAWorkYPos.Enabled = false;
                button15.Enabled = false;
                button16.Enabled = false;

                txtRightFrontCouplingWorkYPos.Enabled = false;
                txtRightFrontOSAWorkYPos.Enabled = false;
                button10.Enabled = false;
                button12.Enabled = false;

            }

            if (!GlobalTool.SysIni.IsDivergeRAxisEnable)
            {
                groupBox19.Visible = false;
            }

            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);

            if (!GlobalTool.IsOffLine)
            {
                try
                {
                    using (SharedTool tool = new SharedTool(GlobalTool.EquipSetting.ViosnComptureName,
                        GlobalTool.EquipSetting.ViosnCompturePwd, "192.168.100.101"))
                    {
                        string selectPath = @"\\192.168.100.101\VisionSystemConfig\ProductConfig";

                        var dicInfo = new DirectoryInfo(selectPath); //选择的目录信息  

                        DirectoryInfo[] dic = dicInfo.GetDirectories("*.*", SearchOption.TopDirectoryOnly);
                        foreach (DirectoryInfo temp in dic)
                        {
                            comboBox1.Items.Add(temp.Name);
                        }
                    }
                }
                catch (Exception exp)
                {
                    //MessageBox.Show(exp.Message);

                }
            }

            try
            {
                comboBox2.Items.AddRange(Enum.GetNames(typeof(OCRStation)));
            }
            catch
            { }
            try
            {
                cbLoadModeType.Items.AddRange(Enum.GetNames(typeof(LoadLoactionType)));
            }
            catch
            { }
            try
            {
                cbUnLoadModeType.Items.AddRange(Enum.GetNames(typeof(UnLoadLoactionType)));
            }
            catch
            { }
           
            try
            {
                cbFixtureUnLoadType.Items.AddRange(Enum.GetNames(typeof(FixtureUnLoadType)));
            }
            catch
            { }
            DefultSetting();

            tsmi_New.Visible = !IsAutoRunSettingMode;
            tsmi_Open.Visible = !IsAutoRunSettingMode;
            另存新档ToolStripMenuItem.Visible = !IsAutoRunSettingMode;
            cbFishBoneTypeName_Load.Items.Clear();
            cbFishBoneTypeName_UnLoad.Items.Clear();

            if (IAutomationDevice.mGlobal.ToTryLoad<GrenralFishboneParameter>(ref grenralFishboneParameter, GlobalTool.FishBoneConfigFilPath))
            {
                for (int i = 0; i < grenralFishboneParameter.singleFishBoneParameters.Count; i++)
                {
                    cbFishBoneTypeName_Load.Items.Add(grenralFishboneParameter.singleFishBoneParameters[i].FishboneTypeName);
                    cbFishBoneTypeName_UnLoad.Items.Add(grenralFishboneParameter.singleFishBoneParameters[i].FishboneTypeName);
                }
            }
            cbLoadWaffleParkName.Items.Clear();
            cbUnLoadWaffleParkName.Items.Clear();
            cbNGWaffleParkName.Items.Clear();

            if (IAutomationDevice.mGlobal.ToTryLoad<GrenralWafflePackParameter>(ref grenralWafflePackParameter, GlobalTool.WafflePackConfigFilPath))
            {
                for (int i = 0; i < grenralWafflePackParameter.singleWafflePackParameters.Count; i++)
                {
                    switch (grenralWafflePackParameter.singleWafflePackParameters[i].WaffleType)
                    {
                        case FrmWafflePackParameters.eWafflePack.Load:
                            cbLoadWaffleParkName.Items.Add(grenralWafflePackParameter.singleWafflePackParameters[i].ToString());
                            break;
                        case FrmWafflePackParameters.eWafflePack.UnLoad:
                            cbUnLoadWaffleParkName.Items.Add(grenralWafflePackParameter.singleWafflePackParameters[i].ToString());
                            break;
                        case FrmWafflePackParameters.eWafflePack.NG:
                            cbNGWaffleParkName.Items.Add(grenralWafflePackParameter.singleWafflePackParameters[i].ToString());
                            break;
                    }
                }
            }

            if (IsAutoRunSettingMode == false)
                currentProduct = null;
            else
            {
                lab_FileName.Text = ProductFullName;
                cbFishBoneTypeName_Load.Enabled = false;
            }

            UpdateConfigToUI();
            if (!GlobalTool.IsOffLine) RefreshPos();

        }

        private void tsmi_New_Click(object sender, EventArgs e)
        {
            this.lab_FileName.Text = "";
            currentProduct = new ProducConfiguration();
            UpdateConfigToUI();
            DefultSetting();
        }

        private void tsmi_Open_Click(object sender, EventArgs e)
        {
            OpenFile.InitialDirectory = GlobalTool.ProductionCofigDir.ToString();
            if (OpenFile.ShowDialog() == DialogResult.OK)
            {
                lab_FileName.Text = OpenFile.FileName;

                if (IAutomationDevice.mGlobal.ToTryLoad<ProducConfiguration>(ref currentProduct, OpenFile.FileName))
                {
                    if (currentProduct == null) currentProduct = new ProducConfiguration(); // zxf 20241205
                    UpdateConfigToUI();
                    RefreshPos();
                }
            }
        }
        public void DefultSetting()
        {

        }
        private void tsmi_Save_Click(object sender, EventArgs e)
        {
            if (lab_FileName.Text == "") return;
            tsmi_Save.Enabled = false;
            if (System.IO.File.Exists(lab_FileName.Text))
                System.IO.File.Delete(lab_FileName.Text);

            UpdateUIToConfig();
            IAutomationDevice.mGlobal.TryToSave<ProducConfiguration>(currentProduct, lab_FileName.Text);
            MyMessageBox.Show("数据保存完成！");
            tsmi_Save.Enabled = true;
        }

        private void 另存新档ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile.InitialDirectory = GlobalTool.ProductionCofigDir.ToString();
            if (SaveFile.ShowDialog() == DialogResult.OK)
            {
                另存新档ToolStripMenuItem.Enabled = false;
                if (System.IO.File.Exists(SaveFile.FileName))
                    System.IO.File.Delete(SaveFile.FileName);
                UpdateUIToConfig();
                IAutomationDevice.mGlobal.TryToSave<ProducConfiguration>(currentProduct, SaveFile.FileName);
                MyMessageBox.Show("数据保存完成！");
                另存新档ToolStripMenuItem.Enabled = true;
                lab_FileName.Text = SaveFile.FileName;
            }
        }

        private void tsmi_Exit_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("确认离开该界面？", "Tips", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }


        private void button55_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Material_Z, txtLoadCameraPreciousZHigh, checkBox54.Text, textBox14);
        }

        private void button35_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Pin_A_Z, txtRightPinFrontWorkZPos, label34.Text, textBox31);
        }

        private void button34_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_X, txtRightFrontCouplingWorkXPos, label37.Text, textBox28);
        }


        private void button32_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_Z, txtRightFrontCouplingWorkZPos, label35.Text, textBox29);
        }

        private void button31_Click(object sender, EventArgs e)
        {

            GetTargetPos(AxisNameType.Ocr_A_Z, txtRightStationAViewOCRPartZPos, label23.Text, textBox32);
        }


        private void button3_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_X, txtLeftFrontCouplingWorkXPos, label118.Text, textBox40);
        }


        private void button5_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_Z, txtLeftFrontCouplingWorkZPos, label115.Text, textBox43);
        }



        private void button25_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Pin_B_Z, txtLeftPinFrontWorkZPos, label125.Text, textBox54);
        }
        private void button75_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_Z, txtLeftFrontOSAWorkZPos, label121.Text, textBox60);
        }

        private void button77_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_X, txtLeftFrontOSAWorkXPos, label116.Text, textBox59);
        }


        private void button83_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_X, txtRightFrontOSAWorkXPos, label102.Text, textBox23);
        }


        private void button81_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_Z, txtRightFrontOSAWorkZPos, label100.Text, textBox18);
        }



        private void button91_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Ocr_B_Z, txtLowCameraAWorlPos, label111.Text, textBox35);
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            GlobalTool.ParmeterSever.Write("DieSizeH," + txt_ProductLenght.Text);
            GlobalTool.ParmeterSever.Write("DieSizeW," + txt_ProductWidth.Text);

        }


        private void button20_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Multiselect = true;//等于true表示可以选择多个文件
            dlg.DefaultExt = ".xml";
            dlg.Filter = "xml|*.xml";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in dlg.FileNames)
                {
                    ProducConfiguration currentProductTmp = null;
                    if (IAutomationDevice.mGlobal.ToTryLoad<ProducConfiguration>(ref currentProductTmp, file))
                    {
                        if (checkBox51.Checked)
                            currentProductTmp.ToolAPickOffset = Convert.ToDouble(txtToolAPickOffset.Text);
                        if (checkBox34.Checked)
                            currentProductTmp.ToolBPickOffset = Convert.ToDouble(txtToolBPickOffset.Text);
                        if (checkBox39.Checked)
                            currentProductTmp.ToolCPickOffset = Convert.ToDouble(txtToolCPickOffset.Text);
                        if (checkBox37.Checked)
                            currentProductTmp.ToolAPlaceOffset = Convert.ToDouble(txtToolAPlaceOffset.Text);
                        if (checkBox38.Checked)
                            currentProductTmp.ToolBPlaceOffset = Convert.ToDouble(txtToolBPlaceOffset.Text);
                        if (checkBox40.Checked)
                            currentProductTmp.ToolCPlaceOffset = Convert.ToDouble(txtToolCPlaceOffset.Text);

                        if (checkBox23.Checked)
                            currentProductTmp.FristLocationLightValue = Convert.ToInt32(txtAssistantLightValue.Text);

                        if (checkBox22.Checked)
                            currentProductTmp.RoughLoadCameraExpTime = Convert.ToInt32(txt_AssistantCamera_Exp.Text);

                        if (checkBox20.Checked)
                            currentProductTmp.SecondLocationLightValue = Convert.ToInt32(txt_LocationSpotLightValue.Text);

                        if (checkBox21.Checked)
                            currentProductTmp.PreLoadCameraExpTime = Convert.ToInt32(txt_LocationCameraExpValue.Text);

                       ;


                        if (checkBox54.Checked)
                            currentProductTmp.MaterialCameraPreciousZWorkPos = Convert.ToDouble(this.txtLoadCameraPreciousZHigh.Text);

                        if (checkBox9.Checked)
                            currentProductTmp.ToolR_PickPosZ = Convert.ToDouble(txtRightToolAPickHight.Text);
                        if (checkBox10.Checked)
                            currentProductTmp.ToolR_PutPosZA = Convert.ToDouble(txtRightToolAPlaceHight.Text);

                        if (checkBox12.Checked)
                            currentProductTmp.ToolM_PickPosZA = Convert.ToDouble(txtToolBPickAHight.Text);

                        if (checkBox14.Checked)
                            currentProductTmp.ToolM_PutPosZA = Convert.ToDouble(txtToolBPlaceAHight.Text);

                        if (checkBox16.Checked)
                            currentProductTmp.ToolL_PickPosZA = Convert.ToDouble(txtLeftToolCPickAHight.Text);

                        if (checkBox17.Checked)
                            currentProductTmp.MidDownCameraViewPos = Convert.ToDouble(txtToolBMidDownViewPosZ.Text);

                        if (checkBox8.Checked)
                        {
                            currentProductTmp.MidDownCameraExpValue = Convert.ToInt32(textBox10.Text);
                            currentProductTmp.MidDownCameraRingLightValue = Convert.ToInt32(textBox5.Text);
                            currentProductTmp.MidDownCameraSpotLightValue = Convert.ToInt32(textBox9.Text);
                        }


                        if (checkBox19.Checked)
                            currentProductTmp.DownCameraViewToolCPos = Convert.ToDouble(textBox12.Text);

                        if (checkBox25.Checked)
                        {
                            currentProductTmp.DownCameraViewPartExpValue = Convert.ToInt32(txt_DownCameraViewPartExpValue.Text);
                            currentProductTmp.DownCameraViewPartSpotLightValue = Convert.ToInt32(txt_DownCameraViewPartSpotLightValue.Text);
                        }

                        if (checkBox29.Checked)
                        {
                            currentProductTmp.OCRStationLightValue = Convert.ToInt16(txtOCRStationALightValue.Text);
                            currentProductTmp.RightFrontCameraExpTime = Convert.ToInt32(txt_RightFront_Exp.Text);
                        }


                        if (checkBox24.Checked)
                        {
                            currentProductTmp.OcrCameraZAWorPos = Convert.ToDouble(txtRightStationAViewOCRPartZPos.Text);
                            currentProductTmp.PinAWorkFrontPos = Convert.ToDouble(txtRightPinFrontWorkZPos.Text);

                            currentProductTmp.RightFrontCouplingXWorkPos = Convert.ToDouble(txtRightFrontCouplingWorkXPos.Text);
                            currentProductTmp.RightFrontCouplingYWorkPos = Convert.ToDouble(txtRightFrontCouplingWorkYPos.Text);
                            currentProductTmp.RightFrontCouplingZWorkPos = Convert.ToDouble(txtRightFrontCouplingWorkZPos.Text);

                            currentProductTmp.RightAOSAX = Convert.ToDouble(txtRightFrontOSAWorkXPos.Text);
                            currentProductTmp.RightAOSAY = Convert.ToDouble(txtRightFrontOSAWorkYPos.Text);
                            currentProductTmp.RightAOSAZ = Convert.ToDouble(txtRightFrontOSAWorkZPos.Text);

                        }

                        if (checkBox27.Checked)
                        {
                            currentProductTmp.LowCamerWorkAHight = Convert.ToDouble(txtLowCameraAWorlPos.Text);
                            currentProductTmp.PinBWorkFrontPos = Convert.ToDouble(txtLeftPinFrontWorkZPos.Text);

                            currentProductTmp.LeftFrontCouplingXWorkPos = Convert.ToDouble(txtLeftFrontCouplingWorkXPos.Text);
                            currentProductTmp.LeftFrontCouplingYWorkPos = Convert.ToDouble(txtLeftFrontCouplingWorkYPos.Text);
                            currentProductTmp.LeftFrontCouplingZWorkPos = Convert.ToDouble(txtLeftFrontCouplingWorkZPos.Text);
                            currentProductTmp.LeftAOSAX = Convert.ToDouble(txtLeftFrontOSAWorkXPos.Text);
                            currentProductTmp.LeftAOSAY = Convert.ToDouble(txtLeftFrontOSAWorkYPos.Text);
                            currentProductTmp.LeftAOSAZ = Convert.ToDouble(txtLeftFrontOSAWorkZPos.Text);
                        }

                        if (checkBox33.Checked)
                        {
                            currentProductTmp.LeftStationALightValue = Convert.ToInt16(txtLeftStationALightValue.Text);
                            currentProductTmp.LeftFrontCameraExpTime = Convert.ToInt32(txt_LeftFront_Exp.Text);
                        }


                        IAutomationDevice.mGlobal.TryToSave<ProducConfiguration>(currentProductTmp, file);
                    }
                }
                checkBox9.Checked = false;
                checkBox10.Checked = false;
                checkBox12.Checked = false;
                checkBox14.Checked = false;

                checkBox20.Checked = false;
                checkBox21.Checked = false;
                checkBox22.Checked = false;
                checkBox23.Checked = false;
                checkBox54.Checked = false;
                checkBox10.Checked = false;
                checkBox12.Checked = false;
                checkBox14.Checked = false;
                checkBox16.Checked = false;

                checkBox17.Checked = false;
                checkBox19.Checked = false;
                checkBox25.Checked = false;
                checkBox29.Checked = false;
                checkBox24.Checked = false;
                checkBox27.Checked = false;
                checkBox33.Checked = false;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, textBox12, checkBox19.Text, textBox22);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, txtToolBMidDownViewPosZ, checkBox17.Text, textBox21);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                GetTargetPos(AxisNameType.Coupling_A_Y, txtRightFrontCouplingWorkYPos, label57.Text, textBox26);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                GetTargetPos(AxisNameType.Coupling_A_Y, txtRightFrontOSAWorkYPos, label56.Text, textBox27);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                GetTargetPos(AxisNameType.Coupling_B_Y, txtLeftFrontCouplingWorkYPos, label127.Text, textBox56);
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                GetTargetPos(AxisNameType.Coupling_B_Y, txtLeftFrontOSAWorkYPos, label126.Text, textBox58);
            }
        }


        private void GetTargetPos(AxisNameType AxisName, TextBox txt, string ParamertName = null, TextBox Currentnud = null)
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisName), ref Pos);
            if (Currentnud != null)
            {
                if (Math.Abs(Convert.ToDouble(txt.Text) - Convert.ToDouble(Currentnud.Text)) > GlobalTool.SysIni.SavePosDifference)
                {
                    string msg = string.Format("{0} 当前位置与之前设定位置偏差过大确认是否需要更新？", new object[] { ParamertName });
                    string msgEn = string.Format("{0} Confirm if the current position deviates significantly from the previously set position and needs to be updated ？", new object[] { ParamertName });
                    if (MessageBox.Show(msgEn, "Tip", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    {
                        return;
                    }
                }
            }
            txt.Text = Pos.ToString("0.0000");

        }



        private void button110_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, txtRightToolAPlaceHight, checkBox10.Text, textBox37);
        }


        private void button109_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, txtToolBPickAHight, checkBox12.Text, textBox36);
        }


        private void button134_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, txtToolBPlaceAHight, checkBox14.Text, textBox16);
        }


        private void RefreshPos()
        {
            try
            {

                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
                textBox11.Text = Pos.ToString("0.0000");
                textBox41.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
                textBox15.Text = Pos.ToString("0.0000");
                textBox13.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
                textBox47.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos);
                textBox37.Text = Pos.ToString("0.0000");
                textBox6.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Material_Z), ref Pos);
                textBox14.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos);
                textBox36.Text = Pos.ToString("0.0000");
                textBox16.Text = Pos.ToString("0.0000");
                textBox21.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos);
                textBox20.Text = Pos.ToString("0.0000");
                textBox22.Text = Pos.ToString("0.0000");



                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref Pos);
                textBox31.Text = Pos.ToString("0.0000");


                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref Pos);
                textBox28.Text = Pos.ToString("0.0000");
                textBox23.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Z), ref Pos);
                textBox29.Text = Pos.ToString("0.0000");
                textBox18.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref Pos);
                textBox54.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref Pos);
                textBox40.Text = Pos.ToString("0.0000");
                textBox59.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Z), ref Pos);
                textBox43.Text = Pos.ToString("0.0000");
                textBox60.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_A_Z), ref Pos);
                textBox32.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Ocr_B_Z), ref Pos);
                textBox35.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), ref Pos);
                textBox26.Text = Pos.ToString("0.0000");
                textBox27.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), ref Pos);
                textBox56.Text = Pos.ToString("0.0000");
                textBox58.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), ref Pos);
                textBox_R_CaptureCurPosX.Text = Pos.ToString("0.0000");
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), ref Pos);
                textBox_R_CaptureCurPosY.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), ref Pos);
                textBox7.Text = Pos.ToString("0.0000");
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), ref Pos);
                textBox17.Text = Pos.ToString("0.0000");
            }
            catch (Exception e)
            {
            }
        }

        private void button127_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, txtLeftToolCPickAHight, checkBox16.Text, textBox20);
        }



        private void button11_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, txtRightToolAPickHight, checkBox9.Text, textBox6);
        }

        private void GetTargetOffset(AxisNameType AxisName, TextBox txtOffset, TextBox SetPos, TextBox CurPos, CheckBox ParamertName)
        {
            double Offset = Convert.ToDouble(CurPos.Text) - Convert.ToDouble(SetPos.Text);
            if (Math.Abs(Offset) > GlobalTool.SysIni.SavePosDifference)
            {
                string msg = string.Format("{0} 当前位置与之前设定位置偏差过大确认是否需要更新？", new object[] { ParamertName.Text });
                string msgEn = string.Format("{0} Confirm if the current position deviates significantly from the previously set position and needs to be updated ？", new object[] { ParamertName.Text });
                if (MyMessageBox.Show(msgEn, "Tip", MessageBoxButtons.OKCancel) != DialogResult.OK)
                {
                    return;
                }
            }
            txtOffset.Text = Offset.ToString("0.0000");
        }

        private void button22_Click(object sender, EventArgs e)
        {
            GetTargetOffset(AxisNameType.Carry_X1, txtToolAPickOffset, txtToolAPickPosX, textBox11, checkBox51);
        }

        private void button27_Click(object sender, EventArgs e)
        {
            GetTargetOffset(AxisNameType.Carry_X1, txtToolAPlaceOffset, txtToolAPutPosX, textBox41, checkBox37);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            GetTargetOffset(AxisNameType.Carry_X2, txtToolBPickOffset, txtToolBPickPosX, textBox15, checkBox34);
        }

        private void button26_Click(object sender, EventArgs e)
        {
            GetTargetOffset(AxisNameType.Carry_X2, txtToolBPlaceOffset, txtToolBPutPosX, textBox13, checkBox38);
        }

        private void button28_Click(object sender, EventArgs e)
        {
            GetTargetOffset(AxisNameType.Carry_X2, txtToolCPickOffset, txtToolCPickPosX, textBox47, checkBox39);
        }

        //private void button29_Click(object sender, EventArgs e)
        //{
        //    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
        //    {
        //        GetTargetPos(AxisNameType.Coupling_B_Y, textBox34, label36.Text);
        //    }
        //}

        //private void button30_Click(object sender, EventArgs e)
        //{
        //    if (GlobalTool.SysIni.IsCollimateAxisYEnable)
        //    {
        //        GetTargetPos(AxisNameType.Coupling_B_Y, textBox33, label32.Text);
        //    }
        //}

        private void doubleCheck_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                double value = 0;
                TextBox txt = sender as TextBox;
                if (!double.TryParse(txt.Text, out value))
                {
                    string msg = string.Format("数值输入异常 【{0}】，请重新输入！", new object[] { txt.Text });
                    string msgEn = string.Format("input abnormal 【{0}】，please input again ！", new object[] { txt.Text });
                    MessageBox.Show(msgEn);
                    e.Cancel = true;
                }
            }
            catch (Exception exp)
            {
                MyMessageBox.Show(exp.Message);
            }
        }

        private void button137_Click(object sender, EventArgs e)
        {
          //  GetTargetPos(AxisNameType.Tool_A_Z, txtToolRPickPartHight);
        }

        private void txtToolAPickPartHight_TextChanged(object sender, EventArgs e)
        {

        }
        private void button37_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_LoadXScanBarcodePos);
        }

        private void button36_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_LoadYScanBarcodePos);
        }

        private void button33_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Material_Z, txt_LoadZScanBarcodePos);
        }

        private void button38_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.BlueTape_θ, this.txt_LoadθScanBarcodePos);
           
        }

        

        private void button14_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_FirstFitureSolt1LoadXLoaction);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_FirstFitureSolt1LoadYLoaction);
        }

        private void button39_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.BlueTape_θ, this.txt_LoadθScrewPos);
        }

        private void button42_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_LoadXScrewPos);
        }

        private void button41_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_LoadYScrewPos);
        }

        private void button40_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, txt_CarryXScrewPos);

           
        }

        private void button46_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadXScanBarcodePos);
        }

        private void button50_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadXScrewPos);
        }

        private void button49_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadYScrewPos);
        }

        private void button45_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadYScanBarcodePos);
        }

        private void button44_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Z, txt_UnLoadZScanBarcodePos);
        }

        private void button48_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, txt_CarryX3ScrewPos);
        }

        private void button43_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_θ, txt_UnLoadθScanBarcodePos);
        }

        private void button47_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_θ, txt_UnLoadθScrewPos);
        }

        private void button51_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.BlueTape_θ, txt_FirstFitureSolt1LoadθLoaction);
        }

        private void button54_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_FirstFitureSolt6LoadXLoaction);
        }

        private void button53_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_FirstFitureSolt6LoadYLoaction);
        }

        private void button52_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.BlueTape_θ, txt_FirstFitureSolt6LoadθLoaction);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos1);
        }
        private void button18_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos1);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos2);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos2);
        }

        /// <summary>
        /// 下料相机Z
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            if (sender.Equals(button64)) GetTargetPos(AxisNameType.UnLoad_Z, txtSnapCameraZPos2);
            else if (sender.Equals(button61)) GetTargetPos(AxisNameType.UnLoad_Z, txtSnapCameraZPos_WafflePack);
        }

        /// <summary>
        /// 吸嘴放物料的高度(mm):
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, txtUnLoadPutDieZPos);
        }
        /// <summary>
        /// 旋转角度拍圆孔位置X1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button56_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos1_Rotate);
        }

        /// <summary>
        /// 旋转角度拍圆孔位置X2
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button58_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos2_Rotate);
        }

        /// <summary>
        /// 旋转角度拍圆孔位置Y1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button57_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos1_Rotate);
        }

        /// <summary>
        /// 旋转角度拍圆孔位置Y2
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button59_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos2_Rotate);
        }

        private void txt_CircleCentertoacrossSlotXDis_TextChanged(object sender, EventArgs e)
        {

        }

        private void label76_Click(object sender, EventArgs e)
        {

        }

        private void txt_CircleCentertoacrossSlotYDis_TextChanged(object sender, EventArgs e)
        {

        }

        private void label77_Click(object sender, EventArgs e)
        {

        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// A载台-X拍照位置(右平台)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_R_WorkPosOffset(object sender, EventArgs e)
        {
            if (sender.Equals(button_R_WorkPosOffsetX))
            {
                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), ref Pos); // zxf 20241125

                double posX = 0, posY = 0, posR = 0;
                WorkFlow.GetTestPos(DATAStation.RightStage, out posX, out posY, out posR);
                textBox_R_WorkPosOffsetX.Text = (Pos - posX).ToString("F4");
            }
            else if (sender.Equals(button_R_WorkPosOffsetY))
            {
                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), ref Pos); // zxf 20241125

                double posX = 0, posY = 0, posR = 0;
                WorkFlow.GetTestPos(DATAStation.RightStage, out posX, out posY, out posR);
                textBox_R_WorkPosOffsetY.Text = (Pos - posY).ToString("F4");
            }
        }

        /// <summary>
        /// A载台-X拍照位置(左平台)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_L_WorkPosOffset(object sender, EventArgs e)
        {
            if (sender.Equals(button_L_WorkPosOffsetX))
            {
                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), ref Pos); // zxf 20241125

                double posX = 0, posY = 0, posR = 0;
                WorkFlow.GetTestPos(DATAStation.LeftStage, out posX, out posY, out posR);
                textBox_L_WorkPosOffsetX.Text = (Pos - posX).ToString("F4");
            }
            else if (sender.Equals(button_L_WorkPosOffsetY))
            {
                double Pos = 0;
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), ref Pos); // zxf 20241125

                double posX = 0, posY = 0, posR = 0;
                WorkFlow.GetTestPos(DATAStation.LeftStage, out posX, out posY, out posR);
                textBox_L_WorkPosOffsetY.Text = (Pos - posY).ToString("F4");
            }
        }
        private void button65_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_LoadLaserAltimeterPosX1);
        }

        private void button63_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_LoadLaserAltimeterPosY1);
        }

        private void button69_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadLaserAltimeterPosX1);
        }

        private void button68_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadLaserAltimeterPosY1);
        }

        private void button73_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadLaserAltimeterPosX2);
        }

        private void button72_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadLaserAltimeterPosY2);
        }

        private void button71_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_LoadLaserAltimeterPosX2);
        }

        private void button70_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_LoadLaserAltimeterPosY2);
        }

        private void button24_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_LoadLaserAltimeterPosXBase);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_LoadLaserAltimeterPosYBase);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadLaserAltimeterPosXBase);
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadLaserAltimeterPosYBase);
        }

        private void cbFishBoneTypeName_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateLoadFishBoneConfigToUI();
        }
        private void UpdateLoadFishBoneConfigToUI()
        {
            SingleFishBoneParameter currentProduct = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == cbFishBoneTypeName_Load.Text);
            if (currentProduct == null) return;
            try
            {
                txt_CircleCentertoSlotXDis_Load.Text = currentProduct.FixtureBevelCenterToSlotDistanceX.ToString();
                txt_CircleCentertoSlotYDis_Load.Text = currentProduct.FixtureBevelCenterToSlotDistanceY.ToString();
                txt_Circle3CentertoSlot5XDis_Load.Text = currentProduct.Circle3CentertoSlot5XDis.ToString();
                txt_Circle3CentertoSlot5YDis_Load.Text = currentProduct.Circle3CentertoSlot5YDis.ToString();
                txt_Slot_Width_Load.Text = currentProduct.FixtureSlotWieth.ToString();
                txt_Slot_Height_Load.Text = currentProduct.FixtureSlotHeight.ToString();
                txt_LoadFixture_Pitch_Load.Text = currentProduct.FixtureLoadSpacing.ToString();
                txt_UnLoadFixture_Pitch_Load.Text = currentProduct.FixtureUnLoadSpacing.ToString();
                txt_FixtureSideCount_Load.Text = currentProduct.FixtureSlotCount.ToString();
                txt_Slot_ColumPitch_Load.Text = currentProduct.FixtureSlotColumnDistance.ToString();
            }
            catch
            {

            }
            try
            {

                txt_PutChipAirTime.Text = currentProduct.UnLoadAirTime.ToString();

                txt_FirstFitureSolt1LoadXLoaction.Text = currentProduct.FirstFitureSolt1LoadXLoaction.ToString();
                txt_FirstFitureSolt1LoadYLoaction.Text = currentProduct.FirstFitureSolt1LoadYLoaction.ToString();
                txt_FirstFitureSolt1LoadθLoaction.Text = currentProduct.FirstFitureSolt1LoadθLoaction.ToString();

                txt_FirstFitureSolt6LoadXLoaction.Text = currentProduct.FirstFitureSolt6LoadXLoaction.ToString();
                txt_FirstFitureSolt6LoadYLoaction.Text = currentProduct.FirstFitureSolt6LoadYLoaction.ToString();
                txt_FirstFitureSolt6LoadθLoaction.Text = currentProduct.FirstFitureSolt6LoadθLoaction.ToString();


                //测高仪
                txt_LoadLaserAltimeterPosX1.Text = currentProduct.LaserAltimeterLoadXLoaction1.ToString();
                txt_LoadLaserAltimeterPosY1.Text = currentProduct.LaserAltimeterLoadYLoaction1.ToString();
                txt_UnLoadLaserAltimeterPosX1.Text = currentProduct.LaserAltimeterUnLoadXLoaction1.ToString();
                txt_UnLoadLaserAltimeterPosY1.Text = currentProduct.LaserAltimeterUnLoadYLoaction1.ToString();
                txt_LoadLaserAltimeterPosX2.Text = currentProduct.LaserAltimeterLoadXLoaction2.ToString();
                txt_LoadLaserAltimeterPosY2.Text = currentProduct.LaserAltimeterLoadYLoaction2.ToString();
                txt_UnLoadLaserAltimeterPosX2.Text = currentProduct.LaserAltimeterUnLoadXLoaction2.ToString();
                txt_UnLoadLaserAltimeterPosY2.Text = currentProduct.LaserAltimeterUnLoadYLoaction2.ToString();
                txt_LoadLaserAltimeterPosXBase.Text = currentProduct.LaserAltimeterLoadXLoactionBase.ToString();
                txt_LoadLaserAltimeterPosYBase.Text = currentProduct.LaserAltimeterLoadYLoactionBase.ToString();
                txt_UnLoadLaserAltimeterPosXBase.Text = currentProduct.LaserAltimeterUnLoadXLoactionBase.ToString();
                txt_UnLoadLaserAltimeterPosYBase.Text = currentProduct.LaserAltimeterUnLoadYLoactionBase.ToString();
                txt_LoadLaserAltimeterUpperLimit.Text = currentProduct.LaserAltimeterLoadUpperLimit.ToString();
                txt_LoadLaserAltimeterLowerLimit.Text = currentProduct.LaserAltimeterLoadLowerLimit.ToString();
                txt_UnLoadLaserAltimeterUpperLimit.Text = currentProduct.LaserAltimeterUnLoadUpperLimit.ToString();
                txt_UnLoadLaserAltimeterLowerLimit.Text = currentProduct.LaserAltimeterUnLoadLowerLimit.ToString();
                txt_LoadLaserAltimeterUpperLimit_Tight.Text = currentProduct.LaserAltimeterLoadUpperLimit_Tight.ToString();
                txt_LoadLaserAltimeterLowerLimit_Tight.Text = currentProduct.LaserAltimeterLoadLowerLimit_Tight.ToString();
                txt_UnLoadLaserAltimeterUpperLimit_Tight.Text = currentProduct.LaserAltimeterUnLoadUpperLimit_Tight.ToString();
                txt_UnLoadLaserAltimeterLowerLimit_Tight.Text = currentProduct.LaserAltimeterUnLoadLowerLimit_Tight.ToString();
                txt_LoadθScanBarcodePos.Text = currentProduct.LoadθScanBarcodePos.ToString();
                txt_LoadZScanBarcodePos.Text = currentProduct.LoadZScanBarcodePos.ToString();
                txt_LoadYScanBarcodePos.Text = currentProduct.LoadYScanBarcodePos.ToString();
                txt_LoadXScanBarcodePos.Text = currentProduct.LoadXScanBarcodePos.ToString();
                txt_LoadXScrewPos.Text = currentProduct.LoadXScrewPos.ToString();
                txt_LoadYScrewPos.Text = currentProduct.LoadYScrewPos.ToString();
                txt_LoadθScrewPos.Text = currentProduct.LoadθScrewPos.ToString();
                txt_CarryXScrewPos.Text = currentProduct.CarryXScrewPos.ToString();
                txt_UnLoadθScanBarcodePos.Text = currentProduct.UnLoadθScanBarcodePos.ToString();
                txt_UnLoadZScanBarcodePos.Text = currentProduct.UnLoadZScanBarcodePos.ToString();
                txt_UnLoadYScanBarcodePos.Text = currentProduct.UnLoadYScanBarcodePos.ToString();
                txt_UnLoadXScanBarcodePos.Text = currentProduct.UnLoadXScanBarcodePos.ToString();
                txtUnLoadSnapCircleXPos1.Text = currentProduct.UnLoadFixtureCircleX1.ToString();
                txtUnLoadSnapCircleYPos1.Text = currentProduct.UnLoadFixtureCircleY1.ToString();
                txtUnLoadSnapCircleXPos2.Text = currentProduct.UnLoadFixtureCircleX2.ToString();
                txtUnLoadSnapCircleYPos2.Text = currentProduct.UnLoadFixtureCircleY2.ToString();
                txtUnLoadSnapCircleXPos1_Rotate.Text = currentProduct.UnLoadFixtureCircleX1_Rotate.ToString();
                txtUnLoadSnapCircleYPos1_Rotate.Text = currentProduct.UnLoadFixtureCircleY1_Rotate.ToString();
                txtUnLoadSnapCircleXPos2_Rotate.Text = currentProduct.UnLoadFixtureCircleX2_Rotate.ToString();
                txtUnLoadSnapCircleYPos2_Rotate.Text = currentProduct.UnLoadFixtureCircleY2_Rotate.ToString();
                txtSnapCameraZPos2.Text = currentProduct.SnapCameraZPos.ToString();
                txtUnLoadPutDieZPos.Text = currentProduct.UnLoadPutDieZPos.ToString();
                txt_UnLoadXScrewPos.Text = currentProduct.UnLoadXScrewPos.ToString();
                txt_UnLoadYScrewPos.Text = currentProduct.UnLoadYScrewPos.ToString();
                txt_UnLoadθScrewPos.Text = currentProduct.UnLoadθScrewPos.ToString();
                txt_CarryX3ScrewPos.Text = currentProduct.CarryX3ScrewPos.ToString();
                txt_AssistantCamera_Exp.Text = currentProduct.RoughLoadCameraExpTime.ToString();
                txt_LocationCameraExpValue.Text = currentProduct.PreLoadCameraExpTime.ToString();
                txt_LocationBuleRingLightValue.Text = currentProduct.PreLoadCameraBuleRingLightValue.ToString();
                // 下料相机
                txt_DownCameraViewPartExpValue.Text = currentProduct.UnLoadCameraExpTime.ToString();
                txt_DownCameraViewPartSpotLightValue.Text = currentProduct.UnLoadCameraLightValue.ToString();
                txt_DownCameraViewPartRingLightValue.Text = currentProduct.UnLoadCameraRingLightValue.ToString();
                txtAssistantLightValue.Text = currentProduct.FristLocationLightValue.ToString();
                txt_LocationSpotLightValue.Text = currentProduct.SecondLocationLightValue.ToString();
                this.txtLoadCameraPreciousZHigh.Text = currentProduct.MaterialCameraPreciousZWorkPos.ToString();
                txtRightToolAPickHight.Text = currentProduct.ToolR_PickPosZ.ToString();
            }
            catch { }
        }

        private void UpdateUnLoadFishBoneConfigToUI()
        {
            SingleFishBoneParameter currentProduct = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == cbFishBoneTypeName_UnLoad.Text);
            if (currentProduct == null) return;
            try
            {
                #region 治具参数
                try
                {
                    txt_CircleCentertoSlotXDis_UnLoad.Text = currentProduct.FixtureBevelCenterToSlotDistanceX.ToString();
                    txt_CircleCentertoSlotYDis_UnLoad.Text = currentProduct.FixtureBevelCenterToSlotDistanceY.ToString();
                    txt_Circle3CentertoSlot5XDis_UnLoad.Text = currentProduct.Circle3CentertoSlot5XDis.ToString();
                    txt_Circle3CentertoSlot5YDis_UnLoad.Text = currentProduct.Circle3CentertoSlot5YDis.ToString();
                    txt_Slot_Width_UnLoad.Text = currentProduct.FixtureSlotWieth.ToString();
                    txt_Slot_Height_UnLoad.Text = currentProduct.FixtureSlotHeight.ToString();
                    txt_LoadFixture_Pitch_UnLoad.Text = currentProduct.FixtureLoadSpacing.ToString();
                    txt_UnLoadFixture_Pitch_UnLoad.Text = currentProduct.FixtureUnLoadSpacing.ToString();
                    txt_FixtureSideCount_UnLoad.Text = currentProduct.FixtureSlotCount.ToString();
                    txt_Slot_ColumPitch_UnLoad.Text = currentProduct.FixtureSlotColumnDistance.ToString();
                }
                catch
                {

                }
                #endregion
            }
            catch (Exception ex)
            {

            }

        }
        private void cbLoadWaffleParkName_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConfigToUI_LoadWaffle();
        }
        private void UpdateConfigToUI_LoadWaffle()
        {
            SingleWafflePackParameter currentProduct = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == cbLoadWaffleParkName.Text);
            if (currentProduct == null) return;
            try
            {
                //if (cbLoadModeType.Text== LoadLoactionType.Waffle_Pack.ToString())
                {
                    txt_LocationSpotLightValue.Text = currentProduct.PointLight.ToString();
                    txt_LocationBuleRingLightValue.Text = currentProduct.RingLight.ToString();
                    txt_LocationCameraExpValue.Text= currentProduct.ExposureTime.ToString();
                    txtLoadCameraPreciousZHigh.Text = currentProduct.CameraLocationZ.ToString();
                    收纳配置.Instance._SheetAreaCollectIni.SheetAearSettingCollection_Load = currentProduct.SheetAearSettingCollection;
                    收纳配置.Instance.UpDateConfigToUI();
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void cbUnLoadWaffleParkName_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConfigToUI_UnLoadWaffle();
        }
        private void UpdateConfigToUI_UnLoadWaffle()
        {
            SingleWafflePackParameter currentProduct = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == cbUnLoadWaffleParkName.Text);
            if (currentProduct == null) return;
            try
            {
                //if (cbUnLoadModeType.Text == UnLoadLoactionType.Waffle_Pack.ToString())
                {
                    txt_DownCameraViewPartSpotLightValue2.Text = currentProduct.PointLight.ToString();
                    txt_DownCameraViewPartRingLightValue2.Text = currentProduct.RingLight.ToString();
                    txt_DownCameraViewPartExpValue2.Text = currentProduct.ExposureTime.ToString();
                    txtSnapCameraZPos_WafflePack.Text = currentProduct.CameraLocationZ.ToString();
                    List<cSingleAearSetting> _list = new List<cSingleAearSetting>();
                    if (currentProduct.SheetAearSettingCollection.Count >= 4)
                    {
                        _list.Add(currentProduct.SheetAearSettingCollection[0]);
                        _list.Add(currentProduct.SheetAearSettingCollection[1]);
                        _list.Add(currentProduct.SheetAearSettingCollection[2]);
                        _list.Add(currentProduct.SheetAearSettingCollection[3]);
                    }
                    收纳配置.Instance._SheetAreaCollectIni.SheetAearSettingCollection_Unload = _list;
                    收纳配置.Instance.UpDateConfigToUI();
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void cbNGWaffleParkName_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConfigToUI_NGLoadWaffle();
        }
        private void UpdateConfigToUI_NGLoadWaffle()
        {
            SingleWafflePackParameter currentProduct = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == cbNGWaffleParkName.Text);
            if (currentProduct == null) return;
            try
            {
                //if (cbUnLoadModeType.Text == UnLoadLoactionType.Waffle_Pack.ToString())
                {
                    txt_DownCameraViewPartSpotLightValue2.Text = currentProduct.PointLight.ToString();
                    txt_DownCameraViewPartRingLightValue2.Text = currentProduct.RingLight.ToString();
                    txt_DownCameraViewPartExpValue2.Text = currentProduct.ExposureTime.ToString();
                    txtSnapCameraZPos_WafflePack.Text = currentProduct.CameraLocationZ.ToString();
                    List<cSingleAearSetting> _list = new List<cSingleAearSetting>();
                    if (currentProduct.SheetAearSettingCollection.Count >= 2)
                    {
                        _list.Add(currentProduct.SheetAearSettingCollection[0]);
                        _list.Add(currentProduct.SheetAearSettingCollection[1]);
                    }
                    收纳配置.Instance._SheetAreaCollectIni.SheetAearSettingCollection_NG = _list;
                    收纳配置.Instance.UpDateConfigToUI();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void cbLoadModeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoadModeType.Text== "Fishbone")
            {
                label157.Visible = false;
                cbLoadWaffleParkName.Visible = false;
            }
            else
            {
                label157.Visible = true;
                cbLoadWaffleParkName.Visible = true;
            }
            Refresh();
        }

        private void cbUnLoadModeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbUnLoadModeType.Text == "Fishbone")
            {
                label158.Visible = false;
                cbUnLoadWaffleParkName.Visible = false;
            }
            else
            {
                label158.Visible = true;
                cbUnLoadWaffleParkName.Visible = true;
            }
            Refresh();

        }

        private void cbFishBoneTypeName_UnLoad_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUnLoadFishBoneConfigToUI();
        }

    }

    public class SharedTool : IDisposable
    {
        // obtains user token     
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool LogonUser(string pszUsername, string pszDomain, string pszPassword,
          int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

        // closes open handes returned by LogonUser     
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        extern static bool CloseHandle(IntPtr handle);

        [DllImport("Advapi32.DLL")]
        static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

        [DllImport("Advapi32.DLL")]
        static extern bool RevertToSelf();
        const int LOGON32_PROVIDER_DEFAULT = 0;
        const int LOGON32_LOGON_NEWCREDENTIALS = 9;//域控中的需要用:Interactive = 2     
        private bool disposed;

        public SharedTool(string username, string password, string ip)
        {
            // initialize tokens     
            IntPtr pExistingTokenHandle = new IntPtr(0);
            IntPtr pDuplicateTokenHandle = new IntPtr(0);

            try
            {
                // get handle to token     
                bool bImpersonated = LogonUser(username, ip, password,
                  LOGON32_LOGON_NEWCREDENTIALS, LOGON32_PROVIDER_DEFAULT, ref pExistingTokenHandle);

                if (bImpersonated)
                {
                    if (!ImpersonateLoggedOnUser(pExistingTokenHandle))
                    {
                        int nErrorCode = Marshal.GetLastWin32Error();
                        throw new Exception("ImpersonateLoggedOnUser error;Code=" + nErrorCode);
                    }
                }
                else
                {
                    int nErrorCode = Marshal.GetLastWin32Error();
                    throw new Exception("LogonUser error;Code=" + nErrorCode);
                }
            }
            finally
            {
                // close handle(s)     
                if (pExistingTokenHandle != IntPtr.Zero)
                    CloseHandle(pExistingTokenHandle);
                if (pDuplicateTokenHandle != IntPtr.Zero)
                    CloseHandle(pDuplicateTokenHandle);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                RevertToSelf();
                disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
        }
    }

}
