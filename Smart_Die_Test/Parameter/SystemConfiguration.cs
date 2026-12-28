using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public enum TestStationChoose
    {
        Defult,
        A,
        B,
    }
    public enum eUpCameraPostion
    {
        下料轴,
        上料轴,
        中间轴,
    }

    [Serializable]
    public class PinModel
    {
        public int Address { set; get; }
        public bool PinEnable { set; get; }
        public double PressValRef { set; get; }
        public double MonitorDown { set; get; }
        public double MonitorUp { set; get; }
        public bool MonitorEnable { set; get; }
        public double RealVal { set; get; }

        public bool ZeroEnable { set; get; }
        public double ReadDelayTime { set; get; }
        public double ZeroDelayTime { set; get; }
    }



    [Serializable]
    public class SystemConfiguration
    {
        public bool IsOCRStartZero { set; get; } = false;
        public bool IsPutAutoBlow { set; get; } = false;
        public double PutAutoBlowCountDown { set; get; } = 5;

        public double LeftRotationCenterX { set; get; }
        public double LeftRotationCenterY { set; get; }
        public double RightRotationCenterX { set; get; }
        public double RightRotationCenterY { set; get; }

        /// <summary>
        /// 载台要到送料位时，接料位与送料位最大偏移量
        /// </summary>
        public double ToLoad_R_OffsetY { get; set; } = 3;

        /// <summary>
        /// 载台要到送料位时，接料位与送料位最大偏移量
        /// </summary>
        public double ToLoad_L_OffsetY { get; set; } = 3;


        #region Pin 针参数

        public PinModel Pin1 { set; get; }
        public PinModel Pin2 { set; get; }
        public PinModel Pin3 { set; get; }
        public PinModel Pin4 { set; get; }
        public PinModel Pin5 { set; get; }
        public PinModel Pin6 { set; get; }

        public double RPinAutoPLimit { set; get; }
        public double RPinAutoNLimit { set; get; }
        public double RPinAutoStep { set; get; }

        public double LPinAutoPLimit { set; get; }
        public double LPinAutoNLimit { set; get; }
        public double LPinAutoStep { set; get; }
        #endregion


        public bool IsInstallGelPak { set; get; }
        public bool MutilSweepMode { set; get; } = false;
        public bool UnLoadMode1 { set; get; }

        public double SavePosDifference = 0;
        public string ProuductCountStartTime = "08:00";
        public string ProuductCountEndTime = "08:00";

        private eUpCameraPostion _UpCameraPostion = eUpCameraPostion.下料轴;
        public eUpCameraPostion UpCameraPostion { set { _UpCameraPostion = value; } get { return _UpCameraPostion; } }

        #region FixPos
        private double _ToolASlowUpDis = -0.1;
        public double ToolASlowUpDis { set { _ToolASlowUpDis = value; } get { return _ToolASlowUpDis; } }

        private double _ToolASlowSpeed = 100;
        public double ToolASlowUpSpeed { set { _ToolASlowSpeed = value; } get { return _ToolASlowSpeed; } }

        private double _ToolASlowUpStartSpeed = 60;
        public double ToolASlowUpStartSpeed { set { _ToolASlowUpStartSpeed = value; } get { return _ToolASlowUpStartSpeed; } }
         /// <summary>
        /// 吸嘴A的吸取物料的高度
        /// </summary>
        public double ToolAPickHight { set; get; }


        /// <summary>
        /// 吸嘴A的X方向的补偿
        /// </summary>
        public double PickOffSetX { set; get; }
        /// <summary>
        /// 吸嘴A的Y方向的补偿
        /// </summary>
        public double PickOffSetY { set; get; }

        /// <summary>
        /// 右旋转平台原点
        /// </summary>
        public double RightRotationAOrgPos { set; get; }
        /// <summary>
        /// 右旋转平台动点
        /// </summary>
        public double RightRotationWorkPos { set; get; }
        /// <summary>
        /// 右旋转平台前调整X轴OCR拍照位置
        /// </summary>
        public double ChipAFrontViewXPos { set; get; }
        /// <summary>
        /// 右旋转平台前调整Y轴OCR拍照位置
        /// </summary>
        public double ChipAFrontViewYPos { set; get; }
        /// <summary>
        /// 右旋转平台前调整θ轴OCR拍照位置
        /// </summary>
        public double ChipAFrontViewθPos { set; get; }
        /// <summary>
        /// 右旋转平台后调整X轴OCR拍照位置
        /// </summary>
        public double ChipARearViewXPos { set; get; }
        /// <summary>
        /// 右旋转平台后调整Y轴OCR拍照位置
        /// </summary>
        public double ChipARearViewYPos { set; get; }
        /// <summary>
        /// 右旋转平台后调整θ轴OCR拍照位置
        /// </summary>
        public double ChipARearViewθPos { set; get; }
        /// <summary>
        /// 右旋转平台前上料X位置
        /// </summary>
        public double ChipAFrontLoadXPos { set; get; }
        /// <summary>
        /// 右旋转平台前上料Y位置
        /// </summary>
        public double ChipAFrontLoadYPos { set; get; }
        /// <summary>
        /// 右旋转平台前上料θ位置
        /// </summary>
        public double ChipAFrontLoadθPos { set; get; }
        /// <summary>
        /// 右旋转平台后上料X位置
        /// </summary>
        public double ChipARearLoadXPos { set; get; }
        /// <summary>
        /// 右旋转平台后上料Y位置
        /// </summary>
        public double ChipARearLoadYPos { set; get; }
        /// <summary>
        /// 右旋转平台后上料θ位置
        /// </summary>
        public double ChipARearLoadθPos { set; get; }

        /// <summary>
        /// 左旋转平台原点
        /// </summary>
        public double LeftRotationBOrgPos { set; get; }
        /// <summary>
        /// 左旋转平台动点
        /// </summary>
        public double LeftRotationBWorkPos { set; get; }
        /// <summary>
        /// 左旋转平台吸嘴B放置A产品高度
        /// </summary>
        public double ToolBPlaceHight { set; get; }
        /// <summary>
        /// 左旋转平台吸嘴C取物料A高度
        /// </summary>
        public double ToolCPickHight { set; get; }

        /// <summary>
        /// 左旋转平台吸嘴B放置产品B高度
        /// </summary>
        public double ToolBRearPlaceHight { set; get; }
        /// <summary>
        /// 左旋转平台吸嘴C取物料B高度
        /// </summary>
        public double ToolCRearPickHight { set; get; }
        /// <summary>
        /// 左旋转平台前定位拍照X位置
        /// </summary>
        public double ChipBFrontViewXPos { set; get; }
        /// <summary>
        /// 左旋转平台前定位拍照Y位置
        /// </summary>
        public double ChipBFrontViewYPos { set; get; }
        /// <summary>
        /// 左旋转平台前定位拍照θ位置
        /// </summary>
        public double ChipBFrontViewθPos { set; get; }
        /// <summary>
        /// 左旋转平台后定位拍照X位置
        /// </summary>
        public double ChipBRearViewXPos { set; get; }
        /// <summary>
        /// 左旋转平台后定位拍照Y位置
        /// </summary>
        public double ChipBRearViewYPos { set; get; }
        /// <summary>
        /// 左旋转平台后定位拍照θ位置
        /// </summary>
        public double ChipBRearViewθPos { set; get; }

        /// <summary>
        /// 右平台吸嘴A放置A Z高度
        /// </summary>
        public double ToolAPlaceHight { set; get; }
        /// <summary>
        /// 右平台吸嘴B取B 物料的高度
        /// </summary>
        public double ToolBPickHight { set; get; }

        /// <summary>
        /// 右平台吸嘴A放置B Z高度
        /// </summary>
        public double ToolAPlaceBHight { set; get; }
        /// <summary>
        /// 右平台吸嘴B取B 物料的高度
        /// </summary>
        public double ToolBPickBHight { set; get; }
        /// <summary>
        /// 左旋转平台前上料X位置
        /// </summary>
        public double ChipBFrontLoadXPos { set; get; }
        /// <summary>
        /// 左旋转平台前上料Y位置
        /// </summary>
        public double ChipBFrontLoadYPos { set; get; }
        /// <summary>
        /// 左旋转平台前上料θ位置
        /// </summary>
        public double ChipBFrontLoadθPos { set; get; }
        /// <summary>
        /// 左旋转平台后上料X位置
        /// </summary>
        public double ChipBRearLoadXPos { set; get; }
        /// <summary>
        /// 左旋转平台后上料Y位置
        /// </summary>
        public double ChipBRearLoadYPos { set; get; }
        /// <summary>
        /// 左旋转平台后上料θ位置
        /// </summary>
        public double ChipBRearLoadθPos { set; get; }


        public bool IsOCRByPass { set; get; }
        #endregion

        /// <summary>
        /// 吸嘴A到下相机的位置
        /// </summary>
        public PointType ToolAInDownCameraCenterPostition { set; get; }
        /// <summary>
        /// 吸嘴B到下相机的位置
        /// </summary>
        public PointType ToolBInDownCameraCenterPostition { set; get; }
        /// <summary>
        /// 吸嘴C到下相机的位置
        /// </summary>
        public PointType ToolCInDownCameraCenterPostition { set; get; }
        /// <summary>
        /// 下料相机到下相机的位置
        /// </summary>
        public PointType UnLoadCameraInDownCameraCenterPostition { set; get; }
        /// <summary>
        /// 下料相机看右平台的气孔的位置
        /// </summary>
        public PointType UnLoadCameraViewRightStationCirclePostition { set; get; }
        /// <summary>
        /// 下料相机看左平台的气孔的位置
        /// </summary>
        public PointType UnLoadCameraViewLeftStationCirclePostition { set; get; }
        /// <summary>
        /// 搬运轴X1的安全位置
        /// </summary>
        public double CarryX1SafePostition { set; get; }
        /// <summary>
        /// 搬运轴X2的安全位置
        /// </summary>
        public double CarryX2SafePostition { set; get; }
        /// <summary>
        /// 搬运轴X3的安全位置
        /// </summary>
        public double CarryX3SafePostition { set; get; }
        /// <summary>
        /// 搬运轴Z1的安全位置
        /// </summary>
        public double CarryZ1SafePostition { set; get; }
        /// <summary>
        /// 搬运轴Z2的安全位置
        /// </summary>
        public double CarryZ2SafePostition { set; get; }
        /// <summary>
        /// 搬运轴Z31的安全位置
        /// </summary>
        public double CarryZ3SafePostition { set; get; }
        /// <summary>
        /// 右平台探针Z的安全位置
        /// </summary>
        public double RightPinZSafePostition { set; get; }
        /// <summary>
        /// 左平台探针Z的安全位置
        /// </summary>
        public double LeftPinZSafePostition { set; get; }
        /// <summary>
        /// 蓝膜顶针Z的安全位置
        /// </summary>
        public double BlueTape_ZSafePostition { set; get; }
        /// <summary>
        /// OCR识别相机的Z的安全位置
        /// </summary>
        public double OCRZSafePostition { set; get; }
        /// <summary>
        /// 真空延迟时间
        /// </summary>
        public double VaccuumWaitTime { set; get; }
        /// <summary>
        /// 真空延迟时间
        /// </summary>
        public double StationVaccuumWaitTime { set; get; }
        /// <summary>
        /// 吹气时间
        /// </summary>
        public double AirTime { get; set; }

        /// <summary>
        /// 吹气时间
        /// </summary>
        public double StationAirTime { get; set; }
        /// <summary>
        /// 气缸运动逾时时间
        /// </summary>
        public double CylineAlarmTime { set; get; }

        public int CleanCylinderVacTime { set; get; } = 500;

        public int CleanCylinderCount { set; get; } = 200;
        /// <summary>
        /// 吸嘴与下相机中心Y方向位移差
        /// </summary>
        public double ToolAOffsetYDownCamera { set; get; }
        public double LoadCameraViewBlueTapePinMagnification { set; get; }
        /// <summary>
        /// 上料相机看顶针的光源亮度
        /// </summary>
        public double LoadCameraSpotLightValue { set; get; }
        /// <summary>
        /// ToolA吸取物料的X位置
        /// </summary>
        public double ToolAPickPartXPos { set; get; }

        //Brain 合并代码
        public double UpCameraInCalibrationX2 { get; set; }
        public double UpCameraInCalibrationZ2 { get; set; }
        public int UpCameraInCalibrationLightValue { get; set; }
        public int UpCameraInCalibrationExpTime { get; set; }

        public double UpCameraInUnloadStageX { get; set; }
        public double UpCameraInUnloadStageY { get; set; }
        public double UpCameraInUnloadStageθ { get; set; }
        public double UnLoadCameraInUnloadStageZ { get; set; }
        public int UnLoadCameraInCalibrationLightValue { get; set; }
        public int UnLoadCameraInCalibrationExpTime { get; set; }
        public double UnLoadCameraInUnloadStageX { get; set; }
        public double UnLoadCameraInUnloadStageY { get; set; }
        public double UnLoadToolX { get; set; }
        //Brain
        public double CameraRoationX { set; get; }
        public double CameraRoationY { set; get; }


        public PointType CalToolAPoint { set; get; }
        public PointType CalToolBPoint { set; get; }
        public PointType CalToolCPoint { set; get; }

        public double ToolAPickOffset { set; get; }
        public double ToolBPickOffset { set; get; }
        public double ToolCPickOffset { set; get; }

        public double ToolAPlaceOffset { set; get; }
        public double ToolBPlaceOffset { set; get; }
        public double ToolCPlaceOffset { set; get; }


        public bool PinAContactSensor1ByPass { set; get; }
        public bool PinAContactSensor2ByPass { set; get; }
        public bool PinAContactSensor3ByPass { set; get; }


        public bool PinBContactSensor1ByPass { set; get; }
        public bool PinBContactSensor2ByPass { set; get; }
        public bool PinBContactSensor3ByPass { set; get; }


        public double PinPreHight { set; get; }

        public double PinPreSpeed { set; get; }
        public double PinPreStartSpeed { set; get; }

        public double RightPressHight { set; get; }
        public double LeftPressHight { set; get; }


        public double RightYOffset { set; get; }
        public double LeftYOffset { set; get; }


        public bool IsToolAVauumByPass { set; get; }
        public bool IsToolBVauumByPass { set; get; }
        public bool IsToolCVauumByPass { set; get; }

        public bool IsRightAVauumByPass { set; get; }
        public bool IsRightBVauumByPass { set; get; }
        public bool IsLeftAVauumByPass { set; get; }
        public bool IsLeftBVauumByPass { set; get; }
        public bool IsSrcapCylenderByPass { set; get; }


        private PointType _UpCameraViewThimble = new PointType();
        public PointType UpCameraViewThimble { set { _UpCameraViewThimble = value; } get { return _UpCameraViewThimble; } }

        private int _Rs485IOStep = 1000;
        private int _Rs485MoveSpeed = 10000;
        private int _Rs485HomeSpeed = 600;
        private int _Rs485StartSpeed = 600;
        private int _Rs485StopSpeed = 600;
        private int _Rs485Add = 5;

        public int Rs485IOStep { set { _Rs485IOStep = value; } get { return _Rs485IOStep; } }
        public int Rs485MoveSpeed { set { _Rs485MoveSpeed = value; } get { return _Rs485MoveSpeed; } }
        public int Rs485HomeSpeed { set { _Rs485HomeSpeed = value; } get { return _Rs485HomeSpeed; } }
        public int Rs485StartSpeed { set { _Rs485StartSpeed = value; } get { return _Rs485StartSpeed; } }
        public int Rs485StopSpeed { set { _Rs485StopSpeed = value; } get { return _Rs485StopSpeed; } }
        public int Rs485Add { set { _Rs485Add = value; } get { return _Rs485Add; } }


        private int _Rs485IOStep2 = -1;
        private int _Rs485MoveSpeed2 = -1;
        private int _Rs485HomeSpeed2 = -1;
        private int _Rs485StartSpeed2 = -1;
        private int _Rs485StopSpeed2 = -1;
        private int _Rs485Add2 = -1;
        public int Rs485IOStep2 { set { _Rs485IOStep2 = value; } get { return _Rs485IOStep2 == -1 ? _Rs485IOStep : _Rs485IOStep2; } }
        public int Rs485MoveSpeed2 { set { _Rs485MoveSpeed2 = value; } get { return _Rs485MoveSpeed2 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed2; } }
        public int Rs485HomeSpeed2 { set { _Rs485HomeSpeed2 = value; } get { return _Rs485HomeSpeed2 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed2; } }
        public int Rs485StartSpeed2 { set { _Rs485StartSpeed2 = value; } get { return _Rs485StartSpeed2 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed2; } }
        public int Rs485StopSpeed2 { set { _Rs485StopSpeed2 = value; } get { return _Rs485StopSpeed2 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed2; } }
        public int Rs485Add2 { set { _Rs485Add2 = value; } get { return _Rs485Add2 == -1 ? _Rs485Add : _Rs485Add2; } }


        private int _Rs485IOStep3 = -1;
        private int _Rs485MoveSpeed3 = -1;
        private int _Rs485HomeSpeed3 = -1;
        private int _Rs485StartSpeed3 = -1;
        private int _Rs485StopSpeed3 = -1;
        private int _Rs485Add3 = -1;
        public int Rs485IOStep3 { set { _Rs485IOStep3 = value; } get { return _Rs485IOStep3 == -1 ? _Rs485IOStep : _Rs485IOStep3; } }
        public int Rs485MoveSpeed3 { set { _Rs485MoveSpeed3 = value; } get { return _Rs485MoveSpeed3 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed3; } }
        public int Rs485HomeSpeed3 { set { _Rs485HomeSpeed3 = value; } get { return _Rs485HomeSpeed3 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed3; } }
        public int Rs485StartSpeed3 { set { _Rs485StartSpeed3 = value; } get { return _Rs485StartSpeed3 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed3; } }
        public int Rs485StopSpeed3 { set { _Rs485StopSpeed3 = value; } get { return _Rs485StopSpeed3 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed3; } }
        public int Rs485Add3 { set { _Rs485Add3 = value; } get { return _Rs485Add3 == -1 ? _Rs485Add : _Rs485Add3; } }



        private int _Rs485IOStep4 = -1;
        private int _Rs485MoveSpeed4 = -1;
        private int _Rs485HomeSpeed4 = -1;
        private int _Rs485StartSpeed4 = -1;
        private int _Rs485StopSpeed4 = -1;
        private int _Rs485Add4 = -1;
        public int Rs485IOStep4 { set { _Rs485IOStep4 = value; } get { return _Rs485IOStep4 == -1 ? _Rs485IOStep : _Rs485IOStep4; } }
        public int Rs485MoveSpeed4 { set { _Rs485MoveSpeed4 = value; } get { return _Rs485MoveSpeed4 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed4; } }
        public int Rs485HomeSpeed4 { set { _Rs485HomeSpeed4 = value; } get { return _Rs485HomeSpeed4 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed4; } }
        public int Rs485StartSpeed4 { set { _Rs485StartSpeed4 = value; } get { return _Rs485StartSpeed4 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed4; } }
        public int Rs485StopSpeed4 { set { _Rs485StopSpeed4 = value; } get { return _Rs485StopSpeed4 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed4; } }
        public int Rs485Add4 { set { _Rs485Add4 = value; } get { return _Rs485Add4 == -1 ? _Rs485Add : _Rs485Add4; } }



        private int _Rs485IOStep5 = -1;
        private int _Rs485MoveSpeed5 = -1;
        private int _Rs485HomeSpeed5 = -1;
        private int _Rs485StartSpeed5 = -1;
        private int _Rs485StopSpeed5 = -1;
        private int _Rs485Add5 = -1;
        public int Rs485IOStep5 { set { _Rs485IOStep5 = value; } get { return _Rs485IOStep5 == -1 ? _Rs485IOStep : _Rs485IOStep5; } }
        public int Rs485MoveSpeed5 { set { _Rs485MoveSpeed5 = value; } get { return _Rs485MoveSpeed5 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed5; } }
        public int Rs485HomeSpeed5 { set { _Rs485HomeSpeed5 = value; } get { return _Rs485HomeSpeed5 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed5; } }
        public int Rs485StartSpeed5 { set { _Rs485StartSpeed5 = value; } get { return _Rs485StartSpeed5 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed5; } }
        public int Rs485StopSpeed5 { set { _Rs485StopSpeed5 = value; } get { return _Rs485StopSpeed5 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed5; } }
        public int Rs485Add5 { set { _Rs485Add5 = value; } get { return _Rs485Add5 == -1 ? _Rs485Add : _Rs485Add5; } }



        private int _Rs485IOStep6 = -1;
        private int _Rs485MoveSpeed6 = -1;
        private int _Rs485HomeSpeed6 = -1;
        private int _Rs485StartSpeed6 = -1;
        private int _Rs485StopSpeed6 = -1;
        private int _Rs485Add6 = -1;
        public int Rs485IOStep6 { set { _Rs485IOStep6 = value; } get { return _Rs485IOStep6 == -1 ? _Rs485IOStep : _Rs485IOStep6; } }
        public int Rs485MoveSpeed6 { set { _Rs485MoveSpeed6 = value; } get { return _Rs485MoveSpeed6 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed6; } }
        public int Rs485HomeSpeed6 { set { _Rs485HomeSpeed6 = value; } get { return _Rs485HomeSpeed6 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed6; } }
        public int Rs485StartSpeed6 { set { _Rs485StartSpeed6 = value; } get { return _Rs485StartSpeed6 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed6; } }
        public int Rs485StopSpeed6 { set { _Rs485StopSpeed6 = value; } get { return _Rs485StopSpeed6 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed6; } }
        public int Rs485Add6 { set { _Rs485Add6 = value; } get { return _Rs485Add6 == -1 ? _Rs485Add : _Rs485Add6; } }



        private int _Rs485IOStep7 = -1;
        private int _Rs485MoveSpeed7 = -1;
        private int _Rs485HomeSpeed7 = -1;
        private int _Rs485StartSpeed7 = -1;
        private int _Rs485StopSpeed7 = -1;
        private int _Rs485Add7 = -1;
        public int Rs485IOStep7 { set { _Rs485IOStep7 = value; } get { return _Rs485IOStep7 == -1 ? _Rs485IOStep : _Rs485IOStep7; } }
        public int Rs485MoveSpeed7 { set { _Rs485MoveSpeed7 = value; } get { return _Rs485MoveSpeed7 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed7; } }
        public int Rs485HomeSpeed7 { set { _Rs485HomeSpeed7 = value; } get { return _Rs485HomeSpeed7 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed7; } }
        public int Rs485StartSpeed7 { set { _Rs485StartSpeed7 = value; } get { return _Rs485StartSpeed7 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed7; } }
        public int Rs485StopSpeed7 { set { _Rs485StopSpeed7 = value; } get { return _Rs485StopSpeed7 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed7; } }
        public int Rs485Add7 { set { _Rs485Add7 = value; } get { return _Rs485Add7 == -1 ? _Rs485Add : _Rs485Add7; } }



        private int _Rs485IOStep8 = -1;
        private int _Rs485MoveSpeed8 = -1;
        private int _Rs485HomeSpeed8 = -1;
        private int _Rs485StartSpeed8 = -1;
        private int _Rs485StopSpeed8 = -1;
        private int _Rs485Add8 = -1;
        public int Rs485IOStep8 { set { _Rs485IOStep8 = value; } get { return _Rs485IOStep8 == -1 ? _Rs485IOStep : _Rs485IOStep8; } }
        public int Rs485MoveSpeed8 { set { _Rs485MoveSpeed8 = value; } get { return _Rs485MoveSpeed8 == -1 ? _Rs485MoveSpeed : _Rs485MoveSpeed8; } }
        public int Rs485HomeSpeed8 { set { _Rs485HomeSpeed8 = value; } get { return _Rs485HomeSpeed8 == -1 ? _Rs485HomeSpeed : _Rs485HomeSpeed8; } }
        public int Rs485StartSpeed8 { set { _Rs485StartSpeed8 = value; } get { return _Rs485StartSpeed8 == -1 ? _Rs485StartSpeed : _Rs485StartSpeed8; } }
        public int Rs485StopSpeed8 { set { _Rs485StopSpeed8 = value; } get { return _Rs485StopSpeed8 == -1 ? _Rs485StopSpeed : _Rs485StopSpeed8; } }
        public int Rs485Add8 { set { _Rs485Add8 = value; } get { return _Rs485Add8 == -1 ? _Rs485Add : _Rs485Add8; } }

        public bool IsMidAxisREnable { get; set; }
        public bool IsCollimateAxisYEnable { get; set; }
        public bool IsDivergeRAxisEnable { get; set; }
        public bool IsDivergeLAxisEnable { get; set; } = false;
        public bool IsChangeRCameraAxis { get; set; }

        /// <summary>
        /// 启用左右载台真空
        /// </summary>
        public bool EnableCarrierInhal { get; set; }        //
        //上相机看顶针光源
        public int UpCameraViweThimbleUpSpotLightValue { set; get; }

        //上相机看同心光源
        public int UpCameraViweMarkUpSpotLightValue { set; get; }
        public int UpCameraViweMarkDownSpotLightValue { set; get; }
        public int UpCameraViweMarkDownRingLightValue { set; get; }

        //下相机看同心光源
        public int DownCameraViweMarkUpSpotLightValue { set; get; }
        public int DownCameraViweMarkDownSpotLightValue { set; get; }
        public int DownCameraViweMarkDownRingLightValue { set; get; }



        //上相机看右气孔光源
        public int UpCameraViweRightCricleUpSpotLightValue { set; get; }
        //上相机看左气孔光源
        public int UpCameraViweLeftCricleUpSpotLightValue { set; get; }



        //右平台前相机看气孔光源
        public int RightFrontCameraViweCricleUpSpotLightValue { set; get; }
        public int RightFrontCameraViweCricleUpRightLightValue { set; get; }
        //右平台后相机看气孔光源
        public int RightRearCameraViweCricleUpSpotLightValue { set; get; }
        //左平台前相机看气孔光源
        public int LeftFrontCameraViweCricleUpSpotLightValue { set; get; }
        //左平台后相机看气孔光源
        public int LeftRearCameraViweCricleUpSpotLightValue { set; get; }



        public double RightFrontCameraViewZPos { set; get; }
        public double RightRearCameraViewZPos { set; get; }
        public double LeftFrontCameraViewZPos { set; get; }
        public double LeftRearCameraViewZPos { set; get; }



        public double RightFrontCameraViewZ1Pos { set; get; }
        public double RightRearCameraViewZ1Pos { set; get; }
        public double LeftFrontCameraViewZ1Pos { set; get; }
        public double LeftRearCameraViewZ1Pos { set; get; }


        //曝光值
        public int UpCameraViewMarkExpTime { set; get; }
        public int UpCameraViewRightExpTime { set; get; }
        public int UpCameraViewLeftExpTime { set; get; }
        public int UpCameraViewThrimbleExpTime { set; get; }
        public int DowmCameraViewMarkExpTime { set; get; }
        public int RightFrontViewCricleExpTime { set; get; }
        public int RightRearViewCricleExpTime { set; get; }
        public int LeftRearViewCricleExpTime { set; get; }
        public int LeftFrontViewCricleExpTime { set; get; }


        public double UpCameraViewRightBCricleZ { set; get; }
        public double UpCameraViewLeftBCricleZ { set; get; }
        public double RightFrontCameraViewBCricleZ { set; get; }
        public double RightRearCameraViewBCricleZ { set; get; }
        public double LeftFrontCameraViewBCricleZ { set; get; }
        public double LeftRearCameraViewBCricleZ { set; get; }

        /// <summary>
        /// 下相机曝光
        /// </summary>
        public int DownCameraViewNozzleExp { set; get; }

        /// <summary>
        /// 下相机环
        /// </summary>
        public int DownCameraViewNozzleRingLightValue { set; get; }

        /// <summary>
        /// 下相机点光
        /// </summary>

        public int DownCameraViewNozzleSpotLightValue { set; get; }

        public double Coupilng_A_FrontXpos { set; get; }
        public double Coupling_B_FrontXpos { set; get; }
        public double Coupilng_A_FrontYpos { set; get; }
        public double Coupling_B_FrontYpos { set; get; }
        public double Coupilng_A_ClearXpos { set; get; }
        public double Coupling_B_ClearXpos { set; get; }
        public double Coupling_A_SafeYpos { set; get; }
        public double Coupling_B_SafeYpos { set; get; }


        //清洁载台相机参数
        public double CameraFocusChuck_Z_Left { get; set; }//相机高度
        public double CameraFocusChuck_Ex_Left { get; set; } = 2500;//相机曝光
        public double CameraFocusChuck_Light_Left { get; set; } = 23;//光源亮度
        public double CameraFocusChuck_Z_Right { get; set; }//相机高度
        public double CameraFocusChuck_Ex_Right { get; set; } = 2500;//相机曝光
        public double CameraFocusChuck_Light_Right { get; set; } = 23;//光源亮度

        public double LeftStationRotationCleanPos { set; get; }
        public double LeftStationPinZCleanPos { set; get; }
        public double RightStationRotationCleanPos { set; get; }
        public double RightStationPinZCleanPos { set; get; }
        public double AvoidSpeedRate { set; get; }
        private double _ZAvoidSpeedRate = 0.1;
        public double ZAvoidSpeedRate { set { _ZAvoidSpeedRate = value; } get { return _ZAvoidSpeedRate; } }


        public int AlarmCount { set; get; }
        private int _BlueAlarCount = 5;
        private int _CameraAlarmCount = 5;
        private int _DowmCameraAlarmCount = 5;
        public int BlueAlarmCount { set { _BlueAlarCount = value; } get { return _BlueAlarCount; } }
        public int CameraAlarmCount { set { _CameraAlarmCount = value; } get { return _CameraAlarmCount; } }

        public int RFrontCamAlarmCount { set; get; } = 5;

        public int LRearCamAlarmCount { set; get; } = 5;
        public int LFrontCamAlarmCount { set; get; } = 5;

        public int LocationAngleAlarmCount { set; get; } = 5;
        public int RightStationAlarmCount { get; set; } = 1;//右载台流量检查次数
        public int LeftStationAlarmCount { get; set; } = 1;//左载台流量检查次数

        public int DownCameraAlarmCount { set { _DowmCameraAlarmCount = value; } get { return _DowmCameraAlarmCount; } }
        public double BlueCameraViewZ { set; get; }
        public int BlueCameraViewExp { set; get; }
        public int BlueCameraViewSpotLightValue { set; get; }

        /// <summary>
        /// EnableLowCamera
        /// </summary>
        public bool IsDownCameraByPass { set; get; }
        public bool IsMidDownCameraByPass { set; get; }
        public bool IsPlimitEnable { set; get; }
        public bool IsTestPlanEditEnable { set; get; } = false;
        public bool IsNozzleTouchEnable { set; get; }
        public bool IsCheckUnloadNozzleStatus { set; get; }
        public bool IsRearCamCheckChipExist { set; get; }

        /// <summary>
        /// 启用门检测
        /// </summary>
        public bool EnableDoor { set; get; }

        public bool EnableOpenShortAlarm { set; get; }  
        /// <summary>
        /// 循环上下料
        /// </summary>
        public bool EnableLoopLoadUnload { set; get; }

        public int RightPinWaitTime { set; get; }
        public int LeftPinWaitTime { set; get; }

        public double BlueTapLoadX { set; get; }
        public double BlueTapLoadY { set; get; }

        /// <summary>
        /// 上料平台θ初始位(°):
        /// </summary>
        public double BlueTapLoadInitR { set; get; }

        /// <summary>
        /// 上料平台θ旋转位(°):
        /// </summary>
        public double BlueTapLoadRotateR { set; get; }
        /// <summary>
        /// 上料平台旋转安全位置---考虑兼容只有在启用废料盒时生效？
        /// </summary>
        public double BlueTapStageRotateSafeX { set; get; }

        public double BlueTapUnLoadX { set; get; }
        public double ToolCPlaceHight { set; get; }
        public double UnLoadInitialX { set; get; }
        public double UnLoadInitialY { set; get; }
        public double UnLoadInitialθ { set; get; }
        public double UnLoadRotateθ { set; get; }
        public double UnLoadInitialθ_WafflePack { set; get; }
        public double UnLoadRotateθ_WafflePack { set; get; }
        /// <summary>
        /// 下料旋转安全位置X
        /// </summary>
        public double UnLoadStageRotateSafeX { set; get; }
        /// <summary>
        /// 下料旋转安全位置Y
        /// </summary>
        public double UnLoadStageRotateSafeY { set; get; }


        public double _LoadCameraAnlgeSpecLower = -8;
        public double _LoadCameraAnlgeSpecUpper = 8;
        public double _RightCameraAnlgeSpecLower = -10;
        public double _RightCameraAnlgeSpecUpper = 10;
        public double _LeftCameraAnlgeSpecLower = -10;
        public double _LeftCameraAnlgeSpecUpper = 10;
        public double _DownCameraAnlgeSpecLower = -10;
        public double _DownCameraAnlgeSpecUpper = 10;
        public double LoadCameraAnlgeSpecLower { set { _LoadCameraAnlgeSpecLower = value; } get { return _LoadCameraAnlgeSpecLower; } }
        public double LoadCameraAnlgeSpecUpper { set { _LoadCameraAnlgeSpecUpper = value; } get { return _LoadCameraAnlgeSpecUpper; } }
        public double RightCameraAnlgeSpecLower { set { _RightCameraAnlgeSpecLower = value; } get { return _RightCameraAnlgeSpecLower; } }
        public double RightCameraAnlgeSpecUpper { set { _RightCameraAnlgeSpecUpper = value; } get { return _RightCameraAnlgeSpecUpper; } }
        public double LeftCameraAnlgeSpecLower { set { _LeftCameraAnlgeSpecLower = value; } get { return _LeftCameraAnlgeSpecLower; } }
        public double LeftCameraAnlgeSpecUpper { set { _LeftCameraAnlgeSpecUpper = value; } get { return _LeftCameraAnlgeSpecUpper; } }
        public double DownCameraAnlgeSpecLower { set { _DownCameraAnlgeSpecLower = value; } get { return _DownCameraAnlgeSpecLower; } }
        public double DownCameraAnlgeSpecUpper { set { _DownCameraAnlgeSpecUpper = value; } get { return _DownCameraAnlgeSpecUpper; } }


        public bool IsInsatallRight { set; get; }

        #region 平台判断
        public bool IsEnableWatch { set; get; }
        public double RightAPrecentLower { set; get; }
        public double LeftBPrecentLower { set; get; }
        public double RightBPrecentLower { set; get; }
        public double LeftAPrecentLower { set; get; }



        public double RankAPrecentLower { set; get; }
        public double RankBPrecentLower { set; get; }
        public double RankCPrecentLower { set; get; }
        public double RankDPrecentLower { set; get; }
        public double RankEPrecentLower { set; get; }
        public double RankFPrecentLower { set; get; }
        public double RankGPrecentLower { set; get; }
        public double RankHPrecentLower { set; get; }
        public double RankIPrecentLower { set; get; }
        public double RankJPrecentLower { set; get; }
        public double RankKPrecentLower { set; get; }
        public double RankLPrecentLower { set; get; }
        public double RankMPrecentLower { set; get; }
        public double RankNPrecentLower { set; get; }
        public double RankOPrecentLower { set; get; }
        public double RankPPrecentLower { set; get; }
        public double RankQPrecentLower { set; get; }
        public double NGPrecentUpper { set; get; }

        public bool IsEnableRankA { set; get; }
        public bool IsEnableRankB { set; get; }
        public bool IsEnableRankC { set; get; }
        public bool IsEnableRankD { set; get; }
        public bool IsEnableRankE { set; get; }
        public bool IsEnableRankF { set; get; }
        public bool IsEnableRankG { set; get; }
        public bool IsEnableRankH { set; get; }
        public bool IsEnableRankI { set; get; }
        public bool IsEnableRankJ { set; get; }
        public bool IsEnableRankK { set; get; }
        public bool IsEnableRankL { set; get; }
        public bool IsEnableRankM { set; get; }
        public bool IsEnableRankN { set; get; }
        public bool IsEnableRankO { set; get; }
        public bool IsEnableRankP { set; get; }
        public bool IsEnableRankQ { set; get; }
        public bool IsEnableNG { set; get; }

        public bool IsWatchOCR { set; get; }
        public int OCRSamples { set; get; }
        public bool IsSameSampleAlrm { set; get; }
        public int SampleNGCount { set; get; }

        public int OCRSameSampleCoutiunsCount { set; get; }

        public bool IsJudgContiunsNGCount { set; get; }
        public int ContiunsNGCount { set; get; }
        public bool IsJudgSigleStationContiunsNGCount { set; get; }
        public int SigleStationContiunsNGCount { get; set; }

        #endregion


        public bool IsUseBlueVacCheck { set; get; }

        public bool _IsRightStationDoubleVisionConfrim = true;
        public bool IsRightStationDoubleVisionConfrim { set { _IsRightStationDoubleVisionConfrim = value; } get { return _IsRightStationDoubleVisionConfrim; } }
        public bool IsLeftStationDoubleVisionConfrim { set; get; }


        public bool IsJudgFindExit { set; get; }
     
        private bool _IsPdCylineUsed = true;
        public bool IsPdCylineUsed { set { _IsPdCylineUsed = value; } get { return _IsPdCylineUsed; } }

        private bool _ThimbleActionByCyLine = true;
        public bool ThimbleActionByCyLine { set { _ThimbleActionByCyLine = value; } get { return _ThimbleActionByCyLine; } }



        public bool IsCheckCountJudg { set; get; }
        public bool IsCheckInterValJudg { set; get; }
        private int _Tool1SettingCount = 999999;
        private int _Tool2SettingCount = 999999;
        private int _Tool3SettingCount = 999999;
        private int _PinASettingCount = 999999;
        private int _PinBSettingCount = 999999;
        private int _BluePinSettingCount = 999999;
        private int _RightRotationSettingCount = 999999;
        private int _LeftRotationSettingCount = 999999;
        private int _StageUseCount = 1000;
        private int _LoadScrewUseCount = 999999;
        private int _UnLoadScrewUseCount = 999999;


        public int Tool1SettingCount { set { _Tool1SettingCount = value; } get { return _Tool1SettingCount; } }
        public int Tool2SettingCount { set { _Tool2SettingCount = value; } get { return _Tool2SettingCount; } }
        public int Tool3SettingCount { set { _Tool3SettingCount = value; } get { return _Tool3SettingCount; } }

        public int PinASettingCount { set { _PinASettingCount = value; } get { return _PinASettingCount; } }
        public int PinBSettingCount { set { _PinBSettingCount = value; } get { return _PinBSettingCount; } }
        public int BluePinSettingCount { set { _BluePinSettingCount = value; } get { return _BluePinSettingCount; } }
        public int RightRotationSettingCount { set { _RightRotationSettingCount = value; } get { return _RightRotationSettingCount; } }
        public int LeftRotationSettingCount { set { _LeftRotationSettingCount = value; } get { return _LeftRotationSettingCount; } }

        public int StageUseCount { set { _StageUseCount = value; } get { return _StageUseCount; } }

        public int LoadScrewUseCount { set { _LoadScrewUseCount = value; } get { return _LoadScrewUseCount; } }
        public int UnLoadScrewUseCount { set { _UnLoadScrewUseCount = value; } get { return _UnLoadScrewUseCount; } }

        private double _Tool1SettingInterVal = 120;
        private double _Tool2SettingInterVal = 120;
        private double _Tool3SettingInterVal = 120;
        private double _PinASettingInterVal = 120;
        private double _PinBSettingInterVal = 120;
        private double _BluePinSettingInterVal = 120;
        private double _RightRotationSettingInterVal = 120;
        private double _LeftRotationSettingInterVal = 120;
        private double _StageUseInterVal = 120;
        private double _LoadScrewUseInterVal = 120;
        private double _UnLoadScrewUseInterVal = 120;

        public double Tool1SettingInterVal { set { _Tool1SettingInterVal = value; } get { return _Tool1SettingInterVal; } }
        public double Tool2SettingInterVal { set { _Tool2SettingInterVal = value; } get { return _Tool2SettingInterVal; } }
        public double Tool3SettingInterVal { set { _Tool3SettingInterVal = value; } get { return _Tool3SettingInterVal; } }

        public double PinASettingInterVal { set { _PinASettingInterVal = value; } get { return _PinASettingInterVal; } }
        public double PinBSettingInterVal { set { _PinBSettingInterVal = value; } get { return _PinBSettingInterVal; } }
        public double BluePinSettingInterVal { set { _BluePinSettingInterVal = value; } get { return _BluePinSettingInterVal; } }
        public double RightRotationSettingInterVal { set { _RightRotationSettingInterVal = value; } get { return _RightRotationSettingInterVal; } }
        public double LeftRotationSettingInterVal { set { _LeftRotationSettingInterVal = value; } get { return _LeftRotationSettingInterVal; } }

        public double StageUseInterVal { set { _StageUseInterVal = value; } get { return _StageUseInterVal; } }
        public double LoadScrewUseInterVal { set { _LoadScrewUseInterVal = value; } get { return _LoadScrewUseInterVal; } }
        public double UnLoadScrewUseInterVal { set { _UnLoadScrewUseInterVal = value; } get { return _UnLoadScrewUseInterVal; } }



        private bool _Tool1SettingUseCount = true;
        private bool _Tool2SettingUseCount = true;
        private bool _Tool3SettingUseCount = true;
        private bool _PinASettingUseCount = true;
        private bool _PinBSettingUseCount = true;
        private bool _BluePinSettingUseCount = true;
        private bool _RightRotationSettingUseCount = false;
        private bool _LeftRotationSettingUseCount = false;
        private bool _StageSettingUseUseCount = false;
        private bool _LoadScrewSettingUseUseCount = false;
        private bool _UnLoadScrewSettingUseUseCount = false;


        public bool Tool1SettingUseCount { set { _Tool1SettingUseCount = value; } get { return _Tool1SettingUseCount; } }
        public bool Tool2SettingUseCount { set { _Tool2SettingUseCount = value; } get { return _Tool2SettingUseCount; } }
        public bool Tool3SettingUseCount { set { _Tool3SettingUseCount = value; } get { return _Tool3SettingUseCount; } }

        public bool PinASettingUseCount { set { _PinASettingUseCount = value; } get { return _PinASettingUseCount; } }
        public bool PinBSettingUseCount { set { _PinBSettingUseCount = value; } get { return _PinBSettingUseCount; } }
        public bool BluePinSettingUseCount { set { _BluePinSettingUseCount = value; } get { return _BluePinSettingUseCount; } }
        public bool RightRotationSettingUseCount { set { _RightRotationSettingUseCount = value; } get { return _RightRotationSettingUseCount; } }
        public bool LeftRotationSettingUseCount { set { _LeftRotationSettingUseCount = value; } get { return _LeftRotationSettingUseCount; } }
        public bool StageSettingUseCount { set { _StageSettingUseUseCount = value; } get { return _StageSettingUseUseCount; } }

        public bool LoadScrewSettingUseCount { set { _LoadScrewSettingUseUseCount = value; } get { return _LoadScrewSettingUseUseCount; } }
        public bool UnLoadScrewSettingUseCount { set { _UnLoadScrewSettingUseUseCount = value; } get { return _UnLoadScrewSettingUseUseCount; } }

        private bool _IsWaiteUnLoadEvent = true;
        public bool IsWaiteUnLoadEvent { set { _IsWaiteUnLoadEvent = value; } get { return _IsWaiteUnLoadEvent; } }




        private ToolSoftLandingParameter _ToolASoftLanding = new ToolSoftLandingParameter();
        private ToolSoftLandingParameter _ToolBSoftLanding = new ToolSoftLandingParameter();
        private ToolSoftLandingParameter _ToolCSoftLanding = new ToolSoftLandingParameter();

        public ToolSoftLandingParameter ToolASoftLanding { set { _ToolASoftLanding = value; } get { return _ToolASoftLanding; } }
        public ToolSoftLandingParameter ToolBSoftLanding { set { _ToolBSoftLanding = value; } get { return _ToolBSoftLanding; } }
        public ToolSoftLandingParameter ToolCSoftLanding { set { _ToolCSoftLanding = value; } get { return _ToolCSoftLanding; } }


        private double _SevroAllowLosPulse = 0.005;
        public double SevroAllowLosPulse { set { _SevroAllowLosPulse = value; } get { return _SevroAllowLosPulse; } }


        private string _WatchDiskName1 = "C";
        private string _WatchDiskName2 = "D";
        private string _WatchDiskName3 = "D";
        public string WatchDiskName1 { set { _WatchDiskName1 = value; } get { return _WatchDiskName1; } }
        public string WatchDiskName2 { set { _WatchDiskName2 = value; } get { return _WatchDiskName2; } }
        public string WatchDiskName3 { set { _WatchDiskName3 = value; } get { return _WatchDiskName3; } }

        private int _Disk1MinSpace = 10;
        private int _Disk2MinSpace = 10;
        private int _Disk3MinSpace = 10;
        public int Disk1MinSpace { set { _Disk1MinSpace = value; } get { return _Disk1MinSpace; } }
        public int Disk2MinSpace { set { _Disk2MinSpace = value; } get { return _Disk2MinSpace; } }
        public int Disk3MinSpace { set { _Disk3MinSpace = value; } get { return _Disk3MinSpace; } }


        private bool _RecordDataJudgInformation = true;
        public bool RecordDataJudgInformation { set { _RecordDataJudgInformation = value; } get { return _RecordDataJudgInformation; } }


        public bool TOModeEnable { set; get; }
        public bool AutoCleanPinModeEnable { set; get; }
        public TestStationChoose RightNeedTestStation { set; get; }
        public TestStationChoose LeftNeedTestStation { set; get; }



        //自动清针参数
        public double AutoCleanRStartL { set; get; }
        public double AutoCleanRStopL { set; get; }
        public int AutoCleanMaxCountL { set; get; }

        public double AutoCleanPinZPosL { set; get; }
        public double AutoCleanDisL { set; get; }
        public int AutoCleanCountL { set; get; }
        public bool AutoCleanEnableL { set; get; }
        public int AutoCleanMonitorCountL { set; get; }


        public double AutoCleanRStartR { set; get; }
        public double AutoCleanRStopR { set; get; }
        public int AutoCleanMaxCountR { set; get; }

        public double AutoCleanPinZPosR { set; get; }
        public double AutoCleanDisR { set; get; }
        public int AutoCleanCountR { set; get; }

        public bool AutoCleanEnableR { set; get; }
        public int AutoCleanMonitorCountR { set; get; }



        public double ZSwitchLowSpeedDisPos { get; set; } = 0.2;
        public double ZLowSpeedRation { set; get; } = 500;
        public double XSwitchLowSpeedDisPos { set; get; } = 1;
        public double XLowSpeedRation { set; get; } = 10000;

        private List<BackFileConfig> _LstBackFileCfg = new List<BackFileConfig>();
        public List<BackFileConfig> LstBackFileCfg { get { return _LstBackFileCfg; } set { _LstBackFileCfg = value; } }

        public string DataSavePath { set; get; }

        /// <summary>
        ///  TDS路径
        /// </summary>
        public string TDSSavePath { set; get; } = "D:\\TDS";
        /// <summary>
        ///  TDS路径
        /// </summary>
        public string TDSBackUpSavePath { set; get; } = "D:\\BackUpTDS";
        public int MidDownCameraMarkUpSpotLightValue { set; get; }
        public int MidDownCameraMarkDownSpotLightValue { set; get; }
        public int MidDownCameraMarkDownRingLightValue { set; get; }
        public int MidDownCameraMarkExpTime { set; get; }


        public int UpCameraViewMidMarkUpSpotLightValue { set; get; }
        public int UpCameraViewMarkMidDownSpotLightValue { set; get; }
        public int UpCameraViewMarkMidDownRingLightValue { set; get; }
        public int UpCameraViewMidMarkExpTime { set; get; }

        public PointType UnLoadCameraInMidDownCameraCenterPosition { set; get; }

        public double DivergeRAvoidCouplingX_L { set; get; }//右工位耦合避让
        public double DivergeRAvoidCouplingX_R { set; get; }//右工位耦合避让

        public double DivergeLAvoidCouplingX_L { set; get; }//by_yxg_20250601:增加左工位发散角避让位
        public double DivergeLAvoidCouplingX_R { set; get; }

        public bool IsAlarmDIYEnable { set; get; }
        public int AlarmDIYPeriodMin { set; get; } = 10;
        public int AlarmDIYWorkMinTime { set; get; } = 1;
        public int AlarmDIYPerOnMsTime { set; get; } = 2;
        public int AlarmDIYPerOffMsTime { set; get; } = 400;

        public bool IsAlarmMusic { set; get; } = false;



        //NG料盒配置
        private int _NGGelpakRowCount = 20;
        private int _NGGelpakColCount = 20;
        private double _NGGelpakRowPitch = 2;
        private double _NGGelpakColPitch = 2;
        public int NGGelpakRowCount
        { get { return _NGGelpakRowCount; } set { _NGGelpakRowCount = value; } }
        public int NGGelpakColCount
        { get { return _NGGelpakColCount; } set { _NGGelpakColCount = value; } }
        public double NGGelpakRowPitch
        { get { return _NGGelpakRowPitch; } set { _NGGelpakRowPitch = value; } }
        public double NGGelpakColPitch
        { get { return _NGGelpakColPitch; } set { _NGGelpakColPitch = value; } }
        public double NGGelPakStartXPos { set; get; }
        public double NGGelPakStartYPos { set; get; }

        public double NGGelPakToolZ { set; get; }


        public string SystemLang { set; get; }

        #region 上相机标上料平台参数

        public double UpCamCalibLoadSlot1_X2 { get; set; }
        public double UpCamCalibLoadSlot1_Z2 { get; set; }
        public double UpCamCalibLoadSlot6_X2 { get; set; }
        public double UpCamCalibLoadSlot6_Z2 { get; set; }

        public double UpCamCalibLoad_LoadX { get; set; }
        public double UpCamCalibLoad_LoadY { get; set; }
        public double UpCamCalibLoad_LoadR { get; set; }

        public int UpCameraInLoadPlatLightValue { get; set; }
        public int UpCameraInLoadPlatExpTime { get; set; }

        #endregion

        /// <summary>
        /// 是否使用左平台
        /// </summary>
        public bool IsUseLeftPlatform { get; set; } = false;

        #region 吸嘴上抬高度设置

        /// <summary>
        /// 上料吸嘴放料后抬起高度
        /// </summary>
        public double NozzlePlaceHeight_A { get; set; } = 2; // mm

        /// <summary>
        /// 中转吸嘴取料前等待高度
        /// </summary>
        public double NozzleWaitPickHeight_B { get; set; } = 2; // mm

        /// <summary>
        /// 中转吸嘴取料后抬起高度
        /// </summary>
        public double NozzlePickHeight_B { get; set; } = 2; // mm

        /// <summary>
        /// 中转吸嘴放料后抬起高度
        /// </summary>
        public double NozzlePlaceHeight_B { get; set; } = 2; // mm

        /// <summary>
        /// 下料吸嘴取料前等待高度
        /// </summary>
        public double NozzleWaitPickHeight_C { get; set; } = 2; // mm

        /// <summary>
        /// 下料吸嘴取料后抬起高度
        /// </summary>
        public double NozzlePickHeight_C { get; set; } = 2; // mm

        /// <summary>
        /// 下料吸嘴放料后抬起高度
        /// </summary>
        public double NozzlePlaceHeight_C { get; set; } = 3; // mm

        #endregion

        //废料盒子
        public bool CleanScrapEnable { get; set; } = false;
        public double CleanScrapLoadXPos { get; set; }
        public double CleanScrapLoadZPos { get; set; }
        public int CleanScrapLoadVacuumTime { get; set; }

    }
    public enum OCRStation
    {
        LoadCamera,
        RightCamera,
        RightRearCamera,
        LeftRearCamera,
        LeftCamera,
    }
    public class PointType
    {
        public double X1 { set; get; }
        public double Z1 { set; get; }
        public double X2 { set; get; }
        public double Y2 { set; get; }
        public double Z2 { set; get; }
        public double X3 { set; get; }
        public double Z3 { set; get; }
    }  
    public enum LoadLoactionType
    {
        Waffle_Pack,
        Fishbone,
    }
    public enum UnLoadLoactionType
    {
        Waffle_Pack,
        Fishbone,
    }

    public enum FixtureUnLoadType
    {
        Mixed_Placement,
        CorrespondLoad,

    }
    public class ToolSoftLandingParameter
    {
        public double Soft_Landing_Dis { set; get; }
        public double Soft_LandingAcc { set; get; }
        public double Soft_LandingStartSpeed { set; get; }
        public double Soft_LandingFullSpeed { set; get; }
    }

    public class StorageConfig
    {
        public int RowCount { set; get; }
        public int ColCount { set; get; }
        public double RowPitch { set; get; }
        public double ColPitch { set; get; }
        public double RowStartPos { set; get; }
        public double ColStartPos { set; get; }
    }


}
