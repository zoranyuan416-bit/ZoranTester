using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class FrmFishboneParameters : Form
    {
        private GrenralFishboneParameter grenralFishboneParameter = new GrenralFishboneParameter();
        public FrmFishboneParameters()
        {
            InitializeComponent();
        }

        private void FrmFishboneParameters_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            if (System.IO.File.Exists(GlobalTool.FishBoneConfigFilPath))
            {
                if (IAutomationDevice.mGlobal.ToTryLoad<GrenralFishboneParameter>(ref grenralFishboneParameter, GlobalTool.FishBoneConfigFilPath))
                {
                    for (int i = 0; i < grenralFishboneParameter.singleFishBoneParameters.Count; i++)
                    {
                        comboBox1.Items.Add(grenralFishboneParameter.singleFishBoneParameters[i].FishboneTypeName);
                    }
                }
            }
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            if (this.Visible)
            {
                timer1.Enabled = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateUIToConfig();

            if (IAutomationDevice.mGlobal.TryToSave<GrenralFishboneParameter>(grenralFishboneParameter, GlobalTool.FishBoneConfigFilPath))
            {
                MessageBox.Show("Config Save Sucessfully!");
            }
            else
            {
                MessageBox.Show("Config Save UnSucessfully!");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConfigToUI();

        }
         private void button8_Click(object sender, EventArgs e)
        {
            UpdateUIToConfig();
        }
        private void UpdateConfigToUI()
        {
            SingleFishBoneParameter currentProduct = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == comboBox1.Text);
            if (currentProduct == null) return;
            try
            {
                txt_CircleCentertoSlotXDis.Text = currentProduct.FixtureBevelCenterToSlotDistanceX.ToString();
                txt_CircleCentertoSlotYDis.Text = currentProduct.FixtureBevelCenterToSlotDistanceY.ToString();
                txt_Circle3CentertoSlot5XDis.Text = currentProduct.Circle3CentertoSlot5XDis.ToString();
                txt_Circle3CentertoSlot5YDis.Text = currentProduct.Circle3CentertoSlot5YDis.ToString();
                txt_Slot_Width.Text = currentProduct.FixtureSlotWieth.ToString();
                txt_Slot_Height.Text = currentProduct.FixtureSlotHeight.ToString();
                txt_LoadFixture_Pitch.Text = currentProduct.FixtureLoadSpacing.ToString();
                txt_UnLoadFixture_Pitch.Text = currentProduct.FixtureUnLoadSpacing.ToString();
                txt_FixtureSideCount.Text = currentProduct.FixtureSlotCount.ToString();
                txt_Slot_ColumPitch.Text = currentProduct.FixtureSlotColumnDistance.ToString();              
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
        private void UpdateUIToConfig()
        {
            SingleFishBoneParameter currentProduct = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == comboBox1.Text);
            if (currentProduct == null) return;
            try
            {
                currentProduct.FixtureBevelCenterToSlotDistanceX = Convert.ToDouble(txt_CircleCentertoSlotXDis.Text);
                currentProduct.FixtureBevelCenterToSlotDistanceY = Convert.ToDouble(txt_CircleCentertoSlotYDis.Text);
                currentProduct.Circle3CentertoSlot5XDis = Convert.ToDouble(txt_Circle3CentertoSlot5XDis.Text);
                currentProduct.Circle3CentertoSlot5YDis = Convert.ToDouble(txt_Circle3CentertoSlot5YDis.Text);
                currentProduct.FixtureSlotWieth = Convert.ToDouble(txt_Slot_Width.Text);
                currentProduct.FixtureSlotHeight = Convert.ToDouble(txt_Slot_Height.Text);
                currentProduct.FixtureLoadSpacing = Convert.ToDouble(txt_LoadFixture_Pitch.Text);
                currentProduct.FixtureUnLoadSpacing = Convert.ToDouble(txt_UnLoadFixture_Pitch.Text);
                currentProduct.FixtureSlotColumnDistance = Convert.ToDouble(txt_Slot_ColumPitch.Text);
                currentProduct.FixtureSlotCount = Convert.ToInt32(txt_FixtureSideCount.Text);
            }
            catch
            {
            }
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


                currentProduct.LoadθScanBarcodePos = Convert.ToDouble(txt_LoadθScanBarcodePos.Text);
                currentProduct.LoadZScanBarcodePos = Convert.ToDouble(txt_LoadZScanBarcodePos.Text);
                currentProduct.LoadYScanBarcodePos = Convert.ToDouble(txt_LoadYScanBarcodePos.Text);
                currentProduct.LoadXScanBarcodePos = Convert.ToDouble(txt_LoadXScanBarcodePos.Text);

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

                currentProduct.UnLoadPutDieZPos = Convert.ToDouble(txtUnLoadPutDieZPos.Text);


                currentProduct.UnLoadXScrewPos = Convert.ToDouble(txt_UnLoadXScrewPos.Text);
                currentProduct.UnLoadYScrewPos = Convert.ToDouble(txt_UnLoadYScrewPos.Text);
                currentProduct.UnLoadθScrewPos = Convert.ToDouble(txt_UnLoadθScrewPos.Text);
                currentProduct.CarryX3ScrewPos = Convert.ToDouble(txt_CarryX3ScrewPos.Text);
                currentProduct.RoughLoadCameraExpTime = Convert.ToInt32(txt_AssistantCamera_Exp.Text);
                currentProduct.PreLoadCameraExpTime = Convert.ToInt32(txt_LocationCameraExpValue.Text);
                currentProduct.PreLoadCameraBuleRingLightValue = Convert.ToInt32(txt_LocationBuleRingLightValue.Text);
                // 下料相机
                currentProduct.UnLoadCameraExpTime = Convert.ToInt32(txt_DownCameraViewPartExpValue.Text);
                currentProduct.UnLoadCameraLightValue = Convert.ToInt32(txt_DownCameraViewPartSpotLightValue.Text);
                currentProduct.UnLoadCameraRingLightValue = Convert.ToInt32(txt_DownCameraViewPartRingLightValue.Text);
                currentProduct.MaterialCameraPreciousZWorkPos = Convert.ToDouble(this.txtLoadCameraPreciousZHigh.Text);
                currentProduct.FristLocationLightValue = Convert.ToInt32(txtAssistantLightValue.Text);
                currentProduct.SecondLocationLightValue = Convert.ToInt32(txt_LocationSpotLightValue.Text);
                currentProduct.ToolR_PickPosZ = Convert.ToDouble(txtRightToolAPickHight.Text);
            }
            catch
            { }
           


        }

        private void button3_Click(object sender, EventArgs e)
        {
            string NewTypeName = GlobalTool.InputBox("Please Input New TypeName", "", "");           
            grenralFishboneParameter.singleFishBoneParameters.Add(new SingleFishBoneParameter() { FishboneTypeName= NewTypeName });
            comboBox1.Items.Add(NewTypeName);
            comboBox1.SelectedIndex = comboBox1.Items.Count - 1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Is u Need Remove [{comboBox1.Text}] Parameters?", "Tips", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                SingleFishBoneParameter currentProduct = grenralFishboneParameter.singleFishBoneParameters.Find(x => x.FishboneTypeName == comboBox1.Text);
                comboBox1.Items.Remove(comboBox1.Text);
                grenralFishboneParameter.singleFishBoneParameters.Remove(currentProduct);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            double LeftNuzzleZ = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref LeftNuzzleZ);
            textBox20.Text = LeftNuzzleZ.ToString();
            double LeftCameraZ = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Material_Z), ref LeftCameraZ);
            textBox1.Text = LeftCameraZ.ToString();
            double RightNuzzleZ = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref RightNuzzleZ);
            textBox6.Text = RightNuzzleZ.ToString();
            double RightCameraZ = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Z ), ref RightCameraZ);
            textBox14.Text = RightCameraZ.ToString();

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
        #region 上料
        private void button127_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, txtUnLoadPutDieZPos, checkBox16.Text, textBox20);
        }

        private void button64_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Z, txtSnapCameraZPos2, checkBox1.Text, textBox1);
        }

        private void button46_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadXScanBarcodePos);
        }

        private void button45_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadYScanBarcodePos);
        }

        private void button44_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Z, txt_UnLoadZScanBarcodePos);
        }

        private void button43_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_θ, txt_UnLoadθScanBarcodePos);
        }

        private void button50_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadXScrewPos);
        }

        private void button49_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadYScrewPos);
        }

        private void button48_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, txt_CarryX3ScrewPos);
        }

        private void button47_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_θ, txt_UnLoadθScrewPos);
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

        private void button13_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txt_UnLoadLaserAltimeterPosXBase);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txt_UnLoadLaserAltimeterPosYBase);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos1);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos2);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos1);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos2);
        }

        private void button56_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos1_Rotate);
        }

        private void button58_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, txtUnLoadSnapCircleXPos2_Rotate);
        }

        private void button57_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos1_Rotate);
        }

        private void button59_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadSnapCircleYPos2_Rotate);
        }
        #endregion

        #region 下料
        private void button11_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, txtRightToolAPickHight, checkBox9.Text, textBox6);
        }

        private void button55_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Material_Z, txtLoadCameraPreciousZHigh, checkBox54.Text, textBox14);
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

        private void button39_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.BlueTape_θ, this.txt_LoadθScrewPos);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_FirstFitureSolt1LoadXLoaction);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_FirstFitureSolt1LoadYLoaction);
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

        private void button65_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txt_LoadLaserAltimeterPosX1);
        }

        private void button63_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txt_LoadLaserAltimeterPosY1);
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
        #endregion

        private void btn_MoveToCircle1_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
            double xPos =Convert.ToDouble( txtUnLoadSnapCircleXPos1.Text);
            double yPos = Convert.ToDouble(txtUnLoadSnapCircleYPos1.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);

        }

        private void btn_MoveToCircle2_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadInitialθ);
            double xPos = Convert.ToDouble(txtUnLoadSnapCircleXPos2.Text);
            double yPos = Convert.ToDouble(txtUnLoadSnapCircleYPos2.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
        }

        private void btn_MoveToRotateCircle1_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到180°
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadRotateθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);

            double xPos = Convert.ToDouble(txtUnLoadSnapCircleXPos1_Rotate.Text);
            double yPos = Convert.ToDouble(txtUnLoadSnapCircleYPos1_Rotate.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
        }

        private void btn_MoveToRotateCircle2_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到180°
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadRotateθ);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), GlobalTool.SysIni.UnLoadRotateθ);

            double xPos = Convert.ToDouble(txtUnLoadSnapCircleXPos2_Rotate.Text);
            double yPos = Convert.ToDouble(txtUnLoadSnapCircleYPos2_Rotate.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
        }

        private void btn_MoveTo_ScanPos_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_UnLoadθScanBarcodePos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), θPos);
            double xPos = Convert.ToDouble(txt_UnLoadXScanBarcodePos.Text);
            double yPos = Convert.ToDouble(txt_UnLoadYScanBarcodePos.Text);
            double zPos = Convert.ToDouble(txt_UnLoadZScanBarcodePos.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Z), zPos);
        }

        private void btn_MoveTo_ScrewPos_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_UnLoadθScrewPos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_θ), θPos);
            double xPos = Convert.ToDouble(txt_UnLoadXScrewPos.Text);
            double yPos = Convert.ToDouble(txt_UnLoadYScrewPos.Text);
            double cxPos= Convert.ToDouble(txt_CarryX3ScrewPos.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), cxPos);

        }

        private void btn_MoveToL_Laser_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            double xPos = Convert.ToDouble(txt_UnLoadLaserAltimeterPosX1.Text);
            double yPos = Convert.ToDouble(txt_UnLoadLaserAltimeterPosY1.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
        }

        private void btn_MoveToR_Laser_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            double xPos = Convert.ToDouble(txt_UnLoadLaserAltimeterPosX2.Text);
            double yPos = Convert.ToDouble(txt_UnLoadLaserAltimeterPosY2.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
        }

        private void btn_MoveToB_Laser_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            WorkFlow.UnloadToRotateSafe(GlobalTool.SysIni.UnLoadInitialθ);
            double xPos = Convert.ToDouble(txt_UnLoadLaserAltimeterPosXBase.Text);
            double yPos = Convert.ToDouble(txt_UnLoadLaserAltimeterPosYBase.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.UnLoad_Y), yPos);
        }

        private void btn_LoadMoveTo_ScanPos_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_LoadθScanBarcodePos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_LoadXScanBarcodePos.Text);
            double yPos = Convert.ToDouble(txt_LoadYScanBarcodePos.Text);
            double zPos = Convert.ToDouble(txt_LoadZScanBarcodePos.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Material_Z), zPos);
        }

        private void btn_LoadMoveTo_ScrewPos_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_LoadθScrewPos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_LoadXScrewPos.Text);
            double yPos = Convert.ToDouble(txt_LoadYScrewPos.Text);
            double cxPos = Convert.ToDouble(txt_CarryXScrewPos.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), cxPos);
        }

        private void btn_LoadMoveToL_Laser_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_LoadθScrewPos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_LoadLaserAltimeterPosX1.Text);
            double yPos = Convert.ToDouble(txt_LoadLaserAltimeterPosY1.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
        }

        private void btn_LoadMoveToR_Laser_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_LoadθScrewPos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_LoadLaserAltimeterPosX2.Text);
            double yPos = Convert.ToDouble(txt_LoadLaserAltimeterPosY2.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
        }

        private void btn_LoadMoveToB_Laser_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_LoadθScrewPos.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_LoadLaserAltimeterPosXBase.Text);
            double yPos = Convert.ToDouble(txt_LoadLaserAltimeterPosYBase.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
        }

        private void btn_Load1Slot_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_FirstFitureSolt1LoadθLoaction.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_FirstFitureSolt1LoadXLoaction.Text);
            double yPos = Convert.ToDouble(txt_FirstFitureSolt1LoadYLoaction.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
        }

        private void btn_Load6Slot_Click(object sender, EventArgs e)
        {
            if (WorkFlow.IsHomeDown == false)
            {
                MyMessageBox.Show("请先复位在进行手动操作！");
                return;
            }
            if (GlobalTool.EQGoToSafePostion() == false) return;
            if (!GlobalTool.GetEQAxisSafe()) return;
            //旋转到初始位置
            double θPos = Convert.ToDouble(txt_FirstFitureSolt6LoadθLoaction.Text);
            WorkFlow.UnloadToRotateSafe(θPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), θPos);
            double xPos = Convert.ToDouble(txt_FirstFitureSolt6LoadXLoaction.Text);
            double yPos = Convert.ToDouble(txt_FirstFitureSolt6LoadYLoaction.Text);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), xPos);
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), yPos);
        }
    }
    public class GrenralFishboneParameter
    {
        public List<SingleFishBoneParameter> singleFishBoneParameters { set; get; } = new List<SingleFishBoneParameter>();
    }
    public class SingleFishBoneParameter
    {
        [DisplayName("FishBoneTypeName")]
        public string FishboneTypeName { set; get; }       
        public double FixtureBevelCenterToSlotDistanceX { get; set; }       
        public double FixtureBevelCenterToSlotDistanceY { get; set; }       
        public double Circle3CentertoSlot5XDis { get; set; }      
        public double Circle3CentertoSlot5YDis { get; set; }    
        public double FixtureSlotWieth { get; set; }      
        public double FixtureSlotHeight { get; set; }      
        public double FixtureSlotColumnDistance { get; set; }       
        public double FixtureLoadSpacing { get; set; }       
        public double FixtureUnLoadSpacing { get; set; }      
        /// </summary>
        public int FixtureSlotCount { get; set; }
        public double FirstFitureSolt1LoadXLoaction { get; set; }
        public double FirstFitureSolt1LoadYLoaction { get; set; }
        public double FirstFitureSolt1LoadθLoaction { get; set; }

        public double FirstFitureSolt6LoadXLoaction { get; set; }
        public double FirstFitureSolt6LoadYLoaction { get; set; }
        public double FirstFitureSolt6LoadθLoaction { get; set; }
        //激光测高
        public double LaserAltimeterLoadXLoactionBase { get; set; }//夹具平面基准
        public double LaserAltimeterLoadYLoactionBase { get; set; }
        public double LaserAltimeterUnLoadXLoactionBase { get; set; }
        public double LaserAltimeterUnLoadYLoactionBase { get; set; }
        public double LaserAltimeterLoadXLoaction1 { get; set; }//螺丝1位置
        public double LaserAltimeterLoadYLoaction1 { get; set; }
        public double LaserAltimeterUnLoadXLoaction1 { get; set; }
        public double LaserAltimeterUnLoadYLoaction1 { get; set; }
        public double LaserAltimeterLoadXLoaction2 { get; set; }//螺丝2位置
        public double LaserAltimeterLoadYLoaction2 { get; set; }
        public double LaserAltimeterUnLoadXLoaction2 { get; set; }
        public double LaserAltimeterUnLoadYLoaction2 { get; set; }
        public double LaserAltimeterLoadUpperLimit { get; set; }//测高上下限
        public double LaserAltimeterLoadLowerLimit { get; set; }
        public double LaserAltimeterUnLoadUpperLimit { get; set; }
        public double LaserAltimeterUnLoadLowerLimit { get; set; }
        public double LaserAltimeterLoadUpperLimit_Tight { get; set; }//测高上下限
        public double LaserAltimeterLoadLowerLimit_Tight { get; set; }
        public double LaserAltimeterUnLoadUpperLimit_Tight { get; set; }
        public double LaserAltimeterUnLoadLowerLimit_Tight { get; set; }
        public double LoadθScanBarcodePos { get; set; }
        public double LoadZScanBarcodePos { get; set; }
        public double LoadYScanBarcodePos { get; set; }
        public double LoadXScanBarcodePos { get; set; }
        public double LoadXScrewPos { get; set; }
        public double LoadYScrewPos { get; set; }
        public double CarryXScrewPos { get; set; }
        public double LoadθScrewPos { get; set; }
        public double UnLoadθScanBarcodePos { get; set; }
        public double UnLoadZScanBarcodePos { get; set; }
        public double UnLoadYScanBarcodePos { get; set; }
        public double UnLoadXScanBarcodePos { get; set; }
        public double UnLoadXScrewPos { get; set; }
        public double UnLoadYScrewPos { get; set; }
        public double CarryX3ScrewPos { get; set; }
        public double UnLoadθScrewPos { get; set; }
        public double SnapCameraZPos { get; set; }
        public double UnLoadPutDieZPos { get; set; }
        public int UnLoadAirTime { get; set; }
        public int UnLoadCameraExpTime { get; set; }
        public int UnLoadCameraLightValue { get; set; }
        public int UnLoadCameraRingLightValue { get; set; }
        public double ToolR_PickPosZ { set; get; } = -9999;
        public double MaterialCameraPreciousZWorkPos { set; get; }
        public int PreLoadCameraBuleRingLightValue { set; get; }
        public int PreLoadCameraExpTime { set; get; }
        public int SecondLocationLightValue { set; get; }
        public int RoughLoadCameraExpTime { set; get; }
        public int FristLocationLightValue { set; get; }
        public double UnLoadFixtureCircleX1 { get; set; }
        public double UnLoadFixtureCircleY1 { get; set; }
        public double UnLoadFixtureCircleX2 { get; set; }
        public double UnLoadFixtureCircleY2 { get; set; }
        public double UnLoadFixtureCircleX1_Rotate { get; set; }
        public double UnLoadFixtureCircleY1_Rotate { get; set; }
        public double UnLoadFixtureCircleX2_Rotate { get; set; }
        public double UnLoadFixtureCircleY2_Rotate { get; set; }


    }
}
