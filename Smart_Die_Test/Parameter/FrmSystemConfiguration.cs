using Microsoft.WindowsAPICodePack.Dialogs;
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
    public partial class FrmSystemConfiguration : Form
    {
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        public FrmSystemConfiguration()
        {
            InitializeComponent();
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            UpdateUIToConfig();
            try
            {
                Smart_Die_Test.Properties.Settings.Default.DefaultLanguage = (GlobalTool.SysIni.SystemLang.ToUpper() == "CH" ? "" : "en");
                Smart_Die_Test.Properties.Settings.Default.Save();
            }
            catch
            { }
            if (IAutomationDevice.mGlobal.TryToSave<SystemConfiguration>(GlobalTool.SysIni, GlobalTool.Path_System_Setting) == false)
                MyMessageBox.Show("参数保存失败！");
            else
                MyMessageBox.Show("参数保存成功！");

        }

        private void FrmSystemConfiguration_Load(object sender, EventArgs e)
        {
            comboBox3.Items.AddRange(Enum.GetNames(typeof(eUpCameraPostion)));
            UpdateConfigToUI();
            tabControl2.Visible = GlobalTool.EquipSetting.IsMonitorPress;
        }
        public void UpdateConfigToUI()
        {
            if (GlobalTool.SysIni == null) return;
            try
            {
                //废料盒
                cbx_LoadScrapEnable.Checked = GlobalTool.SysIni.CleanScrapEnable;
                txt_LoadNozzleXPos.Text = GlobalTool.SysIni.CleanScrapLoadXPos.ToString();
                txt_LoadNozzleZPos.Text = GlobalTool.SysIni.CleanScrapLoadZPos.ToString();
                txt_LoadNozzleVacuumTime.Text = GlobalTool.SysIni.CleanScrapLoadVacuumTime.ToString();
            }
            catch (Exception)
            {

            }
            try
            {
                cbLange.Text=GlobalTool.SysIni.SystemLang ;
                this.txt_UnLoadStageInitialθPos.Text = GlobalTool.SysIni.UnLoadInitialθ.ToString();
                this.txt_UnLoadStageWorkθPos.Text = GlobalTool.SysIni.UnLoadRotateθ.ToString();
                this.txt_UnLoadStageInitialθPos_WafflePack.Text = GlobalTool.SysIni.UnLoadInitialθ_WafflePack.ToString();
                this.txt_UnLoadStageWorkθPos_WafflePack.Text = GlobalTool.SysIni.UnLoadRotateθ_WafflePack.ToString();

                this.txt_UnLoadStageInitialYPos.Text = GlobalTool.SysIni.UnLoadInitialY.ToString();
                this.txt_UnLoadStageInitialXPos.Text = GlobalTool.SysIni.UnLoadInitialX.ToString();
                this.txt_UnLoadStageRotateSafeX.Text = GlobalTool.SysIni.UnLoadStageRotateSafeX.ToString();
                this.txt_UnLoadStageRotateSafeY.Text = GlobalTool.SysIni.UnLoadStageRotateSafeY.ToString();

                this.txt_LoadStageRotateSafeX.Text = GlobalTool.SysIni.BlueTapStageRotateSafeX.ToString();

                
               // numericUpDown7.Value = (decimal)GlobalTool.SysIni.UnLoadToolX;
                nud_UpCameraUnLoadMarkXPos.Value = (decimal)GlobalTool.SysIni.UpCameraInCalibrationX2;
                nud_UpCameraUnLoadMarkZPos.Value = (decimal)GlobalTool.SysIni.UpCameraInCalibrationZ2;
                nud_UpCameraUnLoadMarkSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraInCalibrationLightValue;
                nud_UpCameraUnLoadMarkExpValue.Value = (decimal)GlobalTool.SysIni.UpCameraInCalibrationExpTime;
                txt_UnLoadStageOnUpCameraXPos.Text = GlobalTool.SysIni.UpCameraInUnloadStageX.ToString();
                txt_UnLoadStageOnUpCameraYPos.Text = GlobalTool.SysIni.UpCameraInUnloadStageY.ToString();
                txt_UnLoadStageOnUpCameraTPos.Text = GlobalTool.SysIni.UpCameraInUnloadStageθ.ToString();

                nud_UnLoadCamerSpotLightValue.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInCalibrationLightValue;
                nud_UnLoadCamerExpValue.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInCalibrationExpTime;
                txt_UnLoadStageOnUnLoadCameraXPos.Text = GlobalTool.SysIni.UnLoadCameraInUnloadStageX.ToString();
                txt_UnLoadStageOnUnLoadCameraYPos.Text = GlobalTool.SysIni.UnLoadCameraInUnloadStageY.ToString();
                txt_UnLoadCameraMarkZPos.Text = GlobalTool.SysIni.UnLoadCameraInUnloadStageZ.ToString();

                nud_UpCameraInLoadPlatLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraInLoadPlatLightValue;
                nud_UpCameraInLoadPlatExpTime.Value = (decimal)GlobalTool.SysIni.UpCameraInLoadPlatExpTime;
                nud_UpCamCalibLoadSlot1_X2.Value = (decimal)GlobalTool.SysIni.UpCamCalibLoadSlot1_X2;
                nud_UpCamCalibLoadSlot1_Z2.Value = (decimal)GlobalTool.SysIni.UpCamCalibLoadSlot1_Z2;
                nud_UpCamCalibLoadSlot6_X2.Value = (decimal)GlobalTool.SysIni.UpCamCalibLoadSlot6_X2;
                nud_UpCamCalibLoadSlot6_Z2.Value = (decimal)GlobalTool.SysIni.UpCamCalibLoadSlot6_Z2;
                nd_UpCamCalibLoad_LoadX.Text = GlobalTool.SysIni.UpCamCalibLoad_LoadX.ToString();
                nd_UpCamCalibLoad_LoadY.Text = GlobalTool.SysIni.UpCamCalibLoad_LoadY.ToString();
                nd_UpCamCalibLoad_LoadR.Text = GlobalTool.SysIni.UpCamCalibLoad_LoadR.ToString();
            }
            catch
            {

            }
            try
            {
                chkbox_PutAutoBlow.Checked = GlobalTool.SysIni.IsPutAutoBlow;
                nud_PutAutoBlowCountDown.Value = (decimal)GlobalTool.SysIni.PutAutoBlowCountDown;

            }
            catch (Exception e)
            {
            }
            try
            {               
                txtRightRotationCenterX.Text = GlobalTool.SysIni.RightRotationCenterX.ToString();
                txtRightRotationCenterY.Text = GlobalTool.SysIni.RightRotationCenterY.ToString();
                txtLeftRotationCenterX.Text = GlobalTool.SysIni.LeftRotationCenterX.ToString();
                txtLeftRotationCenterY.Text = GlobalTool.SysIni.LeftRotationCenterY.ToString();
                textBox_ToLoad_L_Offset.Text = GlobalTool.SysIni.ToLoad_L_OffsetY.ToString();
                textBox_ToLoad_R_Offset.Text = GlobalTool.SysIni.ToLoad_R_OffsetY.ToString();
            }
            catch (Exception e)
            {
            }

            try
            {
                checkBox48.Checked = GlobalTool.SysIni.IsAlarmMusic;
                checkBox54.Checked = GlobalTool.SysIni.IsAlarmDIYEnable;
                textBox61.Text = GlobalTool.SysIni.AlarmDIYPeriodMin.ToString();
                textBox62.Text = GlobalTool.SysIni.AlarmDIYWorkMinTime.ToString();
                textBox63.Text = GlobalTool.SysIni.AlarmDIYPerOnMsTime.ToString();
                textBox64.Text = GlobalTool.SysIni.AlarmDIYPerOffMsTime.ToString();
            }
            catch (Exception e)
            {
            }

            try
            {
                if (GlobalTool.SysIni.UpCameraViewThimble == null)
                    GlobalTool.SysIni.UpCameraViewThimble = new PointType();
                if (GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition == null)
                    GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition = new PointType();
                if (GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition == null)
                    GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition = new PointType();
                if (GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition == null)
                    GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition = new PointType();
                if (GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition == null)
                    GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition = new PointType();


                switch (GlobalTool.SysIni.UpCameraPostion)
                {
                    case eUpCameraPostion.下料轴:
                        {
                            nud_UnLoadCameraViewThimbleZ3.Value = (decimal)GlobalTool.SysIni.UpCameraViewThimble.Z3;
                            nud_UnLoadCamera_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z3;
                            nud_MidDownCamera_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.Z3;
                            nud_UnLoadCameraViewRightStationCircle_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z3;
                            nud_UnLoadCameraViewLeftStationCircle_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z3;
                            break;
                        }
                    case eUpCameraPostion.上料轴:
                        {
                            nud_UnLoadCameraViewThimbleZ3.Value = (decimal)GlobalTool.SysIni.UpCameraViewThimble.Z1;
                            nud_UnLoadCamera_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z1;
                            nud_MidDownCamera_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.Z1;
                            nud_UnLoadCameraViewRightStationCircle_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z1;
                            nud_UnLoadCameraViewLeftStationCircle_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z1;
                            break;
                        }
                    case eUpCameraPostion.中间轴:
                        {
                            nud_UnLoadCameraViewThimbleZ3.Value = (decimal)GlobalTool.SysIni.UpCameraViewThimble.Z2;
                            nud_UnLoadCamera_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z2;
                            nud_MidDownCamera_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.Z2;
                            nud_UnLoadCameraViewRightStationCircle_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z2;
                            nud_UnLoadCameraViewLeftStationCircle_Z3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z2;
                            break;
                        }

                }

                checkBox23.Checked = GlobalTool.IsDryRunMode;
            }
            catch { }
            try
            {


                textBox47.Text = GlobalTool.SysIni.XSwitchLowSpeedDisPos.ToString();
                textBox50.Text = GlobalTool.SysIni.XLowSpeedRation.ToString();
                textBox48.Text = GlobalTool.SysIni.ZSwitchLowSpeedDisPos.ToString();
                textBox49.Text = GlobalTool.SysIni.ZLowSpeedRation.ToString();

                //  comboBox3.Text = GlobalTool.SysIni.UpCameraPostion.ToString();

                #region Pin参数


                txtAutoRPinStart.Text = GlobalTool.SysIni.RPinAutoPLimit.ToString();
                txtAutoRPinStop.Text = GlobalTool.SysIni.RPinAutoNLimit.ToString();
                txtAutoRPinStep.Text = GlobalTool.SysIni.RPinAutoStep.ToString();

                txtAutoLPinStart.Text = GlobalTool.SysIni.LPinAutoPLimit.ToString();
                txtAutoLPinStop.Text = GlobalTool.SysIni.LPinAutoNLimit.ToString();
                txtAutoLPinStep.Text = GlobalTool.SysIni.LPinAutoStep.ToString();


                if (GlobalTool.SysIni.Pin1 == null)
                    GlobalTool.SysIni.Pin1 = new PinModel();
                chkPin1.Checked = GlobalTool.SysIni.Pin1.PinEnable;
                chkpinMonitor1.Checked = GlobalTool.SysIni.Pin1.MonitorEnable;
                nudPinValRef1.Value = (decimal)GlobalTool.SysIni.Pin1.PressValRef;
                nudMonitorDown1.Value = (decimal)GlobalTool.SysIni.Pin1.MonitorDown;
                nudMonitorUp1.Value = (decimal)GlobalTool.SysIni.Pin1.MonitorUp;
                chkpinZero1.Checked = GlobalTool.SysIni.Pin1.ZeroEnable;
                nudpinReadDelay1.Value = (decimal)GlobalTool.SysIni.Pin1.ReadDelayTime;
                nud_ZeroDelay1.Value = (decimal)GlobalTool.SysIni.Pin1.ZeroDelayTime;




                if (GlobalTool.SysIni.Pin2 == null)
                    GlobalTool.SysIni.Pin2 = new PinModel();
                chkPin2.Checked = GlobalTool.SysIni.Pin2.PinEnable;
                chkpinMonitor2.Checked = GlobalTool.SysIni.Pin2.MonitorEnable;
                nudPinValRef2.Value = (decimal)GlobalTool.SysIni.Pin2.PressValRef;
                nudMonitorDown2.Value = (decimal)GlobalTool.SysIni.Pin2.MonitorDown;
                nudMonitorUp2.Value = (decimal)GlobalTool.SysIni.Pin2.MonitorUp;
                chkpinZero2.Checked = GlobalTool.SysIni.Pin2.ZeroEnable;
                nudpinReadDelay2.Value = (decimal)GlobalTool.SysIni.Pin2.ReadDelayTime;
                nud_ZeroDelay2.Value = (decimal)GlobalTool.SysIni.Pin2.ZeroDelayTime;


                if (GlobalTool.SysIni.Pin3 == null)
                    GlobalTool.SysIni.Pin3 = new PinModel();
                chkPin3.Checked = GlobalTool.SysIni.Pin3.PinEnable;
                chkpinMonitor3.Checked = GlobalTool.SysIni.Pin3.MonitorEnable;
                nudPinValRef3.Value = (decimal)GlobalTool.SysIni.Pin3.PressValRef;
                nudMonitorDown3.Value = (decimal)GlobalTool.SysIni.Pin3.MonitorDown;
                nudMonitorUp3.Value = (decimal)GlobalTool.SysIni.Pin3.MonitorUp;
                chkpinZero3.Checked = GlobalTool.SysIni.Pin3.ZeroEnable;
                nudpinReadDelay3.Value = (decimal)GlobalTool.SysIni.Pin3.ReadDelayTime;
                nud_ZeroDelay3.Value = (decimal)GlobalTool.SysIni.Pin3.ZeroDelayTime;

                if (GlobalTool.SysIni.Pin4 == null)
                    GlobalTool.SysIni.Pin4 = new PinModel();
                chkPin4.Checked = GlobalTool.SysIni.Pin4.PinEnable;
                chkpinMonitor4.Checked = GlobalTool.SysIni.Pin4.MonitorEnable;
                nudPinValRef4.Value = (decimal)GlobalTool.SysIni.Pin4.PressValRef;
                nudMonitorDown4.Value = (decimal)GlobalTool.SysIni.Pin4.MonitorDown;
                nudMonitorUp4.Value = (decimal)GlobalTool.SysIni.Pin4.MonitorUp;
                chkpinZero4.Checked = GlobalTool.SysIni.Pin4.ZeroEnable;
                nudpinReadDelay4.Value = (decimal)GlobalTool.SysIni.Pin4.ReadDelayTime;
                nud_ZeroDelay4.Value = (decimal)GlobalTool.SysIni.Pin4.ZeroDelayTime;


                if (GlobalTool.SysIni.Pin5 == null)
                    GlobalTool.SysIni.Pin5 = new PinModel();
                chkPin5.Checked = GlobalTool.SysIni.Pin5.PinEnable;
                chkpinMonitor5.Checked = GlobalTool.SysIni.Pin5.MonitorEnable;
                nudPinValRef5.Value = (decimal)GlobalTool.SysIni.Pin5.PressValRef;
                nudMonitorDown5.Value = (decimal)GlobalTool.SysIni.Pin5.MonitorDown;
                nudMonitorUp5.Value = (decimal)GlobalTool.SysIni.Pin5.MonitorUp;
                chkpinZero5.Checked = GlobalTool.SysIni.Pin5.ZeroEnable;
                nudpinReadDelay5.Value = (decimal)GlobalTool.SysIni.Pin5.ReadDelayTime;
                nud_ZeroDelay5.Value = (decimal)GlobalTool.SysIni.Pin5.ZeroDelayTime;

                if (GlobalTool.SysIni.Pin6 == null)
                    GlobalTool.SysIni.Pin6 = new PinModel();
                chkPin6.Checked = GlobalTool.SysIni.Pin6.PinEnable;
                chkpinMonitor6.Checked = GlobalTool.SysIni.Pin6.MonitorEnable;
                nudPinValRef6.Value = (decimal)GlobalTool.SysIni.Pin6.PressValRef;
                nudMonitorDown6.Value = (decimal)GlobalTool.SysIni.Pin6.MonitorDown;
                nudMonitorUp6.Value = (decimal)GlobalTool.SysIni.Pin6.MonitorUp;
                chkpinZero6.Checked = GlobalTool.SysIni.Pin6.ZeroEnable;
                nudpinReadDelay6.Value = (decimal)GlobalTool.SysIni.Pin6.ReadDelayTime;
                nud_ZeroDelay6.Value = (decimal)GlobalTool.SysIni.Pin6.ZeroDelayTime;
                #endregion

            }
            catch
            { }

            textBox41.Text = GlobalTool.SysIni.SavePosDifference.ToString();
            try
            {
                nud_ToolA_InDownCameraCenter_X1.Value = (decimal)GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1;
                nud_ToolA_InDownCameraCenter_X2.Value = (decimal)GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X2;
                nud_ToolA_InDownCameraCenter_X3.Value = (decimal)GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X3;
                nud_ToolA_InDownCameraCenter_Z1.Value = (decimal)GlobalTool.SysIni.ToolAInDownCameraCenterPostition.Z1;
                nud_ToolB_InDownCameraCenter_X1.Value = (decimal)GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X1;
                nud_ToolB_InDownCameraCenter_X2.Value = (decimal)GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2;
                nud_ToolB_InDownCameraCenter_X3.Value = (decimal)GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X3;
                nud_ToolB_InDownCameraCenter_Z2.Value = (decimal)GlobalTool.SysIni.ToolBInDownCameraCenterPostition.Z2;
                nud_ToolC_InDownCameraCenter_X1.Value = (decimal)GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X1;
                nud_ToolC_InDownCameraCenter_X2.Value = (decimal)GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X2;
                nud_ToolC_InDownCameraCenter_X3.Value = (decimal)GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3;
                nud_ToolC_InDownCameraCenter_Z3.Value = (decimal)GlobalTool.SysIni.ToolCInDownCameraCenterPostition.Z3;
                nud_UnLoadCamera_InDownCameraCenter_X1.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1;
                nud_UnLoadCamera_InDownCameraCenter_X2.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2;
                nud_UnLoadCamera_InDownCameraCenter_X3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3;

                nud_UnLoadCameraViewLeftStationCircle_X1.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1;
                nud_UnLoadCameraViewLeftStationCircle_X2.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2;
                nud_UnLoadCameraViewLeftStationCircle_X3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3;

                nud_UnLoadCameraViewRightStationCircle_X1.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1;
                nud_UnLoadCameraViewRightStationCircle_X2.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2;
                nud_UnLoadCameraViewRightStationCircle_X3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3;
                this.nud_SpeedRate.Value = (decimal)GlobalTool.SysIni.AvoidSpeedRate;
                nud_ZSpeedRate.Value = (decimal)GlobalTool.SysIni.ZAvoidSpeedRate;            

              
                txtCoupling_A_FrontXpos.Text = GlobalTool.SysIni.Coupilng_A_FrontXpos.ToString();
                txtCoupling_B_FrontXpos.Text = GlobalTool.SysIni.Coupling_B_FrontXpos.ToString();

                txtCoupling_A_FrontYpos.Text = GlobalTool.SysIni.Coupilng_A_FrontYpos.ToString();
                txtCoupling_B_FrontYpos.Text = GlobalTool.SysIni.Coupling_B_FrontYpos.ToString();

                textBox44.Text = GlobalTool.SysIni.Coupilng_A_ClearXpos.ToString();
                textBox46.Text = GlobalTool.SysIni.Coupling_B_ClearXpos.ToString();

                txt_Coupling_A_YSafePos.Text= GlobalTool.SysIni.Coupling_A_SafeYpos.ToString();
                txt_Coupling_B_YSafePos.Text = GlobalTool.SysIni.Coupling_B_SafeYpos.ToString();


                txtLeftStationPinZCleanPos.Text = GlobalTool.SysIni.LeftStationPinZCleanPos.ToString();
                txtRightStationPinZCleanPos.Text = GlobalTool.SysIni.RightStationPinZCleanPos.ToString();

                //相机观察载台参数
                txtCameraFocusChuck_Z_Left.Text = GlobalTool.SysIni.CameraFocusChuck_Z_Left.ToString();
                txtCameraFocusChuck_Ex_Left.Text = GlobalTool.SysIni.CameraFocusChuck_Ex_Left.ToString();
                txtCameraFocusChuck_Light_Left.Text = GlobalTool.SysIni.CameraFocusChuck_Light_Left.ToString();
                txtCameraFocusChuck_Z_Right.Text = GlobalTool.SysIni.CameraFocusChuck_Z_Right.ToString();
                txtCameraFocusChuck_Ex_Right.Text = GlobalTool.SysIni.CameraFocusChuck_Ex_Right.ToString();
                txtCameraFocusChuck_Light_Right.Text = GlobalTool.SysIni.CameraFocusChuck_Light_Right.ToString();

                numericUpDown19.Value = (decimal)GlobalTool.SysIni.RightYOffset;
                numericUpDown20.Value = (decimal)GlobalTool.SysIni.LeftYOffset;

                nud_Vaccuum_WaitTime.Value = (decimal)GlobalTool.SysIni.VaccuumWaitTime;
                nud_Air_Time.Value = (decimal)GlobalTool.SysIni.AirTime;
                nud_Cyline_AlarmTime.Value = (decimal)GlobalTool.SysIni.CylineAlarmTime;
                nud_CleanCylinderVacTime.Value = (decimal)GlobalTool.SysIni.CleanCylinderVacTime;
                numericUpDown65.Value = (decimal)GlobalTool.SysIni.CleanCylinderCount;
                nud_ToolAPick_Pos.Value = (decimal)GlobalTool.SysIni.ToolAPickPartXPos;

                numericUpDown15.Value = (decimal)GlobalTool.SysIni.PinPreHight;
                numericUpDown16.Value = (decimal)GlobalTool.SysIni.PinPreSpeed;
                numericUpDown10.Value = (decimal)GlobalTool.SysIni.PinPreStartSpeed;
                numericUpDown1.Value = (decimal)GlobalTool.SysIni.CameraRoationX;
                numericUpDown2.Value = (decimal)GlobalTool.SysIni.CameraRoationY;

                nud_StationAirTime.Value = (decimal)GlobalTool.SysIni.StationAirTime;
                nud_StationVacWaitTime.Value = (decimal)GlobalTool.SysIni.StationVaccuumWaitTime;

                checkBox1.Checked = GlobalTool.SysIni.PinAContactSensor1ByPass;
                checkBox2.Checked = GlobalTool.SysIni.PinAContactSensor2ByPass;
                checkBox3.Checked = GlobalTool.SysIni.PinAContactSensor3ByPass;

                checkBox6.Checked = GlobalTool.SysIni.PinBContactSensor1ByPass;
                checkBox5.Checked = GlobalTool.SysIni.PinBContactSensor2ByPass;
                checkBox4.Checked = GlobalTool.SysIni.PinBContactSensor3ByPass;

                nud_ToolAPickOffset.Value = (decimal)GlobalTool.SysIni.ToolAPickOffset;
                nud_ToolBPickOffset.Value = (decimal)GlobalTool.SysIni.ToolBPickOffset;
                nud_ToolCPickOffset.Value = (decimal)GlobalTool.SysIni.ToolCPickOffset;

                nud_ToolAPlaceOffset.Value = (decimal)GlobalTool.SysIni.ToolAPlaceOffset;
                nud_ToolBPlaceOffset.Value = (decimal)GlobalTool.SysIni.ToolBPlaceOffset;
                nud_ToolCPlaceOffset.Value = (decimal)GlobalTool.SysIni.ToolCPlaceOffset;

                numericUpDown17.Value = (decimal)GlobalTool.SysIni.RightPressHight;
                numericUpDown18.Value = (decimal)GlobalTool.SysIni.LeftPressHight;

                checkBox7.Checked = GlobalTool.SysIni.IsToolAVauumByPass;
                checkBox8.Checked = GlobalTool.SysIni.IsToolBVauumByPass;
                checkBox9.Checked = GlobalTool.SysIni.IsToolCVauumByPass;
                checkBox10.Checked = GlobalTool.SysIni.IsRightAVauumByPass;
                checkBox11.Checked = GlobalTool.SysIni.IsRightBVauumByPass;
                checkBox12.Checked = GlobalTool.SysIni.IsLeftAVauumByPass;
                checkBox13.Checked = GlobalTool.SysIni.IsLeftBVauumByPass;
                checkBox14.Checked = GlobalTool.SysIni.IsSrcapCylenderByPass;

                nud_UnLoadCameraViewThimbleX1.Value = (decimal)GlobalTool.SysIni.UpCameraViewThimble.X1;
                nud_UnLoadCameraViewThimbleX2.Value = (decimal)GlobalTool.SysIni.UpCameraViewThimble.X2;
                nud_UnLoadCameraViewThimbleX3.Value = (decimal)GlobalTool.SysIni.UpCameraViewThimble.X3;


                checkBox26.Checked = GlobalTool.SysIni.IsMidAxisREnable;
                checkBox45.Checked = GlobalTool.SysIni.IsCollimateAxisYEnable;
                checkBox46.Checked = GlobalTool.SysIni.IsDivergeRAxisEnable;
                cbx_EnableDivergence_L_RotateAxis.Checked = GlobalTool.SysIni.IsDivergeLAxisEnable;
                checkBox_EnableCarrierInhal.Checked = GlobalTool.SysIni.EnableCarrierInhal;

                #region FixPos
                #region 上料参数
                txtToolAPickPartHight.Text = GlobalTool.SysIni.ToolAPickHight.ToString();
                txtToolAPickXOffset.Text = GlobalTool.SysIni.PickOffSetX.ToString();
                txtToolAPickYOffset.Text = GlobalTool.SysIni.PickOffSetY.ToString();

                txtToolAUpDis.Text = GlobalTool.SysIni.ToolASlowUpDis.ToString();
                txtToolAUpStartSpeed.Text = GlobalTool.SysIni.ToolASlowUpStartSpeed.ToString();
                txtToolAUpFullSpeed.Text = GlobalTool.SysIni.ToolASlowUpSpeed.ToString();

                #endregion

                #region 右旋转平台

                txtRightToolAPlaceHight.Text = GlobalTool.SysIni.ToolAPlaceHight.ToString();
                txtRightToolBPickHight.Text = GlobalTool.SysIni.ToolBPickHight.ToString();

                txtRightStationFrontLoadPartXPos.Text = GlobalTool.SysIni.ChipAFrontLoadXPos.ToString();
                txtRightStationFrontLoadPartYPos.Text = GlobalTool.SysIni.ChipAFrontLoadYPos.ToString();
                txtRightStationFrontLoadPartθPos.Text = GlobalTool.SysIni.ChipAFrontLoadθPos.ToString();
                txtRightStationRearLoadPartXPos.Text = GlobalTool.SysIni.ChipARearLoadXPos.ToString();
                txtRightStationRearLoadPartYPos.Text = GlobalTool.SysIni.ChipARearLoadYPos.ToString();
                txtRightStationRearLoadPartθPos.Text = GlobalTool.SysIni.ChipARearLoadθPos.ToString();


                txtRightStationFrontViewOCRPartXPos.Text = GlobalTool.SysIni.ChipAFrontViewXPos.ToString();
                txtRightStationFrontViewOCRPartYPos.Text = GlobalTool.SysIni.ChipAFrontViewYPos.ToString();
                txtRightStationFrontViewOCRPartθPos.Text = GlobalTool.SysIni.ChipAFrontViewθPos.ToString();

                #endregion

                #region 左旋转平台
                txtLeftToolCPickHight.Text = GlobalTool.SysIni.ToolCPickHight.ToString();
                txtLeftStationFrontLoadPartXPos.Text = GlobalTool.SysIni.ChipBFrontLoadXPos.ToString();
                txtLeftStationFrontLoadPartYPos.Text = GlobalTool.SysIni.ChipBFrontLoadYPos.ToString();
                txtLeftStationFrontLoadPartθPos.Text = GlobalTool.SysIni.ChipBFrontLoadθPos.ToString();
                txtLeftStationRearLoadPartXPos.Text = GlobalTool.SysIni.ChipBRearLoadXPos.ToString();
                txtLeftStationRearLoadPartYPos.Text = GlobalTool.SysIni.ChipBRearLoadYPos.ToString();
                txtLeftStationRearLoadPartθPos.Text = GlobalTool.SysIni.ChipBRearLoadθPos.ToString();


                txtLeftToolBPlaceHight.Text = GlobalTool.SysIni.ToolBPlaceHight.ToString();

                txtLeftStationFrontViewPartXPos.Text = GlobalTool.SysIni.ChipBFrontViewXPos.ToString();
                txtLeftStationFrontViewPartYPos.Text = GlobalTool.SysIni.ChipBFrontViewYPos.ToString();
                txtLeftStationFrontViewPartθPos.Text = GlobalTool.SysIni.ChipBFrontViewθPos.ToString();


                #region LightConfig
                nud_UpCameraViweThimbleUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViweThimbleUpSpotLightValue;

                nud_UpCameraViewMarkDownRingLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViweMarkDownRingLightValue;
                nud_UpCameraViewMarkDownSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViweMarkDownSpotLightValue;
                nud_UpCameraViewMarkUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViweMarkUpSpotLightValue;

                nud_DownCameraViewMarkDownRingLightValue.Value = (decimal)GlobalTool.SysIni.DownCameraViweMarkDownRingLightValue;
                nud_DownCameraViewMarkDownSpotLightValue.Value = (decimal)GlobalTool.SysIni.DownCameraViweMarkDownSpotLightValue;
                nud_DownCameraViewMarkUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.DownCameraViweMarkUpSpotLightValue;

                nud_UpCameraViewRightUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViweRightCricleUpSpotLightValue;
                nud_UpCameraViewLeftUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViweLeftCricleUpSpotLightValue;

                nud_RightFrontCameraRingLightValue.Value = (decimal)GlobalTool.SysIni.RightFrontCameraViweCricleUpRightLightValue;
                nud_RightFrontCameraSpotLightValue.Value = (decimal)GlobalTool.SysIni.RightFrontCameraViweCricleUpSpotLightValue;

                nud_LeftFrontCameraSpotLightValue.Value = (decimal)GlobalTool.SysIni.LeftFrontCameraViweCricleUpSpotLightValue;

                nud_RightFrontViewZ.Value = (decimal)GlobalTool.SysIni.RightFrontCameraViewZPos;
                nud_LeftFrontViewZ.Value = (decimal)GlobalTool.SysIni.LeftFrontCameraViewZPos;
                #endregion

                #endregion
                #endregion

                try
                {
                    textBox55.Text = GlobalTool.SysIni.DataSavePath;
                    textBox10.Text = GlobalTool.SysIni.TDSSavePath;
                    textBox17.Text = GlobalTool.SysIni.TDSBackUpSavePath;
                    List<CheckBox> lstclkCSV = new List<CheckBox>();
                    List<CheckBox> lstclkMDB = new List<CheckBox>();
                    List<CheckBox> lstclkEable = new List<CheckBox>();
                    List<TextBox> lsttxt = new List<TextBox>();
                    lstclkCSV.Add(checkBox37);
                    lstclkCSV.Add(checkBox35);
                    lstclkCSV.Add(checkBox33);
                    lstclkCSV.Add(checkBox31);
                    lstclkEable.Add(checkBox43);
                    lstclkEable.Add(checkBox40);
                    lstclkEable.Add(checkBox39);
                    lstclkEable.Add(checkBox38);
                    lstclkMDB.Add(checkBox36);
                    lstclkMDB.Add(checkBox34);
                    lstclkMDB.Add(checkBox32);
                    lstclkMDB.Add(checkBox27);
                    lsttxt.Add(textBox54);
                    lsttxt.Add(textBox53);
                    lsttxt.Add(textBox52);
                    lsttxt.Add(textBox51);

                    for (int i = 0; i < GlobalTool.SysIni.LstBackFileCfg.Count; i++)
                    {
                        try
                        {
                            lsttxt[i].Text = GlobalTool.SysIni.LstBackFileCfg[i].BackFilePath;
                            lstclkMDB[i].Checked = GlobalTool.SysIni.LstBackFileCfg[i].IsBackUpMDB;
                            lstclkCSV[i].Checked = GlobalTool.SysIni.LstBackFileCfg[i].IsBackUpCSV;
                            lstclkEable[i].Checked = GlobalTool.SysIni.LstBackFileCfg[i].IsEnableBackUpFile;
                        }
                        catch
                        { }
                    }
                }
                catch
                { }

                nud_UpCameraViewThrimbleExpTime.Value = (decimal)GlobalTool.SysIni.UpCameraViewThrimbleExpTime;
                nud_UpCameraViewMarkExpTime.Value = (decimal)GlobalTool.SysIni.UpCameraViewMarkExpTime;
                nud_UpCameraViewLeftCricleExpTime.Value = (decimal)GlobalTool.SysIni.UpCameraViewLeftExpTime;
                nud_UpCameraViewRightCricleExpTime.Value = (decimal)GlobalTool.SysIni.UpCameraViewRightExpTime;
                nud_DownCameraViewMarkExpTime.Value = (decimal)GlobalTool.SysIni.DowmCameraViewMarkExpTime;
                nud_RightFrontViewCricleExpTime.Value = (decimal)GlobalTool.SysIni.RightFrontViewCricleExpTime;
                nud_LeftFrontViewCricleExpTime.Value = (decimal)GlobalTool.SysIni.LeftFrontViewCricleExpTime;

                nud_DownCameraViewNozzleExp.Value = (decimal)GlobalTool.SysIni.DownCameraViewNozzleExp;
                nud_DownCameraViewNozzleRingLightValue.Value = (decimal)GlobalTool.SysIni.DownCameraViewNozzleRingLightValue;
                /*nud_LeftFrontCameraSpotLightValue.Value*/
                nud_DownCameraViewNozzleSpotLightValue.Value = (decimal)GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue;
                nud_AlarmCount.Value = (decimal)GlobalTool.SysIni.AlarmCount;
                nud_BlueAlarmCount.Value = (decimal)GlobalTool.SysIni.BlueAlarmCount;
                numericUpDown60.Value = (decimal)GlobalTool.SysIni.RFrontCamAlarmCount;
                numericUpDown62.Value = (decimal)GlobalTool.SysIni.LFrontCamAlarmCount;

                numericUpDown66.Value = (decimal)GlobalTool.SysIni.LocationAngleAlarmCount;


                nud_DownCameraAlarmCount.Value = (decimal)GlobalTool.SysIni.DownCameraAlarmCount;

                nud_RightPinWaiteTime.Value = (decimal)GlobalTool.SysIni.RightPinWaitTime;
                nud_LeftPinWaiteTime.Value = (decimal)GlobalTool.SysIni.LeftPinWaitTime;


                nud_BlueCameraViewExp.Value = GlobalTool.SysIni.BlueCameraViewExp;
                nud_BlueCameraViewSpotLightView.Value = GlobalTool.SysIni.BlueCameraViewSpotLightValue;
                nud_BlueCameraViewZ.Value = (decimal)GlobalTool.SysIni.BlueCameraViewZ;
                checkBox15.Checked = GlobalTool.SysIni.IsDownCameraByPass;
                checkBox47.Checked = GlobalTool.SysIni.IsMidDownCameraByPass;
                checkBox49.Checked = GlobalTool.SysIni.IsTestPlanEditEnable;
                checkBox55.Checked = GlobalTool.SysIni.IsNozzleTouchEnable;
                checkBox50.Checked = GlobalTool.SysIni.IsCheckUnloadNozzleStatus;
                checkBox52.Checked = GlobalTool.SysIni.IsRearCamCheckChipExist;
                checkBox51.Checked = GlobalTool.SysIni.IsInsatallRight;
                checkBox20.Checked = GlobalTool.SysIni.IsPdCylineUsed;
                checkBox18.Checked = GlobalTool.SysIni.IsRightStationDoubleVisionConfrim;
                checkBox19.Checked = GlobalTool.SysIni.IsLeftStationDoubleVisionConfrim;
                checkBox17.Checked = GlobalTool.SysIni.IsUseBlueVacCheck;
                checkBox_Door.Checked = GlobalTool.SysIni.EnableDoor;
                cbx_EnableOpenShortAlarm.Checked=GlobalTool.SysIni.EnableOpenShortAlarm;
                checkBox_LoopLoadUnload.Checked = GlobalTool.SysIni.EnableLoopLoadUnload;

                txtLoadBuleTapX.Text = GlobalTool.SysIni.BlueTapLoadX.ToString();
                txtLoadBuleTapY.Text = GlobalTool.SysIni.BlueTapLoadY.ToString();
                txtLoadBuleTapY.Text = GlobalTool.SysIni.BlueTapLoadY.ToString();
                textBox_LoadInitR.Text = GlobalTool.SysIni.BlueTapLoadInitR.ToString();
                textBox_LoadRotateR.Text = GlobalTool.SysIni.BlueTapLoadRotateR.ToString();
                txtUnLoadBuleTapX.Text = GlobalTool.SysIni.BlueTapUnLoadX.ToString();      
                checkBox28.Checked = GlobalTool.SysIni.TOModeEnable;
                checkBox30.Checked = GlobalTool.SysIni.IsInstallGelPak;
                textBox39.Text = GlobalTool.SysIni.ProuductCountStartTime;
                textBox40.Text = GlobalTool.SysIni.ProuductCountEndTime;


                try
                {
                    nud_LoadCamer_Lower.Value = (decimal)GlobalTool.SysIni.LoadCameraAnlgeSpecLower;
                    nud_LoadCamer_Upper.Value = (decimal)GlobalTool.SysIni.LoadCameraAnlgeSpecUpper;
                    nud_RightCamer_Lower.Value = (decimal)GlobalTool.SysIni.RightCameraAnlgeSpecLower;
                    nud_RightCamer_Upper.Value = (decimal)GlobalTool.SysIni.RightCameraAnlgeSpecUpper;
                    nud_LeftCamer_Lower.Value = (decimal)GlobalTool.SysIni.LeftCameraAnlgeSpecLower;
                    nud_LeftCamer_Upper.Value = (decimal)GlobalTool.SysIni.LeftCameraAnlgeSpecUpper;

                    nud_DownCamer_Lower.Value = (decimal)GlobalTool.SysIni.DownCameraAnlgeSpecLower;
                    nud_DownCamer_Upper.Value = (decimal)GlobalTool.SysIni.DownCameraAnlgeSpecUpper;

                }
                catch
                { }
                try
                {
                    checkBox16.Checked = GlobalTool.SysIni.IsEnableWatch;
                    numericUpDown6.Value = (decimal)GlobalTool.SysIni.RightAPrecentLower;
                    numericUpDown8.Value = (decimal)GlobalTool.SysIni.LeftAPrecentLower;


                    nud_RankA.Value = (decimal)GlobalTool.SysIni.RankAPrecentLower;
                    nud_RankB.Value = (decimal)GlobalTool.SysIni.RankBPrecentLower;
                    nud_RankC.Value = (decimal)GlobalTool.SysIni.RankCPrecentLower;
                    nud_RankD.Value = (decimal)GlobalTool.SysIni.RankDPrecentLower;
                    nud_RankE.Value = (decimal)GlobalTool.SysIni.RankEPrecentLower;
                    nud_RankF.Value = (decimal)GlobalTool.SysIni.RankFPrecentLower;
                    nud_RankG.Value = (decimal)GlobalTool.SysIni.RankGPrecentLower;
                    nud_RankH.Value = (decimal)GlobalTool.SysIni.RankHPrecentLower;
                    nud_RankI.Value = (decimal)GlobalTool.SysIni.RankIPrecentLower;
                    nud_RankJ.Value = (decimal)GlobalTool.SysIni.RankJPrecentLower;
                    nud_RankK.Value = (decimal)GlobalTool.SysIni.RankKPrecentLower;
                    nud_RankL.Value = (decimal)GlobalTool.SysIni.RankLPrecentLower;
                    nud_RankM.Value = (decimal)GlobalTool.SysIni.RankMPrecentLower;
                    nud_RankN.Value = (decimal)GlobalTool.SysIni.RankNPrecentLower;
                    nud_RankO.Value = (decimal)GlobalTool.SysIni.RankOPrecentLower;
                    nud_RankP.Value = (decimal)GlobalTool.SysIni.RankPPrecentLower;
                    nud_RankQ.Value = (decimal)GlobalTool.SysIni.RankQPrecentLower;
                    nud_RankNG.Value = (decimal)GlobalTool.SysIni.NGPrecentUpper;


                    ckRankA.Checked = GlobalTool.SysIni.IsEnableRankA;
                    ckRankB.Checked = GlobalTool.SysIni.IsEnableRankB;
                    ckRankC.Checked = GlobalTool.SysIni.IsEnableRankC;
                    ckRankD.Checked = GlobalTool.SysIni.IsEnableRankD;
                    ckRankE.Checked = GlobalTool.SysIni.IsEnableRankE;
                    ckRankF.Checked = GlobalTool.SysIni.IsEnableRankF;
                    ckRankG.Checked = GlobalTool.SysIni.IsEnableRankG;
                    ckRankH.Checked = GlobalTool.SysIni.IsEnableRankH;
                    ckRankI.Checked = GlobalTool.SysIni.IsEnableRankI;
                    ckRankJ.Checked = GlobalTool.SysIni.IsEnableRankJ;
                    ckRankK.Checked = GlobalTool.SysIni.IsEnableRankK;
                    ckRankL.Checked = GlobalTool.SysIni.IsEnableRankL;
                    ckRankM.Checked = GlobalTool.SysIni.IsEnableRankM;
                    ckRankN.Checked = GlobalTool.SysIni.IsEnableRankN;
                    ckRankO.Checked = GlobalTool.SysIni.IsEnableRankO;
                    ckRankP.Checked = GlobalTool.SysIni.IsEnableRankP;
                    ckRankQ.Checked = GlobalTool.SysIni.IsEnableRankQ;
                    ckRankNG.Checked = GlobalTool.SysIni.IsEnableNG;


                    numericUpDown35.Value = (decimal)GlobalTool.SysIni.OCRSamples;
                    numericUpDown36.Value = (decimal)GlobalTool.SysIni.SampleNGCount;
                    checkBox42.Checked = GlobalTool.SysIni.IsSameSampleAlrm;
                    checkBox41.Checked = GlobalTool.SysIni.IsWatchOCR;
                    numericUpDown12.Value = (decimal)GlobalTool.SysIni.OCRSameSampleCoutiunsCount;
                    numericUpDown13.Value = (decimal)GlobalTool.SysIni.ContiunsNGCount;
                    checkBox24.Checked = GlobalTool.SysIni.IsJudgContiunsNGCount;
                    checkBox44.Checked = GlobalTool.SysIni.IsJudgSigleStationContiunsNGCount;
                    numericUpDown11.Value = GlobalTool.SysIni.SigleStationContiunsNGCount;

                }
                catch
                { }
                try
                {
                    nud_ToolACount.Value = (int)GlobalTool.SysIni.Tool1SettingCount;
                    nud_BluePinCount.Value = (int)GlobalTool.SysIni.BluePinSettingCount;
                    nud_ToolBCount.Value = (int)GlobalTool.SysIni.Tool2SettingCount;
                    nud_ToolCCount.Value = (int)GlobalTool.SysIni.Tool3SettingCount;
                    nud_PinACount.Value = (int)GlobalTool.SysIni.PinASettingCount;
                    nud_PinBCount.Value = (int)GlobalTool.SysIni.PinBSettingCount;
                    nud_RRCount.Value = (int)GlobalTool.SysIni.RightRotationSettingCount;
                    nud_LRCount.Value = (int)GlobalTool.SysIni.LeftRotationSettingCount;
                    nud_StageSettingCount.Value = (int)GlobalTool.SysIni.StageUseCount;


                    nud_LoadScrewSettingCount.Value = (int)GlobalTool.SysIni.LoadScrewUseCount;
                    nud_UnLoadScrewSettingCount.Value = (int)GlobalTool.SysIni.UnLoadScrewUseCount;



                    nud_ToolAInterVal.Value = (int)GlobalTool.SysIni.Tool1SettingInterVal;
                    nud_BluePinInterVal.Value = (int)GlobalTool.SysIni.BluePinSettingInterVal;
                    nud_ToolBInterVal.Value = (int)GlobalTool.SysIni.Tool2SettingInterVal;
                    nud_ToolCInterVal.Value = (int)GlobalTool.SysIni.Tool3SettingInterVal;
                    nud_PinAInterVal.Value = (int)GlobalTool.SysIni.PinASettingInterVal;
                    nud_PinBInterVal.Value = (int)GlobalTool.SysIni.PinBSettingInterVal;
                    nud_RRInterVal.Value = (int)GlobalTool.SysIni.RightRotationSettingInterVal;
                    nud_LRInterVal.Value = (int)GlobalTool.SysIni.LeftRotationSettingInterVal;
                    nud_StageSettingInterVal.Value = (int)GlobalTool.SysIni.StageUseInterVal;

                    nud_LoadScrewSettingInterVal.Value = (int)GlobalTool.SysIni.LoadScrewUseInterVal;
                    nud_UnLoadScrewSettingInterVal.Value= (int)GlobalTool.SysIni.UnLoadScrewUseInterVal ;



                    SetPanelRadioButtonValue(panel1, GlobalTool.SysIni.Tool1SettingUseCount);
                    SetPanelRadioButtonValue(panel2, GlobalTool.SysIni.BluePinSettingUseCount);
                    SetPanelRadioButtonValue(panel3, GlobalTool.SysIni.Tool2SettingUseCount);
                    SetPanelRadioButtonValue(panel4, GlobalTool.SysIni.Tool3SettingUseCount);
                    SetPanelRadioButtonValue(panel5, GlobalTool.SysIni.PinASettingUseCount);
                    SetPanelRadioButtonValue(panel6, GlobalTool.SysIni.PinBSettingUseCount);
                    SetPanelRadioButtonValue(panel7, GlobalTool.SysIni.RightRotationSettingUseCount);
                    SetPanelRadioButtonValue(panel8, GlobalTool.SysIni.LeftRotationSettingUseCount);
                    SetPanelRadioButtonValue(panel9, GlobalTool.SysIni.StageSettingUseCount);
                    SetPanelRadioButtonValue(panel10, GlobalTool.SysIni.LoadScrewSettingUseCount);
                    SetPanelRadioButtonValue(panel11, GlobalTool.SysIni.UnLoadScrewSettingUseCount);

                }
                catch
                { }



                try
                {
                    nud_ToolA_SoftLandingDis.Value = (decimal)GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis;
                    this.nud_ToolA_SoftLandingSpeed.Value = (decimal)GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed;
                    this.nud_ToolA_SoftLandingStart.Value = (decimal)GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed;
                }
                catch
                { }
                try
                {
                    nud_ToolB_SoftLandingDis.Value = (decimal)GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis;
                    this.nud_ToolB_SoftLandingSpeed.Value = (decimal)GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed;
                    this.nud_ToolB_SoftLandingStart.Value = (decimal)GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed;
                }
                catch
                { }
                try
                {
                    nud_ToolC_SoftLandingDis.Value = (decimal)GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis;
                    nud_ToolC_SoftLandingSpeed.Value = (decimal)GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed;
                    nud_ToolC_SoftLandingStart.Value = (decimal)GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed;

                    #region 吸嘴上抬高度设置

                    nud_NozzlePlaceHeight_A.Value = (decimal)GlobalTool.SysIni.NozzlePlaceHeight_A;
                    nud_NozzleWaitPickHeight_B.Value = (decimal)GlobalTool.SysIni.NozzleWaitPickHeight_B;
                    nud_NozzlePickHeight_B.Value = (decimal)GlobalTool.SysIni.NozzlePickHeight_B;
                    nud_NozzlePlaceHeight_B.Value = (decimal)GlobalTool.SysIni.NozzlePlaceHeight_B;
                    nud_NozzleWaitPickHeight_C.Value = (decimal)GlobalTool.SysIni.NozzleWaitPickHeight_C;
                    nud_NozzlePickHeight_C.Value = (decimal)GlobalTool.SysIni.NozzlePickHeight_C;
                    nud_NozzlePlaceHeight_C.Value = (decimal)GlobalTool.SysIni.NozzlePlaceHeight_C;

                    #endregion
                }
                catch
                { }

                try
                {
                    textBox6.Text = GlobalTool.SysIni.WatchDiskName1;
                    textBox7.Text = GlobalTool.SysIni.WatchDiskName2;
                    textBox8.Text = GlobalTool.SysIni.WatchDiskName3;
                    numericUpDown14.Value = (decimal)GlobalTool.SysIni.Disk1MinSpace;
                    numericUpDown21.Value = (decimal)GlobalTool.SysIni.Disk2MinSpace;
                    numericUpDown22.Value = (decimal)GlobalTool.SysIni.Disk3MinSpace;
                }
                catch
                { }

                try
                {
                    nud_MidDownCameraViewMarkDownRingLightValue.Value = (decimal)GlobalTool.SysIni.MidDownCameraMarkDownRingLightValue;
                    nud_MidDownCameraViewMarkDownSpotLightValue.Value = (decimal)GlobalTool.SysIni.MidDownCameraMarkDownSpotLightValue;
                    nud_MidDownCameraViewMarkUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.MidDownCameraMarkUpSpotLightValue;
                    nud_MidDownCameraViewMarkExpTime.Value = (decimal)GlobalTool.SysIni.MidDownCameraMarkExpTime;

                    nud_UpCameraViewMidMarkUpSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViewMidMarkUpSpotLightValue;
                    nud_UpCameraViewMarkMidDownSpotLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViewMarkMidDownSpotLightValue;
                    nud_UpCameraViewMarkMidDownRingLightValue.Value = (decimal)GlobalTool.SysIni.UpCameraViewMarkMidDownRingLightValue;
                    nud_UpCameraViewMidMarkExpTime.Value = (decimal)GlobalTool.SysIni.UpCameraViewMidMarkExpTime;

                    nud_MidDownCamera_InDownCameraCenter_X1.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.X1;
                    nud_MidDownCamera_InDownCameraCenter_X2.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.X2;
                    nud_MidDownCamera_InDownCameraCenter_X3.Value = (decimal)GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.X3;

                    txtDivergeRAvoidCouplingX_L.Text = GlobalTool.SysIni.DivergeRAvoidCouplingX_L.ToString();
                    txtDivergeRAvoidCouplingX_R.Text = GlobalTool.SysIni.DivergeRAvoidCouplingX_R.ToString();
                    txtDivergeLAvoidCouplingX_L.Text = GlobalTool.SysIni.DivergeLAvoidCouplingX_L.ToString();
                    txtDivergeLAvoidCouplingX_R.Text = GlobalTool.SysIni.DivergeLAvoidCouplingX_R.ToString();
                }
                catch (Exception e)
                {
                }

            }
            catch
            { }
        }
        public void UpdateUIToConfig()
        {
            if (GlobalTool.SysIni == null) return;

            try
            {
                //废料盒
                GlobalTool.SysIni.CleanScrapEnable = cbx_LoadScrapEnable.Checked;
                GlobalTool.SysIni.CleanScrapLoadXPos = Convert.ToDouble(txt_LoadNozzleXPos.Text);
                GlobalTool.SysIni.CleanScrapLoadZPos = Convert.ToDouble(txt_LoadNozzleZPos.Text);
                GlobalTool.SysIni.CleanScrapLoadVacuumTime = Convert.ToInt32(txt_LoadNozzleVacuumTime.Text);
            }
            catch (Exception)
            {

            }
            try
            {
                GlobalTool.SysIni.SystemLang = cbLange.Text;
                GlobalTool.SysIni.UnLoadInitialθ = Convert.ToDouble(this.txt_UnLoadStageInitialθPos.Text);
                GlobalTool.SysIni.UnLoadRotateθ = Convert.ToDouble(this.txt_UnLoadStageWorkθPos.Text);
                GlobalTool.SysIni.UnLoadInitialθ_WafflePack = Convert.ToDouble(this.txt_UnLoadStageInitialθPos_WafflePack.Text);
                GlobalTool.SysIni.UnLoadRotateθ_WafflePack = Convert.ToDouble(this.txt_UnLoadStageWorkθPos_WafflePack.Text);

                GlobalTool.SysIni.UnLoadInitialY = Convert.ToDouble(this.txt_UnLoadStageInitialYPos.Text);
                GlobalTool.SysIni.UnLoadInitialX = Convert.ToDouble(this.txt_UnLoadStageInitialXPos.Text);
                GlobalTool.SysIni.UnLoadStageRotateSafeX = Convert.ToDouble(this.txt_UnLoadStageRotateSafeX.Text);
                GlobalTool.SysIni.UnLoadStageRotateSafeY = Convert.ToDouble(this.txt_UnLoadStageRotateSafeY.Text);
                GlobalTool.SysIni.BlueTapStageRotateSafeX = Convert.ToDouble(this.txt_LoadStageRotateSafeX.Text);


                try
                {
                    GlobalTool.SysIni.UpCameraInCalibrationX2 = (double)nud_UpCameraUnLoadMarkXPos.Value;
                    GlobalTool.SysIni.UpCameraInCalibrationZ2 = (double)nud_UpCameraUnLoadMarkZPos.Value;
                    GlobalTool.SysIni.UpCameraInCalibrationLightValue = (int)nud_UpCameraUnLoadMarkSpotLightValue.Value;
                    GlobalTool.SysIni.UpCameraInCalibrationExpTime = (int)nud_UpCameraUnLoadMarkExpValue.Value;
                    GlobalTool.SysIni.UpCameraInUnloadStageX = Convert.ToDouble(txt_UnLoadStageOnUpCameraXPos.Text);
                    GlobalTool.SysIni.UpCameraInUnloadStageY = Convert.ToDouble(txt_UnLoadStageOnUpCameraYPos.Text);
                    GlobalTool.SysIni.UpCameraInUnloadStageθ = Convert.ToDouble(txt_UnLoadStageOnUpCameraTPos.Text);

                    GlobalTool.SysIni.UnLoadCameraInCalibrationLightValue = (int)nud_UnLoadCamerSpotLightValue.Value;
                    GlobalTool.SysIni.UnLoadCameraInCalibrationExpTime = (int)nud_UnLoadCamerExpValue.Value;
                    GlobalTool.SysIni.UnLoadCameraInUnloadStageX = Convert.ToDouble(txt_UnLoadStageOnUnLoadCameraXPos.Text);
                    GlobalTool.SysIni.UnLoadCameraInUnloadStageY = Convert.ToDouble(txt_UnLoadStageOnUnLoadCameraYPos.Text);
                    GlobalTool.SysIni.UnLoadCameraInUnloadStageZ = Convert.ToDouble(txt_UnLoadCameraMarkZPos.Text);

                    GlobalTool.SysIni.UpCameraInLoadPlatLightValue = (int)nud_UpCameraInLoadPlatLightValue.Value;
                    GlobalTool.SysIni.UpCameraInLoadPlatExpTime = (int)nud_UpCameraInLoadPlatExpTime.Value;
                    GlobalTool.SysIni.UpCamCalibLoadSlot1_X2 = (double)nud_UpCamCalibLoadSlot1_X2.Value;
                    GlobalTool.SysIni.UpCamCalibLoadSlot1_Z2 = (double)nud_UpCamCalibLoadSlot1_Z2.Value;
                    GlobalTool.SysIni.UpCamCalibLoadSlot6_X2 = (double)nud_UpCamCalibLoadSlot6_X2.Value;
                    GlobalTool.SysIni.UpCamCalibLoadSlot6_Z2 = (double)nud_UpCamCalibLoadSlot6_Z2.Value;
                    GlobalTool.SysIni.UpCamCalibLoad_LoadX = Convert.ToDouble(nd_UpCamCalibLoad_LoadX.Text);
                    GlobalTool.SysIni.UpCamCalibLoad_LoadY = Convert.ToDouble(nd_UpCamCalibLoad_LoadY.Text);
                    GlobalTool.SysIni.UpCamCalibLoad_LoadR = Convert.ToDouble(nd_UpCamCalibLoad_LoadR.Text);
                }
                catch
                {

                }
            }
            catch
            { }
            try
            {
                GlobalTool.SysIni.IsPutAutoBlow = chkbox_PutAutoBlow.Checked;
                GlobalTool.SysIni.PutAutoBlowCountDown = Convert.ToDouble(nud_PutAutoBlowCountDown.Value);
            }
            catch (Exception e)
            {
            }
            try
            {
                GlobalTool.SysIni.LeftRotationCenterX = Convert.ToDouble(txtLeftRotationCenterX.Text);
                GlobalTool.SysIni.LeftRotationCenterY = Convert.ToDouble(txtLeftRotationCenterY.Text);
                GlobalTool.SysIni.RightRotationCenterX = Convert.ToDouble(txtRightRotationCenterX.Text);
                GlobalTool.SysIni.RightRotationCenterY = Convert.ToDouble(txtRightRotationCenterY.Text);

                GlobalTool.SysIni.ToLoad_L_OffsetY = Convert.ToDouble(textBox_ToLoad_L_Offset.Text);
                GlobalTool.SysIni.ToLoad_R_OffsetY = Convert.ToDouble(textBox_ToLoad_R_Offset.Text);
            }
            catch (Exception e)
            {
            }

            try
            {
                GlobalTool.SysIni.IsAlarmMusic = checkBox48.Checked;
                GlobalTool.SysIni.IsAlarmDIYEnable = checkBox54.Checked;
                GlobalTool.SysIni.AlarmDIYPeriodMin = Convert.ToInt32(textBox61.Text);
                GlobalTool.SysIni.AlarmDIYWorkMinTime = Convert.ToInt32(textBox62.Text);
                GlobalTool.SysIni.AlarmDIYPerOnMsTime = Convert.ToInt32(textBox63.Text);
                GlobalTool.SysIni.AlarmDIYPerOffMsTime = Convert.ToInt32(textBox64.Text);
            }
            catch (Exception e)
            {
            }

            try
            {
                GlobalTool.SysIni.UpCameraPostion = eUpCameraPostion.中间轴;

                #region Pin参数

                GlobalTool.SysIni.RPinAutoPLimit = Convert.ToDouble(txtAutoRPinStart.Text);
                GlobalTool.SysIni.RPinAutoNLimit = Convert.ToDouble(txtAutoRPinStop.Text);
                GlobalTool.SysIni.RPinAutoStep = Convert.ToDouble(txtAutoRPinStep.Text);

                GlobalTool.SysIni.LPinAutoPLimit = Convert.ToDouble(txtAutoLPinStart.Text);
                GlobalTool.SysIni.LPinAutoNLimit = Convert.ToDouble(txtAutoLPinStop.Text);
                GlobalTool.SysIni.LPinAutoStep = Convert.ToDouble(txtAutoLPinStep.Text);

                GlobalTool.SysIni.Pin1 = new PinModel()
                {
                    Address = 1,
                    PinEnable = chkPin1.Checked,
                    PressValRef = (double)nudPinValRef1.Value,
                    MonitorUp = (double)nudMonitorUp1.Value,
                    MonitorDown = (double)nudMonitorDown1.Value,
                    MonitorEnable = chkpinMonitor1.Checked,
                    ZeroEnable = chkpinZero1.Checked,
                    ReadDelayTime = (double)nudpinReadDelay1.Value,
                    ZeroDelayTime = (double)nud_ZeroDelay1.Value,
                };
                GlobalTool.SysIni.Pin2 = new PinModel()
                {
                    Address = 2,
                    PinEnable = chkPin2.Checked,
                    PressValRef = (double)nudPinValRef2.Value,
                    MonitorUp = (double)nudMonitorUp2.Value,
                    MonitorDown = (double)nudMonitorDown2.Value,
                    MonitorEnable = chkpinMonitor2.Checked,
                    ZeroEnable = chkpinZero2.Checked,
                    ReadDelayTime = (double)nudpinReadDelay2.Value,
                    ZeroDelayTime = (double)nud_ZeroDelay2.Value,
                };

                GlobalTool.SysIni.Pin3 = new PinModel()
                {
                    Address = 3,
                    PinEnable = chkPin3.Checked,
                    PressValRef = (double)nudPinValRef3.Value,
                    MonitorUp = (double)nudMonitorUp3.Value,
                    MonitorDown = (double)nudMonitorDown3.Value,
                    MonitorEnable = chkpinMonitor3.Checked,
                    ZeroEnable = chkpinZero3.Checked,
                    ReadDelayTime = (double)nudpinReadDelay3.Value,
                    ZeroDelayTime = (double)nud_ZeroDelay3.Value,
                };

                GlobalTool.SysIni.Pin4 = new PinModel()
                {
                    Address = 4,
                    PinEnable = chkPin4.Checked,
                    PressValRef = (double)nudPinValRef4.Value,
                    MonitorUp = (double)nudMonitorUp4.Value,
                    MonitorDown = (double)nudMonitorDown4.Value,
                    MonitorEnable = chkpinMonitor4.Checked,
                    ZeroEnable = chkpinZero4.Checked,
                    ReadDelayTime = (double)nudpinReadDelay4.Value,
                    ZeroDelayTime = (double)nud_ZeroDelay4.Value,
                };

                GlobalTool.SysIni.Pin5 = new PinModel()
                {
                    Address = 5,
                    PinEnable = chkPin5.Checked,
                    PressValRef = (double)nudPinValRef5.Value,
                    MonitorUp = (double)nudMonitorUp5.Value,
                    MonitorDown = (double)nudMonitorDown5.Value,
                    MonitorEnable = chkpinMonitor5.Checked,
                    ZeroEnable = chkpinZero5.Checked,
                    ReadDelayTime = (double)nudpinReadDelay5.Value,
                    ZeroDelayTime = (double)nud_ZeroDelay5.Value,
                };

                GlobalTool.SysIni.Pin6 = new PinModel()
                {
                    Address = 6,
                    PinEnable = chkPin6.Checked,
                    PressValRef = (double)nudPinValRef6.Value,
                    MonitorUp = (double)nudMonitorUp6.Value,
                    MonitorDown = (double)nudMonitorDown6.Value,
                    MonitorEnable = chkpinMonitor6.Checked,
                    ZeroEnable = chkpinZero6.Checked,
                    ReadDelayTime = (double)nudpinReadDelay6.Value,
                    ZeroDelayTime = (double)nud_ZeroDelay6.Value,
                };


                #endregion
            }
            catch
            { }

            try
            {
                GlobalTool.SysIni.UpCameraViewThimble.X1 = (double)nud_UnLoadCameraViewThimbleX1.Value;
                GlobalTool.SysIni.UpCameraViewThimble.X2 = (double)nud_UnLoadCameraViewThimbleX2.Value;
                GlobalTool.SysIni.UpCameraViewThimble.X3 = (double)nud_UnLoadCameraViewThimbleX3.Value;

                GlobalTool.SysIni.Coupilng_A_FrontXpos = double.Parse(txtCoupling_A_FrontXpos.Text);
                GlobalTool.SysIni.Coupling_B_FrontXpos = double.Parse(txtCoupling_B_FrontXpos.Text);

                GlobalTool.SysIni.Coupilng_A_FrontYpos = double.Parse(txtCoupling_A_FrontYpos.Text);
                GlobalTool.SysIni.Coupling_B_FrontYpos = double.Parse(txtCoupling_B_FrontYpos.Text);

                GlobalTool.SysIni.Coupilng_A_ClearXpos = double.Parse(textBox44.Text);
                GlobalTool.SysIni.Coupling_B_ClearXpos = double.Parse(textBox46.Text);

                GlobalTool.SysIni.Coupling_A_SafeYpos = double.Parse(txt_Coupling_A_YSafePos.Text);
                GlobalTool.SysIni.Coupling_B_SafeYpos = double.Parse(txt_Coupling_B_YSafePos.Text);


                GlobalTool.SysIni.LeftStationPinZCleanPos = double.Parse(txtLeftStationPinZCleanPos.Text);
                GlobalTool.SysIni.RightStationPinZCleanPos = double.Parse(txtRightStationPinZCleanPos.Text);

                //相机观察载台参数
                  GlobalTool.SysIni.CameraFocusChuck_Z_Left=Convert.ToDouble(txtCameraFocusChuck_Z_Left.Text);
                  GlobalTool.SysIni.CameraFocusChuck_Ex_Left = Convert.ToDouble(txtCameraFocusChuck_Ex_Left.Text);
                 GlobalTool.SysIni.CameraFocusChuck_Light_Left = Convert.ToDouble(txtCameraFocusChuck_Light_Left.Text);
                  GlobalTool.SysIni.CameraFocusChuck_Z_Right = Convert.ToDouble(txtCameraFocusChuck_Z_Right.Text);
                  GlobalTool.SysIni.CameraFocusChuck_Ex_Right = Convert.ToDouble(txtCameraFocusChuck_Ex_Right.Text);
                  GlobalTool.SysIni.CameraFocusChuck_Light_Right = Convert.ToDouble(txtCameraFocusChuck_Light_Right.Text);
                GlobalTool.SysIni.SavePosDifference = Convert.ToDouble(textBox41.Text);

                GlobalTool.SysIni.ProuductCountStartTime = textBox39.Text;
                GlobalTool.SysIni.ProuductCountEndTime = textBox40.Text;

                if (GlobalTool.SysIni.ToolAInDownCameraCenterPostition == null) GlobalTool.SysIni.ToolAInDownCameraCenterPostition = new PointType();
                GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 = (double)nud_ToolA_InDownCameraCenter_X1.Value;
                GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X2 = (double)nud_ToolA_InDownCameraCenter_X2.Value;
                GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X3 = (double)nud_ToolA_InDownCameraCenter_X3.Value;
                GlobalTool.SysIni.ToolAInDownCameraCenterPostition.Z1 = (double)nud_ToolA_InDownCameraCenter_Z1.Value;
                if (GlobalTool.SysIni.ToolBInDownCameraCenterPostition == null) GlobalTool.SysIni.ToolBInDownCameraCenterPostition = new PointType();
                GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X1 = (double)nud_ToolB_InDownCameraCenter_X1.Value;
                GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 = (double)nud_ToolB_InDownCameraCenter_X2.Value;
                GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X3 = (double)nud_ToolB_InDownCameraCenter_X3.Value;
                GlobalTool.SysIni.ToolBInDownCameraCenterPostition.Z2 = (double)nud_ToolB_InDownCameraCenter_Z2.Value;
                if (GlobalTool.SysIni.ToolCInDownCameraCenterPostition == null) GlobalTool.SysIni.ToolCInDownCameraCenterPostition = new PointType();
                GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X1 = (double)nud_ToolC_InDownCameraCenter_X1.Value;
                GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X2 = (double)nud_ToolC_InDownCameraCenter_X2.Value;
                GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 = (double)nud_ToolC_InDownCameraCenter_X3.Value;
                GlobalTool.SysIni.ToolCInDownCameraCenterPostition.Z3 = (double)nud_ToolC_InDownCameraCenter_Z3.Value;
                if (GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition == null) GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition = new PointType();
                GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 = (double)nud_UnLoadCamera_InDownCameraCenter_X1.Value;
                GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 = (double)nud_UnLoadCamera_InDownCameraCenter_X2.Value;
                GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 = (double)nud_UnLoadCamera_InDownCameraCenter_X3.Value;

                if (GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition == null) GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition = new PointType();
                GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 = (double)nud_UnLoadCameraViewLeftStationCircle_X1.Value;
                GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 = (double)nud_UnLoadCameraViewLeftStationCircle_X2.Value;
                GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 = (double)nud_UnLoadCameraViewLeftStationCircle_X3.Value;

                if (GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition == null) GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition = new PointType();
                GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1 = (double)nud_UnLoadCameraViewRightStationCircle_X1.Value;
                GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2 = (double)nud_UnLoadCameraViewRightStationCircle_X2.Value;
                GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3 = (double)nud_UnLoadCameraViewRightStationCircle_X3.Value;


                try
                {
                    switch (GlobalTool.SysIni.UpCameraPostion)
                    {
                        case eUpCameraPostion.下料轴:
                            {
                                GlobalTool.SysIni.UpCameraViewThimble.Z3 = (double)nud_UnLoadCameraViewThimbleZ3.Value;
                                GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z3 = (double)nud_UnLoadCamera_InDownCameraCenter_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.Z3 = (double)nud_MidDownCamera_InDownCameraCenter_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z3 = (double)nud_UnLoadCameraViewRightStationCircle_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z3 = (double)nud_UnLoadCameraViewLeftStationCircle_Z3.Value;
                                break;
                            }
                        case eUpCameraPostion.上料轴:
                            {
                                GlobalTool.SysIni.UpCameraViewThimble.Z1 = (double)nud_UnLoadCameraViewThimbleZ3.Value;
                                GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z1 = (double)nud_UnLoadCamera_InDownCameraCenter_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.Z1 = (double)nud_MidDownCamera_InDownCameraCenter_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z1 = (double)nud_UnLoadCameraViewRightStationCircle_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z1 = (double)nud_UnLoadCameraViewLeftStationCircle_Z3.Value;
                                break;
                            }
                        case eUpCameraPostion.中间轴:
                            {
                                GlobalTool.SysIni.UpCameraViewThimble.Z2 = (double)nud_UnLoadCameraViewThimbleZ3.Value;
                                GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.Z2 = (double)nud_UnLoadCamera_InDownCameraCenter_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.Z2 = (double)nud_MidDownCamera_InDownCameraCenter_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.Z2 = (double)nud_UnLoadCameraViewRightStationCircle_Z3.Value;
                                GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.Z2 = (double)nud_UnLoadCameraViewLeftStationCircle_Z3.Value;
                                break;
                            }
                    }
                }
                catch
                { }


                GlobalTool.SysIni.VaccuumWaitTime = (double)nud_Vaccuum_WaitTime.Value;
                GlobalTool.SysIni.AirTime = (double)nud_Air_Time.Value;
                GlobalTool.SysIni.CylineAlarmTime = (double)nud_Cyline_AlarmTime.Value;
                GlobalTool.SysIni.CleanCylinderVacTime = (int)nud_CleanCylinderVacTime.Value;
                GlobalTool.SysIni.CleanCylinderCount = (int)numericUpDown65.Value;
                //   GlobalTool.SysIni.ToolAOffsetYDownCamera = (double)nud_ToolAoffSetYDownCamera.Value;
                GlobalTool.SysIni.ToolAPickPartXPos = (double)nud_ToolAPick_Pos.Value;

                GlobalTool.SysIni.CameraRoationX = (double)numericUpDown1.Value;
                GlobalTool.SysIni.CameraRoationY = (double)numericUpDown2.Value;

                GlobalTool.SysIni.StationAirTime = (double)nud_StationAirTime.Value;
                GlobalTool.SysIni.StationVaccuumWaitTime = (double)nud_StationVacWaitTime.Value;

                GlobalTool.SysIni.PinAContactSensor1ByPass = false;
                GlobalTool.SysIni.PinAContactSensor2ByPass = false;
                GlobalTool.SysIni.PinAContactSensor3ByPass = false;

                GlobalTool.SysIni.PinBContactSensor1ByPass = false;
                GlobalTool.SysIni.PinBContactSensor2ByPass = false;
                GlobalTool.SysIni.PinBContactSensor3ByPass = false;
                GlobalTool.SysIni.AvoidSpeedRate = (double)this.nud_SpeedRate.Value;
                GlobalTool.SysIni.ZAvoidSpeedRate = (double)nud_ZSpeedRate.Value;

                GlobalTool.SysIni.RightYOffset = (double)numericUpDown19.Value;
                GlobalTool.SysIni.LeftYOffset = (double)numericUpDown20.Value;

                GlobalTool.SysIni.PinPreHight = (double)numericUpDown15.Value;
                GlobalTool.SysIni.PinPreSpeed = (double)numericUpDown16.Value;
                GlobalTool.SysIni.PinPreStartSpeed = (double)numericUpDown10.Value;



                GlobalTool.SysIni.ToolAPickOffset = (double)nud_ToolAPickOffset.Value;
                GlobalTool.SysIni.ToolBPickOffset = (double)nud_ToolBPickOffset.Value;
                GlobalTool.SysIni.ToolCPickOffset = (double)nud_ToolCPickOffset.Value;

                GlobalTool.SysIni.ToolAPlaceOffset = (double)this.nud_ToolAPlaceOffset.Value;
                GlobalTool.SysIni.ToolBPlaceOffset = (double)this.nud_ToolBPlaceOffset.Value;
                GlobalTool.SysIni.ToolCPlaceOffset = (double)this.nud_ToolCPlaceOffset.Value;

                GlobalTool.SysIni.LeftPressHight = (double)numericUpDown18.Value;
                GlobalTool.SysIni.RightPressHight = (double)numericUpDown17.Value;

                GlobalTool.SysIni.IsToolAVauumByPass = checkBox7.Checked;
                GlobalTool.SysIni.IsToolBVauumByPass = checkBox8.Checked;
                GlobalTool.SysIni.IsToolCVauumByPass = checkBox9.Checked;
                GlobalTool.SysIni.IsRightAVauumByPass = checkBox10.Checked;
                GlobalTool.SysIni.IsRightBVauumByPass = checkBox11.Checked;
                GlobalTool.SysIni.IsLeftAVauumByPass = checkBox12.Checked;
                GlobalTool.SysIni.IsLeftBVauumByPass = checkBox13.Checked;
                GlobalTool.SysIni.IsSrcapCylenderByPass = checkBox14.Checked;

                GlobalTool.SysIni.IsMidAxisREnable = checkBox26.Checked;
                GlobalTool.SysIni.IsCollimateAxisYEnable = checkBox45.Checked;
                GlobalTool.SysIni.IsDivergeRAxisEnable = checkBox46.Checked;
                GlobalTool.SysIni.IsDivergeLAxisEnable = cbx_EnableDivergence_L_RotateAxis.Checked;

                GlobalTool.SysIni.EnableCarrierInhal = checkBox_EnableCarrierInhal.Checked;

                #region FixPos
                #region 上料参数
                GlobalTool.SysIni.ToolAPickHight = Convert.ToDouble(txtToolAPickPartHight.Text);
                GlobalTool.SysIni.PickOffSetX = Convert.ToDouble(txtToolAPickXOffset.Text);
                GlobalTool.SysIni.PickOffSetY = Convert.ToDouble(txtToolAPickYOffset.Text);
                GlobalTool.SysIni.ToolASlowUpDis = Convert.ToDouble(txtToolAUpDis.Text);
                GlobalTool.SysIni.ToolASlowUpStartSpeed = Convert.ToDouble(txtToolAUpStartSpeed.Text);
                GlobalTool.SysIni.ToolASlowUpSpeed = Convert.ToDouble(txtToolAUpFullSpeed.Text);

                #endregion

                #region 下料参数

                #endregion

                #region 右旋转平台



                GlobalTool.SysIni.ToolAPlaceHight = Convert.ToDouble(txtRightToolAPlaceHight.Text);
                GlobalTool.SysIni.ToolBPickHight = Convert.ToDouble(txtRightToolBPickHight.Text);

                GlobalTool.SysIni.ChipAFrontLoadXPos = Convert.ToDouble(txtRightStationFrontLoadPartXPos.Text);
                GlobalTool.SysIni.ChipAFrontLoadYPos = Convert.ToDouble(txtRightStationFrontLoadPartYPos.Text);
                GlobalTool.SysIni.ChipAFrontLoadθPos = Convert.ToDouble(txtRightStationFrontLoadPartθPos.Text);
                GlobalTool.SysIni.ChipARearLoadXPos = Convert.ToDouble(this.txtRightStationRearLoadPartXPos.Text);
                GlobalTool.SysIni.ChipARearLoadYPos = Convert.ToDouble(txtRightStationRearLoadPartYPos.Text);
                GlobalTool.SysIni.ChipARearLoadθPos = Convert.ToDouble(txtRightStationRearLoadPartθPos.Text);

                GlobalTool.SysIni.ChipAFrontViewXPos = Convert.ToDouble(txtRightStationFrontViewOCRPartXPos.Text);
                GlobalTool.SysIni.ChipAFrontViewYPos = Convert.ToDouble(txtRightStationFrontViewOCRPartYPos.Text);
                GlobalTool.SysIni.ChipAFrontViewθPos = Convert.ToDouble(txtRightStationFrontViewOCRPartθPos.Text);

                #endregion

                #region 左旋转平台

                GlobalTool.SysIni.ToolBPlaceHight = Convert.ToDouble(txtLeftToolBPlaceHight.Text);
                GlobalTool.SysIni.ToolCPickHight = Convert.ToDouble(txtLeftToolCPickHight.Text);
                GlobalTool.SysIni.ChipBFrontLoadXPos = Convert.ToDouble(txtLeftStationFrontLoadPartXPos.Text);
                GlobalTool.SysIni.ChipBFrontLoadYPos = Convert.ToDouble(txtLeftStationFrontLoadPartYPos.Text);
                GlobalTool.SysIni.ChipBFrontLoadθPos = Convert.ToDouble(txtLeftStationFrontLoadPartθPos.Text);
                GlobalTool.SysIni.ChipBRearLoadXPos = Convert.ToDouble(txtLeftStationRearLoadPartXPos.Text);
                GlobalTool.SysIni.ChipBRearLoadYPos = Convert.ToDouble(txtLeftStationRearLoadPartYPos.Text);
                GlobalTool.SysIni.ChipBRearLoadθPos = Convert.ToDouble(txtLeftStationRearLoadPartθPos.Text);
                GlobalTool.SysIni.ChipBFrontViewXPos = Convert.ToDouble(txtLeftStationFrontViewPartXPos.Text);
                GlobalTool.SysIni.ChipBFrontViewYPos = Convert.ToDouble(txtLeftStationFrontViewPartYPos.Text);
                GlobalTool.SysIni.ChipBFrontViewθPos = Convert.ToDouble(txtLeftStationFrontViewPartθPos.Text);

                #endregion
                #endregion


                #region LightConfig
                GlobalTool.SysIni.UpCameraViweThimbleUpSpotLightValue = (int)nud_UpCameraViweThimbleUpSpotLightValue.Value;

                GlobalTool.SysIni.UpCameraViweMarkDownRingLightValue = (int)nud_UpCameraViewMarkDownRingLightValue.Value;
                GlobalTool.SysIni.UpCameraViweMarkDownSpotLightValue = (int)nud_UpCameraViewMarkDownSpotLightValue.Value;
                GlobalTool.SysIni.UpCameraViweMarkUpSpotLightValue = (int)nud_UpCameraViewMarkUpSpotLightValue.Value;

                GlobalTool.SysIni.DownCameraViweMarkDownRingLightValue = (int)nud_DownCameraViewMarkDownRingLightValue.Value;
                GlobalTool.SysIni.DownCameraViweMarkDownSpotLightValue = (int)nud_DownCameraViewMarkDownSpotLightValue.Value;
                GlobalTool.SysIni.DownCameraViweMarkUpSpotLightValue = (int)nud_DownCameraViewMarkUpSpotLightValue.Value;



                GlobalTool.SysIni.UpCameraViweRightCricleUpSpotLightValue = (int)nud_UpCameraViewRightUpSpotLightValue.Value;
                GlobalTool.SysIni.UpCameraViweLeftCricleUpSpotLightValue = (int)nud_UpCameraViewLeftUpSpotLightValue.Value;


                GlobalTool.SysIni.RightFrontCameraViweCricleUpRightLightValue = (int)nud_RightFrontCameraRingLightValue.Value;
                GlobalTool.SysIni.RightFrontCameraViweCricleUpSpotLightValue = (int)nud_RightFrontCameraSpotLightValue.Value;
                GlobalTool.SysIni.LeftFrontCameraViweCricleUpSpotLightValue = (int)nud_LeftFrontCameraSpotLightValue.Value;

                #endregion



                GlobalTool.SysIni.RightFrontCameraViewZPos = (double)nud_RightFrontViewZ.Value;
                GlobalTool.SysIni.LeftFrontCameraViewZPos = (double)nud_LeftFrontViewZ.Value;

                GlobalTool.SysIni.UpCameraViewThrimbleExpTime = (int)nud_UpCameraViewThrimbleExpTime.Value;
                GlobalTool.SysIni.UpCameraViewMarkExpTime = (int)nud_UpCameraViewMarkExpTime.Value;
                GlobalTool.SysIni.UpCameraViewLeftExpTime = (int)nud_UpCameraViewLeftCricleExpTime.Value;
                GlobalTool.SysIni.UpCameraViewRightExpTime = (int)nud_UpCameraViewRightCricleExpTime.Value;
                GlobalTool.SysIni.DowmCameraViewMarkExpTime = (int)nud_DownCameraViewMarkExpTime.Value;

                GlobalTool.SysIni.RightFrontViewCricleExpTime = (int)nud_RightFrontViewCricleExpTime.Value;
                GlobalTool.SysIni.LeftFrontViewCricleExpTime = (int)nud_LeftFrontViewCricleExpTime.Value;

                GlobalTool.SysIni.AutoCleanEnableL = false;
                GlobalTool.SysIni.AutoCleanEnableR = false;

                GlobalTool.SysIni.DownCameraViewNozzleExp = (int)nud_DownCameraViewNozzleExp.Value;
                GlobalTool.SysIni.DownCameraViewNozzleRingLightValue = (int)nud_DownCameraViewNozzleRingLightValue.Value;
                GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue = (int)nud_DownCameraViewNozzleSpotLightValue.Value; // (int)nud_LeftFrontCameraSpotLightValue.Value;

                GlobalTool.SysIni.AlarmCount = (int)nud_AlarmCount.Value;
                GlobalTool.SysIni.RFrontCamAlarmCount = (int)numericUpDown60.Value;
                GlobalTool.SysIni.LFrontCamAlarmCount = (int)numericUpDown62.Value;
                GlobalTool.SysIni.LocationAngleAlarmCount = (int)numericUpDown66.Value;

                GlobalTool.SysIni.DownCameraAlarmCount = (int)nud_DownCameraAlarmCount.Value;
                GlobalTool.SysIni.BlueAlarmCount = (int)nud_BlueAlarmCount.Value;
                GlobalTool.SysIni.IsDownCameraByPass = checkBox15.Checked;
                GlobalTool.SysIni.IsMidDownCameraByPass = checkBox47.Checked;
                GlobalTool.SysIni.IsTestPlanEditEnable = checkBox49.Checked;
                GlobalTool.SysIni.IsNozzleTouchEnable = checkBox55.Checked;
                GlobalTool.SysIni.IsCheckUnloadNozzleStatus = checkBox50.Checked;
                GlobalTool.SysIni.IsRearCamCheckChipExist = checkBox52.Checked;
                GlobalTool.SysIni.IsInsatallRight = checkBox51.Checked;

                GlobalTool.SysIni.IsUseBlueVacCheck = checkBox17.Checked;
                GlobalTool.SysIni.IsRightStationDoubleVisionConfrim = checkBox18.Checked;
                GlobalTool.SysIni.EnableDoor = checkBox_Door.Checked;
                GlobalTool.SysIni.EnableOpenShortAlarm = cbx_EnableOpenShortAlarm.Checked;
                GlobalTool.SysIni.EnableLoopLoadUnload  = checkBox_LoopLoadUnload.Checked;

                GlobalTool.SysIni.ThimbleActionByCyLine = false;
                GlobalTool.SysIni.IsPdCylineUsed = checkBox20.Checked;
                GlobalTool.SysIni.RecordDataJudgInformation = false;
                // GlobalTool.SysIni.IsShunting_Mode = checkBox27.Checked;
                GlobalTool.SysIni.TOModeEnable = checkBox28.Checked;
                GlobalTool.SysIni.AutoCleanPinModeEnable = false;
                GlobalTool.SysIni.IsInstallGelPak = checkBox30.Checked;
                GlobalTool.SysIni.IsLeftStationDoubleVisionConfrim = checkBox19.Checked;
                GlobalTool.SysIni.RightPinWaitTime = (int)nud_RightPinWaiteTime.Value;
                GlobalTool.SysIni.LeftPinWaitTime = (int)nud_LeftPinWaiteTime.Value;

                GlobalTool.SysIni.BlueCameraViewExp = (int)nud_BlueCameraViewExp.Value;
                GlobalTool.SysIni.BlueCameraViewSpotLightValue = (int)nud_BlueCameraViewSpotLightView.Value;
                GlobalTool.SysIni.BlueCameraViewZ = (double)nud_BlueCameraViewZ.Value;


                GlobalTool.SysIni.BlueTapLoadX = Convert.ToDouble(txtLoadBuleTapX.Text);
                GlobalTool.SysIni.BlueTapLoadY = Convert.ToDouble(txtLoadBuleTapY.Text);
                GlobalTool.SysIni.BlueTapLoadInitR = Convert.ToDouble(textBox_LoadInitR.Text);
                GlobalTool.SysIni.BlueTapLoadRotateR = Convert.ToDouble(textBox_LoadRotateR.Text);

                GlobalTool.SysIni.BlueTapUnLoadX = Convert.ToDouble(txtUnLoadBuleTapX.Text);    
                GlobalTool.SysIni.XSwitchLowSpeedDisPos = Convert.ToDouble(textBox47.Text);
                GlobalTool.SysIni.XLowSpeedRation = Convert.ToDouble(textBox50.Text);
                GlobalTool.SysIni.ZSwitchLowSpeedDisPos = Convert.ToDouble(textBox48.Text);
                GlobalTool.SysIni.ZLowSpeedRation = Convert.ToDouble(textBox49.Text);

                try
                {
                    GlobalTool.SysIni.LoadCameraAnlgeSpecLower = (double)nud_LoadCamer_Lower.Value;
                    GlobalTool.SysIni.LoadCameraAnlgeSpecUpper = (double)nud_LoadCamer_Upper.Value;
                    GlobalTool.SysIni.RightCameraAnlgeSpecLower = (double)nud_RightCamer_Lower.Value;
                    GlobalTool.SysIni.RightCameraAnlgeSpecUpper = (double)nud_RightCamer_Upper.Value;
                    GlobalTool.SysIni.LeftCameraAnlgeSpecLower = (double)nud_LeftCamer_Lower.Value;
                    GlobalTool.SysIni.LeftCameraAnlgeSpecUpper = (double)nud_LeftCamer_Upper.Value;

                    GlobalTool.SysIni.DownCameraAnlgeSpecLower = (double)nud_DownCamer_Lower.Value;
                    GlobalTool.SysIni.DownCameraAnlgeSpecUpper = (double)nud_DownCamer_Upper.Value;
                }
                catch
                { }
                try
                {
                    GlobalTool.SysIni.IsEnableWatch = checkBox16.Checked;
                    GlobalTool.SysIni.RightAPrecentLower = (double)numericUpDown6.Value;
                    GlobalTool.SysIni.LeftAPrecentLower = (double)numericUpDown8.Value;

                    GlobalTool.SysIni.RankAPrecentLower = (double)nud_RankA.Value;
                    GlobalTool.SysIni.RankBPrecentLower = (double)nud_RankB.Value;
                    GlobalTool.SysIni.RankCPrecentLower = (double)nud_RankC.Value;
                    GlobalTool.SysIni.RankDPrecentLower = (double)nud_RankD.Value;
                    GlobalTool.SysIni.RankEPrecentLower = (double)nud_RankE.Value;
                    GlobalTool.SysIni.RankFPrecentLower = (double)nud_RankF.Value;
                    GlobalTool.SysIni.RankGPrecentLower = (double)nud_RankG.Value;
                    GlobalTool.SysIni.RankHPrecentLower = (double)nud_RankH.Value;
                    GlobalTool.SysIni.RankIPrecentLower = (double)nud_RankI.Value;
                    GlobalTool.SysIni.RankJPrecentLower = (double)nud_RankJ.Value;
                    GlobalTool.SysIni.RankKPrecentLower = (double)nud_RankK.Value;
                    GlobalTool.SysIni.RankLPrecentLower = (double)nud_RankL.Value;
                    GlobalTool.SysIni.RankMPrecentLower = (double)nud_RankM.Value;
                    GlobalTool.SysIni.RankNPrecentLower = (double)nud_RankN.Value;
                    GlobalTool.SysIni.RankOPrecentLower = (double)nud_RankO.Value;
                    GlobalTool.SysIni.RankPPrecentLower = (double)nud_RankP.Value;
                    GlobalTool.SysIni.RankQPrecentLower = (double)nud_RankQ.Value;
                    GlobalTool.SysIni.NGPrecentUpper = (double)nud_RankNG.Value;


                    GlobalTool.SysIni.IsEnableRankA = ckRankA.Checked;
                    GlobalTool.SysIni.IsEnableRankB = ckRankB.Checked;
                    GlobalTool.SysIni.IsEnableRankC = ckRankC.Checked;
                    GlobalTool.SysIni.IsEnableRankD = ckRankD.Checked;
                    GlobalTool.SysIni.IsEnableRankE = ckRankE.Checked;
                    GlobalTool.SysIni.IsEnableRankF = ckRankF.Checked;
                    GlobalTool.SysIni.IsEnableRankG = ckRankG.Checked;
                    GlobalTool.SysIni.IsEnableRankH = ckRankH.Checked;
                    GlobalTool.SysIni.IsEnableRankI = ckRankI.Checked;
                    GlobalTool.SysIni.IsEnableRankJ = ckRankJ.Checked;
                    GlobalTool.SysIni.IsEnableRankK = ckRankK.Checked;
                    GlobalTool.SysIni.IsEnableRankL = ckRankL.Checked;
                    GlobalTool.SysIni.IsEnableRankM = ckRankM.Checked;
                    GlobalTool.SysIni.IsEnableRankN = ckRankN.Checked;
                    GlobalTool.SysIni.IsEnableRankO = ckRankO.Checked;
                    GlobalTool.SysIni.IsEnableRankP = ckRankP.Checked;
                    GlobalTool.SysIni.IsEnableRankQ = ckRankQ.Checked;
                    GlobalTool.SysIni.IsEnableNG = ckRankNG.Checked;

                    GlobalTool.SysIni.OCRSamples = (int)numericUpDown35.Value;
                    GlobalTool.SysIni.SampleNGCount = (int)numericUpDown36.Value;
                    GlobalTool.SysIni.IsSameSampleAlrm = checkBox42.Checked;
                    GlobalTool.SysIni.IsWatchOCR = checkBox41.Checked;


                    GlobalTool.SysIni.OCRSameSampleCoutiunsCount = (int)numericUpDown12.Value;
                    GlobalTool.SysIni.ContiunsNGCount = (int)numericUpDown13.Value;
                    GlobalTool.SysIni.IsJudgContiunsNGCount = checkBox24.Checked;

                    GlobalTool.SysIni.IsJudgSigleStationContiunsNGCount = checkBox44.Checked;
                    GlobalTool.SysIni.SigleStationContiunsNGCount = (int)numericUpDown11.Value;
                }
                catch
                { }    
                try
                {
                    GlobalTool.SysIni.Tool1SettingCount = (int)nud_ToolACount.Value;
                    GlobalTool.SysIni.BluePinSettingCount = (int)nud_BluePinCount.Value;
                    GlobalTool.SysIni.Tool2SettingCount = (int)nud_ToolBCount.Value;
                    GlobalTool.SysIni.Tool3SettingCount = (int)nud_ToolCCount.Value;
                    GlobalTool.SysIni.PinASettingCount = (int)nud_PinACount.Value;
                    GlobalTool.SysIni.PinBSettingCount = (int)nud_PinBCount.Value;
                    GlobalTool.SysIni.RightRotationSettingCount = (int)nud_RRCount.Value;
                    GlobalTool.SysIni.LeftRotationSettingCount = (int)nud_LRCount.Value;
                    GlobalTool.SysIni.StageUseCount = (int)nud_StageSettingCount.Value;

                    GlobalTool.SysIni.LoadScrewUseCount = (int)nud_LoadScrewSettingCount.Value;
                    GlobalTool.SysIni.UnLoadScrewUseCount= (int)nud_UnLoadScrewSettingCount.Value  ;



                    GlobalTool.SysIni.Tool1SettingInterVal = (double)nud_ToolAInterVal.Value;
                    GlobalTool.SysIni.BluePinSettingInterVal = (double)nud_BluePinInterVal.Value;
                    GlobalTool.SysIni.Tool2SettingInterVal = (double)nud_ToolBInterVal.Value;
                    GlobalTool.SysIni.Tool3SettingInterVal = (double)nud_ToolCInterVal.Value;
                    GlobalTool.SysIni.PinASettingInterVal = (double)nud_PinAInterVal.Value;
                    GlobalTool.SysIni.PinBSettingInterVal = (double)nud_PinBInterVal.Value;
                    GlobalTool.SysIni.RightRotationSettingInterVal = (double)nud_RRInterVal.Value;
                    GlobalTool.SysIni.LeftRotationSettingInterVal = (double)nud_LRInterVal.Value;
                    GlobalTool.SysIni.StageUseInterVal = (double)nud_StageSettingInterVal.Value;

                    GlobalTool.SysIni.LoadScrewUseInterVal = (double)nud_LoadScrewSettingInterVal.Value;
                    GlobalTool.SysIni.UnLoadScrewUseInterVal = (double)nud_UnLoadScrewSettingInterVal.Value;





                    GlobalTool.SysIni.Tool1SettingUseCount = GetPanelRadioButtonValue(panel1);
                    GlobalTool.SysIni.BluePinSettingUseCount = GetPanelRadioButtonValue(panel2);
                    GlobalTool.SysIni.Tool2SettingUseCount = GetPanelRadioButtonValue(panel3);
                    GlobalTool.SysIni.Tool3SettingUseCount = GetPanelRadioButtonValue(panel4);
                    GlobalTool.SysIni.PinASettingUseCount = GetPanelRadioButtonValue(panel5);
                    GlobalTool.SysIni.PinBSettingUseCount = GetPanelRadioButtonValue(panel6);
                    GlobalTool.SysIni.RightRotationSettingUseCount = GetPanelRadioButtonValue(panel7);
                    GlobalTool.SysIni.LeftRotationSettingUseCount = GetPanelRadioButtonValue(panel8);
                    GlobalTool.SysIni.StageSettingUseCount = GetPanelRadioButtonValue(panel9);
                    GlobalTool.SysIni.LoadScrewSettingUseCount = GetPanelRadioButtonValue(panel10);
                    GlobalTool.SysIni.UnLoadScrewSettingUseCount = GetPanelRadioButtonValue(panel11);




                    GlobalTool.SysIni.IsWaiteUnLoadEvent = false;
                    //    GlobalTool.SysIni.ocrstation =radioButton2.Checked ? OCRStation.右后相机 : OCRStation.右前相机;
                }
                catch
                { }

                try
                {
                    GlobalTool.SysIni.ToolASoftLanding.Soft_Landing_Dis = (double)nud_ToolA_SoftLandingDis.Value;
                    GlobalTool.SysIni.ToolASoftLanding.Soft_LandingFullSpeed = (double)this.nud_ToolA_SoftLandingSpeed.Value;
                    GlobalTool.SysIni.ToolASoftLanding.Soft_LandingStartSpeed = (double)this.nud_ToolA_SoftLandingStart.Value;
                }
                catch
                { }
                try
                {
                    GlobalTool.SysIni.ToolBSoftLanding.Soft_Landing_Dis = (double)nud_ToolB_SoftLandingDis.Value;
                    GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingFullSpeed = (double)this.nud_ToolB_SoftLandingSpeed.Value;
                    GlobalTool.SysIni.ToolBSoftLanding.Soft_LandingStartSpeed = (double)this.nud_ToolB_SoftLandingStart.Value;
                }
                catch
                { }
                try
                {
                    GlobalTool.SysIni.ToolCSoftLanding.Soft_Landing_Dis = (double)nud_ToolC_SoftLandingDis.Value;
                    GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingFullSpeed = (double)this.nud_ToolC_SoftLandingSpeed.Value;
                    GlobalTool.SysIni.ToolCSoftLanding.Soft_LandingStartSpeed = (double)this.nud_ToolC_SoftLandingStart.Value;

                    #region 吸嘴上抬高度设置

                    GlobalTool.SysIni.NozzlePlaceHeight_A = (double)nud_NozzlePlaceHeight_A.Value;
                    GlobalTool.SysIni.NozzleWaitPickHeight_B = (double)nud_NozzleWaitPickHeight_B.Value;
                    GlobalTool.SysIni.NozzlePickHeight_B = (double)nud_NozzlePickHeight_B.Value;
                    GlobalTool.SysIni.NozzlePlaceHeight_B = (double)nud_NozzlePlaceHeight_B.Value;
                    GlobalTool.SysIni.NozzleWaitPickHeight_C = (double)nud_NozzleWaitPickHeight_C.Value;
                    GlobalTool.SysIni.NozzlePickHeight_C = (double)nud_NozzlePickHeight_C.Value;
                    GlobalTool.SysIni.NozzlePlaceHeight_C = (double)nud_NozzlePlaceHeight_C.Value;

                    #endregion
                }
                catch
                { }

                try
                {
                    GlobalTool.SysIni.WatchDiskName1 = textBox6.Text;
                    GlobalTool.SysIni.WatchDiskName2 = textBox7.Text;
                    GlobalTool.SysIni.WatchDiskName3 = textBox8.Text;
                    GlobalTool.SysIni.Disk1MinSpace = (int)numericUpDown14.Value;
                    GlobalTool.SysIni.Disk2MinSpace = (int)numericUpDown21.Value;
                    GlobalTool.SysIni.Disk3MinSpace = (int)numericUpDown22.Value;
                }
                catch
                { }

            }
            catch
            { }



            try
            {
                GlobalTool.SysIni.DataSavePath = textBox55.Text;
                GlobalTool.SysIni.TDSSavePath = textBox10.Text;
                GlobalTool.SysIni.TDSBackUpSavePath = textBox17.Text;
                GlobalTool.SysIni.LstBackFileCfg.Clear();
                GlobalTool.SysIni.LstBackFileCfg.Add(new BackFileConfig() { IsEnableBackUpFile = checkBox43.Checked, IsBackUpMDB = checkBox36.Checked, IsBackUpCSV = checkBox37.Checked, BackFilePath = textBox54.Text });
                GlobalTool.SysIni.LstBackFileCfg.Add(new BackFileConfig() { IsEnableBackUpFile = checkBox40.Checked, IsBackUpMDB = checkBox34.Checked, IsBackUpCSV = checkBox35.Checked, BackFilePath = textBox53.Text });
                GlobalTool.SysIni.LstBackFileCfg.Add(new BackFileConfig() { IsEnableBackUpFile = checkBox39.Checked, IsBackUpMDB = checkBox32.Checked, IsBackUpCSV = checkBox33.Checked, BackFilePath = textBox52.Text });
                GlobalTool.SysIni.LstBackFileCfg.Add(new BackFileConfig() { IsEnableBackUpFile = checkBox38.Checked, IsBackUpMDB = checkBox27.Checked, IsBackUpCSV = checkBox31.Checked, BackFilePath = textBox51.Text });
            }
            catch
            { }

            try
            {
                GlobalTool.SysIni.UpCameraViewMidMarkUpSpotLightValue = (int)nud_UpCameraViewMidMarkUpSpotLightValue.Value;
                GlobalTool.SysIni.UpCameraViewMarkMidDownSpotLightValue = (int)nud_UpCameraViewMarkMidDownSpotLightValue.Value;
                GlobalTool.SysIni.UpCameraViewMarkMidDownRingLightValue = (int)nud_UpCameraViewMarkMidDownRingLightValue.Value;
                GlobalTool.SysIni.UpCameraViewMidMarkExpTime = (int)nud_UpCameraViewMidMarkExpTime.Value;

                GlobalTool.SysIni.MidDownCameraMarkDownRingLightValue = (int)nud_MidDownCameraViewMarkDownRingLightValue.Value;
                GlobalTool.SysIni.MidDownCameraMarkDownSpotLightValue = (int)nud_MidDownCameraViewMarkDownSpotLightValue.Value;
                GlobalTool.SysIni.MidDownCameraMarkUpSpotLightValue = (int)nud_MidDownCameraViewMarkUpSpotLightValue.Value;
                GlobalTool.SysIni.MidDownCameraMarkExpTime = (int)nud_MidDownCameraViewMarkExpTime.Value;

                if (GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition == null) GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition = new PointType();
                GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.X1 = (double)nud_MidDownCamera_InDownCameraCenter_X1.Value;
                GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.X2 = (double)nud_MidDownCamera_InDownCameraCenter_X2.Value;
                GlobalTool.SysIni.UnLoadCameraInMidDownCameraCenterPosition.X3 = (double)nud_MidDownCamera_InDownCameraCenter_X3.Value;

                GlobalTool.SysIni.DivergeRAvoidCouplingX_L = Convert.ToDouble(txtDivergeRAvoidCouplingX_L.Text);
                GlobalTool.SysIni.DivergeRAvoidCouplingX_R = Convert.ToDouble(txtDivergeRAvoidCouplingX_R.Text);
                GlobalTool.SysIni.DivergeLAvoidCouplingX_L = Convert.ToDouble(txtDivergeLAvoidCouplingX_L.Text);
                GlobalTool.SysIni.DivergeLAvoidCouplingX_R = Convert.ToDouble(txtDivergeLAvoidCouplingX_R.Text);
            }
            catch (Exception e)
            {
            }
        }


        private bool GetPanelRadioButtonValue(Panel obj)
        {
            foreach (var Item in obj.Controls)
            {
                if (Item is RadioButton)
                {
                    RadioButton tmp = (RadioButton)Item;
                    if (tmp.Checked)
                    {
                        if (tmp.Text == "1")
                            return true;
                        else
                            return false;
                    }
                }
            }
            return false;
        }

        private void SetPanelRadioButtonValue(Panel obj, bool Status)
        {
            foreach (var Item in obj.Controls)
            {
                if (Item is RadioButton)
                {
                    RadioButton tmp = (RadioButton)Item;
                    if (tmp.Text == "1")
                    {
                        tmp.Checked = Status ? true : false;
                    }
                    if (tmp.Text == "2")
                    {
                        tmp.Checked = Status ? false : true;
                    }
                }
            }
        }
        private void button20_Click(object sender, EventArgs e)
        {
            机台轴等待位置配置 frm = new 机台轴等待位置配置(GlobalTool.SysIni);
            frm.ShowDialog();
        }







        private void button13_Click(object sender, EventArgs e)
        {
            手动操作.Instance.Show();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            double Pos = 0;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.上料轴:
                    {
                        Pos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (GlobalTool.SysIni.UpCameraViewThimble.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);
                        break;
                    }
                case eUpCameraPostion.下料轴:
                    {
                        Pos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (GlobalTool.SysIni.UpCameraViewThimble.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        Pos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (GlobalTool.SysIni.UpCameraViewThimble.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                        break;
                    }
            }

            nud_ToolAPick_Pos.Value = (decimal)Pos;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), GlobalTool.SysIni.ToolAPickPartXPos);
        }




        private void GoToTargetPos(AxisNameType axisname, NumericUpDown nud)
        {

            DialogResult tmp = MyMessageBox.Show("确认机台是否处于安全", "警示", MessageBoxButtons.OKCancel);
            if (tmp == DialogResult.OK)
            {
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), GlobalTool.SysIni.CarryZ1SafePostition, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), GlobalTool.SysIni.CarryZ2SafePostition, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), GlobalTool.SysIni.CarryZ3SafePostition, 1, true);
                GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(axisname), Convert.ToDouble(nud.Value));
            }
        }
        private void GetTargetPos(AxisNameType axisname, NumericUpDown nud, string ParamertName = null, NumericUpDown Currentnud = null)
        {
            double Pos = 0;

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(axisname), ref Pos);
            double DiffPos = 0.5;
            if (axisname == AxisNameType.Tool_A_Z || axisname == AxisNameType.Tool_B_Z || axisname == AxisNameType.Tool_C_Z)
                DiffPos = GlobalTool.SysIni.SavePosDifference;
            if (Currentnud != null)
            {
                if (Math.Abs((double)nud.Value - (double)Currentnud.Value) > GlobalTool.SysIni.SavePosDifference)
                {
                    string msg = string.Format("{0} 当前位置与之前设定位置偏差过大确认是否需要更新？", new object[] { ParamertName });
                    string msgEn = string.Format("{0} Confirm if the current position deviates significantly from the previously set position and needs to be updated ？", new object[] { ParamertName });
                    if (MessageBox.Show(msgEn, "Tip", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    {
                        return;
                    }
                }
            }
            nud.Value = (decimal)Pos;
        }

        private void RefreshPos()
        {
            double Pos = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X1), ref Pos);
            numericUpDown25.Value = (decimal)Pos;
            numericUpDown29.Value = (decimal)Pos;
            numericUpDown34.Value = (decimal)Pos;
            numericUpDown42.Value = (decimal)Pos;
            numericUpDown43.Value = (decimal)Pos;
            numericUpDown49.Value = (decimal)Pos;
            numericUpDown53.Value = (decimal)Pos;
            numericUpDown58.Value = (decimal)Pos;

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X2), ref Pos);
            numericUpDown26.Value = (decimal)Pos;
            numericUpDown30.Value = (decimal)Pos;
            numericUpDown37.Value = (decimal)Pos;
            numericUpDown41.Value = (decimal)Pos;
            numericUpDown46.Value = (decimal)Pos;
            numericUpDown48.Value = (decimal)Pos;
            numericUpDown52.Value = (decimal)Pos;
            numericUpDown59.Value = (decimal)Pos;

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Carry_X3), ref Pos);
            numericUpDown23.Value = (decimal)Pos;
            numericUpDown27.Value = (decimal)Pos;
            numericUpDown33.Value = (decimal)Pos;
            numericUpDown40.Value = (decimal)Pos;
            numericUpDown45.Value = (decimal)Pos;
            numericUpDown51.Value = (decimal)Pos;
            numericUpDown50.Value = (decimal)Pos;
            numericUpDown56.Value = (decimal)Pos;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos);
            numericUpDown44.Value = (decimal)Pos;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos);
            numericUpDown47.Value = (decimal)Pos;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos);
            numericUpDown54.Value = (decimal)Pos;
            AxisNameType tmpZ = AxisNameType.Tool_A_Z;
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        tmpZ = AxisNameType.Tool_C_Z;
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        tmpZ = AxisNameType.Tool_B_Z;
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        tmpZ = AxisNameType.Tool_A_Z;

                        break;
                    }
            }
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(tmpZ), ref Pos);
            numericUpDown24.Value = (decimal)Pos;
            numericUpDown28.Value = (decimal)Pos;
            numericUpDown32.Value = (decimal)Pos;
            numericUpDown39.Value = (decimal)Pos;
            numericUpDown57.Value = (decimal)Pos;

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref Pos);
            textBox37.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos);
            textBox36.Text = Pos.ToString("0.0000");

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_X1), ref Pos);
            textBox33.Text = Pos.ToString("0.0000");

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_Y1), ref Pos);
            textBox34.Text = Pos.ToString("0.0000");
            textBox4.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_A_θ1), ref Pos);
            textBox35.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref Pos);
            textBox32.Text = Pos.ToString("0.0000");
            textBox43.Text = Pos.ToString("0.0000");
            textBox60.Text = Pos.ToString("0.0000");
            textBox2.Text = Pos.ToString("0.0000");


            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), ref Pos);
            textBox30.Text = Pos.ToString("0.0000");

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref Pos);
            textBox16.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref Pos);
            textBox15.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_X1), ref Pos);
            textBox12.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_Y1), ref Pos);
            textBox13.Text = Pos.ToString("0.0000");
            textBox3.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Chip_B_θ1), ref Pos);
            textBox14.Text = Pos.ToString("0.0000");
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref Pos);
            textBox11.Text = Pos.ToString("0.0000");
            textBox45.Text = Pos.ToString("0.0000");
            textBox57.Text = Pos.ToString("0.0000");
            textBox9.Text = Pos.ToString("0.0000");

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), ref Pos);
            textBox1.Text = Pos.ToString("0.0000");

            if (GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_Y), ref Pos);
                textBox56.Text = Pos.ToString("0.0000");
                textBox5.Text = Pos.ToString("0.0000");

                GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_Y), ref Pos);
                textBox18.Text = Pos.ToString("0.0000");
                textBox58.Text = Pos.ToString("0.0000");
            }

            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_X), ref Pos);
            nd_UpCamCalibLoad_LoadCurX.Value = (decimal)Pos;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Load_Y), ref Pos);
            nd_UpCamCalibLoad_LoadCurY.Value = (decimal)Pos;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.BlueTape_θ), ref Pos);
            nd_UpCamCalibLoad_LoadCurR.Value = (decimal)Pos;
        }

        private void button94_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_UnLoadCameraViewThimbleX1, /*"上相机看顶针X1位置"*/"UpCamera View TopPin X1 pos", numericUpDown25);
        }

        private void button93_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_UnLoadCameraViewThimbleX2, /*"上相机看顶针X2位置"*/"UpCamera View TopPin X2 pos", numericUpDown26);
        }


        private void button92_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_UnLoadCameraViewThimbleX3, /*"上相机看顶针X3位置"*/"UpCamera View TopPin X3 pos", numericUpDown23);
        }


        private void button91_Click(object sender, EventArgs e)
        {
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_C_Z, nud_UnLoadCameraViewThimbleZ3, /*"上相机看顶针Z位置"*/"UpCamera View TopPin Z pos", numericUpDown24);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GetTargetPos(AxisNameType.Tool_B_Z, nud_UnLoadCameraViewThimbleZ3, /*"上相机看顶针Z位置"*/"UpCamera View TopPin Z pos", numericUpDown24);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_A_Z, nud_UnLoadCameraViewThimbleZ3, /*"上相机看顶针Z位置"*/"UpCamera View TopPin Z pos", numericUpDown24);
                        break;
                    }
            }
        }



        private void button82_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_UnLoadCamera_InDownCameraCenter_X1, /*"到下相机中心X1位置"*/"To DownCamera center X1 pos", numericUpDown29);
        }



        private void button81_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_UnLoadCamera_InDownCameraCenter_X2, /*"到下相机中心X2位置"*/"To DownCamera center X2 pos", numericUpDown30);
        }



        private void button80_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_UnLoadCamera_InDownCameraCenter_X3, /*"到下相机中心X3位置"*/"To DownCamera center X3 pos", numericUpDown27);
        }



        private void button79_Click(object sender, EventArgs e)
        {
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_C_Z, nud_UnLoadCamera_InDownCameraCenter_Z3, /*"到下相机中心Z位置"*/"To DownCamera center Z pos", numericUpDown28);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GetTargetPos(AxisNameType.Tool_B_Z, nud_UnLoadCamera_InDownCameraCenter_Z3, /*"到下相机中心Z位置"*/"To DownCamera center Z pos", numericUpDown28);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_A_Z, nud_UnLoadCamera_InDownCameraCenter_Z3, /*"到下相机中心Z位置"*/"To DownCamera center Z pos", numericUpDown28);
                        break;
                    }
            }
        }



        private void button67_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, nud_ToolA_InDownCameraCenter_Z1, /*"到下相机中心Z1位置"*/"To DownCamera center Z1 pos", numericUpDown44);
        }

        private void button69_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_ToolA_InDownCameraCenter_X2, /*"到下相机中心Z2位置"*/"To DownCamera center Z2 pos", numericUpDown46);
        }

        private void button68_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_ToolA_InDownCameraCenter_X3, /*"到下相机中心Z3位置"*/"To DownCamera center Z3 pos", numericUpDown45);
        }

        private void button70_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_ToolA_InDownCameraCenter_X1, /*"到下相机中心X1位置"*/"To DownCamera center X1 pos", numericUpDown43);
        }



        private void button71_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, nud_ToolB_InDownCameraCenter_Z2, /*"到下相机中心Z2位置"*/"To DownCamera center Z2 pos", numericUpDown47);
        }

        private void button73_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_ToolB_InDownCameraCenter_X2, /*"到下相机中心X2位置"*/"To DownCamera center X2 pos", numericUpDown48);
        }

        private void button72_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_ToolB_InDownCameraCenter_X3, /*"到下相机中心X3位置"*/"To DownCamera center X3 pos", numericUpDown50);
        }

        private void button74_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_ToolB_InDownCameraCenter_X1, /*"到下相机中心X1位置"*/"To DownCamera center X1 pos", numericUpDown49);
        }


        private void button78_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_ToolC_InDownCameraCenter_X1, /*"到下相机中心X1位置"*/"To DownCamera center X1 pos", numericUpDown53);
        }

        private void button77_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_ToolC_InDownCameraCenter_X2, /*"到下相机中心X2位置"*/"To DownCamera center X2 pos", numericUpDown52);
        }

        private void button76_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_ToolC_InDownCameraCenter_X3, /*"到下相机中心X3位置"*/"To DownCamera center X3 pos", numericUpDown51);
        }

        private void button75_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, nud_ToolC_InDownCameraCenter_Z3, /*"到下相机中心Z3位置"*/"To DownCamera center Z3 pos", numericUpDown54);
        }


        private void button86_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_UnLoadCameraViewRightStationCircle_X1, /*"到下相机中心X1位置"*/"To DownCamera center X1 pos", numericUpDown34);
        }

        private void button85_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_UnLoadCameraViewRightStationCircle_X2, /*"到下相机中心X2位置"*/"To DownCamera center X2 pos", numericUpDown37);
        }

        private void button84_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_UnLoadCameraViewRightStationCircle_X3, /*"到下相机中心X3位置"*/"To DownCamera center X3 pos", numericUpDown33);
        }

        private void button83_Click(object sender, EventArgs e)
        {
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_C_Z, nud_UnLoadCameraViewRightStationCircle_Z3, /*"下料相机看气孔AZ3位置"*/"UnloadCamera View aire hole AZ3 pos", numericUpDown32);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GetTargetPos(AxisNameType.Tool_B_Z, nud_UnLoadCameraViewRightStationCircle_Z3, /*"下料相机看气孔AZ3位置"*/"UnloadCamera View aire hole AZ3 pos", numericUpDown32);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_A_Z, nud_UnLoadCameraViewRightStationCircle_Z3, /*"下料相机看气孔AZ3位置"*/"UnloadCamera View aire hole AZ3 pos", numericUpDown32);
                        break;
                    }
            }
        }


        private void button90_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_UnLoadCameraViewLeftStationCircle_X1, /*"下料相机看气孔AX1位置"*/"UnloadCamera View aire hole AX1 pos", numericUpDown42);
        }

        private void button89_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_UnLoadCameraViewLeftStationCircle_X2, /*"下料相机看气孔AX2位置"*/"UnloadCamera View aire hole AX2 pos", numericUpDown41);
        }

        private void button88_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_UnLoadCameraViewLeftStationCircle_X3, /*"下料相机看气孔AX3位置"*/"UnloadCamera View aire hole AX3 pos", numericUpDown40);
        }

        private void button87_Click(object sender, EventArgs e)
        {
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_C_Z, nud_UnLoadCameraViewLeftStationCircle_Z3, /*"下料相机看气孔AZ3位置"*/"UnloadCamera View aire hole AZ3 pos", numericUpDown39);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GetTargetPos(AxisNameType.Tool_B_Z, nud_UnLoadCameraViewLeftStationCircle_Z3, /*"下料相机看气孔AZ3位置"*/"UnloadCamera View aire hole AZ3 pos", numericUpDown39);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_A_Z, nud_UnLoadCameraViewLeftStationCircle_Z3, /*"下料相机看气孔AZ3位置"*/"UnloadCamera View aire hole AZ3 pos", numericUpDown39);
                        break;
                    }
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

        private void button137_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, txtToolAPickPartHight);
        }


        private void button134_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, txtLeftToolBPlaceHight, /*"中转吸嘴放置物料A高度"*/"MidNozzle place chip A height", textBox16);
        }


        private void button127_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, txtLeftToolCPickHight, /*"下料吸嘴吸取A物料高度"*/"MidNozzle pick chip A height", textBox15);
        }



        private void button133_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_B_X1, txtLeftStationFrontViewPartXPos, /*"微动平台AX工作位"*/"platform work pos AX", textBox12);
            GetTargetPos(AxisNameType.Chip_B_X1, txtLeftStationFrontLoadPartXPos);
        }



        private void button132_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_B_Y1, txtLeftStationFrontViewPartYPos, /*"微动平台AY工作位"*/"platform work pos AY", textBox13);
        }


        private void button131_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_B_θ1, txtLeftStationFrontLoadPartθPos, /*"微动平台Aθ工作位"*/"platform work pos Aθ", textBox14);
            GetTargetPos(AxisNameType.Chip_B_θ1, txtLeftStationFrontViewPartθPos);
        }


        private void button130_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_B_X1, txtLeftStationFrontLoadPartXPos);
        }

        private void button123_Click(object sender, EventArgs e)
        {
        }

        private void button129_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_B_Y1, txtLeftStationFrontLoadPartYPos, /*"微动平台AY接料位"*/"platform load pos AY", textBox3);
        }

        private void button122_Click(object sender, EventArgs e)
        {
        }

        private void button128_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_B_θ1, txtLeftStationFrontLoadPartθPos);
        }

        private void button121_Click(object sender, EventArgs e)
        {
        }



        private void button110_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, txtRightToolAPlaceHight, /*"上料吸嘴放置A物料高度"*/"LoadNozzle place chip A height", textBox37);
        }



        private void button109_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, txtRightToolBPickHight, /*"中转吸嘴吸取A物料高度"*/"MidNozzle place chip A height", textBox36);
        }



        private void button116_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_A_X1, txtRightStationFrontViewOCRPartXPos, /*"微动平台AX工作位"*/"platform work pos AX", textBox33);
            GetTargetPos(AxisNameType.Chip_A_X1, txtRightStationFrontLoadPartXPos);
        }


        private void button115_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_A_Y1, txtRightStationFrontViewOCRPartYPos, /*"微动平台AY拍照位"*/"platform capture pos AY", textBox34);
        }


        private void button114_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_A_θ1, txtRightStationFrontViewOCRPartθPos, /*"微动平台Aθ工作位"*/"platform capture pos Aθ", textBox35);
            GetTargetPos(AxisNameType.Chip_A_θ1, txtRightStationFrontLoadPartθPos);
        }


        private void button113_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_A_X1, txtRightStationFrontLoadPartXPos);
        }

        private void button105_Click(object sender, EventArgs e)
        {
        }

        private void button112_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_A_Y1, txtRightStationFrontLoadPartYPos, /*"微动平台AY接料位"*/"platform load pos AY", textBox4);
        }

        private void button104_Click(object sender, EventArgs e)
        {
        }

        private void button111_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Chip_A_θ1, txtRightStationFrontLoadPartθPos);
        }

        private void button103_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UpCameraViweThimbleUpSpotLightValue);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UpCameraViweMarkUpSpotLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.UpCameraViweMarkDownRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.UpCameraViweMarkDownSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewMarkExpTime);
            }
            catch
            { }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.DownCameraViweMarkUpSpotLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViweMarkDownRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViweMarkDownSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DowmCameraViewMarkExpTime);
            }
            catch
            { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UpCameraViweRightCricleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewRightExpTime);
            }
            catch
            { }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UpCameraViweLeftCricleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewLeftExpTime);
            }
            catch
            { }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.ORC相机点光源, GlobalTool.SysIni.RightFrontCameraViweCricleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("RightFrontCamera," + GlobalTool.SysIni.RightFrontViewCricleExpTime);
            }
            catch
            { }
        }



        private void button98_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.左相机点光源, GlobalTool.SysIni.LeftFrontCameraViweCricleUpSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("LeftFrontCamera," + GlobalTool.SysIni.LeftFrontViewCricleExpTime);
            }
            catch
            { }
        }

        private void button36_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Ocr_A_Z, nud_RightFrontViewZ);
        }

        private void button99_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Ocr_B_Z, nud_LeftFrontViewZ);
        }
        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewThrimbleExpTime);
            }
            catch
            { }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下相机点光源, GlobalTool.SysIni.DownCameraViewNozzleRingLightValue);
            GlobalTool.OpenLight(LightControllerName.下相机环形光源, GlobalTool.SysIni.DownCameraViewNozzleSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("DownCamera," + GlobalTool.SysIni.DownCameraViewNozzleExp);
            }
            catch
            { }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_X, txtCoupling_A_FrontXpos, /*"监控相机工作位X"*/"View camera work pos X", textBox32);
        }

        private void button146_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_X, txtCoupling_B_FrontXpos, /*"监控相机工作位X"*/"View camera work pos X", textBox11);
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.上料相机点光源, GlobalTool.SysIni.BlueCameraViewSpotLightValue);
        }

        private void button5_Click(object sender, EventArgs e)
        {

            try
            {
                GlobalTool.ParmeterSever.Write("LoadCamera," + GlobalTool.SysIni.BlueCameraViewExp);
            }
            catch
            { }
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Material_Z, nud_BlueCameraViewZ);
        }
        private void button26_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Pin_B_Z, txtLeftStationPinZCleanPos, /*"探针清针位置"*/"Probe clean pos", textBox1);
        }

        private void button24_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Pin_A_Z, txtRightStationPinZCleanPos, /*"探针清针位置"*/"Probe clean pos", textBox30);
        }

        private void button29_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, txtLoadBuleTapX);
        }

        private void button30_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_Y, txtLoadBuleTapY);
        }

        private void button31_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, txtUnLoadBuleTapX);
        }



        private void button32_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_C_Z, txtToolCPlaceHight);
        }

      

        private void button37_Click_1(object sender, EventArgs e)
        {
            //GetTargetPos(AxisNameType.Thimble_Z, this.textBox5);
        }

        private void button35_Click_1(object sender, EventArgs e)
        {
          //  GetTargetPos(AxisNameType.Thimble_Z, this.textBox2);
        }


        private void checkBox23_CheckedChanged(object sender, EventArgs e)
        {
            GlobalTool.IsDryRunMode = checkBox23.Checked;
        }

        private void tabPage11_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage6_Click(object sender, EventArgs e)
        {

        }

        private void tabPage16_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshPos();
        }
        private void tabPage10_Click(object sender, EventArgs e)
        {

        }

        private void button44_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_X, textBox46, /*"监控相机工作位X"*/"View camera work pos X", textBox45);
        }

        private void button43_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_X, textBox44, /*"监控相机工作位X"*/"View camera work pos X", textBox43);
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {

        }
        private void button102_Click_1(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show("文件夹路径不能为空", "提示");
                    return;
                }
                textBox10.Text = dialog.FileName;

            }
        }
        private void button97_Click_1(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show( "文件夹路径不能为空", "提示");
                    return;
                }
                textBox55.Text = dialog.FileName;

            }
        }

        private void button96_Click_1(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show( "文件夹路径不能为空", "提示");
                    return;
                }
                textBox54.Text = dialog.FileName;

            }
        }

        private void button66_Click_1(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show( "文件夹路径不能为空", "提示");
                    return;
                }
                textBox53.Text = dialog.FileName;

            }
        }

        private void button65_Click_1(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show( "文件夹路径不能为空", "提示");
                    return;
                }
                textBox52.Text = dialog.FileName;

            }
        }

        private void button64_Click_1(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show( "文件夹路径不能为空", "提示");
                    return;
                }
                textBox51.Text = dialog.FileName;

            }
        }
        private void button142_Click_1(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.MidDownCameraMarkUpSpotLightValue);
            GlobalTool.OpenLight(LightControllerName.中下相机环形光源, GlobalTool.SysIni.MidDownCameraMarkDownRingLightValue);
            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.MidDownCameraMarkDownSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("MidDownCamera," + GlobalTool.SysIni.MidDownCameraMarkExpTime);
            }
            catch
            { }
        }

        private void button149_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UpCameraViewMidMarkUpSpotLightValue);
            GlobalTool.OpenLight(LightControllerName.中下相机环形光源, GlobalTool.SysIni.UpCameraViewMarkMidDownRingLightValue);
            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraViewMarkMidDownSpotLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewMidMarkExpTime);
            }
            catch
            { }

        }

        private void button148_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, nud_MidDownCamera_InDownCameraCenter_X1,  /*"到下相机中心X1位置"*/"To DownCamera center X1 pos", numericUpDown58);
        }

        private void button147_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_MidDownCamera_InDownCameraCenter_X2,  /*"到下相机中心X2位置"*/"To DownCamera center X2 pos", numericUpDown59);
        }

        private void button145_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X3, nud_MidDownCamera_InDownCameraCenter_X3,  /*"到下相机中心X3位置"*/"To DownCamera center X3 pos", numericUpDown56);
        }

        private void button144_Click_1(object sender, EventArgs e)
        {
            switch (GlobalTool.SysIni.UpCameraPostion)
            {
                case eUpCameraPostion.下料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_C_Z, nud_MidDownCamera_InDownCameraCenter_Z3,  /*"到下相机中心Z位置"*/"To DownCamera center Z pos", numericUpDown57);
                        break;
                    }
                case eUpCameraPostion.中间轴:
                    {
                        GetTargetPos(AxisNameType.Tool_B_Z, nud_MidDownCamera_InDownCameraCenter_Z3, /*"到下相机中心Z位置"*/"To DownCamera center Z pos", numericUpDown57);
                        break;
                    }
                case eUpCameraPostion.上料轴:
                    {
                        GetTargetPos(AxisNameType.Tool_A_Z, nud_MidDownCamera_InDownCameraCenter_Z3, /*"到下相机中心Z位置"*/"To DownCamera center Z pos", numericUpDown57);
                        break;
                    }
            }
        }

        private void button150_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                MyMessageBox.Show("功能未启用！"); return;
            }
            GetTargetPos(AxisNameType.Coupling_A_Y, txtCoupling_A_FrontYpos, /*"监控相机工作位Y"*/"View camera work pos Y", textBox56);

        }

        private void button151_Click(object sender, EventArgs e)
        {
            if (!GlobalTool.SysIni.IsCollimateAxisYEnable)
            {
                MyMessageBox.Show("功能未启用！"); return;
            }
            GetTargetPos(AxisNameType.Coupling_B_Y, txtCoupling_B_FrontYpos, /*"监控相机工作位Y"*/"View camera work pos Y", textBox58);
        }

        private void button152_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_X, txtDivergeRAvoidCouplingX_L, /*"发散角测试耦合X_L避位"*/"discharge test coupling X_L avoid", textBox57);
        }

        private void button153_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_X, txtDivergeRAvoidCouplingX_R, /*"发散角测试耦合X_R避位"*/"discharge test coupling X_R avoid", textBox60);
        }

       

        private void doubleCheck_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                double value = 0;
                TextBox txt = sender as TextBox;
                if (!double.TryParse(txt.Text, out value))
                {
                    MyMessageBox.Show(string.Format("数值输入异常 【{0}】，请重新输入！", new object[] { txt.Text }));
                    e.Cancel = true;
                }
            }
            catch (Exception exp)
            {
                MyMessageBox.Show(exp.Message);
            }
        }
        private void button10_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UpCameraInCalibrationLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.UpCamera.ToString() + "," + GlobalTool.SysIni.UpCameraInCalibrationExpTime);
            }
            catch
            { }
        }

        private void button25_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.下料相机点光源, GlobalTool.SysIni.UnLoadCameraInCalibrationLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.UnLoadCamera.ToString() + "," + GlobalTool.SysIni.UnLoadCameraInCalibrationExpTime);
            }
            catch
            { }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Z, this.txt_UnLoadCameraMarkZPos);
        }

        private void button27_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, this.txt_UnLoadStageOnUnLoadCameraXPos);
        }

        private void button45_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, this.txt_UnLoadStageOnUnLoadCameraYPos);
        }

        private void button38_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X2, nud_UpCameraUnLoadMarkXPos);
        }

        private void button28_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_B_Z, nud_UpCameraUnLoadMarkZPos);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, this.txt_UnLoadStageOnUpCameraXPos);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, this.txt_UnLoadStageOnUpCameraYPos);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_θ, this.txt_UnLoadStageOnUpCameraTPos);
        }

        private void button46_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, this.txt_UnLoadStageInitialXPos);
        }

        private void button47_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, this.txt_UnLoadStageInitialYPos);
        }

        private void button48_Click(object sender, EventArgs e)
        {
            if (sender.Equals(button48)) GetTargetPos(AxisNameType.UnLoad_θ, this.txt_UnLoadStageInitialθPos);
            else if (sender.Equals(button95)) GetTargetPos(AxisNameType.UnLoad_θ, this.txt_UnLoadStageInitialθPos_WafflePack);
        }

        private void button49_Click(object sender, EventArgs e)
        {
            if (sender.Equals(button49)) GetTargetPos(AxisNameType.UnLoad_θ, this.txt_UnLoadStageWorkθPos);
            else if (sender.Equals(button101)) GetTargetPos(AxisNameType.UnLoad_θ, this.txt_UnLoadStageWorkθPos_WafflePack);
        }

        private void buttonUpCameraCalibrateLoadPlatform_Click(object sender, EventArgs e)
        {
            if (sender.Equals(button_UpCamCalibLoadSlot1_X2))
            {
                GetTargetPos(AxisNameType.Carry_X2, nud_UpCamCalibLoadSlot1_X2);
            }
            else if (sender.Equals(button_UpCamCalibLoadSlot1_Z2))
            {
                GetTargetPos(AxisNameType.Tool_B_Z, nud_UpCamCalibLoadSlot1_Z2);
            }
            else if (sender.Equals(button_UpCamCalibLoadSlot6_X2))
            {
                GetTargetPos(AxisNameType.Carry_X2, nud_UpCamCalibLoadSlot6_X2);
            }
            else if (sender.Equals(button_UpCamCalibLoadSlot6_Z2))
            {
                GetTargetPos(AxisNameType.Tool_B_Z, nud_UpCamCalibLoadSlot6_Z2);
            }
        }

        private void button_UpCamCalibLoad_Load_Click(object sender, EventArgs e)
        {
            if (sender.Equals(button_UpCamCalibLoad_LoadX))
            {
                GetTargetPos(AxisNameType.Load_X, this.nd_UpCamCalibLoad_LoadX);
            }
            else if (sender.Equals(button_UpCamCalibLoad_LoadY))
            {
                GetTargetPos(AxisNameType.Load_Y, this.nd_UpCamCalibLoad_LoadY);
            }
            else if (sender.Equals(button_UpCamCalibLoad_LoadR))
            {
                GetTargetPos(AxisNameType.BlueTape_θ, this.nd_UpCamCalibLoad_LoadR);
            }
        }

        private void button_UpCamCalibLoad_Set_Click(object sender, EventArgs e)
        {
            GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraInLoadPlatLightValue);
            try
            {
                GlobalTool.ParmeterSever.Write(CameraType.UpCamera.ToString() + "," + GlobalTool.SysIni.UpCameraInLoadPlatExpTime);
            }
            catch
            { }
        }

        private void button_LoadR_Click(object sender, EventArgs e)
        {
            if (sender.Equals(button_LoadInitR))
            {
                GetTargetPos(AxisNameType.BlueTape_θ, textBox_LoadInitR);
            }
            else if (sender.Equals(button_LoadRotateR))
            {
                GetTargetPos(AxisNameType.BlueTape_θ, textBox_LoadRotateR);
            }
        }

        private void button50_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalTool.OpenLight(LightControllerName.中下相机点光源, GlobalTool.SysIni.UpCameraViweThimbleUpSpotLightValue);
                GlobalTool.ParmeterSever.Write("UpCamera," + GlobalTool.SysIni.UpCameraViewThrimbleExpTime);
            }
            catch
            { }
        }



        /// <summary>
        /// 下料平台X旋转安全位X
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button21_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_X, this.txt_UnLoadStageRotateSafeX);
        }

        /// <summary>
        /// 下料平台X旋转安全位Y
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, this.txt_UnLoadStageRotateSafeY);
        }

        private void button106_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MyMessageBox.Show("文件夹路径不能为空", "提示");
                    return;
                }
                textBox17.Text = dialog.FileName;
            }
        }

        private void button31_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.UnLoad_Y, this.txtUnLoadBuleTapX);
        }

        private void button33_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Carry_X1, txt_LoadNozzleXPos);
        }

        private void button15_Click_1(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Tool_A_Z, txt_LoadNozzleZPos);
        }

        private void button35_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_X, txtDivergeLAvoidCouplingX_L, /*"发散角测试耦合X_L避位"*/"discharge test coupling X_L avoid", textBox9);
        }

        private void button34_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_X, txtDivergeLAvoidCouplingX_R, /*"发散角测试耦合X_R避位"*/"discharge test coupling X_R avoid", textBox2);
        }

        private void button37_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Load_X, this.txt_LoadStageRotateSafeX);
        }

        private void button39_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Ocr_B_Z, this.txtCameraFocusChuck_Z_Left);

        }

        private void button40_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Ocr_A_Z, this.txtCameraFocusChuck_Z_Right);

        }


        private void button41_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_A_Y, txt_Coupling_A_YSafePos, "Coupling Y Safe Position", textBox5);
        }

        private void button42_Click(object sender, EventArgs e)
        {
            GetTargetPos(AxisNameType.Coupling_B_Y, txt_Coupling_B_YSafePos, "Coupling Y Safe Position", textBox18);
        }
    }
}
