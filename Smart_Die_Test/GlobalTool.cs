
using Aspose.Cells;
using HZH_Controls.Controls;
using IStelightSMU;
using MathNet.Numerics.LinearRegression;
using MathNet.Numerics.Statistics;
using Oracle.ManagedDataAccess.Client;
using ProductionDatabase;
using PUNP;
using Smart_Die_Test.SubForm;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using TestPlanConfiguration;
using TmctlAPINet;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Smart_Die_Test
{
    public enum ProductionLoadType
    {
        G_Peak,
        BlueTape,
    }

    public enum TrayDefineType
    {
        Pass,
        Fail,
        IDFail,
        CheckError,
        Load,
    }
    public enum LightControllerName
    {
        上料相机点光源,
        下料相机点光源,
        下相机环形光源,
        下相机点光源,
        左相机点光源,
        ORC相机点光源,
        蓝魔条形光源,
        左监控前光源,
        左监控后光源,
        右监控前光源,
        右监控后光源,
        蓝膜辅助条形光源,
        上料蓝膜右侧相机光源,
        收纳光源,
        中下相机环形光源,
        中下相机点光源,
    }
  
    public enum MachineRunStatu
    {
        WaitReset,
        Stop,
        Homing,
        WaitRun,
        Running,
        Alarm,
        Pause,
        EStop,
    }
    public enum WorkStation
    {
        RightStageA,
        RightStageB,
        LeftStageA,
        LeftStageB,
        基准A,
        基准B
    }

    public enum CameraType
    {
        LoadCamera,
        LoadAuxCamera,
        RightCamera,
        LeftCamera,
        UpCamera,
        DownCamera,
        UnLoadCamera,
    }

    public enum SMCAxisType
    {
        LeftFrontCamera_Z = 1,
        LeftRearCamera_Z = 2,
        Thimble_Z = 3,
        ToolB_θ = 4,
        CouplingB_Y = 5,
        CouplingA_Y = 6,
        DivergeR_Y = 7,
        DivergeR_X = 8,

        RightRearCamera_Z = 7,
        RightFrontCamera_Z = 8,

    }


    public enum AxisNameType
    {
        Carry_X1,
        Carry_X2,
        Carry_X3,
        Tool_A_Z,
        Tool_B_Z,
        Tool_C_Z,

        Tool_A_θ,
        //Tool_B_θ, // 无
        Tool_C_θ,

        Load_X,
        Load_Y,
       // BlueTape_Z, // 无
        BlueTape_θ,
        Material_Z,
        //顶针载体Z
        //Thimble_Z, // 无

        Chip_A_X1,
        Chip_A_Y1,
        Chip_A_θ1,

        Chip_B_X1,
        Chip_B_Y1,
        Chip_B_θ1,

        Pin_A_Z,
        Pin_B_Z,
        Ocr_A_Z,
        Ocr_B_Z,
        // Down_Y,

        Coupling_A_X,
        Coupling_B_X,
        Coupling_A_Z,
        Coupling_B_Z,


        Coupling_A_Y, // 无
        Coupling_B_Y, // 无

        DivergeR_Y,
        DivergeR_X,
        DivergeL_Y,
        DivergeL_X,

        UnLoad_X,
        UnLoad_Y,
        UnLoad_Z, // 下料相机Z
        UnLoad_θ

    }
    public enum OutPutNameType
    {
        Tool_A_Vaccuum,
        Tool_A_Air,
        Tool_A_Air_Switch,//add_by_yxg_20250618:增加破真空气体大气切换
        Tool_B_Vaccuum,
        Tool_B_Air,
        Tool_C_Air,
        Tool_C_Vaccuum,
        Materiel_A_Vaccuum_1,
        Meteriel_A_Air_1,
        Materiel_B_Vaccuum_1,
        Meteriel_B_Air_1,
        Scrap_Vaaccum_A,
        Scrap_Vaaccum_B,
        Scrap_Cylinder_A,
        Scrap_Cylinder_B,
        Thimble_Cylinder,
        Blue_Tape_Vaccuum,
        Ion_Bar_Control,
        Platform_A_Air,
        Platform_B_Air,
        Platform_Air_Switch,
        Tower_Red,
        Tower_Yellow,
        Tower_Green,
        Tower_Buzzer,
        收纳1真空,
        收纳2真空,
        收纳3真空,
        收纳4真空,
        插座4开关,
        插座4开关_关,
        RightSOATrigSwitch,
        LeftSOATrigSwitch,
        监控画面切换,
        RightPDSwitchToFront,
        RightPdSwitchToFFV,
        RightPdSwitchToFFH,
        LeftPDSwitchToFront,
        LeftPdSwitchToFFV,
        LeftPdSwitchToFFH,
        上料锁螺丝气缸电磁阀1,
        下料锁螺丝气缸电磁阀1,
        上料锁螺丝气缸电磁阀2,
        下料锁螺丝气缸电磁阀2,

        下料锁螺丝右电机3刹车,
        下料锁螺丝左电机4刹车,
        上料锁螺丝右电机1刹车,
        上料锁螺丝左电机2刹车,
        上料搬运X轴复位指令,
        中转搬运X轴复位指令,
        下料搬运X轴复位指令,
        右平台耦合X轴复位指令,
        左平台耦合X轴复位指令,
        右平台除尘电磁阀,
        左平台除尘电磁阀,
        右平台X轴复位指令,
        右平台Y轴复位指令,
        右平台θ轴复位指令,
        左平台X轴复位指令,
        左平台Y轴复位指令,
        左平台θ轴复位指令,

        发散角触发继电器KA3, // zxf 20241123
        右平台发散角触发信号,// zxf 20241123
        左平台发散角触发信号,// zxf 20241123
        VoltageSourceSwitch_RS,//yxg 20251126 电压源切换信号
        VoltageSourceSwitch_LS,//yxg 20251126 电压源切换信号

        DebugMode,//启用调试模式--开门不断电

        LeftDoorLock,
        RightDoorLock,
        FrontDoorLock,
    }

    public enum TOCalculateType
    {
        None,
        RSmuSwitchToFrontTO,
        RSmuSwitchToRearTO,
        LSmuSwitchToFrontTO,
        LSmuSwitchToRearTO,

    }

    public enum InPutNameType
    {
        Total_Air_Sensor,
        Totoal_Vaccum_Sensor,
        Totoal_Nitrogen_Sensor,
        Tool_A_Sensor,
        Tool_B_Sensor,
        Tool_C_Sensor,
        收纳真空,
        水冷机流量,
        水冷机报警,
        露点仪报警,
        监控画面切换,
        Thimble_Cylinder_Up,
        Thimble_Cylinder_Down,
        Scrap_Cylinder_A_Front,
        Scrap_Cylinder_A_Back,
        Scrap_Cylinder_B_Front,
        Scrap_Cylinder_B_Back,
        EMS,
        光栅尺,
        右平台探针安全信号,
        左平台探针安全信号,
        Pin_A_1_Contact,
        Pin_A_2_Contact,
        Pin_A_3_Contact,
        Pin_A_4_Contact,
        Pin_B_1_Contact,
        Pin_B_2_Contact,
        Pin_B_3_Contact,
        Pin_B_4_Contact,
        漏液检测,

        Door_Left,
        Door_Left_Right,//新增左侧右扇门关门感应信号

        Door_Back,
        Door_Right,
        Door_Right_Right,//新增右侧右扇门关门感应信号

        Door_Front_Right,//前测试门右扇门关门感应信号
        Door_Front_Left,

        RightOptics1,
        RightOptics2,
        LeftOptics1,
        LeftOptics2,
        NozzleR_Touch,
        NozzleM_Touch,
        NozzleL_Touch,
        BlueTapeCheck,
        上料锁螺丝气缸上位,
        上料锁螺丝气缸下位,
        下料锁螺丝气缸上位,
        下料锁螺丝气缸下位,
        上料锁螺丝右电机1BUSY,
        上料锁螺丝右电机1OK,
        上料锁螺丝右电机1Error,
        上料锁螺丝左电机2BUSY,
        上料锁螺丝左电机2OK,
        上料锁螺丝左电机2Error,

        下料锁螺丝右电机3BUSY,
        下料锁螺丝右电机3OK,
        下料锁螺丝右电机3Error,
        下料锁螺丝左电机4BUSY,
        下料锁螺丝左电机4OK,
        下料锁螺丝左电机4Error,

        左平台载台流量表,
        右平台载台流量表,
        右耦合X安全信号, // zxf 20241123
        左耦合X安全信号, // zxf 20241123


        上料平台旋转安全信号,//Brain 20250602
        下料平台旋转安全信号,//Brain 20250602
    }


    public enum ChartType
    {
        RightLiv,
        RightEA,
        LeftLiv,
        LeftEA,
    }
    public enum DATAStation
    {
        RightStage,
        LeftStage,

    }
    public enum DATAStationAB
    {
        RightStageA,
        RightStageB,
        LeftStageA,
        LeftStageB,
    }


    internal class GlobalTool
    {

        #region Variable
        public static GrenralWafflePackParameter GrenralWafferPackParameters = new GrenralWafflePackParameter();//Brain 20250717
        public static GrenralFishboneParameter GrenralFishboneParameters = new GrenralFishboneParameter();//Brain 20250717

        public static string SemightTestDir= @"D:\Semight";
        public static bool IsOffLine = false;
        public static bool MachineIsEML = true;
        public static bool IsLMT = true;
        public static bool IsAlarmUsed = true;

        #region Graph Setting
        public static string R_IfSweep = "RS-If Sweep";
        public static string R_BackIfSweep = "RS-BackIf Sweep";
        public static string R_VmStep1 = "RS-Vm Step1";
        public static string R_VmStep2 = "RS-Vm Step2";
        public static string R_VmStep3 = "RS-Vm Step3";
        public static string R_VmStep1_Back = "RS-Vm Step1_Back";
        public static string R_VmStep2_Back = "RS-Vm Step2_Back";
        public static string R_VmStep3_Back = "RS-Vm Step3_Back";
        public static string R_VmSweep1 = "RS-Vm Sweep1";
        public static string R_VmSweep2 = "RS-Vm Sweep2";
        public static string R_VmSweep3 = "RS-Vm Sweep3";
        public static string R_SOASweep1 = "RS-SOA Sweep1";
        public static string R_SOASweep2 = "RS-SOA Sweep2";
        public static string R_SOASweep3 = "RS-SOA Sweep3";

        public static string R_OSA1 = "RS-OSA1";
        public static string R_OSA2 = "RS-OSA2";
        public static string R_OSA3 = "RS-OSA3";
        public static string R_OSA4 = "RS-OSA4";
        public static string R_OSA5 = "RS-OSA5";

        public static string L_IfSweep = "LS-If Sweep";
        public static string L_BackIfSweep = "LS-BackIf Sweep";
        public static string L_VmStep1 = "LS-Vm Step1";
        public static string L_VmStep2 = "LS-Vm Step2";
        public static string L_VmStep3 = "LS-Vm Step3";
        public static string L_VmStep1_Back = "LS-Vm Step1_Back";
        public static string L_VmStep2_Back = "LS-Vm Step2_Back";
        public static string L_VmStep3_Back = "LS-Vm Step3_Back";
        public static string L_VmSweep1 = "LS-Vm Sweep1";
        public static string L_VmSweep2 = "LS-Vm Sweep2";
        public static string L_VmSweep3 = "LS-Vm Sweep3";
        public static string L_SOASweep1 = "LS-SOA Sweep1";
        public static string L_SOASweep2 = "LS-SOA Sweep2";
        public static string L_SOASweep3 = "LS-SOA Sweep3";

        public static string L_OSA1 = "LS-OSA1";
        public static string L_OSA2 = "LS-OSA2";
        public static string L_OSA3 = "LS-OSA3";
        public static string L_OSA4 = "LS-OSA4";
        public static string L_OSA5 = "LS-OSA5";

        public static string FFH = "RS-FFH";
        public static string FFV = "RS-FFV";
        public static string L_FFH = "LS-FFH";
        public static string L_FFV = "LS-FFV";

        public static string TotalRank = "TotalDgv-Rank";
        public static string RightRank = "RightDgv-Rank";
        public static string LeftRank = "LeftDgv-Rank";
        public static string SumData = "AllData";

        #endregion

        public static List<string> StotageName = new List<string>();
        public static ModbusClient_Tcp modbusClient;
        public static bool IsDryRunMode = false;
        public static bool IsAutoRun = false;
        public static double AutoRunTotoalCount = 0;
        public static double AutoRunTotoalRankACount = 0;
        public static double AutoRunTotoalRankBCount = 0;
        public static double AutoRunTotoalRankCCount = 0;
        public static double AutoRunTotoalRankDCount = 0;
        public static double AutoRunTotoalRankECount = 0;
        public static double AutoRunTotoalRankFCount = 0;
        public static double AutoRunTotoalRankGCount = 0;
        public static double AutoRunTotoalRankHCount = 0;
        public static double AutoRunTotoalRankICount = 0;
        public static double AutoRunTotoalRankJCount = 0;
        public static double AutoRunTotoalRankKCount = 0;
        public static double AutoRunTotoalRankLCount = 0;
        public static double AutoRunTotoalRankMCount = 0;
        public static double AutoRunTotoalRankNCount = 0;
        public static double AutoRunTotoalRankOCount = 0;
        public static double AutoRunTotoalRankPCount = 0;
        public static double AutoRunTotoalNGCount = 0;
        public static double AutoRunTotoalLsCount = 0;
        public static double AutoRunTotalRightStationACount = 0;
        public static double AutoRunTotalRightStationBCount = 0;
        public static double AutoRunTotalRightStationARank1Count = 0;
        public static double AutoRunTotalRightStationBRank1Count = 0;
        public static double AutoRunTotalRightStationANGCount = 0;
        public static double AutoRunTotalRightStationBNGCount = 0;

        public static double AutoRunTotalLeftStationACount = 0;
        public static double AutoRunTotalLeftStationBCount = 0;
        public static double AutoRunTotalLeftStationARank1Count = 0;
        public static double AutoRunTotalLeftStationBRank1Count = 0;
        public static double AutoRunTotalLeftStationANGCount = 0;
        public static double AutoRunTotalLeftStationBNGCount = 0;
        public static List<LoadMultipleBar.MultipleBarModel> MultipleBars = new List<LoadMultipleBar.MultipleBarModel>();
        public static BindingSource Bs = new BindingSource();
        public static DataTable AllRankTable = new DataTable();
        public static Dictionary<string, DataTable> EachRankTable = new Dictionary<string, DataTable>();
        public static List<TestItemRankInfor> RankInforDeltial = new List<TestItemRankInfor>();
        public static Dictionary<string, string> TestItemMaxMinRange = new Dictionary<string, string>();

        public static SingleFishBoneParameter LoadFishBoneParam = new SingleFishBoneParameter();//add_by_yxg_20250618:新增上料鱼骨参数和下料鱼骨参数分离
        public static SingleFishBoneParameter UnLoadFishBoneParam = new SingleFishBoneParameter();

        #region 操作信息
        public static string DeviceInfor = "";
        public static string Wafer = "";
        public static string TypeString = "";
        public static string LotNo = "";
        public static string OpName = "";
        public static string Pn = "";//lmt
        public static string BarID = "";//LMT
        public static string SystemStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        public static string SystemFileStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        public static string DataSavePathString = "D:\\ProductionData";
        public static string DataSavePathString2 = "";
        // public static string DataBackUpPathString = "D:\\ProductionData\\Backup\\";
        public static string ConFigBackUpPath = "D:\\SystemConfigBackUp\\";
        public static string FishBoneConfigFilPath = "C:\\LIV\\Config\\FishBoneConfig.xml";
        public static string WafflePackConfigFilPath = "C:\\LIV\\Config\\WafflePackConfig.xml";



        public static DateTime PreStartWorkTime = Convert.ToDateTime(DateTime.Now.AddDays(-1).ToString("yyyy/MM/dd") + " 16:00");
        public static DateTime StartWorkTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd") + " 16:00");
        public static DateTime EndWorkTime = Convert.ToDateTime(DateTime.Now.AddDays(1).ToString("yyyy/MM/dd") + " 16:00");
        #endregion

        #region 相机通讯实列
        public static SocketClient LoadLocationClient = new SocketClient();
        public static SocketClient OCRClient = new SocketClient();
        public static SocketClient DownClient = new SocketClient();
        public static SocketClient LeftClient = new SocketClient();
        public static SocketClient UnLoadClient = new SocketClient();
        public static SocketSevre LoadLocationSever = new SocketSevre();
        public static SocketSevre RoughLoadLocationSever = new SocketSevre();
        public static SocketSevre OCRSever = new SocketSevre();
        public static SocketSevre DownSever = new SocketSevre();
        public static SocketSevre LeftSever = new SocketSevre();
        public static SocketSevre LeftRearSever = new SocketSevre();
        public static SocketSevre RightRearSever = new SocketSevre();
        public static SocketSevre ParmeterSever = new SocketSevre();
        public static SocketSevre UnLoadSever = new SocketSevre();
        // public static SocketSevre MidDownCamSever = new SocketSevre();
        #endregion

        #region 参数
        /// <summary>
        /// 设备参数保存路径
        /// </summary>
        public static string Path_Equipment_Setting = "c:\\LIV\\Config\\EquipmentSetting.xml";
        public static string Path_Profile_Setting = "c:\\LIV\\Config\\Profile.xml";
        public static string Path_System_Setting = "c:\\LIV\\Config\\SystemConfiguration.xml";
        public static string Path_System_StroageSetting = "c:\\LIV\\Config\\收纳配置.xml";
        public static string Path_System_LoadingSetting = "c:\\LIV\\Config\\上料配置.xml";
        public static FixPosition PosIni = new FixPosition();
        // public static Dictionary<DATAStation, System.Windows.Forms.DataGridView> ReslutView = new Dictionary<DATAStation, System.Windows.Forms.DataGridView>();
        /// <summary>
        /// 产品配置的文件夹
        /// </summary>
        public static DirectoryInfo ProductionCofigDir = new DirectoryInfo(STD_IFrameWork.cFrameWork.ApplicationConfiguration.FullName + "ProductionConfiguration\\");
        public static DirectoryInfo ProductionPosCofigDir = new DirectoryInfo(STD_IFrameWork.cFrameWork.ApplicationConfiguration.FullName + "ProductionConfiguration\\Pos\\");

        public static string TestPlanCofigPath = @"C:\LIV\Config\TestPlan\";
        /// <summary>
        /// Log的文件夹
        /// </summary>
        private static DirectoryInfo LogDir = new DirectoryInfo(STD_IFrameWork.cFrameWork.ApplicationLog.FullName + "AppLog\\");

        /// <summary>
        /// 系统设备的参数
        /// </summary>
        public static EquipmentSetting EquipSetting = null;
        /// <summary>
        /// 轴卡对象
        /// </summary>
        public static IAutomationDevice.IAxisControl AxisContorl = null;
        /// <summary>
        /// 条码枪
        /// </summary>
        public static Honywell LoadHonyWellHandler = new Honywell();
        /// <summary>
        /// Srecew右
        /// </summary>
        public static ScrewDriver_CH100 UnLoadScrewHandler = new ScrewDriver_CH100();
        /// <summary>
        /// Srecew左
        /// </summary>
        public static ScrewDriver_CH100 UnLoadScrewHandler2 = new ScrewDriver_CH100();
        /// <summary>
        /// Srecew右
        /// </summary>
        public static ScrewDriver_CH100 LoadScrewHandler = new ScrewDriver_CH100();
        /// <summary>
        /// Srecew左
        /// </summary>
        public static ScrewDriver_CH100 LoadScrewHandler2 = new ScrewDriver_CH100();
        /// <summary>
        /// 条码枪
        /// </summary>
        public static Honywell UnLoadHonyWellHandler = new Honywell();
        /// <summary>
        /// 系统参数
        /// </summary>
        public static LIV_Profile_Paramter ProfileParameter = new LIV_Profile_Paramter();
        public static WeifenLuo.WinFormsUI.Docking.DockPanel FrmdockPanel = new WeifenLuo.WinFormsUI.Docking.DockPanel();
        public static ucLog LogView = new ucLog();
        public static System.Windows.Forms.ListView AlramAyasizeTree = new System.Windows.Forms.ListView();
        public static SystemConfiguration SysIni = new SystemConfiguration();
        public static cAearSettingCollection SheetAreaCollectIni = new cAearSettingCollection();
        public static ProducConfiguration ProductIni = new ProducConfiguration();
        public static string ProductFilePath = null;
        public static bool IsLoadProductConfig = false;
        public static bool IsLoadProductConfig1 = false;
        public static bool IsLoadProductConfig2 = false;
        public static List<GlobleCorrelation> GlobleCorrelations = new List<GlobleCorrelation>();
        public static string Path_GlobleCorrelations = "C:\\LIV\\Config\\AllItemCorrFile.file";
        public static int LoadOcrCount = 0;

        #region Semight AAVS
        public static ProductionService productionService;
        public static AlarmInfo CurrentAlarmInfo = new AlarmInfo();
        #endregion

        /// <summary>
        /// 界面数量统计
        /// </summary>
        public static Dictionary<SheetName, SheetRank> SheetLiveInfor = new Dictionary<SheetName, SheetRank>();
        public static List<AlarmInfor> AlarmInfors = new List<AlarmInfor>();

        public static bool IsClearAllChips = false;
        public static bool IsOcrVerify = false;

        #region 机台运行状态
        public static PartStatus RightLoadToolAStatus = new PartStatus();
        public static PartStatus MidLoadToolBStatus = new PartStatus();
        public static PartStatus LeftUnLoadToolCStatus = new PartStatus();
        public static PartStatus RightRoationFront = new PartStatus();
        public static PartStatus RightRoationRear = new PartStatus();
        public static PartStatus LeftRoationFront = new PartStatus();
        public static PartStatus LeftRoationRear = new PartStatus();
        public static Dictionary<TrayDefineType, string> DataCollection = new Dictionary<TrayDefineType, string>();


        public static bool OutsideAlarm = false;
        public static MachineRunStatu RunStatus = MachineRunStatu.Stop;

        public static CameraRecInformation LoadCameraInformation = new CameraRecInformation();

        public static CameraRecInformation RightForntCameraInformation = new CameraRecInformation();

        public static CameraRecInformation LeftForntCameraInformation = new CameraRecInformation();

        public static CameraRecInformation RightRearCameraInformation = new CameraRecInformation();

        public static CameraRecInformation LeftRearCameraInformation = new CameraRecInformation();
        public static CameraRecInformation UnLoadCameraInformation = new CameraRecInformation();
        public static CameraRecInformation DownCameraInformation = new CameraRecInformation();
        public static CameraRecInformation MidDownCameraInformation = new CameraRecInformation();


        public static Dictionary<ChartType, System.Windows.Forms.DataVisualization.Charting.Chart> Graph = new Dictionary<ChartType, System.Windows.Forms.DataVisualization.Charting.Chart>();

        public static bool IsHigTestAStableEnd = false;
        public static bool IsHigTestBStableEnd = false;
        public static bool IsLowTestAStableEnd = false;
        public static bool IsLowTestBStableEnd = false;

        public static string HighTestATime = "";
        public static string HighTestBTime = "";
        public static string LowTestATime = "";
        public static string LowTestBTime = "";

        public static double HighTestATemprature;
        public static double HighTestBTemprature;
        public static double LowTestATemprature;
        public static double LowTestBTemprature;


        public static Algorithm_New RightAlgorithm = new Algorithm_New();
        public static Algorithm_New LeftAlgorithm = new Algorithm_New();
        public static string WatchTempStatus = "ON";

        #endregion



        #endregion

        public static NumericUpDown LoadRowNumValue = new NumericUpDown();
        public static NumericUpDown LoadColNumValue = new NumericUpDown();

        public static Dictionary<string, bool> CalculationItemCondition = new Dictionary<string, bool>();
        public static Dictionary<string, string> CalculationItemUserDefName = new Dictionary<string, string>();
        public static Dictionary<string, string> CalculationItemUnit = new Dictionary<string, string>();

        public static List<string> PostCalculationItemName = new List<string>();

        public static Dictionary<string, string> RightCalculationItemRank = new Dictionary<string, string>();
        public static Dictionary<string, string> LeftCalculationItemRank = new Dictionary<string, string>();

        //public static Algorithm RightAlgorithm = new Algorithm();
        //public static Algorithm LeftAlgorithm = new Algorithm();
        public static FrmPunp Punp = new FrmPunp();
        public static IShaftCard Rs485IO;//定义Rs485IO类,引入控制卡dll

        public static IStelightSMU.ISMU RightSMU;
        public static IStelightSMU.ISMU LeftSMU;


        public static TestPlanParmeter CurrentTestPlanParameter = new TestPlanParmeter();
        public static System.IO.DirectoryInfo MainTestPlanDir = new DirectoryInfo("C:\\LIV\\Config\\TestPlan\\");

        public static TestPlanMode CurrentRdTestPlan = new TestPlanMode();
        public static List<TestItemSpec> LstProductSpec = new List<TestItemSpec>();
        public static string RD_DataPath = "";
        public static string RD_DataBakPath = "";

        public static Dictionary<string, double> RightTestItem = new Dictionary<string, double>();
        public static Dictionary<string, double> LeftTestItem = new Dictionary<string, double>();

        public static Dictionary<string, List<string>> RightUITestInfor = new Dictionary<string, List<string>>();
        public static Dictionary<string, List<string>> LeftUITestInfor = new Dictionary<string, List<string>>();

        public static Dictionary<DATAStation, System.Windows.Forms.DataGridView> ReslutView =
            new Dictionary<DATAStation, System.Windows.Forms.DataGridView>();
        public static Dictionary<int, string> LoadVehicleDictionary = new Dictionary<int, string>();
        public static Dictionary<int, string> UnLoadVehicleDictionary = new Dictionary<int, string>();

        /// <summary>
        /// 上料平台线程
        /// </summary>
        public static Thread LoadCameraThread = null;
        /// <summary>
        /// 右搬运平台线程
        /// </summary>
        public static Thread LoadRightGantryThread = null;
        /// <summary>
        /// 右旋转平台线程
        /// </summary>
        public static Thread RightRoationThread = null;
        /// <summary>
        ///左旋转平台现场
        /// </summary>
        public static Thread LeftRoationThread = null;
        /// <summary>
        /// 中间搬运平台线程
        /// </summary>
        public static Thread MidGantryThread = null;
        /// <summary>
        /// 左搬运平台线程
        /// </summary>
        public static Thread UnLoadLeftGantry = null;
        /// <summary>
        /// 上料平台线程的状态
        /// </summary>
        public static LoadStationStatus LoadCameraStatus = LoadStationStatus.移动轴到拍照位置;
        public static LoadStationWorkingStatus LoadCameraWorkingStatus = LoadStationWorkingStatus.供给等待;
        /// <summary>
        /// 右搬运平台线程状态
        /// </summary>
        public static TransportStationStatus LoadRightGantryStatus = TransportStationStatus.移动到等待位置;
        /// <summary>
        /// 中间搬运平台线程状态
        /// </summary>
        public static TransportStationStatus MidGantryStatus = TransportStationStatus.移动到等待位置;
        /// <summary>
        /// 左搬运平台线程状态
        /// </summary>
        public static TransportStationStatus UnLoadLeftGantryStatus = TransportStationStatus.移动到等待位置;
        /// <summary>
        /// 右旋转平台线程状态
        /// </summary>
        public static RoationSatationSatatus RightRoationStatus = RoationSatationSatatus.等待位置;
        /// <summary>
        /// 左旋转平台线程状态
        /// </summary>
        public static RoationSatationSatatus LeftRoationStatus = RoationSatationSatatus.等待位置;
        /// <summary>
        /// 右测试工位线程状态
        /// </summary>
        public static TestStation RightTestStationStatus = TestStation.等待通知测试;
        /// <summary>
        /// 左测试工位线程状态
        /// </summary>
        public static TestStation LeftTestStationStatus = TestStation.等待通知测试;
        /// <summary>
        /// 下料平台状态
        /// </summary>
        public static UnLoadStatus UnLoadStationStatus = UnLoadStatus.通知上一站进行放料;

        public static Dictionary<string, string> UserDefineNameDic = new Dictionary<string, string>();

        public static Dictionary<double, double> PlimitCurVoltConvDic = new Dictionary<double, double>();

        public static HardWareCountInfor HardWareCount = new HardWareCountInfor();

        public static Dictionary<DATAStation, ucChart> LIVChart = new Dictionary<DATAStation, ucChart>();
        public static Dictionary<DATAStation, ucChart> FixturmChart = new Dictionary<DATAStation, ucChart>();

        public static double RightATargetTemp = 0;
        public static double RightBTargetTemp = 0;
        public static double LeftATargetTemp = 0;
        public static double LeftBTargetTemp = 0;

        public static bool Sheet1Use = false;
        public static bool Sheet2Use = false;
        public static bool Sheet3Use = false;
        public static bool Sheet4Use = false;

        public static string ProductName = "DemoTest";
        public static string ProductFullName;
        public static string TestPlanFullName;
        public static Dictionary<string, NumericUpDown> HardWareCountUI = new Dictionary<string, NumericUpDown>();
        private static string _CPU = string.Empty;
        public static int FixtureRowCount = 2;
        public static List<TestItemInformation> RightTestItemInfor = new List<TestItemInformation>();
        public static List<TestItemInformation> LeftTestItemInfor = new List<TestItemInformation>();
        public static List<TestItemInformation> TotalTestItemInfor = new List<TestItemInformation>();
        public static List<TestItemInformation> AllTestItemInfor = new List<TestItemInformation>();

        public static BindingSource BsRightTestItemInfor = new BindingSource();
        public static BindingSource BsLeftTestItemInfor = new BindingSource();
        public static BindingSource BsTotalTestItemInfor = new BindingSource();
        public static BindingSource BsAllTestItemInfor = new BindingSource();
        public static List<string> GlobelRankNewName = new List<string>();
        public static bool IsContinue = false;
        public static bool IsDoorOpen = false;

        /// <summary>
        /// 右平台温度目标值
        /// </summary>
        public static double RightTec = 0;
        public static bool IsMunualOp = false;
        public static string TestPlanName = string.Empty;
        public static double SoaVerifyWL = 0;
        public static double SoaVerifyPow = 0;
        /// <summary>
        /// 左平台温度目标值
        /// </summary>
        public static double LeftTec = 0;
        public static bool EnableLeftTest = false;

        private static DateTime TECLastRecordTime = DateTime.Now;
        private static DateTime PrLastRecordTime = DateTime.Now;
        public static double _TempValue = 25;
        public static double _HumiValue = 40;
        public static bool IsJudgkillCurrentProduct = false;
        public static Dictionary<string, bool> TotalCalculationItem = new Dictionary<string, bool>();

        #region Summary
        public const string ColNx1 = "tester";
        public const string ColNx2 = "LOT";
        public const string ColNx3 = "Wafer";

        public static string[] ColArray = new string[20];
        public static string[] LIVRawDataName = new[] { "If[mA]", "PoFront[mW]", "SEFront[W/A]", "PoBack[mW]", "SEBack[W/A]", "Vf[V]", "Rd[ohm]" };
        public static string[] EARawDataName = new[] { "Voltage[V]", "FrontPower[mW]", "ATT[dB]", "Current[mA]", "Dex[W/V]", "EA_Rm[ohm]", "BackPower[mW]" };
        public static string[] SOARawDataName = new[] { "If[mA]", "PoFront[mW]", "PoBack[mW]", "Vf[V]" };
        public static string[] OSARawDataName = new[] { "Wvl[nm]", "WvPo[dBm]" };
        public static string[] FFPRawDataName = new[] { "Pos[Angle]", "ReadValue[uW]", "FitValue[uW]", "Integration", };
        public const string Col0 = "Left Result";
        public const string Col1 = "Right Result";
        public const string Col2 = "Rank";
        //public const string Col21 = "Rank_L";
        //public const string Col22 = "Rank_R";
        public const string Col3 = "JudgPlan";
        public const string Col4 = "OCR";
        public const string Col41 = "AutoOCR";//20250724by_yxg
        public const string Col5 = "SER";
        public const string ColN1 = "Tc1";
        public const string ColN2 = "Tc2";
        public const string ColN3 = "Ta";
        public const string ColN4 = "SupplyX";
        public const string ColN5 = "SupplyY";
        public const string ColN6 = "Supplyθ";
        public const string ColN7 = "RegistNo";
        public const string ColN8 = "ColNo";
        public const string ColN9 = "ChildNo";
        public const string ColN10 = "Storage";
        public const string ColN11 = "Storage Area";
        public const string ColN12 = "Storage Position";
        public const string ColN13 = "Storage X-axis";
        public const string ColN14 = "Storage Y-axis";
        public const string ColN15 = "PinPress";
        public const string ColN151 = "PinPress2";
        public const string ColN16 = "Operation";
        public const string ColN161 = "Operation2";
        public const string ColN17 = "StartTime";
        public const string ColN18 = "EndTime";
        public const string ColN19 = "LoadType";
        public const string ColN20 = "LoadSlot";
        public const string ColN21 = "LoadFixtureSN";
        //public const string ColN211 = "LoadFixtureSN";//记录上料鱼骨的测高值

        public const string ColN22 = "LoadRow";
        public const string ColN23 = "LoadCol";
        public const string ColN24 = "UnloadType";
        public const string ColN25 = "UnloadSlot";
        public const string ColN26 = "UnloadFixtureSN";
        public const string ColN27 = "UnloadRow";
        public const string ColN28 = "UnloadCol";
        // zxf 20250116
        public const string ColN29 = "SerialNumber";
        public const string ColN30 = "TestLevel";
        public const string ColN31 = "Elnum";
        public const string ColN32 = "TesterID";
        public const string ColN33 = "SpecDocNo";
        public const string ColN34 = "ProgRev";
        public const string ColN35 = "ProgDate";
        public const string ColN36 = "OperatorID";
        public const string ColN37 = "PartNumber";
        public const string ColN38 = "ProductFamily";
        public const string ColN39 = "TestRecipeName";
        public const string ColN40 = "TestRecipeRev";
        public const string ColN41 = "SpecRev";
        public const string ColN42 = "MESLot";
        public const string ColN43 = "WaferID";
        public const string ColN44 = "DiscDate";
        public const string ColN45 = "DiscTime";
        public const string ColN46 = "Fixt_temp";
        public const string ColN47 = "FailureCode";
        public const string ColN48 = "WorkOrd";
        public const string ColN49 = "BarID";
        public const string NgRate = "NG率";
        public const int num = 5; // 
        public const string strFormat = ",,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,";
        public static bool IsTotalDataExporting = false;

        public static List<Dictionary<string, double>> ExportAllTmpDic = new List<Dictionary<string, double>>();
        public static List<cPartInformation> ExportAllTmp = new List<cPartInformation>();

        #endregion

        #region HardWare
        /// <summary>
        /// 控制温度
        /// </summary>
        public static Dictionary<WorkStation, TCM1031> Tcm1031 = new Dictionary<WorkStation, TCM1031>();

        public static Dictionary<WorkStation, double> TcmTempture = new Dictionary<WorkStation, double>();

        public static System.IO.Ports.SerialPort OSALightSwitchHandle = new System.IO.Ports.SerialPort();

        public static System.IO.Ports.SerialPort LowLightSwitchHandle = new System.IO.Ports.SerialPort();

        public static System.IO.Ports.SerialPort HighLightSwitchHandle = new System.IO.Ports.SerialPort();

        public static Dictionary<string, ILightController> LightControl = new Dictionary<string, ILightController>();
        public static Hardware.Composition.LightSceneManager LightScenes =
            new Hardware.Composition.LightSceneManager(definition =>
                Hardware.Composition.LightControllerFactory.CreateManaged(definition.Protocol));
        public static Hardware.Composition.LightCaptureGate LightCaptureGate =
            new Hardware.Composition.LightCaptureGate(LightScenes);
        public static cMovetemControl LensControl = new cMovetemControl();

        public static Dictionary<DATAStation, IOSA> OSADriver = new Dictionary<DATAStation, IOSA>();
        #endregion


        public static bool IsOCRRecve = false;

        public static bool IsUnLoadLocationRecve = false;

        private static object StatisticsInforObj = new object();
        public static DataGridView DgvStatisticsInfor = new DataGridView();

        public static int OCRNGCount = 0;
        public static int NGCountContiuns = 0;
        public static int RightANGCountContiuns = 0;
        public static int RightBNGCountContiuns = 0;
        public static int LeftANGCountContiuns = 0;
        public static int LeftBNGCountContiuns = 0;

        #endregion


        #region CPU
        public static string GetCpuInfo()
        {
            if (_CPU != string.Empty) return _CPU;
            string cpuInfo = "";
            try
            {
                using (ManagementClass cimobject = new ManagementClass("Win32_Processor"))
                {
                    ManagementObjectCollection moc = cimobject.GetInstances();

                    foreach (ManagementObject mo in moc)
                    {
                        cpuInfo = mo.Properties["ProcessorId"].Value.ToString();
                        mo.Dispose();
                    }
                }
            }
            catch (Exception)
            {

            }
            _CPU = cpuInfo.ToString();
            return cpuInfo.ToString();
        }

        #endregion

        #region ComFun
        static List<DataColumn> GetColumns(List<Dictionary<string, double>> dictionaries)
        {
            var columns = new List<DataColumn>();
            var dictWithMostKeys = GetDictionaryWithMostKeys(dictionaries);
            var dataColumns = GetDataColumns(dictWithMostKeys);
            foreach (var column in dataColumns)
                columns.Add(column);

            return columns;
        }


        static IEnumerable<DataColumn> GetDataColumns(Dictionary<string, double> dictionary)
        {
            return dictionary.Select(c => new DataColumn(c.Key, c.Value == null ? typeof(string) : c.Value.GetType()));
        }
        static Dictionary<string, double> GetDictionaryWithMostKeys(List<Dictionary<string, double>> dictionaries)
        {
            var maxKeySum = dictionaries.Select(dictionary => dictionary.Count).Max();
            return dictionaries.First(dictionary => dictionary.Count == maxKeySum);
        }

        static List<object[]> GetObjectArrays(List<Dictionary<string, double>> dictionaries, DataColumnCollection columns)
        {
            var arrays = new List<object[]>();
            foreach (var dictionary in dictionaries)
            {
                var rowValues = new object[columns.Count];
                foreach (var valuePair in dictionary)
                    rowValues[columns.IndexOf(valuePair.Key)] = valuePair.Value;
                arrays.Add(rowValues);
            }

            return arrays;
        }
        public static byte[] ObjectToBytes(object obj)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                IFormatter formatter = new BinaryFormatter(); formatter.Serialize(ms, obj); return ms.GetBuffer();
            }
        }
        /// <summary> 
        /// 将一个序列化后的byte[]数组还原         
        /// </summary>
        /// <param name="Bytes"></param>         
        /// <returns></returns> 
        public static object BytesToObject(byte[] Bytes)
        {
            using (MemoryStream ms = new MemoryStream(Bytes))
            {
                IFormatter formatter = new BinaryFormatter(); return formatter.Deserialize(ms);
            }
        }
        /// <summary>
        /// 将文件转换为byte数组
        /// </summary>
        /// <param name="path">文件地址</param>
        /// <returns>转换后的byte数组</returns>
        public static byte[] File2Bytes(string path)
        {
            if (!System.IO.File.Exists(path))
            {
                return new byte[0];
            }

            FileInfo fi = new FileInfo(path);
            byte[] buff = new byte[fi.Length];

            FileStream fs = fi.OpenRead();
            fs.Read(buff, 0, Convert.ToInt32(fs.Length));
            fs.Close();

            return buff;
        }
        #endregion

        #region Mdb %& Summary
        #region SearchProductInfoTest相关调用

        private static void AddTableColumns(ref List<string> LstDic, ref List<MDBTestCal> TestCal, List<string> dbfilepath, ref DataTable inforTable)
        {

            inforTable.Columns.Add(Col0);
            inforTable.Columns.Add(Col1);
            inforTable.Columns.Add(Col2);
            //inforTable.Columns.Add(Col21);
            //inforTable.Columns.Add(Col22);
            inforTable.Columns.Add(Col3);
            inforTable.Columns.Add(Col4);
            inforTable.Columns.Add(Col41);
            inforTable.Columns.Add(ColN16);
            inforTable.Columns.Add(ColN161);
            inforTable.Columns.Add(ColN17);
            inforTable.Columns.Add(ColN19);
            //if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone)
            {
                inforTable.Columns.Add(ColN21);
                inforTable.Columns.Add(ColN20);
            }
            // else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
            {
                inforTable.Columns.Add(ColN22);
                inforTable.Columns.Add(ColN23);
            }

            inforTable.Columns.Add(Col5);
            inforTable.Columns.Add(ColN15);
            inforTable.Columns.Add(ColN151);

            // zxf 20250116
            inforTable.Columns.Add(ColN29);
            inforTable.Columns.Add(ColN30);
            inforTable.Columns.Add(ColN31);
            inforTable.Columns.Add(ColN32);
            inforTable.Columns.Add(ColN33);
            inforTable.Columns.Add(ColN34);
            inforTable.Columns.Add(ColN35);
            inforTable.Columns.Add(ColN36);

            inforTable.Columns.Add(ColN38);
            inforTable.Columns.Add(ColN39);
            inforTable.Columns.Add(ColN40);
            inforTable.Columns.Add(ColN41);

            inforTable.Columns.Add(ColN43);
            inforTable.Columns.Add(ColN44);
            inforTable.Columns.Add(ColN45);
            inforTable.Columns.Add(ColN46);
            inforTable.Columns.Add(ColN42);//MESLot
            inforTable.Columns.Add(ColN37);//partNum
            inforTable.Columns.Add(ColN48);//WorkOder
            inforTable.Columns.Add(ColN49);//BarID
            try
            {
                DataSet dds = null;
                for (int i = 0; i < dbfilepath.Count; i++)
                {
                    using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath[i]))
                    {
                        conn.Open();
                        OleDbCommand com = conn.CreateCommand();
                        string sql = "select  * from  Others ";
                        OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                        dds = new DataSet();
                        od.Fill(dds);
                        conn.Close();
                    }
                    if (dds != null && dds.Tables[0].Rows[0][4] != null) break;
                }

                if (dds == null) return;

                byte[] tmp = (byte[])dds.Tables[0].Rows[0][4];
                TestPlanParmeter plan = new TestPlanParmeter();
                if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref plan, GlobalTool.GetLocalFile(tmp, "TestPlan-Export")))
                {
                    for (int i = 0; i < plan.TestItemList.Count; i++)
                    {
                        string[] items = plan.TestItemList[i].Split(',');
                        try
                        {
                            MDBTestCal tmpcal = new MDBTestCal
                            {
                                UserName = items[1].Replace(" ", ""),
                                StelightName = items[2],
                                Unit = items[3],
                            };

                            if (!CheckTestItemEnable(GlobalTool.CurrentTestPlanParameter, items[2])) continue;

                            if (inforTable.Columns.Contains(tmpcal.UserName.ToString()) == false)
                            {
                                inforTable.Columns.Add(tmpcal.UserName.ToString(), typeof(double));
                                LstDic.Add(tmpcal.UserName.ToString());
                                TestCal.Add(tmpcal);
                            }
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(string.Format("获取测试项目失败：{0}", new object[] { exp.Message }),
                    string.Format("Failed to obtain test project：{0}", new object[] { exp.Message }), Color.Red);

            }

            inforTable.Columns.Add(ColN1);
            inforTable.Columns.Add(ColN2);
            inforTable.Columns.Add(ColN3);
            /*
            inforTable.Columns.Add(ColN4);
            inforTable.Columns.Add(ColN5);
            inforTable.Columns.Add(ColN6);
            inforTable.Columns.Add(ColN7);
            inforTable.Columns.Add(ColN8);
            inforTable.Columns.Add(ColN9);
            inforTable.Columns.Add(ColN10);
            inforTable.Columns.Add(ColN11);
            inforTable.Columns.Add(ColN12);
            inforTable.Columns.Add(ColN13);
            inforTable.Columns.Add(ColN14);
            */
            inforTable.Columns.Add(ColN24);
            //if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
            {
                inforTable.Columns.Add(ColN26);
                inforTable.Columns.Add(ColN25);
            }
            //else if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack)
            {
                inforTable.Columns.Add(ColN27);
                inforTable.Columns.Add(ColN28);
            }

            inforTable.Columns.Add(ColN18);
            inforTable.Columns.Add(ColN47);

            for (int i = 0; i < CurrentTestPlanParameter.VectorParamneters.Count; i++)
            {
                inforTable.Columns.Add(CurrentTestPlanParameter.VectorParamneters[i].VectorName);
            }
            for (int i = 0; i < CurrentTestPlanParameter.VectorParamneters.Count; i++)
            {
                inforTable.Columns.Add(CurrentTestPlanParameter.VectorParamneters[i].VectorName+"_L");
            }
        }

        private static void ExtractData(List<MDBTestCal> TestCal, ref DataTable inforTable)
        {
            object[] InforDataArray = new object[inforTable.Columns.Count];

            for (int i = 0; i < ExportAllTmp.Count; i++)
            {
                var tmp = ExportAllTmp[i];
                var TmpDic = ExportAllTmpDic[i];

                InforDataArray = new object[inforTable.Columns.Count];

                for (int j = 0; j < InforDataArray.Length; j++)
                {
                    var ColName = inforTable.Columns[j].ColumnName;
                    try
                    {
                        switch (ColName)
                        {
                            case Col0:
                                {
                                    bool Right_Isok = true;
                                    bool Leftisok = true;
                                    if (CurrentTestPlanParameter.EnableFalureCode_LS)
                                    {
                                        Leftisok = tmp.FailureCode_L == string.Empty ? true : false;
                                    }
                                    else
                                    {
                                        Leftisok = tmp.LeftTestReslut == eTestReslut.Pass ? true : false;
                                    }
                                    if (CurrentTestPlanParameter.EnableFalureCode_RS)
                                    {
                                        Right_Isok = tmp.FailureCode == string.Empty ? true : false;
                                    }
                                    else
                                    {
                                        Right_Isok = tmp.RightTestReslut == eTestReslut.Pass ? true : false;
                                    }
                                    string lsResult = Leftisok == true ? "Passed" : "Failed";
                                    InforDataArray[j] = Right_Isok == true ? lsResult : "";
                                }
                                break;
                            case Col1:
                                {
                                    bool Right_Isok = true;
                                    if (CurrentTestPlanParameter.EnableFalureCode_RS)
                                    {
                                        Right_Isok = tmp.FailureCode == string.Empty ? true : false;
                                    }
                                    else
                                    {
                                        Right_Isok = tmp.RightTestReslut == eTestReslut.Pass ? true : false;
                                    }
                                    Right_Isok = tmp.FailureCode == string.Empty ? true : false;
                                    InforDataArray[j] = Right_Isok == true ? "Passed" : "Failed";
                                }
                                break;
                            case Col2:
                                InforDataArray[j] = tmp.TotalBinCode;
                                break;
                            case Col3:
                                InforDataArray[j] = tmp.JustPlan;
                                break;
                            case Col4:
                                InforDataArray[j] = tmp.SN;
                                if (tmp.SN != null && tmp.SN.Length > 0 && tmp.SN.Substring(0, 1) == "0")
                                {
                                    InforDataArray[j] = "\t" + tmp.SN;
                                }
                                else
                                {
                                    InforDataArray[j] = tmp.SN;
                                }
                                break;
                            case Col41:
                                InforDataArray[j] = tmp.AutoSN;
                                break;
                            case Col5:
                                InforDataArray[j] = tmp.Index;
                                break;

                            case ColN1:
                                InforDataArray[j] = tmp.Tc1.ToString();
                                break;
                            case ColN2:
                                InforDataArray[j] = tmp.Tc2.ToString();
                                break;
                            case ColN3:
                                InforDataArray[j] = 0;
                                break;
                            case ColN4:
                                InforDataArray[j] = 0;
                                break;
                            case ColN5:
                                InforDataArray[j] = 0;
                                break;
                            case ColN6:
                                InforDataArray[j] = 0;
                                break;
                            case ColN7:
                                InforDataArray[j] = tmp.Index;
                                break;
                            case ColN8:
                                InforDataArray[j] = 0;
                                break;
                            case ColN9:
                                InforDataArray[j] = 0;
                                break;
                            case ColN10:
                                InforDataArray[j] = tmp.StorageName;
                                break;
                            case ColN11:
                                InforDataArray[j] =
                                    "Area" + tmp.StorageArea.Substring(2, tmp.StorageArea.Length - 2);
                                break;
                            case ColN12:
                                InforDataArray[j] = (tmp.StorageRow * 50 + tmp.StorageCol).ToString();
                                break;
                            case ColN13:
                                InforDataArray[j] = tmp.StorageCol;
                                break;
                            case ColN14:
                                InforDataArray[j] = tmp.StorageRow;
                                break;
                            case ColN15:
                                InforDataArray[j] = tmp.PinPress;
                                break;
                            case ColN151:
                                InforDataArray[j] = tmp.PinPress2;
                                break;
                            case ColN16:
                                InforDataArray[j] = tmp.Operation;
                                break;
                            case ColN161:
                                InforDataArray[j] = tmp.Operation_L;
                                break;
                            case ColN17:
                                InforDataArray[j] = tmp.StartTime.ToString("yyyy/MM/dd HH:mm:ss:fff");
                                break;
                            case ColN18:
                                InforDataArray[j] = tmp.EndTime.ToString("yyyy/MM/dd HH:mm:ss:fff");
                                break;
                            case ColN19:
                                InforDataArray[j] = tmp.loadLoactionType == null ? "" : tmp.loadLoactionType.ToString();
                                break;
                            case ColN20:
                                InforDataArray[j] = tmp.SlotNo;
                                break;
                            case ColN21:
                                InforDataArray[j] = tmp.FixtureBarcode;
                                break;
                            case ColN22:
                                InforDataArray[j] = tmp.SuppyRow;
                                break;
                            case ColN23:
                                InforDataArray[j] = tmp.SuppyCol;
                                break;
                            case ColN24:
                                InforDataArray[j] = tmp.unLoadLoactionType == null ? "" : tmp.unLoadLoactionType.ToString();
                                break;
                            case ColN25:
                                InforDataArray[j] = tmp.UnLoadSlotNo;
                                break;
                            case ColN26:
                                InforDataArray[j] = tmp.UnLoadFixtureBarcode;
                                break;
                            case ColN27:
                                InforDataArray[j] = tmp.StorageRow;
                                break;
                            case ColN28:
                                InforDataArray[j] = tmp.StorageCol;
                                break;
                            case ColN29:
                                InforDataArray[j] = tmp.SerialNumber;
                                break;
                            case ColN30:
                                InforDataArray[j] = tmp.TestLevel;
                                break;
                            case ColN31:
                                InforDataArray[j] = tmp.Elnum;
                                break;
                            case ColN32:
                                InforDataArray[j] = tmp.TesterID;
                                break;
                            case ColN33:
                                InforDataArray[j] = tmp.SpecDocNo;
                                break;
                            case ColN34:
                                InforDataArray[j] = tmp.ProgRev;
                                break;
                            case ColN35:
                                InforDataArray[j] = tmp.ProgDate;
                                break;
                            case ColN36:
                                InforDataArray[j] = tmp.OperatorID;
                                break;
                            case ColN37:
                                InforDataArray[j] = tmp.PartNumber;
                                break;


                            case ColN38:
                                InforDataArray[j] = tmp.ProductFamily;
                                break;
                            case ColN39:
                                InforDataArray[j] = tmp.TestRecipeName;
                                break;
                            case ColN40:
                                InforDataArray[j] = tmp.TestRecipeRev;
                                break;
                            case ColN41:
                                InforDataArray[j] = tmp.SpecRev;
                                break;
                            case ColN42:
                                InforDataArray[j] = tmp.MesLot;
                                break;
                            case ColN43:
                                InforDataArray[j] = tmp.WaferID;
                                break;
                            case ColN44:
                                InforDataArray[j] = tmp.DiscDate;
                                break;
                            case ColN45:
                                InforDataArray[j] = tmp.DiscTime;
                                break;
                            case ColN46:
                                InforDataArray[j] = tmp.Fixt_temp;
                                break;
                            case ColN47:
                                InforDataArray[j] = tmp.NgInfo;
                                break;
                            /* inforTable.Columns.Add(ColN42);//MESLot
   inforTable.Columns.Add(ColN37);//partNum
   inforTable.Columns.Add(ColN48);//WorkOder
   inforTable.Columns.Add(ColN49);//BarID*/
                            case ColN48:
                                InforDataArray[j] = tmp.Workorder;
                                break;
                            case ColN49:
                                InforDataArray[j] = "";
                                break;
                            default:
                                {
                                    var item = TestCal.Find(e => e.UserName == ColName);
                                    if (item == null)
                                    {
                                        InforDataArray[j] = -9999;
                                    }
                                    else
                                    {
                                        if (TmpDic.ContainsKey(item.StelightName))
                                        {
                                            InforDataArray[j] = TmpDic[item.StelightName];
                                        }
                                    }


                                    break;
                                }
                        }
                    }
                    catch (Exception e)
                    {
                        InforDataArray[j] = "-9999";
                    }
                }
                try
                {
                    InforDataArray[InforDataArray.Length - 4 * 2 + 0] = tmp.VectorValue1;
                    InforDataArray[InforDataArray.Length - 4 * 2 + 1] = tmp.VectorValue2;
                    InforDataArray[InforDataArray.Length - 4 * 2 + 2] = tmp.VectorValue3;
                    InforDataArray[InforDataArray.Length - 4 * 2 + 3] = tmp.VectorValue4;
                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor("Vector数据导出异常：" + ex.Message, "Vector data export exception：" + ex.Message, Color.Red);
                }

                try
                {

                    InforDataArray[InforDataArray.Length - 4 + 0] = tmp.VectorValue1_L;
                    InforDataArray[InforDataArray.Length - 4 + 1] = tmp.VectorValue2_L;
                    InforDataArray[InforDataArray.Length - 4 + 2] = tmp.VectorValue3_L;
                    InforDataArray[InforDataArray.Length - 4 + 3] = tmp.VectorValue4_L;
                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor("Vector_L数据导出异常：" + ex.Message, "Vector_L data export exception：" + ex.Message, Color.Red);
                }

                inforTable.Rows.Add(InforDataArray);
            }
        }
 
        /// <summary>
        /// 准备统计相关的信息
        /// </summary>
        /// <param name="dbfilepath"></param>
        /// <param name="inforTable"></param>
        /// <param name="inforRankdata"></param>
        /// <param name="dicRanks"></param>
        /// <param name="dicRankNum"></param>
        private static void ExtractInfo(string dbfilepath, ref DataTable inforTable, ref List<List<object>> inforRankdata, ref Dictionary<string, List<string>> dicRanks, ref Dictionary<string, List<object>> dicRankNum, ref Dictionary<string, TestItemSpec> dicProductSpec)
        {
            //List<List<object>> inforRankdata = new List<List<object>>();
            //Dictionary<string, List<string>> dicRanks = new Dictionary<string, List<string>>(); // RankA~P的项目信息及参数
            //Dictionary<string, List<object>> dicRankNum = new Dictionary<string, List<object>>(); // 统计rankA~P的符合范围的数据数量

            Dictionary<string, DataTable> _EachRankTable = new Dictionary<string, DataTable>();
            DataTable RankTable = new DataTable();
            DataSet dss = new DataSet();
            using (OleDbConnection conn =
                new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath))
            {
                conn.Open();
                OleDbCommand com = conn.CreateCommand();
                string sql = "select  * from  RankSetting ";
                OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                od.Fill(dss);
                conn.Close();
            }
            RankTable = dss.Tables[0];

            string[] arrayRankName = Enum.GetNames(typeof(RankName));
            for (int i = 0; i < arrayRankName.Length; i++)
            {
                if (arrayRankName[i] == RankName.NoUsed.ToString()) continue;
                if (arrayRankName[i] == RankName.NG.ToString()) continue;
                DataTable tab = new DataTable();
                tab = RankTable.DefaultView.ToTable(false,
                    new string[]
                    {
                                "项目" + (i + 1).ToString(), "判定" + (i + 1).ToString(),
                                arrayRankName[i] + "_下限", arrayRankName[i] + "_上限"
                    });

                DataRow[] rows = tab.Select("判定" + (i + 1).ToString() + "=true");
                DataTable t = tab.Clone();
                t.Rows.Clear();

                List<string> rankList = new List<string>();
                for (int n = 0; n < rows.Count(); n++)
                {
                    string key = rows[n].ItemArray[0].ToString();
                    t.Rows.Add(rows[n].ItemArray);
                    rankList.Add($"{key},{rows[n].ItemArray[1]},{rows[n].ItemArray[2]},{rows[n].ItemArray[3]}");
                    if (dicProductSpec.ContainsKey(key))
                    {
                        dicProductSpec[key].ModifySpec((double)rows[n].ItemArray[3], (double)rows[n].ItemArray[2]);
                    }
                    else
                    {
                        dicProductSpec.Add(key, new TestItemSpec { TestItemName = key, IsJudg = (bool)rows[n].ItemArray[1], UpperSpec = (double)rows[n].ItemArray[3], LowerSpec = (double)rows[n].ItemArray[2] });
                    }
                }

                _EachRankTable.Add(
                    ((RankName)Enum.Parse(typeof(RankName), arrayRankName[i])).ToString(),
                    t);

                dicRanks.Add(arrayRankName[i], rankList);
                dicRankNum.Add(arrayRankName[i], new List<object>());
            }

            #region 新加

            // 检查dicProductSpec没有则添加
            for (int i = 0; i < GlobalTool.RankInforDeltial.Count; i++)
            {
                if (dicProductSpec.ContainsKey(GlobalTool.RankInforDeltial[i]._TestItem)) continue;

                List<string> rankList = new List<string>();
                double max = -999999, min = 999999;
                for (int k = 0; k < GlobalTool.RankInforDeltial[i]._RankCfg.Count; k++)
                {
                    string strRank = GlobalTool.RankInforDeltial[i]._RankCfg[k].RankName.ToString();
                    max = Math.Max(max, GlobalTool.RankInforDeltial[i]._RankCfg[k].MaxValue);
                    min = Math.Min(min, GlobalTool.RankInforDeltial[i]._RankCfg[k].MinValue);
                    rankList.Add($"{GlobalTool.RankInforDeltial[i]._TestItem},true,{GlobalTool.RankInforDeltial[i]._RankCfg[k].MinValue},{GlobalTool.RankInforDeltial[i]._RankCfg[k].MaxValue}");
                }

                dicProductSpec.Add(GlobalTool.RankInforDeltial[i]._TestItem, new TestItemSpec { TestItemName = GlobalTool.RankInforDeltial[i]._TestItem, IsJudg = true, UpperSpec = max, LowerSpec = min });
            }

            // 检查dicRanks没有则添加
            for (int i = 0; i < GlobalTool.RankInforDeltial.Count; i++)
            {
                for (int k = 0; k < GlobalTool.RankInforDeltial[i]._RankCfg.Count; k++)
                {
                    string strRank = GlobalTool.RankInforDeltial[i]._RankCfg[k].RankName.ToString();
                    if (dicRanks.ContainsKey(strRank))
                    {
                        string testItem = dicRanks[strRank].Find(x => x.Contains(GlobalTool.RankInforDeltial[i]._TestItem));
                        if (string.IsNullOrEmpty(testItem))
                        {
                            dicRanks[strRank].Add($"{GlobalTool.RankInforDeltial[i]._TestItem},true,{GlobalTool.RankInforDeltial[i]._RankCfg[k].MinValue},{GlobalTool.RankInforDeltial[i]._RankCfg[k].MaxValue}");
                        }
                    }
                }
            }

            #endregion

            dicRankNum.Add(RankName.NG.ToString(), new List<object>()); // 添加ng 用来统计NG数量
            dicRankNum.Add(NgRate, new List<object>()); // 添加NgRate

            inforRankdata.Clear();
            for (int n = 0; n < _EachRankTable.Keys.ToArray().Length; n++)
            {
                string key = _EachRankTable.Keys.ToArray()[n];
                inforRankdata.Add(new List<object>());
                for (int i = 0; i < inforTable.Columns.Count; i++)
                {
                    string colName = inforTable.Columns[i].ColumnName;
                    //if (colName == "ER.Max_2")
                    //{
                    //}

                    var ItemRow = _EachRankTable[_EachRankTable.Keys.ToArray()[n]]
                        .Select("项目" + (n + 1).ToString() + "='" + colName + "'");
                    if (ItemRow.Count() == 0)
                    {
                        if (colName == "OCR")
                        {
                            inforRankdata[inforRankdata.Count - 1]
                                .Add(_EachRankTable.Keys.ToArray()[n] + "-Judg");
                        }
                        else
                        {
                            #region 新加

                            // 检查ItemRow没有但GlobalTool.RankInforDeltial中有则添加
                            TestItemRankInfor testItemRankInfor = GlobalTool.RankInforDeltial.Find(x => x._TestItem == colName);
                            if (testItemRankInfor != null)
                            {
                                RankCfg rankCfg = testItemRankInfor._RankCfg.Find(x => x.RankName.ToString() == key);
                                if (rankCfg != null)
                                {
                                    inforRankdata[inforRankdata.Count - 1].Add($"{rankCfg.MinValue}~{rankCfg.MaxValue}");
                                    continue;
                                }
                            }

                            #endregion

                            inforRankdata[inforRankdata.Count - 1].Add("");
                        }
                    }
                    else
                    {
                        if (Convert.ToBoolean(ItemRow[0]["判定" + (n + 1).ToString()]))
                        {
                            var low = ItemRow[0][_EachRankTable.Keys.ToArray()[n] + "_下限"];
                            var upper = ItemRow[0][_EachRankTable.Keys.ToArray()[n] + "_上限"];
                            inforRankdata[inforRankdata.Count - 1].Add(
                                ItemRow[0][_EachRankTable.Keys.ToArray()[n] + "_下限"] + "~" +
                                ItemRow[0][_EachRankTable.Keys.ToArray()[n] + "_上限"]);
                        }
                        else
                        {
                            inforRankdata[inforRankdata.Count - 1].Add("");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 统计rank范围内数据的数量（NG = Total - rankTotal）
        /// </summary>
        /// <param name="inforTable"></param>
        /// <param name="dicRanks"></param>
        /// <param name="userName"></param>
        /// <param name="rowCount"></param>
        /// <param name="dicRankNum"></param>
        private static void StatisticsRankNum(DataTable inforTable, Dictionary<string, List<string>> dicRanks, string userName, int rowCount, ref Dictionary<string, List<object>> dicRankNum)
        {
            try
            {
                // 统计在指定rank范围内的数据的数量
                DataTable dtRank = inforTable.Clone();
                string lastRank = string.Empty;
                int totalRankNum = 0;

                for (int r = 0; r < dicRankNum.Count; r++)
                {
                    string key = dicRankNum.Keys.ToList()[r];
                    if (key == RankName.NG.ToString() || key == NgRate) continue;

                    string rank = dicRanks[key].Find(x => x.Contains(userName));
                    if (!(!string.IsNullOrEmpty(rank) && (lastRank != rank)))
                    {
                        dicRankNum[key].Add("0");
                        continue;
                    }

                    double lower = 0;
                    double upper = 0;
                    var splitString = rank.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                    if (!(splitString.Length > 2))
                    {
                        dicRankNum[key].Add("0");
                        continue;
                    }

                    if (!(double.TryParse(splitString[2], out lower) && double.TryParse(splitString[3], out upper)))
                    {
                        dicRankNum[key].Add("0");
                        continue;
                    }

                    try
                    {
                        lastRank = rank;
                        string strExpression = $"{userName} >= {lower} and {userName} <= {upper}";
                        string strExpression2 = $"{userName} < {lower} or {userName} > {upper}";
                        int num = 0;
                        DataRow[] rows = new DataRow[0];
                        if (r == 0)
                        {
                            num = inforTable.Select(strExpression).Length;
                            rows = inforTable.Select(strExpression2);
                        }
                        else
                        {
                            num = dtRank.Select(strExpression).Length;
                            rows = dtRank.Select(strExpression2);
                        }

                        totalRankNum += num;
                        dicRankNum[key].Add(num < 1 ? "0" : num.ToString());
                        if (rows?.Length > 0) dtRank = rows.CopyToDataTable(); // 不在此rank内的数据
                    }
                    catch (Exception ex)
                    {
                        dicRankNum[key].Add("0");
                        //MyMessageBox.Show("测试项的名称不能有空格，否则会报错!");
                    }
                }

                dicRankNum[RankName.NG.ToString()].Add(totalRankNum == 0 ? 0 : (rowCount - totalRankNum));
                //double ngRate = Math.Round((double)((rowCount - totalRankNum) * 1.0 / rowCount * 100), 3);
                double ngRate = Math.Round((rowCount - totalRankNum) * 1.0 / rowCount * 100, 3);
                dicRankNum[NgRate].Add(totalRankNum == 0 ? "0%" : $"{ngRate}%");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
        public static void CreatRankSettingTable(string dfbFilePath, string TableName = "RankSetting")
        {
            try
            {
                OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dfbFilePath);
                conn.Open();
                string tableToDelete = TableName;
                bool tableExists = false;
                DataTable dt = conn.GetSchema("tables");
                foreach (DataRow row in dt.Rows)
                {
                    if (row["TABLE_NAME"].ToString() == tableToDelete)
                    {
                        tableExists = true;
                        break;
                    }
                }
                if (tableExists)
                {
                    using (OleDbCommand cmd = new OleDbCommand(string.Format("DROP TABLE {0}", tableToDelete), conn))
                    {
                        cmd.ExecuteNonQuery();
                        // GlobalTool.LogView.LogInfor(string.Format("Table {0} not exists", tableToDelete), Color.Black);
                    }
                }
                conn.Close();
                ADODB.Connection conn1 = new ADODB.Connection();
                conn1.Open("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dfbFilePath, null, null, -1);
                ADOX.Catalog catalog = new ADOX.Catalog();
                catalog.ActiveConnection = conn1;
                ADOX.TableClass tbl = new ADOX.TableClass
                {
                    ParentCatalog = catalog,
                    Name = TableName
                };


                ADOX.ColumnClass col11 = new ADOX.ColumnClass();
                col11.ParentCatalog = catalog;
                col11.Type = ADOX.DataTypeEnum.adWChar;
                col11.Name = "ID";
                col11.Properties["Jet OLEDB:Allow Zero Length"].Value = false;
                tbl.Columns.Append(col11, ADOX.DataTypeEnum.adWChar, 100);



                ADOX.ColumnClass col = new ADOX.ColumnClass();
                col.ParentCatalog = catalog;
                col.Type = ADOX.DataTypeEnum.adBoolean; //必须先设置字段类型
                col.Name = "锁定";
                col.Properties["Jet OLEDB:Allow Zero Length"].Value = false;
                tbl.Columns.Append(col, ADOX.DataTypeEnum.adBoolean, 0);





                for (int i = 0; i < Enum.GetNames(typeof(RankName)).Length; i++)
                {

                    if (Enum.GetNames(typeof(RankName))[i].Contains(RankName.NG.ToString())) continue;
                    if (Enum.GetNames(typeof(RankName))[i].Contains(RankName.NoUsed.ToString())) continue;

                    ADOX.ColumnClass col1 = new ADOX.ColumnClass();
                    col1.ParentCatalog = catalog;
                    col1.Type = ADOX.DataTypeEnum.adWChar;
                    col1.Name = "项目" + (i + 1).ToString();
                    col1.Properties["Jet OLEDB:Allow Zero Length"].Value = false;
                    tbl.Columns.Append(col1, ADOX.DataTypeEnum.adWChar, 100);

                    ADOX.ColumnClass col2 = new ADOX.ColumnClass();
                    col2.ParentCatalog = catalog;
                    col2.Type = ADOX.DataTypeEnum.adBoolean;
                    col2.Name = "判定" + (i + 1).ToString();
                    col2.Properties["Jet OLEDB:Allow Zero Length"].Value = false;
                    tbl.Columns.Append(col2, ADOX.DataTypeEnum.adBoolean, 0);




                    ADOX.ColumnClass col3 = new ADOX.ColumnClass();
                    col3.ParentCatalog = catalog;
                    col3.Type = ADOX.DataTypeEnum.adDouble;
                    col3.Name = Enum.GetNames(typeof(RankName))[i].ToString() + "_下限";
                    col3.Properties["Jet OLEDB:Allow Zero Length"].Value = false;
                    tbl.Columns.Append(col3, ADOX.DataTypeEnum.adDouble, 0);

                    ADOX.ColumnClass col4 = new ADOX.ColumnClass();
                    col4.ParentCatalog = catalog;
                    col4.Type = ADOX.DataTypeEnum.adDouble;
                    col4.Name = Enum.GetNames(typeof(RankName))[i].ToString() + "_上限";
                    col4.Properties["Jet OLEDB:Allow Zero Length"].Value = false;
                    tbl.Columns.Append(col4, ADOX.DataTypeEnum.adDouble, 0);
                }

                catalog.Tables.Append(tbl); //把表加入数据库(非常重要)
                (catalog.ActiveConnection as ADODB.Connection).Close();
                catalog.ActiveConnection = null;
                catalog = null;
            }
            catch
            { }

        }
        public static void UpdateRankSettingToMdb(DataTable dt_input1, string accdbFilename)
        {
            try
            {
                DataTable dt_input = new DataTable();
                dt_input = dt_input1.Copy();
                string sqlString = "SELECT *  FROM  RankSetting";
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + accdbFilename))
                {
                    conn.Open();
                    OleDbDataAdapter Bada = new OleDbDataAdapter("select * from RankSetting", conn);//建立一个DataAdapter对象
                    OleDbCommandBuilder cb = new OleDbCommandBuilder(Bada);//这里的CommandBuilder对象一定不要忘了,一般就是写在DataAdapter定义的后面
                    cb.QuotePrefix = "[";
                    cb.QuoteSuffix = "]";
                    DataSet ds = new DataSet();//建立DataSet对象
                    Bada.Fill(ds, "demo");//填充DataSet
                    DataTable dt = ds.Tables["demo"];//建立一个DataTable对象，方便操作
                    foreach (DataRow tempRow in dt_input.Rows)
                    {
                        DataRow dr = dt.NewRow();
                        dr.ItemArray = tempRow.ItemArray;//行复制
                        dt.Rows.Add(dr);
                    }
                    Bada.Update(ds, "demo");//用DataAdapter的Update()方法进行数据库的更新
                }

                dt_input.Dispose();
            }
            catch (Exception exp)
            {
            }
        }
        public static void InsertProductionOthersParameter(string dbfilepath)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath))
                {
                    conn.Open();
                    OleDbCommand command = new OleDbCommand("INSERT INTO Others ([LayOutCfg],[RelativeCorre],[收纳配置],[CurrentPlanCfg],[RankCfg]" + ") VALUES(@LayOutCfg,@RelativeCorre,@收纳配置,@CurrentPlanCfg,@RankCfg)", conn);
                    byte[] ddd = File2Bytes(CurrentTestPlanParameter.LayoutFilePath);
                    byte[] tt = File2Bytes(CurrentTestPlanParameter.TestItemCorrraltionFile);
                    byte[] gg = File2Bytes(CurrentTestPlanParameter.UnLoadCollectFilePath);
                    byte[] gg1 = File2Bytes(CurrentTestPlanParameter.RankCfgFile);
                    byte[] gg2 = File2Bytes(TestPlanFullName);
                    command.Parameters.Add("@LayOutCfg", OleDbType.Binary, ddd.Length).Value = ddd;
                    command.Parameters.Add("@RelativeCorre", OleDbType.Binary, tt.Length).Value = tt;
                    command.Parameters.Add("@收纳配置", OleDbType.Binary, gg.Length).Value = gg;
                    command.Parameters.Add("@CurrentPlanCfg", OleDbType.Binary, gg2.Length).Value = gg2;
                    command.Parameters.Add("@RankCfg", OleDbType.Binary, gg1.Length).Value = gg1;
                    command.ExecuteNonQuery();
                    conn.Close();
                    conn.Dispose();
                }

                GlobalTool.LogView.LogInfor(string.Format("OtherParameter写入数据库成功 文件路径={0}", new object[] { dbfilepath }),
                    string.Format("OtherParameter WriteDataBase Sucessfully FilePath={0}", new object[] { dbfilepath }), Color.Black);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(string.Format("第{0}OtherParameter写入数据库失败  {0}-{1}", new object[] { dbfilepath, exp.ToString() }),
                    string.Format("第{0}OtherParameter  WriteDataBase unSucessfully  {0}-{1}", new object[] { dbfilepath, exp.ToString() }), Color.Black);
                WorkFlow.ActionTriggerPause("OtherParameter写入数据库失败" + exp.ToString(),
                     string.Format("第{0}OtherParameter  WriteDataBase unSucessfully  {0}-{1}", new object[] { dbfilepath, exp.ToString() }));
            }


        }
        public static void InsertProductionTestCal(string dbfilepath)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath))
                {
                    string sqlString = "SELECT *  FROM  testcal";
                    conn.Open();
                    OleDbDataAdapter Bada = new OleDbDataAdapter(sqlString, conn); //建立一个DataAdapter对象
                    OleDbCommandBuilder cb = new OleDbCommandBuilder(Bada); //这里的CommandBuilder对象一定不要忘了,一般就是写在DataAdapter定义的后面
                    cb.QuotePrefix = "[";
                    cb.QuoteSuffix = "]";
                    DataSet ds = new DataSet(); //建立DataSet对象
                    Bada.Fill(ds, "demo"); //填充DataSet
                    DataTable dt = ds.Tables["demo"]; //建立一个DataTable对象，方便操作
                    dt.Rows.Clear();
                    for (int i = 0; i < GlobalTool.CurrentTestPlanParameter.TestItemList.Count; i++)
                    {
                        string[] ItemArray = GlobalTool.CurrentTestPlanParameter.TestItemList[i].Split(',');
                        if (ItemArray.Length > 3)
                        {
                            ItemArray[0] = (i + 1).ToString();
                            DataRow dr = dt.NewRow();
                            dr.ItemArray = ItemArray; //行复制
                            dt.Rows.Add(dr);
                        }
                    }
                    Bada.Update(ds, "demo"); //用DataAdapter的Update()方法进行数据库的更新
                }

                GlobalTool.LogView.LogInfor(string.Format("TestCal写入数据库成功 文件路径={0}", new object[] { dbfilepath }),
                   string.Format("TestCal WriteData SucessFully FilePath={0}", new object[] { dbfilepath }), Color.Black);
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(string.Format("第{0}TestCal写入数据库失败  {0},{1}", new object[] { dbfilepath, exp.Message }),
                    string.Format("第{0}TestCal WriteData unSucessFully  {0},{1}", new object[] { dbfilepath, exp.Message }), Color.Black);
            }
        }
        public static void InsertProductionLog(cPartInformation tmp, string dbfilepath)
        {
            InsertProductionLogChecked(tmp, dbfilepath);
        }

        internal static Hardware.Composition.ProductionLogWriteResult InsertProductionLogChecked(cPartInformation tmp, string dbfilepath)
        {
            return TryPrepareProductionLog(tmp, out var payload)
                ? InsertPreparedProductionLogChecked(tmp, dbfilepath, payload)
                : Hardware.Composition.ProductionLogWriteResult.NotWritten;
        }

        internal static bool TryPrepareProductionLog(cPartInformation tmp, out byte[] payload)
        {
            payload = null;
            if (tmp == null) return false;
            try
            {
                var prepared = tmp;
                CalVector(ref prepared);
                if (!ReferenceEquals(tmp, prepared)) return false;
                payload = ObjectToBytes(tmp);
                if (payload == null || payload.Length == 0) return false;
                cLMTDSXml.CurrentPart = tmp;
                cLMTDSXml.Operator = tmp.Operation;
                cLMTDSXml.Wafer = Wafer;
                cLMTDSXml.Lot = LotNo;
                cLMTDSXml.SaveXmlChecked(CurrentTestPlanParameter.RelativeCorrelation);
                return true;
            }
            catch (Exception ex)
            {
                payload = null;
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                WorkFlow.ActionTriggerPause("下料序列化或 XML 准备失败，未写入 MDB", "Unload serialization or XML failed; MDB insert not attempted");
                return false;
            }
        }

        internal static Hardware.Composition.ProductionLogWriteResult InsertPreparedProductionLogChecked(cPartInformation tmp, string dbfilepath, byte[] payload)
        {
            var receipt = new Hardware.Composition.ProductionLogWriteReceipt();
            try
            {
                if (tmp == null || payload == null || payload.Length == 0) return receipt.Result;
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath))
                {
                    conn.Open();
                    using (OleDbTransaction transaction = conn.BeginTransaction())
                    using (OleDbCommand command = new OleDbCommand("INSERT INTO 生产数据 ([测试数据],[序列号],[开始时间],[Lot],[Wafer],[Type]) VALUES(@测试数据,@序列,@开始时间,@Lot,@Wafer,@Type)", conn, transaction))
                    {
                        command.Parameters.Add("@测试数据", OleDbType.Binary, payload.Length).Value = payload;
                        command.Parameters.Add("@序列", OleDbType.Char, 50).Value = Math.Round(GlobalTool.AutoRunTotoalLsCount).ToString();
                        command.Parameters.Add("@开始时间", OleDbType.Char, 50).Value = SystemFileStarTime;
                        command.Parameters.Add("@Lot", OleDbType.Char, 250).Value = LotNo;
                        command.Parameters.Add("@Wafer", OleDbType.Char, 250).Value = Wafer;
                        command.Parameters.Add("@Type", OleDbType.Char, 250).Value = TypeString;
                        receipt.Execute(command.ExecuteNonQuery, transaction.Commit, transaction.Rollback);
                    }
                }

                if (receipt.Result == Hardware.Composition.ProductionLogWriteResult.Confirmed)
                {
                    GlobalTool.LogView.LogInfor(string.Format("第{0}笔数据写入数据库成功 文件路径={1}", new object[] { tmp.Index, dbfilepath }),
                        string.Format("{0} Data WriteDataBase SucessFully FilePath={1}", new object[] { tmp.Index, dbfilepath }), Color.Black);
                }
                else
                    WorkFlow.ActionTriggerPause("下料写库未收到单行提交确认", "Unload database insert did not confirm one committed row");
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(string.Format("第{0}笔数据写入数据库失败  {1}", new object[] { tmp.Index, exp.ToString() }),
                    string.Format("{0} Data WriteDataBase unSucessFully  {1}", new object[] { tmp.Index, exp.ToString() }), Color.Red);
                WorkFlow.ActionTriggerPause("数据记入汇总缓存失败" + exp.ToString(),
                      "Failed to insert the data"); 
            }
            return receipt.Result;
        }
        public static List<string> GetUserRankName(string dbfilepath)
        {
            List<string> tmp = new List<string>();
            try
            {
                OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath);
                string sql = "SELECT * FROM RankName";
                OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                DataSet ds = new DataSet();
                od.Fill(ds);
                for (int i = 1; i < ds.Tables[0].Columns.Count; i++)
                {
                    tmp.Add(ds.Tables[0].Rows[0][i].ToString());
                }
                conn.Close();
            }
            catch
            { }

            return tmp;
        }
        public static void SearchProductInfoTest(List<string> dbfilepath, bool IsReCalTest = false,bool IsManualTest=false)
        {
            if (GlobalTool.IsTotalDataExporting)
            {
                GlobalTool.LogView.LogInfor("数据正在导出，请稍后再试！",
                    "The data is being exported, please try again later!", Color.Black);
                return;
            }

            IsTotalDataExporting = true;
            try
            {
                int rowCount = 0;
                List<int> lostList = new List<int>();
                for (int i = 0; i < dbfilepath.Count; i++)
                {
                    using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath[i]))
                    {
                        string sql = "SELECT COUNT(1) FROM 生产数据";
                        OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                        DataSet ds = new DataSet();
                        od.Fill(ds);
                        rowCount += Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
                        conn.Close();
                        conn.Open();
                        OleDbCommand com = conn.CreateCommand();
                        com.CommandText = "select  序列号  from  生产数据";
                        OleDbDataReader dr = com.ExecuteReader();
                        while (dr.Read())
                        {
                            lostList.Add(Convert.ToInt32(dr[0]));
                        }

                        conn.Close();
                    }

                    GlobalTool.LogView.LogInfor(string.Format("数据来源{0} ", new object[] { dbfilepath[i] }),
                        string.Format("Data Source {0} ", new object[] { dbfilepath[i] }), Color.Black);
                }

                int LostCount = 0;
                if (lostList.Count > 0) LostCount = lostList.Max();

                rowCount += LostCount;

                string msg = string.Format("正在汇总生产数据总共{0} pcs 物料", new object[] { rowCount });
                string Enmsg = string.Format("Summarizing production data for a total of {0} pcs of materials", new object[] { rowCount });
                GlobalTool.LogView.LogInfor(string.Format("总共生产{0} pcs 物料 ", new object[] { rowCount }),
                    string.Format("Total production of {0} pcs of materials ", new object[] { rowCount }), Color.Black);
                GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Black);
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.NoError);

                DateTime StartTime = DateTime.Now;
                DataTable inforTable = new DataTable();

                List<MDBTestCal> TestCal = new List<MDBTestCal>();
                List<string> LstDic = new List<string>();

                try
                {
                    AddTableColumns(ref LstDic, ref TestCal, dbfilepath, ref inforTable);
                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(string.Format("获取测试项目失败：{0}", new object[] { exp.Message }),
                        string.Format("Failed to obtain test item：{0}", new object[] { exp.Message }), Color.Red);
                }

                ExportAllTmpDic.Clear();
                ExportAllTmp.Clear();

                for (int i = 0; i < dbfilepath.Count; i++)
                {
                    GetTestDataTest(/*ref ExportAllTmpDic, ref ExportAllTmp,*/ dbfilepath[i], TestCal, IsReCalTest,IsManualTest);
                }

                try
                {
                    ExtractData(TestCal, ref inforTable);
                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(string.Format("获取excel列名失败：{0}", new object[] { exp.Message }),
                        string.Format("Failed to retrieve Excel column names：{ 0}", new object[] { exp.Message }), Color.Red);
                }

                List<List<object>> inforRankdata = new List<List<object>>(); // judge相关信息
                Dictionary<string, List<string>> dicRanks = new Dictionary<string, List<string>>(); // RankA~P的项目信息及参数
                Dictionary<string, List<object>> dicRankNum = new Dictionary<string, List<object>>(); // 统计rankA~P的符合范围的数据数量
                Dictionary<string, TestItemSpec> dicProductSpec = new Dictionary<string, TestItemSpec>(); // 产品上下限

                try
                {
                    ExtractInfo(dbfilepath[0], ref inforTable, ref inforRankdata, ref dicRanks, ref dicRankNum, ref dicProductSpec);
                }
                catch (Exception exp)
                {
                }

                List<object> MaxValue = new List<object>();
                List<object> MinValue = new List<object>();
                List<object> MideanValue = new List<object>();
                List<object> AvgValue = new List<object>();
                List<object> STDValue = new List<object>();
                for (int i = 0; i < num; i++)
                {
                    MaxValue.Add("");
                    MinValue.Add("");
                    MideanValue.Add("");
                    AvgValue.Add("");
                    STDValue.Add("");
                    if (i == 3)
                    {
                        MaxValue.Add($"MaxValue{strFormat}");
                        MinValue.Add($"MinValue{strFormat}");
                        MideanValue.Add($"MideanValue{strFormat}");
                        AvgValue.Add($"AvgValue{strFormat}");
                        STDValue.Add($"STDValue{strFormat}");
                    }
                }

                for (int i = 0; i < LstDic.Count; i++)
                {
                    // 通过设定的范围来筛选(注：当不需要筛选的时候，只需要设置 strFilter = ""即可)
                    string key = LstDic[i];
                    bool isContained = dicProductSpec.ContainsKey(key);

                    List<double> lstID = new List<double>();
                    if (!isContained)
                    {
                        try
                        {
                            lstID = (from d in inforTable.AsEnumerable()
                                     select d.Field<double>(string.Format("{0}", new object[] { LstDic[i] }))).ToList().Where(x => double.IsNaN(x) == false).ToList();
                        }
                        catch (Exception)
                        {

                        }

                    }

                    string strFilter = dicProductSpec.ContainsKey(key) ? $"{key} >= {dicProductSpec[key].LowerSpec} and {key} <= {dicProductSpec[key].UpperSpec}" : "";
                    object objTemp;
                    try
                    {
                        objTemp = isContained ? inforTable.Compute(string.Format("max({0})", new object[] { LstDic[i] }), strFilter) : lstID.Max();
                        MaxValue.Add(objTemp);
                    }
                    catch (Exception e)
                    {
                        MaxValue.Add(0);
                    }

                    try
                    {
                        objTemp = isContained ? inforTable.Compute(string.Format("min({0})", new object[] { LstDic[i] }), strFilter) : lstID.Min();
                        MinValue.Add(objTemp);
                    }
                    catch (Exception e)
                    {
                        MinValue.Add(0);
                    }

                    try
                    {
                        objTemp = isContained ? inforTable.Compute(string.Format("avg({0})", new object[] { LstDic[i] }), strFilter) : lstID.Average();
                        AvgValue.Add(objTemp);
                    }
                    catch (Exception e)
                    {
                        AvgValue.Add(0);
                    }

                    try
                    {
                        objTemp = isContained ? inforTable.Compute(string.Format("StDev({0})", new object[] { LstDic[i] }), strFilter) : lstID.StandardDeviation();
                        STDValue.Add(objTemp);
                    }
                    catch (Exception e)
                    {
                        STDValue.Add(0);
                    }

                    try
                    {
                        //中位数
                        if (dicProductSpec.ContainsKey(key))
                        {
                            //    lstID = (from d in inforTable.AsEnumerable()
                            //                          select d.Field<double>(string.Format("{0}", new object[] { LstDic[i] }))).Where(x => x >= dicProductSpec[key].LowerSpec && x <= dicProductSpec[key].UpperSpec).ToList();

                            //lstID.Where(x => x >= dicProductSpec[key].LowerSpec && x <= dicProductSpec[key].UpperSpec).ToList();

                            lstID = (from d in inforTable.AsEnumerable()
                                     select d.Field<double>(string.Format("{0}", new object[] { LstDic[i] }))).Where(x => x >= dicProductSpec[key].LowerSpec && x <= dicProductSpec[key].UpperSpec).ToList();
                        }
                        //else
                        //{
                        //    lstID = (from d in inforTable.AsEnumerable()
                        //             select d.Field<double>(string.Format("{0}", new object[] { LstDic[i] }))).ToList();
                        //}

                        if (lstID?.Count > 0)
                        {
                            IEnumerable<double> data = lstID;
                            double median = data.Median();
                            MideanValue.Add(median);
                        }
                        else
                        {
                            MideanValue.Add(0);
                        }
                    }
                    catch (Exception exp)
                    {
                        MideanValue.Add(0);
                    }

                    try
                    {
                        StatisticsRankNum(inforTable, dicRanks, LstDic[i], rowCount, ref dicRankNum);
                    }
                    catch (Exception ex)
                    {

                    }
                }

                inforTable.Rows.Add();
                inforTable.Rows.Add(MaxValue.ToArray());
                inforTable.Rows.Add(MinValue.ToArray());
                inforTable.Rows.Add(MideanValue.ToArray());
                inforTable.Rows.Add(AvgValue.ToArray());
                inforTable.Rows.Add(STDValue.ToArray());
                inforTable.Rows.Add();

                string CurrentDate = GlobalTool.Wafer + "_" + GlobalTool.TypeString + "_" + GlobalTool.LotNo + "_" + GlobalTool.SystemFileStarTime + "_1.csv";
                //string MainPath = DataSavePathString + "\\" + GlobalTool.ProductName + "\\" + "SummaryData\\TotalSummary\\";
                string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "Summary\\TotalSummary\\";
                if (!Directory.Exists(MainPath))
                    System.IO.Directory.CreateDirectory(MainPath);
                if (System.IO.File.Exists(MainPath + CurrentDate) == true)
                    System.IO.File.Delete(MainPath + CurrentDate);

                StringBuilder sb = new StringBuilder();
                try
                {
                    string TitilInfor1 = string.Empty;
                    string datainfor = string.Format("WAFER,{0},TYPE,{1},LOT,{2},OP.NAME,{3}", new object[]
                    {
                        GlobalTool.Wafer, GlobalTool.TypeString, GlobalTool.LotNo, GlobalTool.OpName
                    });

                    string STARTTIME = DateTime.Now.ToString("yyyy/MM/dd/HH:mm");
                    try
                    {
                        DateTime T = DateTime.ParseExact(GlobalTool.SystemFileStarTime, "yyyyMMddHHmmss",
                            System.Globalization.CultureInfo.CurrentCulture);
                        STARTTIME = T.ToString("yyyy/M/dd  HH:mm:ss");
                    }
                    catch (Exception exp)
                    {
                    }

                    try
                    {
                        datainfor += string.Format(",Meas count,{0},Parameter,{1},Meas start,{2},Meas end,{3},Device,{4}", new object[]
                            {
                                rowCount, GlobalTool.TestPlanFullName, STARTTIME,
                                DateTime.Now.ToString("yyyy/M/dd  HH:mm:ss"),
                                STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo
                            });
                    }
                    catch (Exception exp)
                    {
                    }

                    sb.Append(datainfor);
                    sb.Append(Environment.NewLine);
                    for (int k = 0; k < inforTable.Columns.Count; k++)
                    {
                        sb.Append(inforTable.Columns[k].ColumnName.ToString() + ",");
                    }

                    sb.Append(Environment.NewLine);
                    for (int k = 0; k < inforTable.Columns.Count; k++)
                    {
                        try
                        {
                            var Item = TestCal.Find(e => e.UserName == inforTable.Columns[k].ColumnName.ToString());
                            if (Item != null)
                            {
                                sb.Append(Item.Unit + ",");
                            }
                            else
                            {
                                sb.Append(",");
                            }
                        }
                        catch (Exception exp)
                        {
                        }
                    }

                    sb.Append(Environment.NewLine);


                    using (StreamWriter sw = new StreamWriter(MainPath + CurrentDate, false, Encoding.GetEncoding(936)))
                    {
                        sw.Write(sb.ToString());

                        for (int i = 0; i < inforTable.Rows.Count; i++)
                        {
                            for (int j = 0; j < inforTable.Columns.Count; j++)
                            {
                                var TITAL = inforTable.Columns[j];
                                var RES = inforTable.Rows[i][j].ToString();
                                sw.Write(inforTable.Rows[i][j].ToString() + ",");
                            }

                            sw.Write(Environment.NewLine); //每写一行数据后换行
                        }
                        sw.Write(Environment.NewLine);

                        sw.Flush();
                        sw.Close();
                    }

                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor(string.Format("测试数据汇总异常! {0}", new object[] { ex.Message }),
                        string.Format("Abnormal summary of test data! {0}", new object[] { ex.Message }), Color.Red);
                }

                StringBuilder sb2 = new StringBuilder();
                List<string> RankNewName = new List<string>();
                try
                {
                    RankNewName = GetUserRankName(dbfilepath[0]);

                    // A-Judge
                    for (int i = 0; i < inforRankdata.Count; i++)
                    {
                        sb2.Append(string.Join(",", inforRankdata[i].ToArray()));
                        sb2.Append(Environment.NewLine);
                    }

                    sb2.Append(Environment.NewLine);

                    // A-Rank
                    string[] rankNames = Enum.GetNames(typeof(RankName));
                    for (int i = 0; i < rankNames.Length - 2; i++)
                    {
                        sb2.Append(",,,,{rankNames[i]}-Rank,," + strFormat + string.Join(",", dicRankNum[rankNames[i]]) + Environment.NewLine);
                    }

                    sb2.Append($",,,,{RankName.NG.ToString()},,{strFormat}" + string.Join(",", dicRankNum[RankName.NG.ToString()]) + Environment.NewLine); // 添加NG
                    sb2.Append($",,,,{NgRate},,{strFormat}" + string.Join(",", dicRankNum[NgRate]) + Environment.NewLine); // 添加NG率
                    sb2.Append(Environment.NewLine);

                    // [1]
                    for (int i = 0; i < rankNames.Length - 2; i++)
                    {
                        List<object> TotalInfor = new List<object>();
                        TotalInfor.Add(" , , , ,[" + (i + 1) + "]," + strFormat);
                        string FilterName = rankNames[i];
                        try
                        {
                            FilterName = RankNewName[i];
                        }
                        catch
                        {
                        }
                        TotalInfor.Add(inforTable.Select("Rank='" + FilterName + "'").Count());
                        sb2.Append(string.Join(",", TotalInfor.ToArray()) + Environment.NewLine);
                    }

                    List<object> TotalInfor1 = new List<object>();
                    TotalInfor1.Add($" , , , ,[" + "GOOD" + "]," + strFormat);
                    TotalInfor1.Add(inforTable.Select("Rank<>'" + "NG" + "'and Rank<>'Rank' and Rank<>''and Rank<>''and Rank<>'NG2'").Count());

                    sb2.Append(string.Join(",", TotalInfor1.ToArray()) + Environment.NewLine);

                    TotalInfor1.Clear();
                    TotalInfor1.Add(" , , , ,[" + "NG" + "]," + strFormat);
                    TotalInfor1.Add(inforTable.Select("Rank='" + "NG" + "'").Count() + inforTable.Select("Rank='" + "NG2" + "'").Count());

                    sb2.Append(string.Join(",", TotalInfor1.ToArray()) + Environment.NewLine);

                    TotalInfor1.Clear();
                    TotalInfor1.Add(" , , , ,[" + "Ls" + "]," + strFormat);
                    TotalInfor1.Add(LostCount);

                    sb2.Append(string.Join(",", TotalInfor1.ToArray()) + Environment.NewLine);

                    TotalInfor1.Clear();
                    TotalInfor1.Add(" , , , ," + "TOTAL:," + strFormat);
                    TotalInfor1.Add(rowCount);

                    sb2.Append(string.Join(",", TotalInfor1.ToArray()) + Environment.NewLine);

                    TotalInfor1.Clear();
                    TotalInfor1.Add(" , , , ," + "YIELD:," + strFormat);
                    TotalInfor1.Add(100 * inforTable.Select("Rank<>'" + "NG" + "'and Rank<>'Rank' and Rank<>''and Rank<>'NG2'").Count() / rowCount);
                    TotalInfor1.Add("%");
                    sb2.Append(string.Join(",", TotalInfor1.ToArray()) + Environment.NewLine);

                    using (StreamWriter sw2 = new StreamWriter(MainPath + CurrentDate, true, Encoding.GetEncoding(936)))
                    {
                        sw2.WriteLine(sb2.ToString());
                        sw2.Flush();
                        sw2.Close();
                    }
                }
                catch (Exception ex)
                {
                    GlobalTool.LogView.LogInfor(string.Format("分析数据写入异常! {0}", new object[] { ex.Message }),
                        string.Format("Abnormal data writing analysis! {0}", new object[] { ex.Message }), Color.Red);
                }

                new Task(new Action(() =>
                {
                    try
                    {
                        for (int i = 0; i < SysIni.LstBackFileCfg.Count; i++)
                        {
                            if (SysIni.LstBackFileCfg[i].IsEnableBackUpFile)
                            {
                                try
                                {
                                    if (SysIni.LstBackFileCfg[i].IsBackUpCSV)
                                        System.IO.File.Copy(MainPath + CurrentDate, SysIni.LstBackFileCfg[i].BackFilePath + "\\" + CurrentDate, true);
                                }
                                catch
                                {
                                }
                            }
                        }

                        for (int i = 0; i < SysIni.LstBackFileCfg.Count; i++)
                        {
                            if (SysIni.LstBackFileCfg[i].IsEnableBackUpFile)
                            {
                                if (SysIni.LstBackFileCfg[i].IsBackUpMDB)
                                {
                                    for (int n = 0; n < dbfilepath.Count; n++)
                                    {
                                        try
                                        {
                                            if (System.IO.Directory.Exists(SysIni.LstBackFileCfg[i].BackFilePath) == false)
                                                System.IO.Directory.CreateDirectory(SysIni.LstBackFileCfg[i].BackFilePath);
                                            string CurrentDate1 = dbfilepath[n];
                                            string BackFileName = CurrentDate1.Split('\\')[CurrentDate1.Split('\\').Length - 1];
                                            System.IO.File.Copy(CurrentDate1, SysIni.LstBackFileCfg[i].BackFilePath + "\\" + BackFileName, true);
                                        }
                                        catch
                                        {
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception EXP)
                    {
                    }
                })).Start();

                GlobalTool.LogView.LogInfor("数据写入本地文件成功 " + MainPath + CurrentDate,
                    "Data successfully written to local file " + MainPath + CurrentDate, Color.Black);
                GlobalTool.LogView.LogInfor(string.Format("结束汇总生产数据总共{0} pcs 物料", new object[] { rowCount }),
                    string.Format("Finished summarizing production data with a total of {0} pcs of materials", new object[] { rowCount }), Color.Black);
                GlobalTool.LogView.LogInfor("数据写入总共花费：" + DateTime.Now.Subtract(StartTime).TotalSeconds.ToString("0.00"),
                    "Total cost of data writing：" + DateTime.Now.Subtract(StartTime).TotalSeconds.ToString("0.00"), Color.Black);
                msg = string.Format("完成汇总共{0} pcs 物料的数据", new object[] { rowCount });
                Enmsg = string.Format("Complete the data collection for a total of {0} pcs of materials", new object[] { rowCount });
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.NoError);
            }
            catch (Exception ex)
            {
                string msg = string.Format("未完成汇总物料的数据,请联系工程师检查!", new object[] { "" });
                string Enmsg = string.Format("Incomplete summary of material data, please contact the engineer for inspection!", new object[] { "" });
                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                GlobalTool.LogView.LogInfor(string.Format("未完成汇总物料的数据! {0}", new object[] { ex.Message }),
                    string.Format("Incomplete summary of material data! {0}", new object[] { ex.Message }), Color.Red);
            }

            finally
            {
                IsTotalDataExporting = false;
            }

        }
        public static bool CheckTestItemEnable(TestPlanParmeter plan, string LxItem)
        {
            bool IsEnable = false;
            try
            {
                MeasSequenceParameter MeasSequence = plan.RightStageMeasSequence;
                if (LxItem.EndsWith("_2"))
                {
                    MeasSequence = plan.LeftStageMeasSequence;
                    LxItem = LxItem.Remove(LxItem.Length - 2, 2);
                }

                #region 短电流加电

                if (MeasSequence.VfLDEnable == "ON")
                {
                    if (LxItem == TestItemName.Vr.ToString()) return true;
                }
                if (MeasSequence.IrLDEnable == "ON")
                {
                    if (LxItem == TestItemName.Ir.ToString()) return true;
                }

                if (MeasSequence.SVfLDEnable == "ON")
                {
                    if (LxItem == TestItemName.Svf.ToString()) return true;
                }

                if (MeasSequence.IpdrEAEnable == "ON")
                {
                    if (LxItem == TestItemName.EA_Ipdr1.ToString()) return true;
                }
                if (MeasSequence.Ipdr2EAEnable == "ON")
                {
                    if (LxItem == TestItemName.EA_Ipdr2.ToString()) return true;
                }
                if (MeasSequence.ROEAEnable == "ON")
                {
                    if (LxItem == TestItemName.EA_RO1.ToString()) return true;
                }
                if (MeasSequence.RO2EAEnable == "ON")
                {
                    if (LxItem == TestItemName.EA_RO2.ToString()) return true;
                }
                if (MeasSequence.RSEAEnable == "ON")
                {
                    if (LxItem == TestItemName.EA_RS1.ToString()) return true;
                }

                if (MeasSequence.RSSOAEnable == "ON")
                {
                    if (LxItem == TestItemName.SOA_RS1.ToString()) return true;
                }

                #endregion

                if (MeasSequence.IfSweepEnable == "ON")
                {
                    foreach (LIVItemName item in Enum.GetValues(typeof(LIVItemName)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }
                if (MeasSequence.IfSweepEnable2 == "ON")
                {
                    foreach (LIVItemName2 item in Enum.GetValues(typeof(LIVItemName2)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.IfSweepEnable3 == "ON")
                {
                    foreach (LIVItemName3 item in Enum.GetValues(typeof(LIVItemName3)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.IfSweepEnable4 == "ON")
                {
                    foreach (LIVItemName4 item in Enum.GetValues(typeof(LIVItemName4)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.EMLEnale == "ON")
                {
                    foreach (EAItemName item in Enum.GetValues(typeof(EAItemName)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.EMLEnale2 == "ON")
                {
                    foreach (EAItemName2 item in Enum.GetValues(typeof(EAItemName2)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.EMLEnale3 == "ON")
                {
                    foreach (EAItemName3 item in Enum.GetValues(typeof(EAItemName3)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.SOAEnale == "ON")
                {
                    foreach (SOAItemName item in Enum.GetValues(typeof(SOAItemName)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }
                if (MeasSequence.SOAEnale2 == "ON")
                {
                    foreach (SOAItemName2 item in Enum.GetValues(typeof(SOAItemName2)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }
                if (MeasSequence.SOAEnale3 == "ON")
                {
                    foreach (SOAItemName3 item in Enum.GetValues(typeof(SOAItemName3)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.Spectrum1Enable == "ON")
                {
                    foreach (OSAItemName1 item in Enum.GetValues(typeof(OSAItemName1)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.Spectrum2Enable == "ON")
                {
                    foreach (OSAItemName2 item in Enum.GetValues(typeof(OSAItemName2)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.Spectrum3Enable == "ON")
                {
                    foreach (OSAItemName3 item in Enum.GetValues(typeof(OSAItemName3)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.Spectrum4Enable == "ON")
                {
                    foreach (OSAItemName4 item in Enum.GetValues(typeof(OSAItemName4)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.Spectrum5Enable == "ON")
                {
                    foreach (OSAItemName5 item in Enum.GetValues(typeof(OSAItemName5)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (MeasSequence.FFP_H == "ON" || MeasSequence.FFP_V == "ON")
                {
                    foreach (FFPItemName item in Enum.GetValues(typeof(FFPItemName)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }

                if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID)
                {
                    foreach (BiItemName item in Enum.GetValues(typeof(BiItemName)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }
                if (GlobalTool.CurrentTestPlanParameter.IsOnlyForWafferToWafferCanCalDelta)//Brain 20250411
                {
                    foreach (BiItemName item in Enum.GetValues(typeof(BiItemName)))
                    {
                        if (LxItem == item.ToString()) return true;
                    }
                }
            }
            catch (Exception e)
            {
                // GlobalTool.LogView.LogInfor(e.Message, Color.Red);
            }
            return IsEnable;
        }
        public static void GetTestDataTest(/*ref List<Dictionary<string, double>> ExportAllTmpDic,
            ref List<cPartInformation> ExportAllTmp,*/ string dbfilepath, List<MDBTestCal> mDBTestCals, bool IsReCalTest = false,bool IsManualTest=false)
        {
            try
            {
                DataSet ds = new DataSet();
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbfilepath))
                {
                    conn.Open();
                    string sql = "select  测试数据  from  生产数据  order by [ID] asc";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(sql, conn);
                    adapter.Fill(ds);
                    adapter.Dispose();
                }

                if (ds.Tables.Count > 0)
                {
                    cPartInformation tmp = new cPartInformation();

                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        byte[] bFile = (byte[])ds.Tables[0].Rows[j][0];//读取之后转换成二进制字节数组
                        var p = GlobalTool.BytesToObject(bFile);
                        tmp = (cPartInformation)GlobalTool.BytesToObject(bFile);

                        if (IsReCalTest)
                        {
                            GlobalTool.ReCalAlgorithm(ref tmp, DATAStation.RightStage);
                            GlobalTool.ReCalAlgorithm(ref tmp, DATAStation.LeftStage);
                            GlobalTool.ReCalRationItem(ref tmp);

                            string JudgPaln = "";
                            string NgInfo = "";
                            tmp.TotalRank = WorkFlow.JudgAllTestItemNew(tmp, ref JudgPaln, ref NgInfo);
                            tmp.JustPlan = JudgPaln;
                            tmp.NgInfo = NgInfo;
                            if (string.IsNullOrEmpty(JudgPaln))
                            { }
                        }
                        CalVector(ref tmp);
                        Dictionary<string, double> TmpDic = new Dictionary<string, double>();

                        if (IsManualTest)
                        {
                            //Brain  20241211
                            cLMTDSXml.Operation = OpName;
                            cLMTDSXml.Operation = tmp.Operation;
                            cLMTDSXml.Wafer = Wafer;
                            cLMTDSXml.Lot = LotNo;
                            cLMTDSXml.CurrentPart = tmp;
                            cLMTDSXml.SaveXml(/*mDBTestCals, dbfilepath, */CurrentTestPlanParameter.RelativeCorrelation);
                        }
                        if (tmp.RightCalculationItem != null)
                        {
                            foreach (var item in tmp.RightCalculationItem)
                            {
                                if (!TmpDic.ContainsKey(item.Key))
                                {
                                    TmpDic.Add(item.Key, item.Value);
                                }
                            }
                        }

                        if (tmp.LeftCalculationItem != null)
                        {
                            foreach (var item in tmp.LeftCalculationItem)
                            {
                                if (!TmpDic.ContainsKey(item.Key))
                                {
                                    TmpDic.Add(item.Key, item.Value);
                                }
                            }
                        }

                        ExportAllTmpDic.Add(TmpDic);

                        var tmpInfo = new cPartInformation();
                        tmpInfo = tmp;
                        tmpInfo.FixtureBarcode = tmp.FixtureBarcode == null ? "" : tmp.FixtureBarcode.ToString().Replace("\n", "").Replace("\r", "").Replace("\r\n", "");
                        tmpInfo.UnLoadFixtureBarcode = tmp.UnLoadFixtureBarcode == null ? "" : tmp.UnLoadFixtureBarcode.ToString().Replace("\n", "").Replace("\r", "").Replace("\r\n", "");
                        ExportAllTmp.Add(tmpInfo);

                    }
                }

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(string.Format("获取测试数据失败：{0}+{1}", new object[] { dbfilepath, exp.Message }),
                    string.Format("Failed to obtain test data：{0}+{1}", new object[] { dbfilepath, exp.Message }), Color.Red);
            }
        }
        #endregion

        public static void UpdateGlobleCorrelations()
        {
            for (int i = 0; i < GlobalTool.CalculationItemUserDefName.Keys.ToArray().Length; i++)
            {
                try
                {
                    GlobleCorrelation tmp = GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[GlobalTool.CalculationItemUserDefName.Keys.ToArray()[i]]);
                    if (tmp == null)
                    {
                        GlobleCorrelations.Add(new GlobleCorrelation()
                        {
                            TestItemName = GlobalTool.CalculationItemUserDefName[GlobalTool.CalculationItemUserDefName.Keys.ToArray()[i]],
                            CorrelationK = 1,
                            CorrelationB = 0,
                        });
                    }
                }
                catch
                { }
            }
            IAutomationDevice.mGlobal.TryToSave<List<GlobleCorrelation>>(GlobalTool.GlobleCorrelations, GlobalTool.Path_GlobleCorrelations);
        }

        public static void UpdateTreeView(string Msg)
        {
            try
            {
                AlramAyasizeTree.Invoke(new Action(() =>
                {
                    try
                    {
                        var tmp = AlarmInfors.Where(t => t.Msg == Msg).FirstOrDefault();
                        if (AlarmInfors.Count > 1000)
                            AlarmInfors.Clear();
                        AlarmInfors.Insert(0, new AlarmInfor());
                        AlarmInfors[0].Msg = Msg;
                        AlarmInfors[0].Time = DateTime.Now.ToString("HH:mm:ss");
                        if (tmp != null)
                            AlarmInfors[0].Count = tmp.Count + 1;
                        else
                            AlarmInfors[0].Count = 1;
                        ListViewItem item = new ListViewItem();
                        item.Text = DateTime.Now.ToString("HH:mm:ss");
                        item.SubItems.Add(new ListViewItem.ListViewSubItem());
                        item.SubItems.Add(new ListViewItem.ListViewSubItem());
                        item.SubItems[1].Text = AlarmInfors[0].Count.ToString();
                        item.SubItems[2].Text = Msg;
                        item.ForeColor = Color.Red;
                        AlramAyasizeTree.Items.Insert(0, item);
                        if (AlramAyasizeTree.Items.Count > 1000)
                            AlramAyasizeTree.Items.Clear();
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(STD_IFrameWork.cFrameWork.ApplicationLog + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".AlraCountlog", true))
                        {
                            sw.Write(DateTime.Now.ToString() + ">" + AlarmInfors[0].Count.ToString() + ">" + Msg + Environment.NewLine);
                            sw.Close();
                        }
                    }
                    catch
                    { }
                }));
            }
            catch
            { }
        }
        public static void CouppingAxisToSafe()
        {
            double Pos1 = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_A_X), ref Pos1);
            double Pos2 = 0;
            GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Coupling_B_X), ref Pos2);

            bool IsRightXInLIVRight = (Pos1 < ProductIni.RightFrontCouplingXWorkPos - 4);
            bool IsRightXInOSALeft = (Pos1 > ProductIni.RightBOSAX + 4);

            bool IsLeftXInLIVRight = (Pos2 < ProductIni.LeftFrontCouplingXWorkPos + 4);
            bool IsLeftXInOSALeft = (Pos2 < ProductIni.LeftBOSAX - 4);
            if (IsRightXInLIVRight)
            {
                WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.LIV);
                WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.LIV);
            }
            if (IsLeftXInOSALeft)
            {
                WorkFlow.CupplingAxisMove(DATAStation.RightStage, RotationType.A, eCouplingAxisWorkType.LIV);
                WorkFlow.CupplingAxisMove(DATAStation.LeftStage, RotationType.A, eCouplingAxisWorkType.LIV);
            }
        }
        public static void ResetCount()
        {
            AutoRunTotoalCount = 0;
            AutoRunTotoalRankACount = 0;
            AutoRunTotoalRankBCount = 0;
            AutoRunTotoalRankCCount = 0;
            AutoRunTotoalRankDCount = 0;
            AutoRunTotoalRankECount = 0;
            AutoRunTotoalRankFCount = 0;
            AutoRunTotoalRankGCount = 0;
            AutoRunTotoalRankHCount = 0;
            AutoRunTotoalRankICount = 0;
            AutoRunTotoalRankJCount = 0;
            AutoRunTotoalRankKCount = 0;
            AutoRunTotoalRankLCount = 0;
            AutoRunTotoalRankMCount = 0;
            AutoRunTotoalRankNCount = 0;
            AutoRunTotoalRankOCount = 0;
            AutoRunTotoalRankPCount = 0;
            AutoRunTotoalLsCount = 0;
            AutoRunTotalRightStationACount = 0;
            AutoRunTotalRightStationBCount = 0;
            AutoRunTotalRightStationARank1Count = 0;
            AutoRunTotalRightStationBRank1Count = 0;
            AutoRunTotalLeftStationACount = 0;
            AutoRunTotalLeftStationBCount = 0;
            AutoRunTotalLeftStationARank1Count = 0;
            AutoRunTotalLeftStationBRank1Count = 0;
            AutoRunTotoalNGCount = 0;
            AutoRunTotalRightStationANGCount = 0;
            AutoRunTotalRightStationBNGCount = 0;
            AutoRunTotalLeftStationANGCount = 0;
            AutoRunTotalLeftStationBNGCount = 0;
        }   
        public static void Judgcontinue()
        {
            RunStatus = MachineRunStatu.Alarm;
            WorkFlow.ActionTriggerPause("提示是否结束档案！", "Confirm whether to end production!");
            if (MyMessageBox.Show("是否结束当前档案？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                try
                {
                    RunStatus = MachineRunStatu.Running;
                    IsJudgkillCurrentProduct = true;
                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
            }
            else
            {
                RunStatus = MachineRunStatu.Running;
                IsJudgkillCurrentProduct = false;
            }
        }

        #region  Cal Vector

        public static bool GetFailureCode()
        {
            bool isok_ls = false;
            bool isok_rs = false;
            try
            {
                FailureCodeResponse failureCodeTable_RS = new FailureCodeResponse();
                FailureCodeResponse failureCodeTable_LS = new FailureCodeResponse();
                string file_r = @"C:\LIV\Config\FailureCode_R.xml";
                string file_l = @"C:\LIV\Config\FailureCode_L.xml";

                //从服务器下载failureCode表格
                string familyName = GlobalTool.CurrentTestPlanParameter.ProductionFamilyName;
                string operationName_RS = GlobalTool.CurrentTestPlanParameter.OperationName_RS;
                string operationName_LS = GlobalTool.CurrentTestPlanParameter.OperationName_LS;
                if (GlobalTool.CurrentTestPlanParameter.EnableFalureCode_RS)
                {
                    isok_rs = cLMTWebApi.GetFailureCodeInfos(familyName, operationName_RS, ref failureCodeTable_RS);
                    if (isok_rs && failureCodeTable_RS != null)
                    {
                        CurrentTestPlanParameter.FailureCode_R = failureCodeTable_RS;
                        FailureCodeXmlHelper.SerializeToXmlFile(file_r, CurrentTestPlanParameter.FailureCode_R);

                    }
                }
                else
                {
                    //读取本地的FailureCode
                    GlobalTool.LogView.LogInfor("获取本地FailureCode", "Get local FailureCode", Color.Black);
                    failureCodeTable_RS= FailureCodeXmlHelper.DeserializeFromXmlFile(file_r);
                    if (failureCodeTable_RS != null)
                        isok_rs = true;

                }

                if (GlobalTool.CurrentTestPlanParameter.EnableFalureCode_LS)
                {
                    isok_ls = cLMTWebApi.GetFailureCodeInfos(familyName, operationName_LS, ref failureCodeTable_LS);
                    if (isok_ls && failureCodeTable_LS != null)
                    {
                        CurrentTestPlanParameter.FailureCode_L = failureCodeTable_LS;
                        FailureCodeXmlHelper.SerializeToXmlFile(file_l, CurrentTestPlanParameter.FailureCode_L);

                    }
                }
                else
                {                   
                    //读取本地的FailureCode
                    GlobalTool.LogView.LogInfor("获取本地FailureCode","Get local FailureCode", Color.Black);
                    failureCodeTable_LS = FailureCodeXmlHelper.DeserializeFromXmlFile(file_l);
                    if (failureCodeTable_LS != null)
                        isok_ls = true;
                }

                return isok_ls && isok_rs;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor("获取FailureCode表格失败：" + ex.Message, "Failed to obtain FailureCode table：" + ex.Message, Color.Red);
                return false;
            }

          
        }
        public static FailureCodeResponse GetFailureCode(string familyName, string operationName)
        {
            FailureCodeResponse failureCodeTable = new FailureCodeResponse();
            cLMTWebApi.GetFailureCodeInfos(familyName, operationName, ref failureCodeTable);
            return failureCodeTable;
        }

        //只需在下料的时间进行执行一次就ok了
        public static void CalVector(ref cPartInformation Tmp)
        {
            try
            {
                string[] NgInfor = Tmp.NgInfo.Split(';');
                string msg = $"{Tmp.NgInfo} NgInfo:{Tmp.NgInfo}";
                GlobalTool.LogView.LogInfor(msg, msg, Color.Black);
                List<string> LeftNgInfor = new List<string>();
                List<string> RightNgInfor = new List<string>();
                for (int i = 0; i < NgInfor.Length; i++)
                {
                    if (NgInfor[i] == string.Empty)
                    {
                        continue;
                    }
                    if (NgInfor[i].EndsWith("_L"))
                    {
                        string ngInfo = NgInfor[i].Substring(0, NgInfor[i].Length - 2);
                        LeftNgInfor.Add(ngInfo);
                    }
                    else
                    {
                        RightNgInfor.Add(NgInfor[i]);
                    }
                }
                if (RightNgInfor.Count > 0)
                {
                    Tmp.RightTestReslut = eTestReslut.Fail;
                }
                else
                {
                    Tmp.RightTestReslut = eTestReslut.Pass;
                }

                if (LeftNgInfor.Count > 0)
                {
                    Tmp.LeftTestReslut = eTestReslut.Fail;
                }
                else
                {
                    Tmp.LeftTestReslut = eTestReslut.Pass;
                }

                //计算右边
                string ngInfo_R = string.Join(";", RightNgInfor.ToArray());
                string failureMode = string.Empty;
                string failureCode = string.Empty;
                string failureCodeDescription = string.Empty;
                int vectorValue1 = 1;
                int vectorValue2 = 1;
                int vectorValue3 = 1;
                int vectorValue4 = 1;
                CurrentTestPlanParameter.FailureCode_R.CalVector(ngInfo_R, ref failureMode, ref failureCode, ref failureCodeDescription); ;
                CurrentTestPlanParameter.FailureCode_R.CalVector(ngInfo_R, ref vectorValue1, ref vectorValue2, ref vectorValue3, ref vectorValue4);
                Tmp.FailureTableVersion = CurrentTestPlanParameter.FailureCode_R.GetFailureTableVersion();
                Tmp.FAILUREMODE = failureMode;
                Tmp.FailureCode = failureCode;
                Tmp.FailureCodeDescription = failureCodeDescription;
                Tmp.VectorValue1 = vectorValue1;
                Tmp.VectorValue2 = vectorValue2;
                Tmp.VectorValue3 = vectorValue3;
                Tmp.VectorValue4 = vectorValue4;

                //计算左边
                string ngInfo_L = string.Join(";", LeftNgInfor.ToArray());
                string failureMode_L = string.Empty;
                string failureCode_L = string.Empty;
                string failureCodeDescription_L = string.Empty;
                int vectorValue1_L = 1;
                int vectorValue2_L = 1;
                int vectorValue3_L = 1;
                int vectorValue4_L = 1;
                CurrentTestPlanParameter.FailureCode_L.CalVector(ngInfo_L, ref failureMode_L, ref failureCode_L, ref failureCodeDescription_L); ;
                CurrentTestPlanParameter.FailureCode_L.CalVector(ngInfo_L, ref vectorValue1_L, ref vectorValue2_L, ref vectorValue3_L, ref vectorValue4_L);
                Tmp.FailureTableVersion_L = CurrentTestPlanParameter.FailureCode_L.GetFailureTableVersion();
                Tmp.FAILUREMODE_L = failureMode_L;
                Tmp.FailureCode_L = failureCode_L;
                Tmp.FailureCodeDescription_L = failureCodeDescription_L;
                Tmp.VectorValue1_L = vectorValue1_L;
                Tmp.VectorValue2_L = vectorValue2_L;
                Tmp.VectorValue3_L = vectorValue3_L;
                Tmp.VectorValue4_L = vectorValue4_L;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor("计算Vector失败：" + ex.Message, "Failed to calculate Vector：" + ex.Message, Color.Red);
            }

        }

        //public static void CalVector(ref cPartInformation Tmp)
        //{
        //    try
        //    {
        //        if (Tmp.Vector == null)
        //            Tmp.Vector = new Dictionary<string, List<int>>();
        //        if (Tmp.Vector2 == null)
        //            Tmp.Vector2 = new Dictionary<string, List<int>>();
        //        string[] NgInfor = Tmp.NgInfo.Split(';');
        //        List<string> LeftNgInfor = new List<string>();//Brain20250605
        //        List<string> RightNgInfor = new List<string>();//Brain20250605
        //        for (int i = 0; i < NgInfor.Length; i++)
        //        {
        //            if (NgInfor[i].EndsWith("_L"))
        //            {
        //                string ngInfo = NgInfor[i].Substring(0, NgInfor[i].Length-2);
        //                LeftNgInfor.Add(ngInfo);
        //            }
        //            else
        //            {
        //                RightNgInfor.Add(NgInfor[i]);
        //            }
        //        }
        //        //Right 20250605
        //        for (int i = 0; i < GlobalTool.CurrentTestPlanParameter.VectorParamneters.Count; i++)
        //        {
        //            var vectortmp = GlobalTool.CurrentTestPlanParameter.VectorParamneters[i];
        //            if (Tmp.Vector.ContainsKey(vectortmp.VectorName) == false)
        //                Tmp.Vector.Add(vectortmp.VectorName, new List<int>());
        //            Tmp.Vector[vectortmp.VectorName].Clear();
        //            for (int n = 0; n < vectortmp.BitLinkLst.Count; n++)
        //            {
        //                if (n == 0)
        //                {
        //                    Tmp.Vector[vectortmp.VectorName].Add(1);
        //                }
        //                else
        //                {
        //                    string[] DecVector = vectortmp.BitLinkLst[n].BitDec.Split(',');
        //                    Tmp.Vector[vectortmp.VectorName].Add(0);
        //                    for (int m = 0; m < DecVector.Length; m++)
        //                    {
        //                        //Right
        //                        if (RightNgInfor.ToArray().Contains(DecVector[m]))
        //                        {
        //                            Tmp.Vector[vectortmp.VectorName][Tmp.Vector[vectortmp.VectorName].Count - 1] = 1;
        //                            break;
        //                        }
        //                        else
        //                        {
        //                            Tmp.Vector[vectortmp.VectorName][Tmp.Vector[vectortmp.VectorName].Count - 1] = 0;
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        //Left 20250605
        //        for (int i = 0; i < GlobalTool.CurrentTestPlanParameter.VectorParamneters.Count; i++)
        //        {
        //            var vectortmp = GlobalTool.CurrentTestPlanParameter.VectorParamneters[i];
        //            if (Tmp.Vector2.ContainsKey(vectortmp.VectorName) == false)
        //                Tmp.Vector2.Add(vectortmp.VectorName, new List<int>());
        //            Tmp.Vector2[vectortmp.VectorName].Clear();
        //            for (int n = 0; n < vectortmp.BitLinkLst.Count; n++)
        //            {
        //                if (n == 0)
        //                {
        //                    Tmp.Vector2[vectortmp.VectorName].Add(1);
        //                }
        //                else
        //                {
        //                    string[] DecVector = vectortmp.BitLinkLst[n].BitDec.Split(',');
        //                    Tmp.Vector2[vectortmp.VectorName].Add(0);
        //                    for (int m = 0; m < DecVector.Length; m++)
        //                    {
        //                        //Left
        //                        if (LeftNgInfor.ToArray().Contains(DecVector[m]))
        //                        {
        //                            Tmp.Vector2[vectortmp.VectorName][Tmp.Vector2[vectortmp.VectorName].Count - 1] = 1;
        //                            break;
        //                        }
        //                        else
        //                        {
        //                            Tmp.Vector2[vectortmp.VectorName][Tmp.Vector2[vectortmp.VectorName].Count - 1] = 0;
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //    }
        //    catch
        //    { }
        //}
        #endregion



        #region FishBoneUpdateToProdcut
        public static bool FindFishBoneParameterByFishBoneTypeName()
        {
            GrenralFishboneParameter grenralFishboneParameter = new GrenralFishboneParameter();

            if (ProductIni.loadLoactionType == LoadLoactionType.Fishbone|| ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
            {
                if (IAutomationDevice.mGlobal.ToTryLoad(ref grenralFishboneParameter, FishBoneConfigFilPath) == false)
                {
                    MessageBox.Show("FishType cannot Find,Pls Chect It!");
                    return false;
                }
            }

            if (ProductIni.loadLoactionType== LoadLoactionType.Fishbone)
            {
                LoadFishBoneParam = null;
                if (ProductIni.EnableFishboneUnspecified_Load)//如果启用盲选模式，则先返回参数中第一个配置
                {
                    LoadFishBoneParam = grenralFishboneParameter.singleFishBoneParameters.First();
                }
                else
                {
                    LoadFishBoneParam = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == ProductIni.FishBoneTypeName);
                }

                if (LoadFishBoneParam == null)
                {
                    MessageBox.Show($"FishType cannot Find {ProductIni.FishBoneTypeName},Pls Chect It!");
                    return false;
                }
                //同步上料视觉,吹气，取料高度相关参数
                ProductIni.FristLocationLightValue = LoadFishBoneParam.FristLocationLightValue;
                ProductIni.SecondLocationLightValue = LoadFishBoneParam.SecondLocationLightValue;
                ProductIni.PreLoadCameraBuleRingLightValue = LoadFishBoneParam.PreLoadCameraBuleRingLightValue;
                ProductIni.PreLoadCameraExpTime = LoadFishBoneParam.PreLoadCameraExpTime;
                ProductIni.MaterialCameraPreciousZWorkPos = LoadFishBoneParam.MaterialCameraPreciousZWorkPos;
                ProductIni.ToolR_PickPosZ = LoadFishBoneParam.ToolR_PickPosZ;
            }

            if (ProductIni.unLoadLoactionType ==  UnLoadLoactionType.Fishbone)
            {
                UnLoadFishBoneParam = null;
                if (ProductIni.EnableFishboneUnspecified_UnLoad)//如果启用模式，则先返回参数中第一个配置
                {
                    UnLoadFishBoneParam = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == ProductIni.FishBoneTypeName_UnLoad);
                }
                else
                {
                    UnLoadFishBoneParam = grenralFishboneParameter.singleFishBoneParameters.Find(e => e.FishboneTypeName == ProductIni.FishBoneTypeName_UnLoad);
                }

                if (UnLoadFishBoneParam == null)
                {
                    MessageBox.Show($"FishType cannot Find {ProductIni.FishBoneTypeName_UnLoad},Pls Chect It!");
                    return false;
                }
                //同步下料视觉,吹气，放料高度相关参数
                ProductIni.UnLoadCameraExpTime = UnLoadFishBoneParam.UnLoadCameraExpTime;
                ProductIni.UnLoadCameraLightValue = UnLoadFishBoneParam.UnLoadCameraLightValue;
                ProductIni.UnLoadCameraRingLightValue = UnLoadFishBoneParam.UnLoadCameraRingLightValue;
                ProductIni.SnapCameraZPos = UnLoadFishBoneParam.SnapCameraZPos;
                ProductIni.UnLoadAirTime = UnLoadFishBoneParam.UnLoadAirTime;
                ProductIni.UnLoadPutDieZPos = UnLoadFishBoneParam.UnLoadPutDieZPos;
            }
            return true;
        }
        #endregion

        #region WaffleParkUpdateToProduct
        public static bool FindWaffleParamterByWaffleName()
        {
            try
            {
                GrenralWafflePackParameter grenralWafflePackParameter = new GrenralWafflePackParameter();
                IAutomationDevice.mGlobal.ToTryLoad(ref grenralWafflePackParameter, GlobalTool.WafflePackConfigFilPath);

                //上料华夫盒---上料类型为华夫盒才更新
                SingleWafflePackParameter currentProduct = new SingleWafflePackParameter();
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack)
                {
                    currentProduct = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == GlobalTool.ProductIni.LoadWaffleTypeName);
                    if (currentProduct == null)
                    {
                        MessageBox.Show("WaffleType cannot Find,Pls Chect It!");
                        return false;
                    }
                    ProductIni.SecondLocationLightValue = currentProduct.PointLight;
                    ProductIni.PreLoadCameraBuleRingLightValue = currentProduct.RingLight;
                    ProductIni.PreLoadCameraExpTime = currentProduct.ExposureTime;
                    ProductIni.MaterialCameraPreciousZWorkPos = currentProduct.CameraLocationZ;
                    //by_yxg_20250717:将华夫盒布局参数写进产品档
                    GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Load = currentProduct.SheetAearSettingCollection;
                }

                //下料华夫盒
                if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack)
                {
                    currentProduct = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == GlobalTool.ProductIni.UnLoadWaffleTypeName);
                    if (currentProduct == null)
                    {
                        MessageBox.Show("WaffleType cannot Find,Pls Chect It!");
                        return false;
                    }
                    ProductIni.UnLoadCameraLightValue_WafflePack = currentProduct.PointLight;
                    ProductIni.UnLoadCameraRingLightValue_WafflePack = currentProduct.RingLight;
                    ProductIni.UnLoadCameraExpTime_WafflePack = currentProduct.ExposureTime;
                    ProductIni.SnapCameraZPos_WafflePack = currentProduct.CameraLocationZ;
                    ProductIni.UnLoadAirTime = currentProduct.UnLoadAirTime;

                    //by_yxg_20250717:将华夫盒布局参数写进产品档
                    GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Unload = currentProduct.SheetAearSettingCollection;

                }

                //NG华夫盒
                currentProduct = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == GlobalTool.ProductIni.NGWaffleTypeName);
                if (currentProduct == null)
                {
                    MessageBox.Show("WaffleType cannot Find,Pls Chect It!");
                    return false;
                }
                ProductIni.UnLoadCameraLightValue_WafflePack = currentProduct.PointLight;
                ProductIni.UnLoadCameraRingLightValue_WafflePack = currentProduct.RingLight;
                ProductIni.UnLoadCameraExpTime_WafflePack = currentProduct.ExposureTime;
                ProductIni.SnapCameraZPos_WafflePack = currentProduct.CameraLocationZ;

                //by_yxg_20250717:将华夫盒布局参数写进产品档
                GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_NG = currentProduct.SheetAearSettingCollection;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public static void GetRowColFormWaffle(string name,ref int Rows,ref int Cols)
        {
            GrenralWafflePackParameter grenralWafflePackParameter = new GrenralWafflePackParameter();
            IAutomationDevice.mGlobal.ToTryLoad(ref grenralWafflePackParameter, GlobalTool.WafflePackConfigFilPath);
             Rows = 6;
             Cols = 6;
            switch (name)
            {
                case "NG":
                    var currentProductNG = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == GlobalTool.ProductIni.NGWaffleTypeName);
                    if (currentProductNG != null)
                    {
                        if (currentProductNG.SheetAearSettingCollection.Count > 0)
                        {
                            Rows = currentProductNG.SheetAearSettingCollection.First().RowMaxCount;
                            Cols = currentProductNG.SheetAearSettingCollection.First().ColMaxCount;
                        }
                    }
                    break;
                case "Load":
                    var currentProductLoad = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == GlobalTool.ProductIni.LoadWaffleTypeName);
                    if (currentProductLoad != null)
                    {
                        if (currentProductLoad.SheetAearSettingCollection.Count > 0)
                        {
                            Rows = currentProductLoad.SheetAearSettingCollection.First().RowMaxCount;
                            Cols = currentProductLoad.SheetAearSettingCollection.First().ColMaxCount;
                        }
                    }
                    break;
                case "Unload":
                    var currentProductUnLoad = grenralWafflePackParameter.singleWafflePackParameters.Find(e => e.ToString() == GlobalTool.ProductIni.UnLoadWaffleTypeName);
                    if (currentProductUnLoad != null)
                    {
                        if (currentProductUnLoad.SheetAearSettingCollection.Count > 0)
                        {
                            Rows = currentProductUnLoad.SheetAearSettingCollection.First().RowMaxCount;
                            Cols = currentProductUnLoad.SheetAearSettingCollection.First().ColMaxCount;
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        #endregion

        #region 压力计

        public static bool AutoPinZero(DATAStation Wst)
        {
            try
            {

                if (EquipSetting.IsMonitorPress == false) return false;
                if (GlobalTool.EquipSetting.IsMonitorPress && GlobalTool.IsLoadProductConfig && modbusClient != null)
                {

                    switch (Wst)
                    {
                        case DATAStation.RightStage:
                            if (SysIni.Pin1.MonitorEnable && SysIni.Pin1.ZeroEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin1.ZeroDelayTime * 1000));
                                // GlobalTool.LogView.LogInfor(Wst+ "Pin1" + "执行归零前，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(1), 1), Color.Black);
                                GlobalTool.modbusClient.ZeroClear(EquipSetting.RightPinChannel);
                                //  GlobalTool.LogView.LogInfor(Wst + "Pin1" + "执行归零后，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(1), 1), Color.Black);
                            }

                            if (SysIni.Pin2.MonitorEnable && SysIni.Pin2.ZeroEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin2.ZeroDelayTime * 1000));
                                // GlobalTool.LogView.LogInfor(Wst + "Pin2" + "执行归零前，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(2), 1), Color.Black);
                                GlobalTool.modbusClient.ZeroClear(2);
                                // GlobalTool.LogView.LogInfor(Wst + "Pin2" + "执行归零后，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(2), 1), Color.Black);
                            }

                            if (SysIni.Pin3.MonitorEnable && SysIni.Pin3.ZeroEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin3.ZeroDelayTime * 1000));
                                // GlobalTool.LogView.LogInfor(Wst + "Pin3" + "执行归零前，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(3), 1), Color.Black);
                                GlobalTool.modbusClient.ZeroClear(3);
                                // GlobalTool.LogView.LogInfor(Wst + "Pin3" + "执行归零后，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(3), 1), Color.Black);
                            }
                            break;
                        case DATAStation.LeftStage:
                            if (SysIni.Pin4.MonitorEnable && SysIni.Pin4.ZeroEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin4.ZeroDelayTime * 1000));
                                //GlobalTool.LogView.LogInfor(Wst + "Pin4" + "执行归零前，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(4), 1), Color.Black);
                                GlobalTool.modbusClient.ZeroClear(EquipSetting.LeftPinChannel);
                                //GlobalTool.LogView.LogInfor(Wst + "Pin4" + "执行归零后，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(4), 1), Color.Black);
                            }
                            if (SysIni.Pin5.MonitorEnable && SysIni.Pin5.ZeroEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin5.ZeroDelayTime * 1000));
                                // GlobalTool.LogView.LogInfor(Wst + "Pin5" + "执行归零前，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(5), 1), Color.Black);
                                GlobalTool.modbusClient.ZeroClear(5);
                                // GlobalTool.LogView.LogInfor(Wst + "Pin5" + "执行归零后，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(5), 1), Color.Black);
                            }

                            if (SysIni.Pin6.MonitorEnable && SysIni.Pin6.ZeroEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin6.ZeroDelayTime * 1000));
                                //GlobalTool.LogView.LogInfor(Wst + "Pin6" + "执行归零前，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(6), 1), Color.Black);
                                GlobalTool.modbusClient.ZeroClear(6);
                                // GlobalTool.LogView.LogInfor(Wst + "Pin6" + "执行归零后，电压值：" + Math.Round(GlobalTool.modbusClient.GetFromPLC(6), 1), Color.Black);
                            }

                            break;
                    }
                }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                return false;
            }
            return true;
        }
        public static bool AutoPinMonitor(DATAStation Wst)
        {
            try
            {
                if (EquipSetting.IsMonitorPress == false) return false;
                if (GlobalTool.EquipSetting.IsMonitorPress && GlobalTool.IsLoadProductConfig && modbusClient != null)
                {
                    List<bool> PinStatus = new List<bool>();
                    PinStatus.Clear();
                    switch (Wst)
                    {
                        case DATAStation.RightStage:
                            if (SysIni.Pin1.MonitorEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin1.ReadDelayTime * 1000));
                                SysIni.Pin1.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(GlobalTool.EquipSetting.RightPinChannel), 2);
                                if (SysIni.Pin1.PinEnable)
                                {
                                    PinStatus.Add(SysIni.Pin1.RealVal >= SysIni.Pin1.PressValRef);
                                }
                            }

                            if (SysIni.Pin2.MonitorEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin2.ReadDelayTime * 1000));
                                SysIni.Pin2.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(2), 2);
                                if (SysIni.Pin2.PinEnable)
                                {
                                    PinStatus.Add(SysIni.Pin2.RealVal >= SysIni.Pin2.PressValRef);
                                }
                            }

                            if (SysIni.Pin3.MonitorEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin3.ReadDelayTime * 1000));
                                SysIni.Pin3.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(3), 2);
                                if (SysIni.Pin3.PinEnable)
                                {
                                    PinStatus.Add(SysIni.Pin3.RealVal >= SysIni.Pin3.PressValRef);
                                }
                            }
                            break;
                        case DATAStation.LeftStage:
                            if (SysIni.Pin4.MonitorEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin4.ReadDelayTime * 1000));
                                SysIni.Pin4.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(GlobalTool.EquipSetting.LeftPinChannel), 2);
                                if (SysIni.Pin4.PinEnable)
                                {
                                    PinStatus.Add(SysIni.Pin4.RealVal >= SysIni.Pin4.PressValRef);
                                }
                            }
                            if (SysIni.Pin5.MonitorEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin5.ReadDelayTime * 1000));
                                SysIni.Pin5.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(5), 2);
                                if (SysIni.Pin5.PinEnable)
                                {
                                    PinStatus.Add(SysIni.Pin5.RealVal >= SysIni.Pin5.PressValRef);
                                }
                            }

                            if (SysIni.Pin6.MonitorEnable)
                            {
                                System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin6.ReadDelayTime * 1000));
                                SysIni.Pin6.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(6), 2);
                                if (SysIni.Pin6.PinEnable)
                                {
                                    PinStatus.Add(SysIni.Pin6.RealVal >= SysIni.Pin6.PressValRef);
                                }
                            }

                            break;
                    }

                    foreach (var pin in PinStatus)
                    {
                        if (!pin) return false;
                    }
                }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                return false;
            }
            return true;
        }
        public static void PinMonitorJudge(DATAStation Wst, string SN)
        {
            try
            {
                if (GlobalTool.EquipSetting.IsMonitorPress && SysIni != null && modbusClient != null)
                {
                    if (System.IO.Directory.Exists(DataSavePathString + "\\" + GlobalTool.ProductName + "\\" + "RawData\\PinMonitor\\") == false)
                    {
                        System.IO.Directory.CreateDirectory(DataSavePathString + "\\" + GlobalTool.ProductName + "\\" + "RawData\\PinMonitor\\");
                    }
                    string SavePath = DataSavePathString + "\\" + GlobalTool.ProductName + "\\RawData\\PinMonitor\\";
                    string fileName = string.Format("{0}_{1}.csv", new object[] { Wst, DateTime.Now.ToString("yyyy-MM-dd") });

                    switch (Wst)
                    {
                        case DATAStation.RightStage:
                            {

                                if (SysIni.Pin1.MonitorEnable)
                                {
                                    System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin1.ReadDelayTime * 1000));
                                    SysIni.Pin1.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(GlobalTool.EquipSetting.RightPinChannel), 2);
                                }

                                if (SysIni.Pin2.MonitorEnable)
                                {
                                    System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin2.ReadDelayTime * 1000));
                                    SysIni.Pin2.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(2), 1);
                                }

                                if (SysIni.Pin3.MonitorEnable)
                                {
                                    System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin3.ReadDelayTime * 1000));
                                    SysIni.Pin3.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(3), 1);
                                }

                                if (System.IO.File.Exists(SavePath + fileName) == false)
                                {
                                    string s = "time,No,Pin1,Pin2,Pin3";
                                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(SavePath + fileName, true))
                                    {
                                        sw.WriteLine(s);
                                    }
                                }


                                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(SavePath + fileName, true))
                                {
                                    string msg = string.Format("{0},{1},{2},{3},{4}", new object[]
                                    {
                                    DateTime.Now.ToString("MM-dd HH:mm:ss"), SN,
                                    SysIni.Pin1.RealVal, SysIni.Pin2.RealVal,
                                    SysIni.Pin3.RealVal
                                    });
                                    sw.WriteLine(msg);
                                }

                            }
                            break;
                        case DATAStation.LeftStage:
                            {
                                if (SysIni.Pin4.MonitorEnable)
                                {
                                    System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin4.ReadDelayTime * 1000));
                                    SysIni.Pin4.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(GlobalTool.EquipSetting.LeftPinChannel), 2);
                                }

                                if (SysIni.Pin5.MonitorEnable)
                                {
                                    System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin5.ReadDelayTime * 1000));
                                    SysIni.Pin5.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(5), 1);
                                }

                                if (SysIni.Pin6.MonitorEnable)
                                {
                                    System.Threading.Thread.Sleep(Convert.ToInt32(SysIni.Pin6.ReadDelayTime * 1000));
                                    SysIni.Pin6.RealVal = Math.Round(GlobalTool.modbusClient.GetFromPLC(6), 1);
                                }

                                if (System.IO.File.Exists(SavePath + fileName) == false)
                                {
                                    string s = "time,No,Pin4,Pin5,Pin6";
                                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(SavePath + fileName, true))
                                    {
                                        sw.WriteLine(s);
                                    }
                                }

                                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(SavePath + fileName, true))
                                {
                                    string msg = string.Format("{0},{1},{2},{3},{4}", new object[]
                                    {
                                    DateTime.Now.ToString("MM-dd HH:mm:ss"), SN,
                                    SysIni.Pin4.RealVal, SysIni.Pin5.RealVal,
                                    SysIni.Pin6.RealVal
                                    });
                                    sw.WriteLine(msg);
                                }
                            }
                            break;
                    }
                }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
        }
        public static bool PinMonitorJudge(DATAStation Wst, string SN,double pinPress)
        {
            bool PinStatus = true;
            try
            {
                if (GlobalTool.EquipSetting.IsMonitorPress && SysIni != null && modbusClient != null)
                {
                    double min = -999;
                    double max = 999;
                    int pinIndex = 1;
                    switch (Wst)
                    {
                        case DATAStation.RightStage:
                            pinIndex = EquipSetting.RightPinChannel;
                            break;
                        case DATAStation.LeftStage:
                            pinIndex = EquipSetting.LeftPinChannel;

                            break;
                        default:
                            break;
                    }
                    switch (pinIndex)
                    {
                        case 1:
                            if (SysIni.Pin1.MonitorEnable)
                            {
                                min = SysIni.Pin1.MonitorDown;
                                max = SysIni.Pin1.MonitorUp;
                            }
                            break;
                        case 2:
                            if (SysIni.Pin2.MonitorEnable)
                            {
                                min = SysIni.Pin2.MonitorDown;
                                max = SysIni.Pin2.MonitorUp;
                            }
                            break;
                        case 3:
                            if (SysIni.Pin3.MonitorEnable)
                            {
                                min = SysIni.Pin3.MonitorDown;
                                max = SysIni.Pin3.MonitorUp;
                            }
                            break;
                        case 4:
                            if (SysIni.Pin4.MonitorEnable)
                            {
                                min = SysIni.Pin4.MonitorDown;
                                max = SysIni.Pin4.MonitorUp;
                            }
                            break;
                        case 5:
                            if (SysIni.Pin5.MonitorEnable)
                            {
                                min = SysIni.Pin5.MonitorDown;
                                max = SysIni.Pin5.MonitorUp;
                            }
                            break;
                        case 6:
                            if (SysIni.Pin6.MonitorEnable)
                            {
                                min = SysIni.Pin6.MonitorDown;
                                max = SysIni.Pin6.MonitorUp;
                            }
                            break;

                        default:
                            break;
                    }

                    if (pinPress>max||pinPress< min)
                    {
                        string msg = $"{Wst} 扎针压力异常！监测压力值：{pinPress}，压力上限：{max}，压力下限：{min}";
                        string Enmsg = $"{Wst} Abnormal needle pressure!Monitoring pressure values：{pinPress}，pressure Upper：{max}，pressure Lower：{min}";
                        PinStatus = false;
                        STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                        WorkFlow.ActionTriggerPause(msg, Enmsg);
                        GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Red);
                    }
                }
            }
            catch (Exception exp)
            {
                PinStatus=false;
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                string msg  = $"{Wst} 扎针压力异常！请检查压力监控器连接状态！";
                string Enmsg = $"{Wst} Abnormal needle pressure! Please check the pressure monitor connection status!";
                WorkFlow.ActionTriggerPause(msg, Enmsg);
            }
            return PinStatus;
        }

        public static bool IsAutoRPinRun = false;
        public static bool FindPressR()
        {
            IsAutoRPinRun = true;
            var Wst = DATAStation.RightStage;
            try
            {
                if (EquipSetting.IsMonitorPress == false) return true;
                if (GlobalTool.AutoPinMonitor(Wst))
                {
                    while (IsAutoRPinRun)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm) return false;
                        if (!GlobalTool.AutoPinMonitor(Wst)) break;
                        double Pos1 = 0;
                        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z),
                            ref Pos1);
                        Pos1 -= SysIni.RPinAutoStep;
                        if (Pos1 < SysIni.RPinAutoNLimit || Pos1 > SysIni.RPinAutoPLimit)
                        {
                            GlobalTool.LogView.LogInfor(string.Format("{0} 位置超出界限，循环结束！", new object[] { Wst }),
                                string.Format("{0} position exceeds the limit, loop ends！", new object[] { Wst }),
                                Color.Red);
                            break;
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), Pos1);
                        Thread.Sleep(200);
                    }

                    while (IsAutoRPinRun)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm) return false;
                        if (GlobalTool.AutoPinMonitor(Wst)) break;
                        double Pos1 = 0;
                        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z),
                            ref Pos1);
                        Pos1 += SysIni.RPinAutoStep;
                        if (Pos1 < SysIni.RPinAutoNLimit || Pos1 > SysIni.RPinAutoPLimit)
                        {
                            GlobalTool.LogView.LogInfor(string.Format("{0} 位置超出界限，循环结束！", new object[] { Wst }),
                                 string.Format("{0} position exceeds the limit, loop ends！", new object[] { Wst }),
                                Color.Red);
                            return false;
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), Pos1);
                        Thread.Sleep(200);
                    }
                    return true;
                }
                else
                {
                    while (IsAutoRPinRun)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm) return false;
                        if (GlobalTool.AutoPinMonitor(Wst)) break;
                        double Pos1 = 0;
                        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z),
                            ref Pos1);
                        Pos1 += SysIni.RPinAutoStep;
                        if (Pos1 < SysIni.RPinAutoNLimit || Pos1 > SysIni.RPinAutoPLimit)
                        {
                            GlobalTool.LogView.LogInfor(string.Format("{0} 位置超出界限，循环结束！", new object[] { Wst }),
                                 string.Format("{0} position exceeds the limit, loop ends！", new object[] { Wst }),
                                Color.Red);
                            return false;
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_A_Z), Pos1);
                        Thread.Sleep(200);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                IsAutoRPinRun = false;
                GlobalTool.LogView.LogInfor(string.Format("{0} {1}", new object[] { Wst, ex.Message }), string.Format("{0} {1}", new object[] { Wst, ex.Message }), Color.Red);
                return false;
            }
        }
        public static bool IsAutoLPinRun = false;
        public static bool FindPressL()
        {
            IsAutoLPinRun = true;
            var Wst = DATAStation.LeftStage;
            try
            {
                if (EquipSetting.IsMonitorPress == false) return true;
                if (GlobalTool.AutoPinMonitor(Wst))
                {
                    while (IsAutoLPinRun)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm) return false;
                        if (!GlobalTool.AutoPinMonitor(Wst)) break;
                        double Pos1 = 0;
                        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z),
                            ref Pos1);
                        Pos1 -= SysIni.LPinAutoStep;
                        if (Pos1 < SysIni.LPinAutoNLimit || Pos1 > SysIni.LPinAutoPLimit)
                        {
                            GlobalTool.LogView.LogInfor(string.Format("{0} 位置超出界限，循环结束！", new object[] { Wst }),
                                 string.Format("{0} position exceeds the limit, loop ends！", new object[] { Wst }),
                                Color.Red);
                            break;
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), Pos1);
                        Thread.Sleep(200);
                    }

                    while (IsAutoLPinRun)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm) return false;
                        if (GlobalTool.AutoPinMonitor(Wst)) break;
                        double Pos1 = 0;
                        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z),
                            ref Pos1);
                        Pos1 += SysIni.LPinAutoStep;
                        if (Pos1 < SysIni.LPinAutoNLimit || Pos1 > SysIni.LPinAutoPLimit)
                        {
                            GlobalTool.LogView.LogInfor(string.Format("{0} 位置超出界限，循环结束！", new object[] { Wst }),
                                 string.Format("{0} position exceeds the limit, loop ends！", new object[] { Wst }),
                                Color.Red);
                            return false;
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), Pos1);
                        Thread.Sleep(200);
                    }
                    return true;
                }
                else
                {
                    while (IsAutoLPinRun)
                    {
                        if (GlobalTool.RunStatus == MachineRunStatu.Alarm) return false;
                        if (GlobalTool.AutoPinMonitor(Wst)) break;
                        double Pos1 = 0;
                        GlobalTool.AxisContorl.GetCommandPos(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z),
                            ref Pos1);
                        Pos1 += SysIni.LPinAutoStep;
                        if (Pos1 < SysIni.LPinAutoNLimit || Pos1 > SysIni.LPinAutoPLimit)
                        {
                            GlobalTool.LogView.LogInfor(string.Format("{0} 位置超出界限，循环结束！", new object[] { Wst }),
                                 string.Format("{0} position exceeds the limit, loop ends！", new object[] { Wst }),
                                Color.Red);
                            return false;
                        }
                        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Pin_B_Z), Pos1);
                        Thread.Sleep(200);
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                IsAutoRPinRun = false;
                GlobalTool.LogView.LogInfor(string.Format("{0} {1}", new object[] { Wst, ex.Message }), string.Format("{0} {1}", new object[] { Wst, ex.Message }), Color.Red);
                return false;
            }
        }
        #endregion

        public static void CopyDirectory()
        {
            try
            {
                Directory.CreateDirectory(GlobalTool.ConFigBackUpPath);
                string dirName = string.Empty, dirToZip = string.Empty, zipedFile = string.Empty;
                dirToZip = "C:\\LIV\\Config\\";
                if (System.IO.Directory.Exists(ConFigBackUpPath) == false)
                    System.IO.Directory.CreateDirectory(ConFigBackUpPath);
                zipedFile = ConFigBackUpPath + "\\Config-" + DateTime.Now.ToString("yyyy-MM-dd_hh_mm") + ".zip"; //压缩后的目标文件 
                ZipClass Zc = new ZipClass();
                Zc.ZipDir(dirToZip, zipedFile, 6);
                LogView.LogInfor("Config已备份", "Config BackUp Over", Color.Black);
            }

            catch (Exception ex)
            {
            }
        }    
        public static void JudgNgCount(string RankName)
        {
            try
            {
                if (SysIni.IsJudgContiunsNGCount)
                {
                    if (RankName == "NG")
                    {
                        NGCountContiuns = NGCountContiuns + 1;
                        if (NGCountContiuns > SysIni.ContiunsNGCount)
                        {
                            // NGCountContiuns = 0;
                            WorkFlow.ActionTriggerPause("测试结果连续 NG 个数超标！", "The number of consecutive NG test results exceeds the standard");
                        }
                    }
                    else
                    { NGCountContiuns = 0; }
                }
            }
            catch
            { }
        }
        public static void JudgOCR(string OCR)
        {
            if (SysIni.IsWatchOCR)
            {
                try
                {
                    WorkFlow.SampleOCRPeek.Add(OCR);
                }
                catch
                { }
                try
                {
                    if (OCR.Contains("$"))
                        OCRNGCount++;
                    if (OCRNGCount > SysIni.SampleNGCount)
                    {
                        OCRNGCount = 0;
                        WorkFlow.ActionTriggerPause("OCR识别异常个数超标！", "The number of OCR recognition anomalies exceeds the limit!");
                    }
                }
                catch
                { }
                try
                {
                    if (SysIni.IsSameSampleAlrm)
                    {
                        List<string> tmp = WorkFlow.SampleOCRPeek.GroupBy(x => x).Where(x => x.Count() > 1).Select(x => x.Key).ToList();
                        if (tmp.Count > SysIni.OCRSameSampleCoutiunsCount)
                        {
                            WorkFlow.SampleOCRPeek.Clear();
                            WorkFlow.ActionTriggerPause("OCR识别有重复项个数过多！", "OCR recognition has too many duplicate items");
                            return;
                        }
                    }
                    if (WorkFlow.SampleOCRPeek.Count > SysIni.OCRSamples)
                        WorkFlow.SampleOCRPeek.Clear();
                }
                catch
                { }
            }
        }

     
        #region 初始化
        public static void InitialAll()
        {
            if (System.IO.Directory.Exists(MainTestPlanDir.FullName) == false)
            {
                System.IO.Directory.CreateDirectory(MainTestPlanDir.FullName);
            }
            STD_IFrameWork.cFrameWork.SetInitializationComponentNumber(12);

            try
            {
                GlobelRankNewName = GlobalTool.GetUserRankName("c:\\LIV\\Config\\TestData.mdb");
            }
            catch
            { }
            //BackUp
            for (int i = 0; i < Enum.GetNames(typeof(SheetAreaName)).Length; i++)
            {
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), Enum.GetNames(typeof(SheetAreaName))[i])] = 0;
            }
            try
            {
                if (IAutomationDevice.mGlobal.ToTryLoad<List<GlobleCorrelation>>(ref GlobalTool.GlobleCorrelations, GlobalTool.Path_GlobleCorrelations) == false)
                    GlobalTool.GlobleCorrelations = new List<GlobleCorrelation>();
            }
            catch
            { }

           
            LoadEquipmentConfig();

            //
            #region Initial Folder
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Check Need Folder Exist");
            if (ProductionCofigDir.Exists == false) ProductionCofigDir.Create();
            if (ProductionPosCofigDir.Exists == false) ProductionPosCofigDir.Create();
            // if (LogDir.Exists == false) LogDir.Create();
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Check Need Folder Over");
            #endregion
            GlobalTool.CopyDirectory();
            #region Read Setting
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Load Profile Setting");
            LoadProfile();
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Load Profile Setting");
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Load Equipment Setting");
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Load Equipment Setting");
            #endregion
            #region Initial AxisController
            if (IAutomationDevice.mGlobal.CreatAxisObject(IAutomationDevice.mGlobal.AxisCardTpye.DMC500, Application.StartupPath, ref AxisContorl) == IAutomationDevice.mGlobal.CreatObjectError.NoError)
            {
                Hashtable tmp = new Hashtable();
                AxisContorl.Initial();
                tmp.Add("IniFile", "");
                if (EquipSetting.ConfigFile1 != null)
                    tmp.Add("DMCIniFile", EquipSetting.ConfigFile1);
                if (EquipSetting.ConfigFile2 != null)
                    tmp.Add("DMCIniFile1", EquipSetting.ConfigFile2);
                if (EquipSetting.ConfigFile3 != null)
                    tmp.Add("DMCIniFile2", EquipSetting.ConfigFile3);
                AxisContorl.Operation(ref tmp);
                AxisContorl.SetSeverOn(0, 1);
                AxisContorl.SetSeverOn(1, 1);
                AxisContorl.SetSeverOn(2, 1);
                for (int i = 0; i < 36; i++)
                {
                    AxisContorl.StopImmediate(i);
                    AxisContorl.SetSeverOn(i, 1);
                    AxisContorl.SetSeverOn(i, 1);
                }
                //增加canIO连接
                try
                {
                    short ret = CanIO. nmc_set_connect_state(2, 1, 1, 0);
                    LogView.LogInfor($"Can IO Connect ret={ret}", $"Can IO Connect ret={ret}", Color.Black);
                }
                catch (Exception ex)
                {
                    LogView.LogInfor($"Can io 连接失败!{ex}", $"Can io 连接失败!{ex}", Color.Black);
                }
            }
            else
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor("轴卡设备初始失败，请确认相关配置是否正确？");
                STD_IFrameWork.异常信息.Instance.ShowPannel();
            }
            #endregion
            ////软件启动默认开启屏蔽模式
            GlobalTool.SetOutPut(OutPutNameType.DebugMode, false);

            Thread.Sleep(500);
            #region Initial TCM 1031
            string enMsg = "Init temperature controller ";
            string msg = "开始初始化 控温模组 ";
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage(enMsg);
            LogView.LogInfor("开始初始化 控温模组", "Temperature control module initialization", Color.Black);

            for (int i = 0; i < EquipSetting.TECEquipment.Count; i++)
            {
                try
                {
                    Tcm1031.Add(EquipSetting.TECEquipment[i].BingStation, new TCM1031(EquipSetting.TECEquipment[i].TECCOMAddr));
                    Tcm1031[EquipSetting.TECEquipment[i].BingStation].SP_Open();
                    TcmTempture.Add(EquipSetting.TECEquipment[i].BingStation, 0);
                }
                catch (Exception exp)
                {
                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor(exp.ToString());
                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                    LogView.LogInfor(string.Format("{0} 平台 TEC地址为：{1} 初始化失败", new object[] { EquipSetting.TECEquipment[i].BingStation, EquipSetting.TECEquipment[i].TECCOMAddr }),
                        string.Format("The TEC address of platform {0} is: {1} Initialization failed", new object[] { EquipSetting.TECEquipment[i].BingStation, EquipSetting.TECEquipment[i].TECCOMAddr }), Color.Red);
                }
            }

            enMsg = "Temperature control module initialization completed";
            msg = "结束初始化 控温模组";
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage(enMsg);
            LogView.LogInfor(msg, enMsg, Color.Black);
            #endregion

            #region Initial Light Control
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial Light Control");
            var lightControllerDefinitions = EquipSetting.LightControllerConfiguration.Select(configuration =>
                new Hardware.Composition.LightControllerDefinition
                {
                    Name = configuration.LightControllerName,
                    Address = configuration.ControllerAdrr,
                    Protocol = ToLightControllerProtocol(configuration.LightControllerType)
                }).ToList();
            var lightChannelMappings = EquipSetting.CameraLightConfiguration.Select(configuration =>
                new Hardware.Composition.LightChannelMapping
                {
                    CameraName = configuration.CameraName.ToString(),
                    ControllerName = configuration.LightControllerName,
                    Channel = configuration.Channel
                }).ToList();
            IList<Hardware.Composition.LightControllerInitializationFailure> lightFailures =
                LightScenes.Initialize(lightControllerDefinitions, lightChannelMappings, IsOffLine);
            LightControl.Clear();
            foreach (KeyValuePair<string, ILightController> connectedController in LightScenes.GetConnectedControllers())
                LightControl[connectedController.Key] = connectedController.Value;
            foreach (Hardware.Composition.LightControllerInitializationFailure failure in lightFailures)
            {
                enMsg = string.Format("Init light controller failed，name:{0}", failure.Name);
                msg = string.Format("光源控制器初始化失败，控制器名称为:{0}", failure.Name);
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor(enMsg);
                STD_IFrameWork.异常信息.Instance.ShowPannel();
                LogView.LogInfor(msg, "The initialization of the light source controller failed, and the controller name is:" + failure.Name, Color.Red);
            }
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Initial Light Control");
            #endregion

            #region Initial LightSwtich
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Start Initial 光开关 ");

            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("End Initial 光开关 ");
            #endregion

            #region Initial AutoZoom Lens
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial AutoZoom Lens");
            if (LensControl.Initial(EquipSetting.LensCOMAddr) == false)
            {
                enMsg = "auto focus len init failed!";
                msg = "自动对焦镜头初始化失败！";
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor(enMsg);
                STD_IFrameWork.异常信息.Instance.ShowPannel();
                LogView.LogInfor("自动对焦镜头初始化失败！", "Auto focus lens initialization failed！", Color.Red);
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial AutoZoom Lens unSuceefully");
            }
            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial AutoZoom Lens unSuceefully");
            #endregion



            #region 光谱仪初始化
            for (int i = 0; i < EquipSetting.SpectrumConfigs.Count; i++)
            {
                if (EquipSetting.SpectrumConfigs[i].IsUseSpectrum&& !GlobalTool.IsOffLine)
                {
                    if (EquipSetting.SpectrumConfigs[i].SpectrumStation == DATAStation.RightStage)
                    {
                        if (OSADriver.ContainsKey(DATAStation.RightStage) == false)
                        {
                            if (EquipSetting.SpectrumConfigs[i].OSA_Type == OSAType.AQ6370B)
                            {
                                AQ6370_Socket tmp = new AQ6370_Socket(EquipSetting.SpectrumConfigs[i].IPAddress);
                                if (tmp.IsOSAExist)
                                    OSADriver.Add(DATAStation.RightStage, (IOSA)tmp);
                                else
                                {
                                    msg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "光谱仪初始化失败！";
                                    string Enmsg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "Spectrometer initialization failed！";
                                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor(msg);
                                    LogView.LogInfor(msg,Enmsg, Color.Red);
                                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                                }
                            }
                            else
                            {
                                MS9740A tmp = new MS9740A(EquipSetting.SpectrumConfigs[i].IPAddress);
                                if (tmp.IsOSAExist == true)
                                    OSADriver.Add(DATAStation.RightStage, (IOSA)tmp);
                                else
                                {
                                     msg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "光谱仪初始化失败！";
                                    string Enmsg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "Spectrometer initialization failed！";
                                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor(msg);
                                    LogView.LogInfor(msg, Enmsg, Color.Red);
                                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                                }
                            }
                            //  OSADriver.Add(DATAStation.RightStage, (IOSA)tmp);
                            GlobalTool.SetOsaZero(DATAStation.RightStage);
                        }
                    }
                    else
                    {
                        if (OSADriver.ContainsKey(DATAStation.LeftStage) == false)
                        {
                            if (EquipSetting.SpectrumConfigs[i].OSA_Type == OSAType.AQ6370B)
                            {
                                AQ6370_Socket tmp = new AQ6370_Socket(EquipSetting.SpectrumConfigs[i].IPAddress);
                                if (tmp.IsOSAExist)
                                    OSADriver.Add(DATAStation.LeftStage, (IOSA)tmp);
                                else
                                {
                                    msg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "光谱仪初始化失败！";
                                    string Enmsg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "Spectrometer initialization failed！";
                                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor(msg);
                                    LogView.LogInfor(msg, Enmsg, Color.Red);
                                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                                }
                            }
                            else
                            {
                                MS9740A tmp = new MS9740A(EquipSetting.SpectrumConfigs[i].IPAddress);
                                if (tmp.IsOSAExist)
                                    OSADriver.Add(DATAStation.LeftStage, (IOSA)tmp);
                                else
                                {
                                    msg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "光谱仪初始化失败！";
                                    string Enmsg = EquipSetting.SpectrumConfigs[i].SpectrumStation + "Spectrometer initialization failed！";
                                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor(msg);
                                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                                    LogView.LogInfor(msg, Enmsg, Color.Red);
                                }
                            }
                            GlobalTool.SetOsaZero(DATAStation.LeftStage);

                        }
                    }
                }
            }
            #endregion

            #region 冷水机
            if (EquipSetting.IsUsePunp&& !GlobalTool.IsOffLine)
            {
                Punp.StrComPort = EquipSetting.PunpCOMAddr.ToUpper().Contains("COM")
                   ? EquipSetting.PunpCOMAddr : "COM" + EquipSetting.PunpCOMAddr;

                if (!Punp.InitialComPort())
                {
                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor("冷却机串口初始化失败");
                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                    LogView.LogInfor("冷却机串口初始化失败！", "Cooling machine serial port initialization failed！" ,Color.Red);
                }
                else
                {
                    Punp.AlarmAction += Punp_AlarmAction;
                    Punp.IoSwitchON += Punp_IoSwitchON;
                    Punp.IoSwitchOff += Punp_IoSwitchOff;
                }
            }
            #endregion

            #region ModBusRTU

            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial 探针压力计");
            if (EquipSetting.IsMonitorPress&& !GlobalTool.IsOffLine)
            {
                modbusClient = new ModbusClient_Tcp(EquipSetting.MonitorCOMStr, 502); // zxf 20241127
                modbusClient.Connect();
                if (modbusClient.IsConnected == false)
                {
                    modbusClient = null;
                    STD_IFrameWork.异常信息.Instance.ShowMsgInfor("探针压力计初始化失败！");
                    STD_IFrameWork.异常信息.Instance.ShowPannel();
                    LogView.LogInfor($"探针压力计初始化失败！ip:{EquipSetting.MonitorCOMStr}, port:502 ", $"Probe pressure gauge initialization failed！ip:{EquipSetting.MonitorCOMStr}, port:502 ", Color.Red);
                    STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial 探针压力计 unSuceefully");
                }

            }

            STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Initial AutoZoom Lens unSuceefully");

            #endregion

            #region Scan Barcode
            if (EquipSetting.EnableScanFun&& !GlobalTool.IsOffLine)
            {
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Start Initial LoadHoneyWell ");
                LogView.LogInfor("上料条码枪初始化中！", "Start Initial LoadHoneyWell", Color.Black);
                LoadHonyWellHandler.Initial(EquipSetting.LoadScanPort);
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Initial LoadHoneyWell ");
                LogView.LogInfor("上料条码枪初始化结束！", "Over Initial LoadHoneyWell ", Color.Black);
                LogView.LogInfor("下料条码枪初始化中！", "Start Initial UnLoadHoneyWell", Color.Black);
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Start Initial UnLoadHoneyWell ");
                UnLoadHonyWellHandler.Initial(EquipSetting.UnLoadScanPort);
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Initial LoadHoneyWell ");
                LogView.LogInfor("下料条码枪初始化结束！", "Over Initial LoadHoneyWell ", Color.Black);
            }
            #endregion

            #region Srcew
            if (EquipSetting.EnableSrcew && !GlobalTool.IsOffLine)
            {
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Start Initial LoadScrewHandler ");
                LogView.LogInfor("上料螺丝批初始化中！", "Start Initial LoadScrewHandler", Color.Black);
                LoadScrewHandler.Connect(EquipSetting.LoadScrewPort, EquipSetting.LoadScrewIp);
                LoadScrewHandler.RevData += LoadScrewHandler_RevData;
                LoadScrewHandler2.Connect(EquipSetting.LoadScrewPort2, EquipSetting.LoadScrewIp2);
                LoadScrewHandler2.RevData += LoadScrewHandler_RevData;
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Initial LoadScrewHandler ");
                LogView.LogInfor("上料螺丝批初始化结束！", "Over Initial LoadScrewHandler ", Color.Black);

                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Start Initial UnLoadScrewHandler ");
                LogView.LogInfor("下料螺丝批初始化中！", "Start Initial UnLoadScrewHandler", Color.Black);
                UnLoadScrewHandler.Connect(EquipSetting.UnLoadScrewPort, EquipSetting.UnLoadScrewIp);
                UnLoadScrewHandler.RevData += LoadScrewHandler_RevData;
                UnLoadScrewHandler2.Connect(EquipSetting.UnLoadScrewPort2, EquipSetting.UnLoadScrewIp2);
                UnLoadScrewHandler2.RevData += LoadScrewHandler_RevData;
                STD_IFrameWork.cFrameWork.SetInitializationPanelMessage("Over Initial UnLoadScrewHandler ");
                LogView.LogInfor("下料螺丝批初始化结束！", "Over Initial UnLoadScrewHandler ", Color.Black);
            }
            #endregion

            #region 测高仪连接
            if (!GlobalTool.IsOffLine)
            {
                if (EquipSetting.HLG_LoadSensor.Enable)
                {
                    EquipSetting.HLG_LoadSensor.Connect();
                }
                if (EquipSetting.HLG_UnloadSensor.Enable)
                {
                    EquipSetting.HLG_UnloadSensor.Connect();
                }
            }
            #endregion

            if (!GlobalTool.IsOffLine)
            {
                if (EquipSetting.VisionCommucationMode == eCommiuncationMode.客户端)
                {
                    Task t = new Task(new Action(() => { LoadLocationClient.Connect(EquipSetting.LoadCamerePort, EquipSetting.CamereIP); }));
                    t.Start();
                    LoadLocationClient.RevData += LoadLocationClient_RevData;
                    Task t1 = new Task(new Action(() => { OCRClient.Connect(EquipSetting.OCRCamerePort, EquipSetting.CamereIP); }));
                    t1.Start();
                    OCRClient.RevData += OCRClient_RevData;
                    Task t2 = new Task(new Action(() => { LeftClient.Connect(EquipSetting.LowTestCamerePort, EquipSetting.CamereIP); }));
                    t2.Start();
                    LeftClient.RevData += LeftClient_RevData;

                    Task t3 = new Task(new Action(() => { DownClient.Connect(EquipSetting.UnLoadCamerePort, EquipSetting.CamereIP); }));
                    t3.Start();
                    DownClient.RevData += DownClient_RevData; ;

                    Task t4 = new Task(new Action(() => { UnLoadClient.Connect(EquipSetting.UnLoadCamerePort, EquipSetting.CamereIP); }));
                    t4.Start();
                    UnLoadClient.RevData += UnLoadClient_RevData;
                }
                else
                {
                    //Task t111 = new Task(new Action(() => { RoughLoadLocationSever.InitialSever(EquipSetting.RoughLoadCamerePort, EquipSetting.CamereIP); }));
                    //t111.Start();
                    //RoughLoadLocationSever.ClientData += LoadLocationClient_RevData;
                    Task t = new Task(new Action(() => { LoadLocationSever.InitialSever(EquipSetting.LoadCamerePort, EquipSetting.CamereIP); }));
                    t.Start();
                    LoadLocationSever.ClientData += LoadLocationClient_RevData;
                    Task t1 = new Task(new Action(() => { OCRSever.InitialSever(EquipSetting.OCRCamerePort, EquipSetting.CamereIP); }));
                    t1.Start();
                    OCRSever.ClientData += OCRClient_RevData;
                    Task t2 = new Task(new Action(() => { LeftSever.InitialSever(EquipSetting.LowTestCamerePort, EquipSetting.CamereIP); }));
                    t2.Start();
                    LeftSever.ClientData += LeftClient_RevData;

                    Task t3 = new Task(new Action(() => { DownSever.InitialSever(EquipSetting.DownCameraPort, EquipSetting.CamereIP); }));
                    t3.Start();
                    DownSever.ClientData += DownClient_RevData;

                    Task t4 = new Task(new Action(() => { UnLoadSever.InitialSever(EquipSetting.UnLoadCamerePort, EquipSetting.CamereIP); }));
                    t4.Start();
                    UnLoadSever.ClientData += UnLoadClient_RevData;
                    //Task t4 = new Task(new Action(() => { LeftRearSever.InitialSever(EquipSetting.LeftRearCamerePort, EquipSetting.CamereIP); }));
                    //t4.Start();
                    //LeftRearSever.ClientData += LeftRearClient_RevData;

                    //Task t5 = new Task(new Action(() => { RightRearSever.InitialSever(EquipSetting.RightRearCamerePort, EquipSetting.CamereIP); }));
                    //t5.Start();
                    //RightRearSever.ClientData += RightRearClient_RevData;


                    Task t6 = new Task(new Action(() => { ParmeterSever.InitialSever(EquipSetting.ParameterPort, EquipSetting.CamereIP); }));
                    t6.Start();
                    ParmeterSever.ClientData += ParmeterSever_ClientData;

                    //Task t7 = new Task(new Action(() => { MidDownCamSever.InitialSever(EquipSetting.MidDownCameraPort, EquipSetting.CamereIP); }));
                    //t7.Start();
                    //MidDownCamSever.ClientData += MidDownClient_RevData;
                }
            }

            IAutomationDevice.mGlobal.InitialParameter();
            IAutomationDevice.mGlobal.LoadAxisConfig();
            switch (EquipSetting.SMUType)
            {
                case eSMUType.Ke260x_3022F:
                    {
                        SMUController.cSMU2600_Trig3022 tmp1 = new SMUController.cSMU2600_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp1.InitialSMU();
                        }
                        tmp1.OnMessage += Tmp1_OnMessage;
                        RightSMU = tmp1;
                        LeftSMU = tmp1;
                        
                        break;

                    }
                case eSMUType.Ke260x2_3022F:
                    {
                        SMUController.cSMU2600x2_Trig3022 tmp1 = new SMUController.cSMU2600x2_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp1.InitialSMU();
                        }
                        tmp1.OnMessage += Tmp1_OnMessage;
                        RightSMU = tmp1;
                        LeftSMU = tmp1;

                        break;
                    }
                case eSMUType.Ke260x_260x2_3022F:
                    {
                        SMUController.cSMU2600_Trig3022 tmp2 = new SMUController.cSMU2600_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp2.InitialSMU();
                        }
                        object _3022f = tmp2.Get3022F();
                        SMUController.cSMU2600x2_Trig3022 tmp1 = new SMUController.cSMU2600x2_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp1.InitialSMU();
                            tmp1.Set3022F(_3022f);
                        }

                        tmp1.OnMessage += Tmp1_OnMessage;
                        RightSMU = tmp1;
                        LeftSMU = tmp2;
                        break;
                    }
                case eSMUType.Ke260x_Vektrex_3022F:
                    {
                        SMUController.cSMU2600_Trig3022 tmp2 = new SMUController.cSMU2600_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp2.InitialSMU();
                        }
                        object _3022f = tmp2.Get3022F();
                        SMUController.cSMUVektrex_7510_Trig3022 tmp1 = new SMUController.cSMUVektrex_7510_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp1.InitialSMU();
                            tmp1.Set3022F(_3022f);
                        }

                        tmp1.OnMessage += Tmp1_OnMessage;
                        RightSMU = tmp1;
                        LeftSMU = tmp2;
                        break;
                    }
                case eSMUType.Vektrex_7510_Trig3022:
                    {
                        SMUController.cSMUVektrex_7510_Trig3022 tmp1 = new SMUController.cSMUVektrex_7510_Trig3022();
                        if (!GlobalTool.IsOffLine)
                        {
                            tmp1.InitialSMU();
                        }
                        tmp1.OnMessage += Tmp1_OnMessage;
                        RightSMU = tmp1;
                        LeftSMU = tmp1;

                        break;

                    }
                
                case eSMUType.None:
                    break;
            }

            try
            {
                string[] useraxisname = File.ReadAllLines(Application.StartupPath + "\\AxisName.txt");
                for (int i = 0; i < useraxisname.Length; i++)
                {
                    try
                    {
                        UserDefineNameDic.Add(useraxisname[i].Split(',')[0], useraxisname[i].Split(',')[1]);
                    }
                    catch (Exception exp)
                    {
                        LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                    }
                }
            }
            catch (Exception exp)
            {
                LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

            try
            {
                IAutomationDevice.mGlobal.ToTryLoad<HardWareCountInfor>(ref HardWareCount, @"C:\LIV\Config\\HardWareCount.xml");
            }
            catch
            { }

            GlobalTool.SetDoorStatus(true);
            
        }

        private static void LoadScrewHandler_RevData(string Msg)
        {
            try
            {
                LogView.LogInfor(Msg, Msg, Color.Black);
            }
            catch
            { }
        }

        private static void Tmp1_OnMessage(string Msg, int ErrorCode)
        {
            try
            {
                if (ErrorCode==-1)
                {
                    LogView.LogInfor(Msg, Msg, Color.Red);
                }
                LogView.LogInfor(Msg, Msg, Color.Black);
                if (Msg.Split(',').Length == 3)
                {
                    try
                    {
                        CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), Msg.Split(',')[0]);
                        FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(cTAnalysisStep, Msg.Split(',')[1], Msg.Split(',')[2]);
                    }
                    catch
                    { }
                }
            }
            catch
            { }
        }

        public static bool IsVisionProjectChangeOk;
        public static bool IsVisionProjectChangeRevice;
        static void ParmeterSever_ClientData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                try
                {
                    if (Msg.Contains("LoadProject"))
                    {
                        IsVisionProjectChangeRevice = true;
                        if (Msg.Split(',')[1] == "1")
                        {
                            IsVisionProjectChangeOk = true;
                        }
                        else
                        {
                            IsVisionProjectChangeOk = false;
                        }
                    }
                }
                catch
                { }
            }
        }

        static void Punp_IoSwitchOff()
        {
            SetOutPut(OutPutNameType.插座4开关, false);
        }

        static void Punp_IoSwitchON()
        {
            SetOutPut(OutPutNameType.插座4开关, true);
            System.Threading.Thread.Sleep(2000);
            SetOutPut(OutPutNameType.插座4开关, false);
        }

        static void Punp_AlarmAction(IEnumerable<string> obj)
        {
            for (int i = 0; i < obj.Count(); i++)
            {
                LogView.LogInfor(((List<string>)obj)[i], ((List<string>)obj)[i], Color.Red);
            }
        }


        public static int SNIndex = 0;
        #region 相机通讯
        static void OCRClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                if (Msg == "") return;
                RightForntCameraInformation.IsRecvieData = false;
                RightForntCameraInformation.OffSetX = 0;
                RightForntCameraInformation.OffSetY = 0;
                RightForntCameraInformation.OffSetAngle = 0;

                string[] ReciveData = Msg.Split(',');

                RightForntCameraInformation.IsVisionReslut = false;
                RightForntCameraInformation.OCRSN = "$$$$$";
                SNIndex++;
                try
                {
                    if (ReciveData[0] == "CYES")
                    {
                        RightForntCameraInformation.IsVisionReslut = true;
                        string[] OffSetData = ReciveData[1].Split('_');
                        RightForntCameraInformation.OffSetX = 1 * Convert.ToDouble(OffSetData[0]);
                        RightForntCameraInformation.OffSetY = 1 * Convert.ToDouble(OffSetData[1]);
                        RightForntCameraInformation.OffSetAngle = 1 * Convert.ToDouble(OffSetData[2]);

                        if (OffSetData.Length >= 4)
                        {
                            if (OffSetData[3].Length > 3 && OffSetData[3].Contains("?") == false)
                            {
                                switch (GlobalTool.ProductIni.ocrstation)
                                {
                                    case OCRStation.RightCamera:
                                        {
                                            RightForntCameraInformation.OCRSN = OffSetData[3];
                                            break;
                                        }
                                }
                            }
                        }
                        if (OffSetData.Length >= 5)
                        {
                            RightForntCameraInformation.OcrPictruePath = OffSetData[4];
                        }
                    }
                    if (ReciveData[0] == "CNO")
                    {
                        RightForntCameraInformation.OffSetAngle = 0;
                        RightForntCameraInformation.OffSetX = 0;
                        RightForntCameraInformation.OffSetY = 0;

                    }
                }
                catch (Exception exp)
                {
                    LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }

                if (ReciveData[0] == "OCR_Letter")
                {
                    RightForntCameraInformation.OCRSN = ReciveData[1];
                    IsOCRRecve = true;
                }

                RightForntCameraInformation.IsRecvieData = true;

            }
        }
        static void RightRearClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                if (Msg == "") return;
                RightRearCameraInformation.OCRSN = "$$$$$";
                GlobalTool.RightRearCameraInformation.IsRecvieData = false;
                GlobalTool.RightRearCameraInformation.OffSetX = 0;
                GlobalTool.RightRearCameraInformation.OffSetY = 0;
                GlobalTool.RightRearCameraInformation.OffSetAngle = 0;
                string[] ReciveData = Msg.Split(',');
                GlobalTool.RightRearCameraInformation.IsVisionReslut = false;
                if (ReciveData[0] == "CYES")
                {
                    GlobalTool.RightRearCameraInformation.IsVisionReslut = true;
                    string[] OffSetData = ReciveData[1].Split('_');
                    GlobalTool.RightRearCameraInformation.OffSetX = -Convert.ToDouble(OffSetData[0]);
                    GlobalTool.RightRearCameraInformation.OffSetY = -Convert.ToDouble(OffSetData[1]);
                    GlobalTool.RightRearCameraInformation.OffSetAngle = -1 * Convert.ToDouble(OffSetData[2]);
                    try
                    {
                        if (OffSetData[3].Length > 3)
                        {
                            if (OffSetData[3].Contains("?")) OffSetData[3] = OffSetData[3].Replace('?', '$');
                            RightRearCameraInformation.OCRSN = OffSetData[3];

                        }
                    }
                    catch
                    { }
                }
                if (ReciveData[0] == "CNO")
                {
                    GlobalTool.RightRearCameraInformation.OffSetX = 0;
                    GlobalTool.RightRearCameraInformation.OffSetY = 0;
                    GlobalTool.RightRearCameraInformation.OffSetAngle = 0;
                    RightRearCameraInformation.OCRSN = "$$$$$";
                }
                GlobalTool.RightRearCameraInformation.IsRecvieData = true;
            }
        }

        static void LeftClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                if (Msg == "") return;
                GlobalTool.LeftForntCameraInformation.IsRecvieData = false;
                GlobalTool.LeftForntCameraInformation.OffSetX = 0;
                GlobalTool.LeftForntCameraInformation.OffSetY = 0;
                GlobalTool.LeftForntCameraInformation.OffSetAngle = 0;
                string[] ReciveData = Msg.Split(',');
                GlobalTool.LeftForntCameraInformation.IsVisionReslut = false;
                if (ReciveData[0] == "CYES")
                {
                    GlobalTool.LeftForntCameraInformation.IsVisionReslut = true;
                    string[] OffSetData = ReciveData[1].Split('_');
                    GlobalTool.LeftForntCameraInformation.OffSetX = Convert.ToDouble(OffSetData[0]);
                    GlobalTool.LeftForntCameraInformation.OffSetY = Convert.ToDouble(OffSetData[1]);
                    GlobalTool.LeftForntCameraInformation.OffSetAngle = 1 * Convert.ToDouble(OffSetData[2]);
                    try
                    {
                        if (ProductIni.ocrstation == OCRStation.LeftCamera)
                            LeftForntCameraInformation.OCRSN = OffSetData[3];
                    }
                    catch
                    { }
                }
                if (ReciveData[0] == "CNO")
                {
                    GlobalTool.LeftForntCameraInformation.OffSetX = 0;
                    GlobalTool.LeftForntCameraInformation.OffSetY = 0;
                    GlobalTool.LeftForntCameraInformation.OffSetAngle = 0;
                }
                GlobalTool.LeftForntCameraInformation.IsRecvieData = true;
            }
        }
        static void LeftRearClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                if (Msg == "") return;
                GlobalTool.LeftRearCameraInformation.IsRecvieData = false;
                GlobalTool.LeftRearCameraInformation.OffSetX = 0;
                GlobalTool.LeftRearCameraInformation.OffSetY = 0;
                GlobalTool.LeftRearCameraInformation.OffSetAngle = 0;
                string[] ReciveData = Msg.Split(',');
                GlobalTool.LeftRearCameraInformation.IsVisionReslut = false;
                if (ReciveData[0] == "CYES")
                {
                    GlobalTool.LeftRearCameraInformation.IsVisionReslut = true;
                    string[] OffSetData = ReciveData[1].Split('_');
                    GlobalTool.LeftRearCameraInformation.OffSetX = Convert.ToDouble(OffSetData[0]);
                    GlobalTool.LeftRearCameraInformation.OffSetY = Convert.ToDouble(OffSetData[1]);
                    GlobalTool.LeftRearCameraInformation.OffSetAngle = -1 * Convert.ToDouble(OffSetData[2]);
                    try
                    {
                        if (ProductIni.ocrstation == OCRStation.LeftRearCamera)
                            LeftRearCameraInformation.OCRSN = OffSetData[3];
                    }
                    catch
                    { }
                }
                if (ReciveData[0] == "CNO")
                {
                    GlobalTool.LeftRearCameraInformation.OffSetX = 0;
                    GlobalTool.LeftRearCameraInformation.OffSetY = 0;
                    GlobalTool.LeftRearCameraInformation.OffSetAngle = 0;
                }
                GlobalTool.LeftRearCameraInformation.IsRecvieData = true;
            }
        }
        private static void UnLoadClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                if (Msg == "") return;
                GlobalTool.UnLoadCameraInformation.IsRecvieData = false;
                GlobalTool.UnLoadCameraInformation.OffSetX = 0;
                GlobalTool.UnLoadCameraInformation.OffSetY = 0;
                GlobalTool.UnLoadCameraInformation.OffSetAngle = 0;
                string[] ReciveData = Msg.Split(',');
                GlobalTool.UnLoadCameraInformation.IsVisionReslut = false;
                if (ReciveData[0] == "CYES")
                {
                    GlobalTool.UnLoadCameraInformation.IsVisionReslut = true;
                    string[] OffSetData = ReciveData[1].Split('_');
                    GlobalTool.UnLoadCameraInformation.OffSetX = Convert.ToDouble(OffSetData[0]);
                    GlobalTool.UnLoadCameraInformation.OffSetY = Convert.ToDouble(OffSetData[1]);
                    GlobalTool.UnLoadCameraInformation.OffSetAngle = Convert.ToDouble(OffSetData[2]);
                }
                if (ReciveData[0] == "CNO")
                {
                    GlobalTool.UnLoadCameraInformation.OffSetX = 0;
                    GlobalTool.UnLoadCameraInformation.OffSetY = 0;
                    GlobalTool.UnLoadCameraInformation.OffSetAngle = 0;
                }

                if (ReciveData[0].ToUpper() == "PRERUN")
                {
                    GlobalTool.UnLoadCameraInformation.IsPreRun = true;
                    return;
                }
                GlobalTool.UnLoadCameraInformation.IsRecvieData = true;
            }
        }
        private static void DownClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                GlobalTool.DownCameraInformation.IsRecvieData = false;
                GlobalTool.DownCameraInformation.OffSetX = 0;
                GlobalTool.DownCameraInformation.OffSetY = 0;
                GlobalTool.DownCameraInformation.OffSetAngle = 0;
                string[] ReciveData = Msg.Split(',');
                GlobalTool.DownCameraInformation.IsVisionReslut = false;
                if (ReciveData[0] == "CYES")
                {
                    GlobalTool.DownCameraInformation.IsVisionReslut = true;
                    string[] OffSetData = ReciveData[1].Split('_');
                    GlobalTool.DownCameraInformation.OffSetX = Convert.ToDouble(OffSetData[0]);
                    GlobalTool.DownCameraInformation.OffSetY = Convert.ToDouble(OffSetData[1]);
                    GlobalTool.DownCameraInformation.OffSetAngle = Convert.ToDouble(OffSetData[2]);
                }
                if (ReciveData[0] == "CNO")
                {
                    GlobalTool.DownCameraInformation.OffSetX = 0;
                    GlobalTool.DownCameraInformation.OffSetY = 0;
                    GlobalTool.DownCameraInformation.OffSetAngle = 0;
                }

                if (ReciveData[0].ToUpper() == "PRERUN")
                {
                    GlobalTool.DownCameraInformation.IsPreRun = true;
                    return;
                }
                GlobalTool.DownCameraInformation.IsRecvieData = true;
            }
        }

        private static void MidDownClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType == RecDataType.RecClientData)
            {
                GlobalTool.MidDownCameraInformation.IsRecvieData = false;
                GlobalTool.MidDownCameraInformation.OffSetX = 0;
                GlobalTool.MidDownCameraInformation.OffSetY = 0;
                GlobalTool.MidDownCameraInformation.OffSetAngle = 0;
                string[] ReciveData = Msg.Split(',');
                GlobalTool.MidDownCameraInformation.IsVisionReslut = false;
                if (ReciveData[0] == "CYES")
                {
                    GlobalTool.MidDownCameraInformation.IsVisionReslut = true;
                    string[] OffSetData = ReciveData[1].Split('_');
                    GlobalTool.MidDownCameraInformation.OffSetX = Convert.ToDouble(OffSetData[0]);
                    GlobalTool.MidDownCameraInformation.OffSetY = Convert.ToDouble(OffSetData[1]);
                    GlobalTool.MidDownCameraInformation.OffSetAngle = Convert.ToDouble(OffSetData[2]);
                }
                if (ReciveData[0] == "CNO")
                {
                    GlobalTool.MidDownCameraInformation.OffSetX = 0;
                    GlobalTool.MidDownCameraInformation.OffSetY = 0;
                    GlobalTool.MidDownCameraInformation.OffSetAngle = 0;
                }

                if (ReciveData[0].ToUpper() == "PRERUN")
                {
                    GlobalTool.MidDownCameraInformation.IsPreRun = true;
                    return;
                }
                GlobalTool.MidDownCameraInformation.IsRecvieData = true;
            }
        }

        static void LoadLocationClient_RevData(string Msg, RecDataType DataType)
        {
            if (DataType != RecDataType.RecClientData) return;
            if (Msg == "") return;
            LoadCameraInformation.OffSetAngle = 0;
            LoadCameraInformation.OffSetX = 0;
            LoadCameraInformation.OffSetY = 0;
            LoadCameraInformation.OCRSN = "";
            string[] ReciveData = Msg.Split(',');
            LoadCameraInformation.IsVisionReslut = false;
            if (ReciveData[0] == "CYES")
            {

                string[] OffSetData = ReciveData[1].Split('_');
                if (OffSetData.Length > 2)
                {
                    LoadCameraInformation.OffSetAngle = Convert.ToDouble(OffSetData[2]);
                    LoadCameraInformation.OffSetX = Convert.ToDouble(OffSetData[0]);
                    LoadCameraInformation.OffSetY = Convert.ToDouble(OffSetData[1]);
                    LoadCameraInformation.IsVisionReslut = true;
                    try
                    {
                        if (OffSetData.Length > 3)
                        {
                            if (ProductIni.ocrstation == OCRStation.LoadCamera)
                            {
                                LoadCameraInformation.OCRSN = OffSetData[3].Replace('?', '$');
                                //LoadCameraInformation.AutoOCRSN = OffSetData[3].Replace('?', '$');
                            }
                        }
                        if (OffSetData.Length > 4)
                        {
                            if (GlobalTool.ProductIni.ocrstation == OCRStation.LoadCamera)
                            {
                                //LoadCameraInformation.OCRConfidence = OffSetData[4];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
                    }
                }

                if (ReciveData.Length > 2)
                {
                    //LoadCameraInformation.ImagePath = ReciveData[2];
                }
            }
            if (ReciveData[0] == "CNO")
            {
                LoadCameraInformation.IsHaveChip = !GlobalTool.SysIni.IsJudgFindExit;
                LoadCameraInformation.OffSetAngle = 0;
                LoadCameraInformation.OffSetX = 0;
                LoadCameraInformation.OffSetY = 0;
            }
            if (ReciveData[0] == "CP")
            {
                if (ReciveData.Length > 2)
                {
                    if (ReciveData[1] == "YES")
                    {

                        LoadCameraInformation.CellpPitch = Convert.ToDouble(ReciveData[2]);
                        LoadCameraInformation.BarOffSetX = Convert.ToDouble(ReciveData[3]);
                        LoadCameraInformation.BarOffSetY = Convert.ToDouble(ReciveData[4]);

                        try
                        {
                            if (GlobalTool.ProductIni != null)
                            {
                                if (LoadCameraInformation.CellpPitch < GlobalTool.ProductIni.DieSizeWidth)
                                    LoadCameraInformation.CellpPitch = GlobalTool.ProductIni.DieSizeWidth;
                            }
                        }
                        catch (Exception e)
                        {
                        }

                        LoadCameraInformation.BarResult = true;
                    }
                    else
                    {
                        LoadCameraInformation.BarResult = false;
                        LoadCameraInformation.BarOffSetX = 0;
                        LoadCameraInformation.CellpPitch = 0;
                        LoadCameraInformation.BarOffSetY = 0;
                    }
                }
                else
                {
                    LoadCameraInformation.BarResult = false;
                    LoadCameraInformation.BarOffSetX = 0;
                    LoadCameraInformation.CellpPitch = 0;
                    LoadCameraInformation.BarOffSetY = 0;
                }
            }
            GlobalTool.LoadCameraInformation.IsRecvieData = true;
        }
        #endregion

        #endregion

        #region Load Config
        private static void LoadProfile()
        {
            if (IAutomationDevice.mGlobal.ToTryLoad<LIV_Profile_Paramter>(ref ProfileParameter, Path_Profile_Setting) == false)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor("Profile Setting File Not Exit,准备创建新的文件");
                STD_IFrameWork.异常信息.Instance.ShowPannel("OK");
                ProfileParameter = new LIV_Profile_Paramter();
                IAutomationDevice.mGlobal.TryToSave<LIV_Profile_Paramter>(ProfileParameter, Path_Profile_Setting);
            }


        }
        private static void LoadEquipmentConfig()
        {
            if (IAutomationDevice.mGlobal.ToTryLoad<EquipmentSetting>(ref EquipSetting, Path_Equipment_Setting) == false)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor("EquipmentSetting File Not Exit,准备创建新的文件");
                STD_IFrameWork.异常信息.Instance.ShowPannel("OK");
                EquipSetting = new EquipmentSetting();
                IAutomationDevice.mGlobal.TryToSave<EquipmentSetting>(EquipSetting, Path_Equipment_Setting);
            }
            if (IAutomationDevice.mGlobal.ToTryLoad<SystemConfiguration>(ref SysIni, Path_System_Setting) == false)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor("SystemSetting File Not Exit,准备创建新的文件");
                STD_IFrameWork.异常信息.Instance.ShowPannel("OK");
                SysIni = new SystemConfiguration();
                IAutomationDevice.mGlobal.TryToSave<SystemConfiguration>(SysIni, Path_System_Setting);
            }
            SysIni.UpCameraPostion = eUpCameraPostion.中间轴;
            if (IAutomationDevice.mGlobal.ToTryLoad<cAearSettingCollection>(ref SheetAreaCollectIni, Path_System_StroageSetting) == false)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor("收纳配置 File Not Exit,准备创建新的文件");
                STD_IFrameWork.异常信息.Instance.ShowPannel("OK");
                SheetAreaCollectIni = new cAearSettingCollection();
                IAutomationDevice.mGlobal.TryToSave<cAearSettingCollection>(SheetAreaCollectIni, Path_System_StroageSetting);
            }
            if (IAutomationDevice.mGlobal.ToTryLoad<List<LoadMultipleBar.MultipleBarModel>>(ref MultipleBars, Path_System_LoadingSetting) == false)
            {
                STD_IFrameWork.异常信息.Instance.ShowMsgInfor("上料配置 File Not Exit,准备创建新的文件");
                STD_IFrameWork.异常信息.Instance.ShowPannel("OK");
                MultipleBars = new List<LoadMultipleBar.MultipleBarModel>();
                IAutomationDevice.mGlobal.TryToSave<List<LoadMultipleBar.MultipleBarModel>>(MultipleBars, Path_System_LoadingSetting);
            }
        }
        #endregion

        #region 获取轴名称对应的ID
        public static int GetAxisIdByAxisName(AxisNameType Name)
        {
            string AxisName = Name.ToString(); ;
            if (UserDefineNameDic.ContainsKey(Name.ToString()))
            {
                AxisName = UserDefineNameDic[Name.ToString()];
            }
            IAutomationDevice.AxisCardConfig tmp = IAutomationDevice.mGlobal._AxisConfig.ConfigCollection.Find(e => e.name == AxisName);
            if (tmp != null)
            {
                return tmp.CardID;
            }
            return -1;
        }

        #endregion

        #region 获取轴ID对应的名称
        public static string GetAxisNameByAxisID(int CardID)
        {
            IAutomationDevice.AxisCardConfig tmp = IAutomationDevice.mGlobal._AxisConfig.ConfigCollection.Find(e => e.CardID == CardID);
            if (tmp != null)
            {
                return tmp.name;
            }
            return "null";
        }

        #endregion

        #region EQ Axis Move
        public static bool EQGoToSafePostion()
        {
            if (!LoadScrewHandlerUp())
            {
                MyMessageBox.Show("上料螺丝无法归位，请检查！");
                return false;
            }
            if (!UnLoadScrewHandlerUp())
            {
                MyMessageBox.Show("下料螺丝无法归位，请检查！");
                return false;
            }
            WorkFlow.SrcapPickAction(false, DATAStation.LeftStage);
            WorkFlow.SrcapPickAction(false, DATAStation.RightStage);

            WorkFlow.PinGoSafekPos(DATAStation.RightStage);
            WorkFlow.PinGoSafekPos(DATAStation.LeftStage);

            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Tool_A_Z), SysIni.CarryZ1SafePostition);
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Tool_B_Z), SysIni.CarryZ2SafePostition);
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Tool_C_Z), SysIni.CarryZ3SafePostition);

            //if (GlobalTool.SysIni.IsMidAxisREnable)
            //{
            //    GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Tool_B_θ), WorkFlow.MidNozzleR_PosOrig, 1, false);
            //}
            double X1Pos = 0;
            double X2Pos = 0;
            double X3Pos = 0;
            AxisContorl.GetCommandPos(GetAxisIdByAxisName(AxisNameType.Carry_X1), ref X1Pos);
            AxisContorl.GetCommandPos(GetAxisIdByAxisName(AxisNameType.Carry_X2), ref X2Pos);
            AxisContorl.GetCommandPos(GetAxisIdByAxisName(AxisNameType.Carry_X3), ref X3Pos);

            if (Math.Abs(X1Pos - SysIni.ToolAInDownCameraCenterPostition.X1) < 1)
            {
                AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X1), SysIni.CarryX1SafePostition, 1, true);
                AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X2), SysIni.CarryX2SafePostition, 1, true);
            }
            if (Math.Abs(X2Pos - SysIni.UpCameraViewThimble.X2) < 1)
            {
                AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X3), SysIni.CarryX3SafePostition, 1, true);
                AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X2), SysIni.CarryX2SafePostition, 1, true);
            }
            if (Math.Abs(X2Pos - SysIni.ToolBInDownCameraCenterPostition.X2) < 1)
            {
                AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X2), SysIni.CarryX2SafePostition, 1, true);
                AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X3), SysIni.CarryX3SafePostition, 1, true);

            }
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X1), SysIni.CarryX1SafePostition, 1, false);
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X2), SysIni.CarryX2SafePostition, 1, false);
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X3), SysIni.CarryX3SafePostition, 1, false);

            while (true)
            {
                Application.DoEvents();
                bool MotionDonX1 = false, MotionDonX2 = false, MotionDonX3 = false;
                AxisContorl.MotionReady(GetAxisIdByAxisName(AxisNameType.Carry_X1), ref MotionDonX1);
                AxisContorl.MotionReady(GetAxisIdByAxisName(AxisNameType.Carry_X2), ref MotionDonX2);
                AxisContorl.MotionReady(GetAxisIdByAxisName(AxisNameType.Carry_X3), ref MotionDonX3);

                if (MotionDonX1 & MotionDonX2 & MotionDonX3)
                    break;
            }
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X1), SysIni.CarryX1SafePostition, 1, false);
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X2), SysIni.CarryX2SafePostition, 1, false);
            AxisContorl.MoveAbs(GetAxisIdByAxisName(AxisNameType.Carry_X3), SysIni.CarryX3SafePostition, 1, false);
            while (true)
            {
                Application.DoEvents();
                bool MotionDonX1 = false, MotionDonX2 = false, MotionDonX3 = false;
                AxisContorl.MotionReady(GetAxisIdByAxisName(AxisNameType.Carry_X1), ref MotionDonX1);
                AxisContorl.MotionReady(GetAxisIdByAxisName(AxisNameType.Carry_X2), ref MotionDonX2);
                AxisContorl.MotionReady(GetAxisIdByAxisName(AxisNameType.Carry_X3), ref MotionDonX3);

                if (MotionDonX1 & MotionDonX2 & MotionDonX3)
                    break;
            }
            return true;
        }

        #endregion

        #region 温控

        public static void StartTecSafeWatch(WorkStation Wst, double targetValue)
        {
            new Task(new Action(() =>
            {
                DateTime StartTime = DateTime.Now;
                double StartTempture = GlobalTool.Tcm1031[Wst].Temp_Actual_Query();
                while (true)
                {
                    System.Threading.Thread.Sleep(10);
                    if (DateTime.Now.Subtract(StartTime).TotalSeconds > GlobalTool.EquipSetting.TimeCheckTecSafe)
                    {
                        double CurremtTempture = GlobalTool.Tcm1031[Wst].Temp_Actual_Query();
                        if (
                            Math.Abs(CurremtTempture - StartTempture) < GlobalTool.EquipSetting.RangeCheckTecSafe
                            && (Math.Abs(CurremtTempture - targetValue) > GlobalTool.EquipSetting.RangeCheckTecSafe)
                        )
                        {
                            WorkFlow.ActionTriggerPause("TEC传感器异常！TEC 已停止工作！", "TEC sensor abnormal! TEC has stopped working!");
                            GlobalTool.Tcm1031[Wst].TCM_OutputStatus_SET(0);
                            break;
                        }
                        break;
                    }
                }
            })).Start();

        }


        public static double SetPID(double TargetTemperature, WorkStation eType)
        {
            double offset = 0;
            TECEquiment TECParameter = EquipSetting.TECEquipment.Find(e => e.BingStation == eType);
            for (int i = 0; i < TECParameter.Offset.Count; i++)
            {
                if (TargetTemperature >= TECParameter.Offset[i].RangeMinValue && TargetTemperature <= TECParameter.Offset[i].RangeMaxValue)
                {
                    if (TECParameter.Offset[i].IsSetPIDInterVal)
                        GlobalTool.Tcm1031[eType].TCM_PIDInterVal_SET(TECParameter.Offset[i].InterValTime);
                    if (TECParameter.Offset[i].IsSetPID)
                        GlobalTool.Tcm1031[eType].TCM_PID_SET(TECParameter.Offset[i].PValue, TECParameter.Offset[i].IValue, TECParameter.Offset[i].DValue);
                }
            }
            return offset;
        }

        public static double Offset(double TargetTemperature, WorkStation eType)
        {
            double offset = 0;
            TECEquiment TECParameter = EquipSetting.TECEquipment.Find(e => e.BingStation == eType);
            if (TECParameter != null)
            {
                for (int i = 0; i < TECParameter.Offset.Count; i++)
                {
                    if (TargetTemperature >= TECParameter.Offset[i].RangeMinValue && TargetTemperature <= TECParameter.Offset[i].RangeMaxValue)
                    {
                        return TECParameter.Offset[i].Offset;
                    }
                }
            }

            return offset;
        }

        public static eOutPutMode TECOutMode(double TargetTemperature, WorkStation eType, ref bool FindMode)
        {
            FindMode = false;
            TECEquiment TECParameter = EquipSetting.TECEquipment.Find(e => e.BingStation == eType);
            if (TECParameter != null)
            {
                for (int i = 0; i < TECParameter.Offset.Count; i++)
                {
                    if (TargetTemperature >= TECParameter.Offset[i].RangeMinValue && TargetTemperature <= TECParameter.Offset[i].RangeMaxValue)
                    {
                        FindMode = true;
                        LogView.LogInfor(eType + "-控温模式:" + TECParameter.Offset[i].OutPutMode,
                            eType + "-Temperature control mode:" + TECParameter.Offset[i].OutPutMode, Color.Black);
                        return TECParameter.Offset[i].OutPutMode;
                    }
                }
            }
            return eOutPutMode.Cooling_Mode;
        }

        public static bool IsNeedAirWork(double TargetTemperature, WorkStation eType)
        {
            double offset = 0;
            TECEquiment TECParameter = EquipSetting.TECEquipment.Find(e => e.BingStation == eType);
            if (TECParameter != null)
            {
                for (int i = 0; i < TECParameter.Offset.Count; i++)
                {
                    if (TargetTemperature >= TECParameter.Offset[i].RangeMinValue && TargetTemperature <= TECParameter.Offset[i].RangeMaxValue)
                    {
                        return TECParameter.Offset[i].IsNeedAirWork;
                    }
                }
            }

            return false;
        }
        public static bool[] TecBusy = new bool[4];
        public static void StartHighTestATeperature(double TargetTemp, double StabaleTime = 5, bool IsOnlySwitch = false)
        {
            RightATargetTemp = TargetTemp;
            if (WatchTempStatus == "OFF" && IsOnlySwitch == false)
            {
                IsHigTestAStableEnd = true;
                return;
            }
            //if (TecBusy[0])
            //{
            //    LogView.LogInfor("右平台平台A Tec 正在工作，请等待结束后再操作", Color.Red);
            //    return;
            //}
            TecBusy[0] = true;
            Tcm1031[WorkStation.RightStageA].TargetTemp_Adjust(TargetTemp + Offset(TargetTemp, WorkStation.RightStageA));
            HighTestATemprature = TcmTempture[WorkStation.RightStageA];
            Tcm1031[WorkStation.RightStageA].TCM_OutputStatus_SET(1);
            if (IsNeedAirWork(TargetTemp, WorkStation.RightStageA))
            {
                SetOutPut(OutPutNameType.Platform_A_Air, true);
            }
            LogView.LogInfor("右平台平台A开始控温", "Right platform  starts temperature control", Color.Black);
            System.Diagnostics.Stopwatch stopWh = new System.Diagnostics.Stopwatch();
            stopWh.Start();
            while (true)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
                if (RunStatus == MachineRunStatu.Stop) return;
                HighTestATemprature = TcmTempture[WorkStation.RightStageA]; ;
                if (HighTestATemprature > TargetTemp - ProfileParameter.TECRange && HighTestATemprature < TargetTemp + ProfileParameter.TECRange)
                {
                    // SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
                    stopWh.Stop();
                    break;
                }
                System.Threading.Thread.Sleep(10);
            }
            if (IsOnlySwitch == true)
            {
                TecBusy[0] = false;
                return;
            }
            stopWh.Restart();
            LogView.LogInfor("右平台平台A开始稳定，稳定时间为：" + CurrentTestPlanParameter.HighTestAStableTime,
                "Right Platform  started to stabilize, with a stabilization time of：" + CurrentTestPlanParameter.HighTestAStableTime, Color.Black);
            while (true)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
                HighTestATemprature = TcmTempture[WorkStation.RightStageA];
                if (RunStatus == MachineRunStatu.Stop) return;
                HighTestATime = Convert.ToInt16((StabaleTime - stopWh.Elapsed.TotalSeconds)).ToString() + "  s";
                if (stopWh.Elapsed.TotalSeconds > StabaleTime)
                {
                    IsHigTestAStableEnd = true;
                    break;
                }
            }
            TecBusy[0] = false;
        }
        public static void StartHighTestBTeperature(double TargetTemp, double StabaleTime = 5, bool IsOnlySwitch = false)
        {
            RightBTargetTemp = TargetTemp;
            if (WatchTempStatus == "OFF" && IsOnlySwitch == false)
            {
                IsHigTestBStableEnd = true;
                return;
            }
            //if (TecBusy[1])
            //{
            //    LogView.LogInfor("右平台平台B Tec 正在工作，请等待结束后再操作", Color.Red);
            //    return;
            //}
            Tcm1031[WorkStation.RightStageB].TargetTemp_Adjust(TargetTemp + Offset(TargetTemp, WorkStation.RightStageB));
            TecBusy[1] = true;
            HighTestBTemprature = TcmTempture[WorkStation.RightStageB];
            Tcm1031[WorkStation.RightStageB].TCM_OutputStatus_SET(1);
            LogView.LogInfor("右平台平台B开始控温", "Right platform  starts temperature control", Color.Black);
            // if (IsOnlySwitch == true) return;
            if (IsNeedAirWork(TargetTemp, WorkStation.RightStageB))
            {
                SetOutPut(OutPutNameType.Platform_A_Air, true);
            }
            System.Diagnostics.Stopwatch stopWh = new System.Diagnostics.Stopwatch();
            stopWh.Start();
            while (true)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
                if (RunStatus == MachineRunStatu.Stop) return;
                HighTestBTemprature = TcmTempture[WorkStation.RightStageB];
                if (HighTestBTemprature > TargetTemp - ProfileParameter.TECRange && HighTestBTemprature < TargetTemp + ProfileParameter.TECRange)
                {
                    //  SetOutPut(OutPutNameType.Meteriel_A_Air_2, false);
                    stopWh.Stop();
                    break;
                }
                System.Threading.Thread.Sleep(10);
            }
            if (IsOnlySwitch == true)
            {
                TecBusy[1] = false;
                return;
            }
            stopWh.Restart();
            LogView.LogInfor("右平台平台B开始稳定，稳定时间为：" + CurrentTestPlanParameter.HighTestBStableTime,
                "Platform B on the right platform has started to stabilize, with a stabilization time of: " + CurrentTestPlanParameter.HighTestBStableTime, Color.Black);
            while (true)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
                HighTestBTemprature = TcmTempture[WorkStation.RightStageB]; ;
                if (RunStatus == MachineRunStatu.Stop) return;
                HighTestBTime = Convert.ToInt16((StabaleTime - stopWh.Elapsed.TotalSeconds)).ToString() + "  s";
                if (stopWh.Elapsed.TotalSeconds > StabaleTime)
                {
                    IsHigTestBStableEnd = true;
                    break;
                }
            }
            TecBusy[1] = false;
        }
        public static void StartLowTestATeperature(double TargetTemp, double StabaleTime = 5, bool IsOnlySwitch = false)
        {
            LeftATargetTemp = TargetTemp;
            if (WatchTempStatus == "OFF" && IsOnlySwitch == false)
            {
                IsLowTestAStableEnd = true;
                return;
            }
            TecBusy[2] = true;
            Tcm1031[WorkStation.LeftStageA].TargetTemp_Adjust(TargetTemp + Offset(TargetTemp, WorkStation.LeftStageA));
            LowTestATemprature = TcmTempture[WorkStation.LeftStageA];
            Tcm1031[WorkStation.LeftStageA].TCM_OutputStatus_SET(1);
            // if (IsOnlySwitch == true) return;
            LogView.LogInfor("左平台平台A开始控温", "Left platform  starts temperature control", Color.Black);
            if (IsNeedAirWork(TargetTemp, WorkStation.LeftStageA))
            {
                SetOutPut(OutPutNameType.Platform_B_Air, true);
            }
            System.Diagnostics.Stopwatch stopWh = new System.Diagnostics.Stopwatch();
            stopWh.Start();
            while (true)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
                if (RunStatus == MachineRunStatu.Stop) return;
                LowTestATemprature = TcmTempture[WorkStation.LeftStageA];
                // LogView.LogInfor("左平台平台A温度=" + LowTestATemprature, Color.Black);
                if (LowTestATemprature > TargetTemp - ProfileParameter.TECRange && LowTestATemprature < TargetTemp + ProfileParameter.TECRange)
                {
                    //  SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);
                    stopWh.Stop();
                    break;
                }
                System.Threading.Thread.Sleep(10);
            }
            if (IsOnlySwitch == true)
            {
                TecBusy[2] = false;
                return;
            }
            stopWh.Restart();
            LogView.LogInfor("左平台平台A开始稳定，稳定时间为：" + CurrentTestPlanParameter.LowTestAStableTime,
                "Platform A on the left platform begins to stabilize, with a stabilization time of:" + CurrentTestPlanParameter.LowTestAStableTime, Color.Black);
            while (true)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
                LowTestATemprature = TcmTempture[WorkStation.LeftStageA];
                if (RunStatus == MachineRunStatu.Stop) return;
                LowTestATime = Convert.ToInt16((StabaleTime - stopWh.Elapsed.TotalSeconds)).ToString() + "  s";
                if (stopWh.Elapsed.TotalSeconds > StabaleTime)
                {
                    IsLowTestAStableEnd = true;
                    break;
                }
            }
            TecBusy[2] = false;
        }

        #endregion

        #region 光谱仪操作


        public static event EventHandler ShowOSAPIC;
        public static void SetOSAData(int side)
        {
            if (ShowOSAPIC != null)
            {
                ShowOSAPIC.Invoke(side, null);
            }
        }
        public static bool IsSpectrumBusy = false;
        private static System.Diagnostics.Stopwatch TimeWatch = new System.Diagnostics.Stopwatch();


        public static void ConfigOSA(DATAStation Wst, SpectrumTestMode Tmp)
        {
            SpectrumConfig tmp = EquipSetting.SpectrumConfigs.Find(e => e.SpectrumStation == Wst);
            if (tmp == null) return;
            switch (tmp.OSA_Type)
            {
                case OSAType.MS9740A:
                    {
                        OSADriver[Wst].SetSweepMode("AP DFB");
                        OSADriver[Wst].SetResolution(Tmp.Resolution);
                        OSADriver[Wst].SetSamplingPoints(Tmp.Points.ToString());
                        OSADriver[Wst].SetCenterWavelenth(Tmp.CenterWL);
                        OSADriver[Wst].SetRefLvf(-10);
                        string Speed = Tmp.SweepSpeed > 1 ? "FAST" : "";
                        string VBW = "1000" + Speed;
                        switch (Tmp.Sensitivity)
                        {
                            case Sensitivity.HIGH1:
                            case Sensitivity.HIGH2:
                                VBW = "200" + Speed;
                                break;
                        }
                        OSADriver[Wst].SetCommand("VBW " + VBW);
                        OSADriver[Wst].SetSpan(Tmp.Span);
                        string SMT = Tmp.SmoothPt > 0 ? Tmp.SmoothPt.ToString() : "OFF";
                        OSADriver[Wst].SetCommand("SMT " + SMT);
                        if (Tmp.AverageTimes > 1)
                        {
                            OSADriver[Wst].SetCommand("AVT " + Tmp.AverageTimes);
                        }
                        else
                        {
                            OSADriver[Wst].SetCommand("AVT OFF");
                        }
                        if (Tmp.SMSRMDiff > 0)
                        {
                            OSADriver[Wst].SetCommand("STHRS MANUAL ");
                            OSADriver[Wst].SetCommand("AP DFB, SRES," + Tmp.SMSRMDiff);
                        }
                        else
                        {
                            OSADriver[Wst].SetCommand("STHRS AUTO ");
                        }
                        break;
                    }
                case OSAType.AQ6370B:
                    {
                        OSADriver[Wst].SetSweepMode("SMSR3" + "," + Tmp.Sensitivity);
                        OSADriver[Wst].SetResolution(Tmp.Resolution);
                        OSADriver[Wst].SetSamplingPoints(Tmp.Points.ToString());
                        OSADriver[Wst].SetCenterWavelenth(Tmp.CenterWL);
                        OSADriver[Wst].SetRefLvf(-10);
                        OSADriver[Wst].SetSpan(Tmp.Span);
                        OSADriver[Wst].SetCommand(":SENSE:SWEEP:SPEED " + Tmp.SweepSpeed + "X");
                        OSADriver[Wst].SetCommand(":CALCULATE:PARAMETER:SMSR:MASK " + Tmp.Mask + "nm");
                        OSADriver[Wst].SetCommand(":CALCulate:PARameter:COMMon:MDIFf " + Tmp.SMSRMDiff + "db");
                        OSADriver[Wst].SetCommand(":SENSe:SETTing:SMoothing 1");
                        if (Tmp.AverageTimes > 1)
                        {
                            OSADriver[Wst].SetCommand(":SENSE:SWEEP:SPEED 1X");
                        }
                        OSADriver[Wst].SetCommand(":SENSe:AVERage:COUNt " + Tmp.AverageTimes);

                        break;
                    }
            }
        }


        public static void ConfigOSA(DATAStation Wst, SpectrumParameter Tmp)
        {
            GlobalTool.LogView.LogInfor("Start ConfigOSA", "Start ConfigOSA", Color.Black);
            try
            {
                SpectrumConfig tmp = EquipSetting.SpectrumConfigs.Find(e => e.SpectrumStation == Wst);
                if (tmp == null)
                {
                    GlobalTool.LogView.LogInfor("End ConfigOSA Null", "End ConfigOSA  Null", Color.Black);
                    return;
                }
                switch (tmp.OSA_Type)
                {
                    case OSAType.MS9740A:
                        {
                            OSADriver[Wst].SetSweepMode("AP DFB");
                            OSADriver[Wst].SetResolution(Tmp.Resolution);
                            OSADriver[Wst].SetSamplingPoints(Tmp.SweepPoints.ToString());
                            OSADriver[Wst].SetCenterWavelenth(Tmp.CenterWL);
                            OSADriver[Wst].SetRefLvf(Tmp.RefLevel);
                            OSADriver[Wst].SetCommand("VBW " + "1000");
                            OSADriver[Wst].SetSpan(Tmp.Span);
                            break;
                        }
                    case OSAType.AQ6370B:
                        {
                            if (Tmp.FPMode == "OFF")
                            {
                                OSADriver[Wst].SetSweepMode(Tmp.SMSRMode + "," + Tmp.Sensitivity);
                                OSADriver[Wst].SetResolution(Tmp.Resolution);
                                OSADriver[Wst].SetSamplingPoints(Tmp.SweepPoints.ToString());
                                OSADriver[Wst].SetCenterWavelenth(Tmp.CenterWL);
                                OSADriver[Wst].SetRefLvf(Tmp.RefLevel);
                                OSADriver[Wst].SetSpan(Tmp.Span);
                                //":CALCULATE:PARAMETER:SMSR:MASK "
                                OSADriver[Wst].SetCommand(":SENSE:SWEEP:SPEED " + Tmp.SweepSpeed + "X");
                                OSADriver[Wst].SetCommand(":CALCULATE:PARAMETER:SMSR:MASK " + Tmp.SMSRMask + "nm");
                                OSADriver[Wst].SetCommand(":CALCulate:PARameter:COMMon:MDIFf " + Tmp.SMSRMDiff + "db");
                                OSADriver[Wst].SetCommand(":SENSe:SETTing:SMoothing 1");
                                if (Tmp.SweepSpeed == "1")
                                    OSADriver[Wst].SetCommand(":SENSe:AVERage:COUNt " + Tmp.AverageTimes);
                            }
                            else
                            {
                                OSADriver[Wst].SetCommand(":CALCULATE:PARAMETER:FPLD SWIDTH,TH," + Tmp.ThreshValue + "DB");
                                OSADriver[Wst].SetResolution(Tmp.Resolution);
                                OSADriver[Wst].SetSamplingPoints(Tmp.SweepPoints.ToString());
                                OSADriver[Wst].SetCenterWavelenth(Tmp.CenterWL);
                                OSADriver[Wst].SetRefLvf(Tmp.RefLevel);
                                OSADriver[Wst].SetSpan(Tmp.Span);
                                OSADriver[Wst].SetCommand(":SENSE:SWEEP:SPEED " + Tmp.SweepSpeed + "X");
                            }
                            break;
                        }
                }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor("End ConfigOSA   " + exp, "End ConfigOSA  "+ exp, Color.Black);
            }
            GlobalTool.LogView.LogInfor("End ConfigOSA", "End ConfigOSA", Color.Black);
        }

        /// <summary>
        /// 设置OSA 清零
        /// </summary>
        public static void SetOsaZero(DATAStation Wst)
        {
            try
            {
                OSADriver[Wst].SetCommand(":CALIBRATION:ZERO:AUTO OFF");
                OSADriver[Wst].SetCommand(":CALIBRATION:ZERO ONCE");
            }
            catch
            { }
        }
        #region CalOSA
        public static void CalOSAItem(double[] WLLIST, double[] PowerLst, int Index, DATAStation wst)
        {
            return;
            double[] x = WLLIST.ToArray();
            double[] y = PowerLst.ToArray();
            int cnt = PowerLst.Length;
            double[] prm = new double[20];
            double[] ans = new double[10];

            double SMSRSX = 0.7;
            double SMSRMask = 0.1;

            //SMSR
            try
            {
                string SidePKWL = "";
                string SMSR = "";
                string Amp_at_SidePKWL = "";//= wst == DATAStation.RightStage ? "Amp_at_SidePKWL" + (i + 1).ToString() : "Amp_at_SidePKWL" + (i + 1).ToString() + "_2";
                switch (Index)
                {
                    case 0:
                        {
                            SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR1.ToString() : TestItemName.SMSR1.ToString() + "_2";
                            SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL1.ToString() : TestItemName.SidePKWL1.ToString() + "_2";
                            Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL1.ToString() : TestItemName.Amp_at_SidePKWL1.ToString() + "_2";
                            break;
                        }
                    case 1:
                        {
                            SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR2.ToString() : TestItemName.SMSR2.ToString() + "_2";
                            SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL2.ToString() : TestItemName.SidePKWL2.ToString() + "_2";
                            Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL2.ToString() : TestItemName.Amp_at_SidePKWL2.ToString() + "_2";
                            break;
                        }
                    case 2:
                        {
                            SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR3.ToString() : TestItemName.SMSR3.ToString() + "_2";
                            SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL3.ToString() : TestItemName.SidePKWL3.ToString() + "_2";
                            Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL3.ToString() : TestItemName.Amp_at_SidePKWL3.ToString() + "_2";
                            break;
                        }
                    case 3:
                        {
                            SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR4.ToString() : TestItemName.SMSR4.ToString() + "_2";
                            SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL4.ToString() : TestItemName.SidePKWL4.ToString() + "_2";
                            Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL4.ToString() : TestItemName.Amp_at_SidePKWL4.ToString() + "_2";
                            break;
                        }
                    case 4:
                        {
                            SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR5.ToString() : TestItemName.SMSR5.ToString() + "_2";
                            SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL5.ToString() : TestItemName.SidePKWL5.ToString() + "_2";
                            Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL5.ToString() : TestItemName.Amp_at_SidePKWL5.ToString() + "_2";
                            break;
                        }
                }
                //double SMSRSX = 7;
                try
                {
                    SMSRSX = Convert.ToDouble(Algorithm_New.CalculationCodition[SMSR][0]);
                }
                catch
                { }
                try
                {
                    SMSRMask = Convert.ToDouble(Algorithm_New.CalculationCodition[SMSR][1]);
                }
                catch
                {

                }
                prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
                prm[1] = 0;
                prm[2] = SMSRSX;
                prm[3] = SMSRMask;
                prm[4] = WLLIST[PowerLst.ToList().IndexOf(PowerLst.Max())] - SMSRMask;
                prm[5] = WLLIST[PowerLst.ToList().IndexOf(PowerLst.Max())] + SMSRMask;
                CASMSR5_NoSm(ref x, ref y, ref cnt, ref prm, ref ans);
                Algorithm_New.CalculationItem[SMSR] = Math.Round(ans[0], 6);
                GlobalTool.UpdateReslutToView(wst, SMSR, Algorithm_New.CalculationItem[SMSR].ToString("0.000"));
                Algorithm_New.CalculationItem[SidePKWL] = Math.Round(ans[1], 6);
                GlobalTool.UpdateReslutToView(wst, SidePKWL, Algorithm_New.CalculationItem[SidePKWL].ToString("0.000"));
                Algorithm_New.CalculationItem[Amp_at_SidePKWL] = Math.Round(ans[2], 6);
                GlobalTool.UpdateReslutToView(wst, Amp_at_SidePKWL, Algorithm_New.CalculationItem[Amp_at_SidePKWL].ToString("0.000"));
                if (Math.Round(ans[0], 6) < 20)
                { }

            }
            catch (Exception exp)
            { }
            return;

        }

        public static void CalSMSR_LMT(double[] WLLIST, double[] PowerLst,
            ref double wL_PeakMode,ref float peak_dBm,ref double wL_Sidemode,ref float sidemode_dBm,ref double sidemode)
        {
            try
            {
                short width = 11;
                //double sidemode;
                //double wL__64PeakMode;
                //double wL__64Sidemode;
                //float sidemode__32dBm;
                //float peak__32dBm;
                float min__32value = (float)PowerLst.Min();
                float max__32value = (float)PowerLst.Max();
                float[] powerArray = PowerLst.Select(x => (float)x).ToArray();
                SMSR_SJ.LabVIEWExports.Find___32Side___32Mode(
                    WLLIST,
                    powerArray,
                    width,
                    min__32value,
                    max__32value, 
                    out sidemode,
                    out wL_PeakMode,
                    out wL_Sidemode,
                    out sidemode_dBm,
                    out peak_dBm);

            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.ToString(), ex.ToString(), Color.Red);
            }
        }

        public static double CalCenterWL_Raman(double[] WLLIST, double[] PowerLst)
        {
            var wl = WLLIST.ToList();
            var power = PowerLst.ToList();
            double result = -9999;
            try
            {
                if (wl == null || power == null || wl.Count != power.Count || wl.Count < 2)
                    return result;
                // 1. 取首尾 power 中较大的作为 baseline
                double baseline = Math.Max(power[0], power[power.Count - 1]);

                // 2. 上移 10 dB
                double target = baseline + 10;

                // 3. 找左交点
                double leftWL = FindCrossPoint(wl, power, target, searchFromLeft: true);

                // 4. 找右交点
                double rightWL = FindCrossPoint(wl, power, target, searchFromLeft: false);

                // 5. 计算中心波长
                result= leftWL + (rightWL - leftWL) / 2.0;
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor("CalCenterWL_Raman Error:" + ex.ToString(),
                    "CalCenterWL_Raman Error:" + ex.ToString(), Color.Red);
            }
            return result;
        }
        public static double CalculateSpectrumWidth_Raman(List<double> wavelength, List<double> powerDbm)
        {
            if (wavelength == null || powerDbm == null)
                return -9999;

            if (wavelength.Count != powerDbm.Count)
                return -9999;

            int n = wavelength.Count;

            // 1) Convert dBm → Linear scale (mW)
            List<double> powerLinear = powerDbm
                .Select(p => Math.Pow(10, p / 10.0))
                .ToList();

            // 2) Numerical integration using trapezoid rule
            double totalArea = 0.0;
            double[] cumulativeArea = new double[n];
            cumulativeArea[0] = 0.0;

            for (int i = 1; i < n; i++)
            {
                double dx = wavelength[i] - wavelength[i - 1];
                double area = 0.5 * (powerLinear[i] + powerLinear[i - 1]) * dx;
                totalArea += area;
                cumulativeArea[i] = totalArea;
            }

            // Normalize area to 0–1
            for (int i = 0; i < n; i++)
                cumulativeArea[i] /= totalArea;

            // 3) Find LWL (5%) & RWL (95%)
            double LWL = InterpolateWL(wavelength, cumulativeArea, 0.05);
            double RWL = InterpolateWL(wavelength, cumulativeArea, 0.95);

            // 4) Spectrum width
            return RWL - LWL;
        }
        private static double InterpolateWL(List<double> wl, double[] cumArea, double target)
        {
            for (int i = 1; i < wl.Count; i++)
            {
                if (cumArea[i - 1] <= target && cumArea[i] >= target)
                {
                    double x1 = wl[i - 1];
                    double x2 = wl[i];
                    double y1 = cumArea[i - 1];
                    double y2 = cumArea[i];

                    // Linear interpolation
                    return x1 + (target - y1) * (x2 - x1) / (y2 - y1);
                }
            }

            // If not found, return boundary
            return wl.Last();
        }
        /// <summary>
        /// 查找 targetLevel 与光谱曲线的交点，线性插值
        /// </summary>
        private static double FindCrossPoint(List<double> wl, List<double> power, double target, bool searchFromLeft)
        {
            double res = -9999;
            try
            {
                if (searchFromLeft)
                {
                    for (int i = 0; i < power.Count - 1; i++)
                    {
                        // 仅当 target 在 power[i] 到 power[i+1] 之间时才有交点
                        if ((power[i] - target) * (power[i + 1] - target) <= 0)
                        {
                            return LinearInterp(wl[i], wl[i + 1], power[i], power[i + 1], target);
                        }
                    }
                }
                else
                {
                    for (int i = power.Count - 2; i >= 0; i--)
                    {
                        if ((power[i] - target) * (power[i + 1] - target) <= 0)
                        {
                            return LinearInterp(wl[i], wl[i + 1], power[i], power[i + 1], target);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor("CalCenterWL_Raman Error:" + ex.ToString(),
                    "CalCenterWL_Raman Error:" + ex.ToString(), Color.Red);
                return res;
            }
            return res;

        }

        /// <summary>
        /// 线性插值求 Y = target 对应的 X
        /// </summary>
        private static double LinearInterp(double x1, double x2, double y1, double y2, double target)
        {
            if (Math.Abs(y2 - y1) < 1e-12)
                return x1; // 避免除零（罕见平直）

            double t = (target - y1) / (y2 - y1);
            return x1 + t * (x2 - x1);
        }


        //public static void CalOSAItem(double[] WLLIST, double[] PowerLst, int Index, DATAStation wst)
        //{
        //    return;
        //    double[] x = WLLIST.ToArray();
        //    double[] y = PowerLst.ToArray();
        //    int cnt = PowerLst.Length;
        //    double[] prm = new double[20];
        //    double[] ans = new double[10];

        //    double SMSRSX =0.7;
        //    double SMSRMask = 0.1;


        //    //SMSR
        //    try
        //    {
        //        string SidePKWL = ""; 
        //        string SMSR = "";
        //        string Amp_at_SidePKWL = "";//= wst == DATAStation.RightStage ? "Amp_at_SidePKWL" + (i + 1).ToString() : "Amp_at_SidePKWL" + (i + 1).ToString() + "_2";
        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR1.ToString() : TestItemName.SMSR1.ToString() + "_2";
        //                    SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL1.ToString() : TestItemName.SidePKWL1.ToString() + "_2";
        //                    Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL1.ToString() : TestItemName.Amp_at_SidePKWL1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR2.ToString() : TestItemName.SMSR2.ToString() + "_2";
        //                    SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL2.ToString() : TestItemName.SidePKWL2.ToString() + "_2";
        //                    Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL2.ToString() : TestItemName.Amp_at_SidePKWL2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR3.ToString() : TestItemName.SMSR3.ToString() + "_2";
        //                    SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL3.ToString() : TestItemName.SidePKWL3.ToString() + "_2";
        //                    Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL3.ToString() : TestItemName.Amp_at_SidePKWL3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR4.ToString() : TestItemName.SMSR4.ToString() + "_2";
        //                    SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL4.ToString() : TestItemName.SidePKWL4.ToString() + "_2";
        //                    Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL4.ToString() : TestItemName.Amp_at_SidePKWL4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    SMSR = wst == DATAStation.RightStage ? TestItemName.SMSR5.ToString() : TestItemName.SMSR5.ToString() + "_2";
        //                    SidePKWL = wst == DATAStation.RightStage ? TestItemName.SidePKWL5.ToString() : TestItemName.SidePKWL5.ToString() + "_2";
        //                    Amp_at_SidePKWL = wst == DATAStation.RightStage ? TestItemName.Amp_at_SidePKWL5.ToString() : TestItemName.Amp_at_SidePKWL5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        //double SMSRSX = 7;
        //        try
        //        {
        //            SMSRSX = Convert.ToDouble(Algorithm_New.CalculationCodition[SMSR][0]);
        //        }
        //        catch
        //        { }
        //        try
        //        {
        //            SMSRMask = Convert.ToDouble(Algorithm_New.CalculationCodition[SMSR][1]);
        //        }
        //        catch
        //        {

        //        }
        //        prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[1] = 0;
        //        prm[2] = SMSRSX;
        //        prm[3] = SMSRMask;
        //        prm[4] = WLLIST[PowerLst.ToList().IndexOf(PowerLst.Max())] - SMSRMask;
        //        prm[5] = WLLIST[PowerLst.ToList().IndexOf(PowerLst.Max())] + SMSRMask;
        //        CASMSR5_NoSm(ref x, ref y, ref cnt, ref prm, ref ans);
        //        Algorithm_New.CalculationItem[SMSR] = Math.Round(ans[0], 6);
        //        GlobalTool.UpdateReslutToView(wst, SMSR, Algorithm_New.CalculationItem[SMSR].ToString("0.000"));
        //        Algorithm_New.CalculationItem[SidePKWL] = Math.Round(ans[1], 6);
        //        GlobalTool.UpdateReslutToView(wst, SidePKWL, Algorithm_New.CalculationItem[SidePKWL].ToString("0.000"));
        //        Algorithm_New.CalculationItem[Amp_at_SidePKWL] = Math.Round(ans[2], 6);
        //        GlobalTool.UpdateReslutToView(wst, Amp_at_SidePKWL, Algorithm_New.CalculationItem[Amp_at_SidePKWL].ToString("0.000"));
        //        if (Math.Round(ans[0], 6) < 20)
        //        { }

        //    }
        //    catch (Exception exp)
        //    { }
        //    return;
        //    //LCR
        //    try
        //    {
        //        string LcRStr = "";
        //        string dLcRStr = "";
        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    LcRStr = wst == DATAStation.RightStage ? TestItemName.LcR1.ToString() : TestItemName.LcR1.ToString() + "_2";
        //                    dLcRStr = wst == DATAStation.RightStage ? TestItemName.dLR1.ToString() : TestItemName.dLR1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    LcRStr = wst == DATAStation.RightStage ? TestItemName.LcR2.ToString() : TestItemName.LcR2.ToString() + "_2";
        //                    dLcRStr = wst == DATAStation.RightStage ? TestItemName.dLR2.ToString() : TestItemName.dLR2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    LcRStr = wst == DATAStation.RightStage ? TestItemName.LcR3.ToString() : TestItemName.LcR3.ToString() + "_2";
        //                    dLcRStr = wst == DATAStation.RightStage ? TestItemName.dLR3.ToString() : TestItemName.dLR3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    LcRStr = wst == DATAStation.RightStage ? TestItemName.LcR4.ToString() : TestItemName.LcR4.ToString() + "_2";
        //                    dLcRStr = wst == DATAStation.RightStage ? TestItemName.dLR4.ToString() : TestItemName.dLR4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    LcRStr = wst == DATAStation.RightStage ? TestItemName.LcR5.ToString() : TestItemName.LcR5.ToString() + "_2";
        //                    dLcRStr = wst == DATAStation.RightStage ? TestItemName.dLR5.ToString() : TestItemName.dLR5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        double ThreshValue = 10;
        //        double K = 2.5348;
        //        try
        //        {
        //            ThreshValue = Convert.ToDouble(Algorithm_New.CalculationCodition[LcRStr][0]);
        //            K = Convert.ToDouble(Algorithm_New.CalculationCodition[LcRStr][1]);
        //        }
        //        catch
        //        { }
        //        double lcr = 0;
        //        double dlcr = 0;
        //        prm[0] = PowerLst.Max() - ThreshValue;
        //        prm[1] = K;
        //        CARMS2(WLLIST.ToArray(), PowerLst.ToArray(), PowerLst.Length, prm, ref ans);
        //        lcr = ans[1];
        //        dlcr = ans[0];
        //        Algorithm_New.CalculationItem[LcRStr] = lcr;
        //        GlobalTool.UpdateReslutToView(wst, LcRStr, Algorithm_New.CalculationItem[LcRStr].ToString("0.000"));

        //        Algorithm_New.CalculationItem[dLcRStr] = dlcr;
        //        GlobalTool.UpdateReslutToView(wst, dLcRStr, Algorithm_New.CalculationItem[dLcRStr].ToString("0.000"));
        //    }
        //    catch
        //    { }

        //    //LTH
        //    try
        //    {
        //        string LcTHStr = "";
        //        string dLcTHStr = "";
        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    LcTHStr = wst == DATAStation.RightStage ? TestItemName.LcTH1.ToString() : TestItemName.LcTH1.ToString() + "_2";
        //                    dLcTHStr = wst == DATAStation.RightStage ? TestItemName.dLTH1.ToString() : TestItemName.dLTH1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    LcTHStr = wst == DATAStation.RightStage ? TestItemName.LcTH2.ToString() : TestItemName.LcTH2.ToString() + "_2";
        //                    dLcTHStr = wst == DATAStation.RightStage ? TestItemName.dLTH2.ToString() : TestItemName.dLTH2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    LcTHStr = wst == DATAStation.RightStage ? TestItemName.LcTH3.ToString() : TestItemName.LcTH3.ToString() + "_2";
        //                    dLcTHStr = wst == DATAStation.RightStage ? TestItemName.dLTH3.ToString() : TestItemName.dLTH3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    LcTHStr = wst == DATAStation.RightStage ? TestItemName.LcTH4.ToString() : TestItemName.LcTH4.ToString() + "_2";
        //                    dLcTHStr = wst == DATAStation.RightStage ? TestItemName.dLTH4.ToString() : TestItemName.dLTH4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    LcTHStr = wst == DATAStation.RightStage ? TestItemName.LcTH5.ToString() : TestItemName.LcTH5.ToString() + "_2";
        //                    dLcTHStr = wst == DATAStation.RightStage ? TestItemName.dLTH5.ToString() : TestItemName.dLTH5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        double ThreshValue = 20;
        //        try
        //        {
        //            ThreshValue = Convert.ToDouble(Algorithm_New.CalculationCodition[LcTHStr][0]);
        //        }
        //        catch
        //        { }
        //        prm[0] = PowerLst.Max() - ThreshValue;
        //        prm[1] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        CABandWidth2(ref x, ref y, ref cnt, ref prm, ref ans);
        //        Algorithm_New.CalculationItem[LcTHStr] = ans[1];
        //        GlobalTool.UpdateReslutToView(wst, LcTHStr, Algorithm_New.CalculationItem[LcTHStr].ToString("0.000"));
        //        Algorithm_New.CalculationItem[dLcTHStr] = ans[0];
        //        GlobalTool.UpdateReslutToView(wst, dLcTHStr, Algorithm_New.CalculationItem[dLcTHStr].ToString("0.000"));
        //    }
        //    catch
        //    { }

        //    //LCE
        //    try
        //    {
        //        string LcEStr = "";
        //        string dLCEStr = "";
        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    LcEStr = wst == DATAStation.RightStage ? TestItemName.LcE1.ToString() : TestItemName.LcE1.ToString() + "_2";
        //                    dLCEStr = wst == DATAStation.RightStage ? TestItemName.dLE1.ToString() : TestItemName.dLE1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    LcEStr = wst == DATAStation.RightStage ? TestItemName.LcE2.ToString() : TestItemName.LcE2.ToString() + "_2";
        //                    dLCEStr = wst == DATAStation.RightStage ? TestItemName.dLE2.ToString() : TestItemName.dLE2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    LcEStr = wst == DATAStation.RightStage ? TestItemName.LcE3.ToString() : TestItemName.LcE3.ToString() + "_2";
        //                    dLCEStr = wst == DATAStation.RightStage ? TestItemName.dLE3.ToString() : TestItemName.dLE3.ToString() + "_2";

        //                    break;
        //                }
        //            case 3:
        //                {
        //                    LcEStr = wst == DATAStation.RightStage ? TestItemName.LcE4.ToString() : TestItemName.LcE4.ToString() + "_2";
        //                    dLCEStr = wst == DATAStation.RightStage ? TestItemName.dLE4.ToString() : TestItemName.dLE4.ToString() + "_2";

        //                    break;
        //                }
        //            case 4:
        //                {
        //                    LcEStr = wst == DATAStation.RightStage ? TestItemName.LcE5.ToString() : TestItemName.LcE5.ToString() + "_2";
        //                    dLCEStr = wst == DATAStation.RightStage ? TestItemName.dLE5.ToString() : TestItemName.dLE5.ToString() + "_2";

        //                    break;
        //                }
        //        }
        //        double ThreshValue1 = 10;
        //        double ThreshValue2 = 10;
        //        try
        //        {
        //            ThreshValue1 = Convert.ToDouble(Algorithm_New.CalculationCodition[LcEStr][0]);
        //            ThreshValue2 = Convert.ToDouble(Algorithm_New.CalculationCodition[LcEStr][1]);
        //        }
        //        catch
        //        { }
        //        prm[0] = PowerLst.Max() - ThreshValue1;
        //        prm[1] = PowerLst.Max() - ThreshValue2;
        //        prm[2] = 0.1;
        //        prm[3] = 1;
        //        prm[4] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        CAENVELOPE(ref x, ref y, ref cnt, ref prm, ref ans);
        //        Algorithm_New.CalculationItem[LcEStr] = ans[1];
        //        Algorithm_New.CalculationItem[dLCEStr] = ans[0];
        //        //   Algorithm_New.CalculationItem[LMString] = Num;
        //        GlobalTool.UpdateReslutToView(wst, LcEStr, Algorithm_New.CalculationItem[LcEStr].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, dLCEStr, Algorithm_New.CalculationItem[dLCEStr].ToString("0.000"));
        //    }
        //    catch
        //    { }

        //    //HFP
        //    try
        //    {
        //        string HFP = wst == DATAStation.RightStage ? "HFP" + (Index + 1).ToString() : "HFP" + (Index + 1).ToString() + "_2";
        //        double ThreshValue = 3;
        //        try
        //        {
        //            ThreshValue = Convert.ToDouble(Algorithm_New.CalculationCodition[HFP][0]);
        //        }
        //        catch
        //        { }
        //        prm[0] = WLLIST[PowerLst.ToList().IndexOf(PowerLst.Max())];
        //        prm[1] = ThreshValue;
        //        prm[2] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[3] = 0.1;
        //        prm[4] = 1;
        //        CAHFP2(ref x, ref y, ref cnt, ref prm, ref ans);
        //        Algorithm_New.CalculationItem[HFP] = ans[0];
        //        GlobalTool.UpdateReslutToView(wst, HFP, Algorithm_New.CalculationItem[HFP].ToString("0.000"));
        //    }

        //    catch
        //    { }


        //    //LMode
        //    try
        //    {
        //        string Lmode = "";
        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    Lmode = wst == DATAStation.RightStage ? TestItemName.Lm1.ToString() : TestItemName.Lm1.ToString() + "_2";

        //                    break;
        //                }
        //            case 1:
        //                {
        //                    Lmode = wst == DATAStation.RightStage ? TestItemName.Lm2.ToString() : TestItemName.Lm2.ToString() + "_2";

        //                    break;
        //                }
        //            case 2:
        //                {
        //                    Lmode = wst == DATAStation.RightStage ? TestItemName.Lm3.ToString() : TestItemName.Lm3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    Lmode = wst == DATAStation.RightStage ? TestItemName.Lm4.ToString() : TestItemName.Lm4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    Lmode = wst == DATAStation.RightStage ? TestItemName.Lm5.ToString() : TestItemName.Lm5.ToString() + "_2";
        //                    break;
        //                }
        //        }

        //        //try
        //        //{
        //        //    SMSRSX = Convert.ToDouble(Algorithm_New.CalculationCodition[Lmode][0]);
        //        //}
        //        //catch
        //        //{ }
        //        prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[1] = 0.1;
        //        prm[2] = SMSRSX;
        //        CAWLmode(x, y, cnt, prm, ref ans);
        //        Algorithm_New.CalculationItem[Lmode] = Math.Round(ans[0], 6);
        //        GlobalTool.UpdateReslutToView(wst, Lmode, Algorithm_New.CalculationItem[Lmode].ToString("0.000"));
        //    }
        //    catch { }

        //    //STBND
        //    try
        //    {
        //        string STBND = "";
        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    STBND = wst == DATAStation.RightStage ? TestItemName.STBND1.ToString() : TestItemName.STBND1.ToString() + "_2";

        //                    break;
        //                }
        //            case 1:
        //                {
        //                    STBND = wst == DATAStation.RightStage ? TestItemName.STBND2.ToString() : TestItemName.STBND2.ToString() + "_2";

        //                    break;
        //                }
        //            case 2:
        //                {
        //                    STBND = wst == DATAStation.RightStage ? TestItemName.STBND3.ToString() : TestItemName.STBND3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    STBND = wst == DATAStation.RightStage ? TestItemName.STBND4.ToString() : TestItemName.STBND4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    STBND = wst == DATAStation.RightStage ? TestItemName.STBND5.ToString() : TestItemName.STBND5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        //double SMSRSX = 7;
        //        //try
        //        //{
        //        //    SMSRSX = Convert.ToDouble(Algorithm_New.CalculationCodition[STBND][0]);
        //        //}
        //        //catch
        //        //{ }
        //        prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[1] = 0.1;
        //        prm[2] = 0.7;
        //        CASMSR5_NoSm(ref x, ref y, ref cnt, ref prm, ref ans);
        //        Algorithm_New.CalculationItem[STBND] = Math.Round(-ans[1] + WLLIST[PowerLst.ToList().IndexOf(PowerLst.Max())], 6);
        //        GlobalTool.UpdateReslutToView(wst, STBND, Algorithm_New.CalculationItem[STBND].ToString("0.000"));
        //    }
        //    catch { }

        //    // Ls1_S0
        //    try
        //    {
        //        string LpS1 = "";
        //        string LpS0 = "";
        //        string LpS2 = "";

        //        string dLpBtm = "";

        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    LpS0 = wst == DATAStation.RightStage ? TestItemName.Ls1_S0.ToString() : TestItemName.Ls1_S0.ToString() + "_2";
        //                    LpS1 = wst == DATAStation.RightStage ? TestItemName.Ls1_S1.ToString() : TestItemName.Ls1_S1.ToString() + "_2";
        //                    LpS2 = wst == DATAStation.RightStage ? TestItemName.Ls1_S2.ToString() : TestItemName.Ls1_S2.ToString() + "_2";
        //                    dLpBtm = wst == DATAStation.RightStage ? TestItemName.dLpBtm1.ToString() : TestItemName.dLpBtm1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    LpS0 = wst == DATAStation.RightStage ? TestItemName.Ls2_S0.ToString() : TestItemName.Ls2_S0.ToString() + "_2";
        //                    LpS1 = wst == DATAStation.RightStage ? TestItemName.Ls2_S1.ToString() : TestItemName.Ls2_S1.ToString() + "_2";
        //                    LpS2 = wst == DATAStation.RightStage ? TestItemName.Ls2_S2.ToString() : TestItemName.Ls2_S2.ToString() + "_2";
        //                    dLpBtm = wst == DATAStation.RightStage ? TestItemName.dLpBtm2.ToString() : TestItemName.dLpBtm2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    LpS0 = wst == DATAStation.RightStage ? TestItemName.Ls3_S0.ToString() : TestItemName.Ls3_S0.ToString() + "_2";
        //                    LpS1 = wst == DATAStation.RightStage ? TestItemName.Ls3_S1.ToString() : TestItemName.Ls3_S1.ToString() + "_2";
        //                    LpS2 = wst == DATAStation.RightStage ? TestItemName.Ls3_S2.ToString() : TestItemName.Ls3_S2.ToString() + "_2";
        //                    dLpBtm = wst == DATAStation.RightStage ? TestItemName.dLpBtm3.ToString() : TestItemName.dLpBtm3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    LpS0 = wst == DATAStation.RightStage ? TestItemName.Ls4_S0.ToString() : TestItemName.Ls4_S0.ToString() + "_2";
        //                    LpS1 = wst == DATAStation.RightStage ? TestItemName.Ls4_S1.ToString() : TestItemName.Ls4_S1.ToString() + "_2";
        //                    LpS2 = wst == DATAStation.RightStage ? TestItemName.Ls4_S2.ToString() : TestItemName.Ls4_S2.ToString() + "_2";
        //                    dLpBtm = wst == DATAStation.RightStage ? TestItemName.dLpBtm4.ToString() : TestItemName.dLpBtm4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    LpS0 = wst == DATAStation.RightStage ? TestItemName.Ls5_S0.ToString() : TestItemName.Ls5_S0.ToString() + "_2";
        //                    LpS1 = wst == DATAStation.RightStage ? TestItemName.Ls5_S1.ToString() : TestItemName.Ls5_S1.ToString() + "_2";
        //                    LpS2 = wst == DATAStation.RightStage ? TestItemName.Ls5_S2.ToString() : TestItemName.Ls5_S2.ToString() + "_2";
        //                    dLpBtm = wst == DATAStation.RightStage ? TestItemName.dLpBtm5.ToString() : TestItemName.dLpBtm5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        prm = new double[20];
        //        prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[1] = 0.1;
        //        prm[2] = SMSRSX;
        //        prm[3] = 1;
        //        CADGain(x, y, cnt, prm, ref ans);

        //        Algorithm_New.CalculationItem[LpS1] = Math.Round(Math.Pow(10.0, PowerLst.Max() / 10.0) * 1000.0, 3);
        //        Algorithm_New.CalculationItem[LpS2] = Math.Round(Math.Pow(10.0, y[Convert.ToInt32(ans[0])] / 10.0) * 1000.0, 6);
        //        Algorithm_New.CalculationItem[LpS0] = Math.Round(Math.Pow(10.0, y[Convert.ToInt32(ans[1])] / 10.0) * 1000.0, 6);

        //        Algorithm_New.CalculationItem[dLpBtm] = Math.Round(Math.Abs(x[y.ToList().IndexOf(PowerLst.Max())] - x[Convert.ToInt32(ans[1])]), 3);

        //        GlobalTool.UpdateReslutToView(wst, LpS1, Algorithm_New.CalculationItem[LpS1].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpS2, Algorithm_New.CalculationItem[LpS2].ToString("0.000000"));
        //        GlobalTool.UpdateReslutToView(wst, LpS0, Algorithm_New.CalculationItem[LpS0].ToString("0.000000"));
        //        GlobalTool.UpdateReslutToView(wst, dLpBtm, Algorithm_New.CalculationItem[dLpBtm].ToString("0.000"));

        //    }
        //    catch { }

        //    // DGain1
        //    try
        //    {
        //        string DGain = "";

        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    DGain = wst == DATAStation.RightStage ? TestItemName.DGain1.ToString() : TestItemName.DGain1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    DGain = wst == DATAStation.RightStage ? TestItemName.DGain2.ToString() : TestItemName.DGain2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    DGain = wst == DATAStation.RightStage ? TestItemName.DGain3.ToString() : TestItemName.DGain3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    DGain = wst == DATAStation.RightStage ? TestItemName.DGain4.ToString() : TestItemName.DGain4.ToString() + "_2";

        //                    break;
        //                }
        //            case 4:
        //                {
        //                    DGain = wst == DATAStation.RightStage ? TestItemName.DGain5.ToString() : TestItemName.DGain5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        prm = new double[20];
        //        double DiffGain = 0.05;
        //        try
        //        {
        //            DiffGain = Convert.ToDouble(Algorithm_New.CalculationCodition[DGain][0]);
        //        }
        //        catch
        //        { }
        //        prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[1] = 0.1;
        //        prm[2] = SMSRSX;
        //        prm[3] = DiffGain;
        //        CADGain(x, y, cnt, prm, ref ans);
        //        Algorithm_New.CalculationItem[DGain] = Math.Round(ans[4], 3);
        //        GlobalTool.UpdateReslutToView(wst, DGain, Algorithm_New.CalculationItem[DGain].ToString("0.000"));

        //    }
        //    catch { }

        //    // Lp1_S2_L
        //    try
        //    {
        //        string LpS2L = "";
        //        string LpsS2L = "";
        //        string LpS0L = "";
        //        string LpsS0L = "";

        //        string LpS2R = "";
        //        string LpsS2R = "";
        //        string LpS0R = "";
        //        string LpsS0R = "";

        //        switch (Index)
        //        {
        //            case 0:
        //                {

        //                    LpS2L = wst == DATAStation.RightStage ? TestItemName.Lp1_S2_L.ToString() : TestItemName.Lp1_S2_L.ToString() + "_2";
        //                    LpsS2L = wst == DATAStation.RightStage ? TestItemName.Lps1_S2_L.ToString() : TestItemName.Lps1_S2_L.ToString() + "_2";
        //                    LpS0L = wst == DATAStation.RightStage ? TestItemName.Lp1_S0_L.ToString() : TestItemName.Lp1_S0_L.ToString() + "_2";
        //                    LpsS0L = wst == DATAStation.RightStage ? TestItemName.Lps1_S0_L.ToString() : TestItemName.Lps1_S0_L.ToString() + "_2";

        //                    LpS2R = wst == DATAStation.RightStage ? TestItemName.Lp1_S2_R.ToString() : TestItemName.Lp1_S2_R.ToString() + "_2";
        //                    LpsS2R = wst == DATAStation.RightStage ? TestItemName.Lps1_S2_R.ToString() : TestItemName.Lps1_S2_R.ToString() + "_2";
        //                    LpS0R = wst == DATAStation.RightStage ? TestItemName.Lp1_S0_R.ToString() : TestItemName.Lp1_S0_R.ToString() + "_2";
        //                    LpsS0R = wst == DATAStation.RightStage ? TestItemName.Lps1_S0_R.ToString() : TestItemName.Lps1_S0_R.ToString() + "_2";


        //                    break;
        //                }
        //            case 1:
        //                {

        //                    LpS2L = wst == DATAStation.RightStage ? TestItemName.Lp2_S2_L.ToString() : TestItemName.Lp2_S2_L.ToString() + "_2";
        //                    LpsS2L = wst == DATAStation.RightStage ? TestItemName.Lps2_S2_L.ToString() : TestItemName.Lps2_S2_L.ToString() + "_2";
        //                    LpS0L = wst == DATAStation.RightStage ? TestItemName.Lp2_S0_L.ToString() : TestItemName.Lp2_S0_L.ToString() + "_2";
        //                    LpsS0L = wst == DATAStation.RightStage ? TestItemName.Lps2_S0_L.ToString() : TestItemName.Lps2_S0_L.ToString() + "_2";

        //                    LpS2R = wst == DATAStation.RightStage ? TestItemName.Lp2_S2_R.ToString() : TestItemName.Lp2_S2_R.ToString() + "_2";
        //                    LpsS2R = wst == DATAStation.RightStage ? TestItemName.Lps2_S2_R.ToString() : TestItemName.Lps2_S2_R.ToString() + "_2";
        //                    LpS0R = wst == DATAStation.RightStage ? TestItemName.Lp2_S0_R.ToString() : TestItemName.Lp2_S0_R.ToString() + "_2";
        //                    LpsS0R = wst == DATAStation.RightStage ? TestItemName.Lps2_S0_R.ToString() : TestItemName.Lps2_S0_R.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {

        //                    LpS2L = wst == DATAStation.RightStage ? TestItemName.Lp3_S2_L.ToString() : TestItemName.Lp3_S2_L.ToString() + "_2";
        //                    LpsS2L = wst == DATAStation.RightStage ? TestItemName.Lps3_S2_L.ToString() : TestItemName.Lps3_S2_L.ToString() + "_2";
        //                    LpS0L = wst == DATAStation.RightStage ? TestItemName.Lp3_S0_L.ToString() : TestItemName.Lp3_S0_L.ToString() + "_2";
        //                    LpsS0L = wst == DATAStation.RightStage ? TestItemName.Lps3_S0_L.ToString() : TestItemName.Lps3_S0_L.ToString() + "_2";

        //                    LpS2R = wst == DATAStation.RightStage ? TestItemName.Lp3_S2_R.ToString() : TestItemName.Lp3_S2_R.ToString() + "_2";
        //                    LpsS2R = wst == DATAStation.RightStage ? TestItemName.Lps3_S2_R.ToString() : TestItemName.Lps3_S2_R.ToString() + "_2";
        //                    LpS0R = wst == DATAStation.RightStage ? TestItemName.Lp3_S0_R.ToString() : TestItemName.Lp3_S0_R.ToString() + "_2";
        //                    LpsS0R = wst == DATAStation.RightStage ? TestItemName.Lps3_S0_R.ToString() : TestItemName.Lps3_S0_R.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    LpS2L = wst == DATAStation.RightStage ? TestItemName.Lp4_S2_L.ToString() : TestItemName.Lp4_S2_L.ToString() + "_2";
        //                    LpsS2L = wst == DATAStation.RightStage ? TestItemName.Lps4_S2_L.ToString() : TestItemName.Lps4_S2_L.ToString() + "_2";
        //                    LpS0L = wst == DATAStation.RightStage ? TestItemName.Lp4_S0_L.ToString() : TestItemName.Lp4_S0_L.ToString() + "_2";
        //                    LpsS0L = wst == DATAStation.RightStage ? TestItemName.Lps4_S0_L.ToString() : TestItemName.Lps4_S0_L.ToString() + "_2";

        //                    LpS2R = wst == DATAStation.RightStage ? TestItemName.Lp4_S2_R.ToString() : TestItemName.Lp4_S2_R.ToString() + "_2";
        //                    LpsS2R = wst == DATAStation.RightStage ? TestItemName.Lps4_S2_R.ToString() : TestItemName.Lps4_S2_R.ToString() + "_2";
        //                    LpS0R = wst == DATAStation.RightStage ? TestItemName.Lp4_S0_R.ToString() : TestItemName.Lp4_S0_R.ToString() + "_2";
        //                    LpsS0R = wst == DATAStation.RightStage ? TestItemName.Lps4_S0_R.ToString() : TestItemName.Lps4_S0_R.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {

        //                    LpS2L = wst == DATAStation.RightStage ? TestItemName.Lp5_S2_L.ToString() : TestItemName.Lp5_S2_L.ToString() + "_2";
        //                    LpsS2L = wst == DATAStation.RightStage ? TestItemName.Lps5_S2_L.ToString() : TestItemName.Lps5_S2_L.ToString() + "_2";
        //                    LpS0L = wst == DATAStation.RightStage ? TestItemName.Lp5_S0_L.ToString() : TestItemName.Lp5_S0_L.ToString() + "_2";
        //                    LpsS0L = wst == DATAStation.RightStage ? TestItemName.Lps5_S0_L.ToString() : TestItemName.Lps5_S0_L.ToString() + "_2";

        //                    LpS2R = wst == DATAStation.RightStage ? TestItemName.Lp5_S2_R.ToString() : TestItemName.Lp5_S2_R.ToString() + "_2";
        //                    LpsS2R = wst == DATAStation.RightStage ? TestItemName.Lps5_S2_R.ToString() : TestItemName.Lps5_S2_R.ToString() + "_2";
        //                    LpS0R = wst == DATAStation.RightStage ? TestItemName.Lp5_S0_R.ToString() : TestItemName.Lp5_S0_R.ToString() + "_2";
        //                    LpsS0R = wst == DATAStation.RightStage ? TestItemName.Lps5_S0_R.ToString() : TestItemName.Lps5_S0_R.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        prm = new double[20];
        //        prm[0] = PowerLst.ToList().IndexOf(PowerLst.Max());
        //        prm[1] = 0.1;
        //        prm[2] = SMSRSX;

        //        CAS2_S0_LR(x, y, cnt, prm, ref ans);
        //        Algorithm_New.CalculationItem[LpS2L] = Math.Round(x[Convert.ToInt32(ans[0])], 3);
        //        Algorithm_New.CalculationItem[LpsS2L] = Math.Round(y[Convert.ToInt32(ans[0])], 3);
        //        Algorithm_New.CalculationItem[LpS0L] = Math.Round(x[Convert.ToInt32(ans[2])], 3);
        //        Algorithm_New.CalculationItem[LpsS0L] = Math.Round(y[Convert.ToInt32(ans[2])], 3);

        //        Algorithm_New.CalculationItem[LpS2R] = Math.Round(x[Convert.ToInt32(ans[1])], 3);
        //        Algorithm_New.CalculationItem[LpsS2R] = Math.Round(y[Convert.ToInt32(ans[1])], 3);
        //        Algorithm_New.CalculationItem[LpS0R] = Math.Round(x[Convert.ToInt32(ans[3])], 3);
        //        Algorithm_New.CalculationItem[LpsS0R] = Math.Round(y[Convert.ToInt32(ans[3])], 3);

        //        GlobalTool.UpdateReslutToView(wst, LpS2L, Algorithm_New.CalculationItem[LpS2L].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpsS2L, Algorithm_New.CalculationItem[LpsS2L].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpS0L, Algorithm_New.CalculationItem[LpS0L].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpsS0L, Algorithm_New.CalculationItem[LpsS0L].ToString("0.000"));

        //        GlobalTool.UpdateReslutToView(wst, LpS2R, Algorithm_New.CalculationItem[LpS2R].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpsS2R, Algorithm_New.CalculationItem[LpsS2R].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpS0R, Algorithm_New.CalculationItem[LpS0R].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, LpsS0R, Algorithm_New.CalculationItem[LpsS0R].ToString("0.000"));

        //    }
        //    catch { }

        //    //EL
        //    try
        //    {
        //        string LpEL = "";
        //        string dLpEL = "";

        //        switch (Index)
        //        {
        //            case 0:
        //                {
        //                    LpEL = wst == DATAStation.RightStage ? TestItemName.LpEL1.ToString() : TestItemName.LpEL1.ToString() + "_2";
        //                    dLpEL = wst == DATAStation.RightStage ? TestItemName.dLpEL1.ToString() : TestItemName.LpEL1.ToString() + "_2";
        //                    break;
        //                }
        //            case 1:
        //                {
        //                    LpEL = wst == DATAStation.RightStage ? TestItemName.LpEL2.ToString() : TestItemName.LpEL2.ToString() + "_2";
        //                    dLpEL = wst == DATAStation.RightStage ? TestItemName.dLpEL2.ToString() : TestItemName.LpEL2.ToString() + "_2";
        //                    break;
        //                }
        //            case 2:
        //                {
        //                    LpEL = wst == DATAStation.RightStage ? TestItemName.LpEL3.ToString() : TestItemName.LpEL3.ToString() + "_2";
        //                    dLpEL = wst == DATAStation.RightStage ? TestItemName.dLpEL3.ToString() : TestItemName.LpEL3.ToString() + "_2";
        //                    break;
        //                }
        //            case 3:
        //                {
        //                    LpEL = wst == DATAStation.RightStage ? TestItemName.LpEL4.ToString() : TestItemName.LpEL4.ToString() + "_2";
        //                    dLpEL = wst == DATAStation.RightStage ? TestItemName.dLpEL4.ToString() : TestItemName.LpEL4.ToString() + "_2";
        //                    break;
        //                }
        //            case 4:
        //                {
        //                    LpEL = wst == DATAStation.RightStage ? TestItemName.LpEL5.ToString() : TestItemName.LpEL5.ToString() + "_2";
        //                    dLpEL = wst == DATAStation.RightStage ? TestItemName.dLpEL5.ToString() : TestItemName.LpEL5.ToString() + "_2";
        //                    break;
        //                }
        //        }
        //        double dLp = 0.5;
        //        try
        //        {
        //            dLp = Convert.ToDouble(Algorithm_New.CalculationCodition[LpEL][0]);
        //        }
        //        catch
        //        { }
        //        prm = new double[20];
        //        prm[0] = dLp;
        //        prm[1] = x[y.ToList().IndexOf(PowerLst.Max())];
        //        prm[2] = -100.0;
        //        double[] newY = PowerLst.ToArray();
        //        CAWpEL(x, y, cnt, prm, ref ans, ref newY);

        //        Algorithm_New.CalculationItem[LpEL] = Math.Round(ans[0], 3);
        //        Algorithm_New.CalculationItem[dLpEL] = Math.Round(Math.Abs(x[y.ToList().IndexOf(PowerLst.Max())] - ans[0]), 3);

        //        GlobalTool.UpdateReslutToView(wst, LpEL, Algorithm_New.CalculationItem[LpEL].ToString("0.000"));
        //        GlobalTool.UpdateReslutToView(wst, dLpEL, Algorithm_New.CalculationItem[dLpEL].ToString("0.000"));

        //    }
        //    catch (Exception e)
        //    {

        //    }

        //}
        public static bool CASMSR5(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref double[] ans)
        {
            double[] del = new double[2];
            double[] prms = new double[11];
            int[] ans2 = new int[1];
            int[] ans3 = new int[1];
            int[] ans4 = new int[1];
            int[] ans5 = new int[1];
            int peakpnt = Convert.ToInt32(prm[0]);
            double peak = y[peakpnt];
            ans[0] = 0.0;
            ans[1] = x[peakpnt];
            ans[2] = (double)peakpnt;
            prms[0] = 0.0;
            double smsr;
            int smsrpnt;
            checked
            {
                prms[1] = (double)(cnt - 1);
                prms[2] = prm[1];
                prms[3] = prm[2];
                CA_Peak_BtomWL(ref x, ref y, ref cnt, ref prms, ref ans2, ref ans3, ref ans4, ref ans5);
                del[0] = x[ans2[1]];
                del[1] = x[ans4[1]];
                smsr = y[0];
                smsrpnt = 0;
                int num = cnt - 1;
                for (int i = 1; i <= num; i++)
                {
                    bool flag = x[i] >= del[0];
                    if (flag)
                    {
                        break;
                    }
                    bool flag2 = smsr <= y[i];
                    if (flag2)
                    {
                        smsr = y[i];
                        smsrpnt = i;
                    }
                }
                int num2 = cnt - 1;
                for (int i = num2; i >= 0; i += -1)
                {
                    bool flag3 = x[i] <= del[1];
                    if (flag3)
                    {
                        break;
                    }
                    bool flag4 = smsr <= y[i];
                    if (flag4)
                    {
                        smsr = y[i];
                        smsrpnt = i;
                    }
                }
            }
            ans[0] = peak - smsr;
            ans[1] = x[smsrpnt];
            ans[2] = (double)smsrpnt;
            return true;
        }
        public static void CA_Peak_BtomWL(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref int[] ans1, ref int[] ans2, ref int[] ans3, ref int[] ans4, ref double[] ys1)
        {
            int pnt = Convert.ToInt32(prm[0]);
            int pnt2 = Convert.ToInt32(prm[1]);
            ans1 = (int[])CopyArray(ans1, new int[2]);
            ans2 = (int[])CopyArray(ans2, new int[2]);
            ans3 = (int[])CopyArray(ans3, new int[2]);
            ans4 = (int[])CopyArray(ans4, new int[2]);
            checked
            {
                bool flag = pnt2 - pnt < 5;
                if (!flag)
                {
                    bool flag2 = cnt < 5;
                    if (!flag2)
                    {
                        double level = prm[3];
                        double noise = prm[2];
                        double[] ys = new double[cnt - 1 + 1];
                        WLave(x, y, cnt, 0.1, ref ys);
                        ys = y;
                        int peakpnt = 0;
                        double peak = ys[0];
                        int num = cnt - 1;
                        for (int i = 1; i <= num; i++)
                        {
                            bool flag3 = peak < ys[i];
                            if (flag3)
                            {
                                peak = ys[i];
                                peakpnt = i;
                            }
                        }
                        ans1[0] = peakpnt;
                        ans2[0] = peakpnt;
                        ans3[0] = peakpnt;
                        ans4[0] = peakpnt;
                        ans1[1] = peakpnt - 1;
                        ans2[1] = peakpnt - 2;
                        ans3[1] = peakpnt + 1;
                        ans4[1] = peakpnt + 2;
                        int fistbtm = peakpnt - 1;
                        int sndpeak = peakpnt - 2;
                        int botmcnt = 0;
                        int peakcnt = 0;
                        int schcf = -1;
                        int num2 = peakpnt;
                        int num3 = pnt + 1;
                        for (int i = num2; i >= num3; i += -1)
                        {
                            if (x[i] > Convert.ToDouble(prm[5])) continue;
                            bool flag4 = schcf == -1;
                            if (flag4)
                            {
                                bool flag5 = ys[i] < ys[i - 1];
                                if (flag5)
                                {
                                    bool flag6 = botmcnt == 0;
                                    if (flag6)
                                    {
                                        fistbtm = i;
                                    }
                                    int num4 = i;
                                    int num5 = pnt + 1;
                                    int j;
                                    for (j = num4; j >= num5; j += -1)
                                    {
                                        bool flag7 = ys[j] > ys[j - 1];
                                        if (flag7)
                                        {
                                            break;
                                        }
                                    }
                                    bool flag8 = Math.Abs(unchecked(ys[i] - ys[j])) >= level;
                                    if (flag8)
                                    {
                                        botmcnt++;
                                        ans1 = (int[])CopyArray(ans1, new int[botmcnt + 1]);
                                        ans1[botmcnt] = i;
                                        schcf = 1;
                                    }
                                }
                            }
                            else
                            {
                                bool flag9 = ys[i] > ys[i - 1];
                                if (flag9)
                                {
                                    peakcnt++;
                                    ans2 = (int[])CopyArray(ans2, new int[peakcnt + 1]);
                                    ans2[peakcnt] = i;
                                    schcf = -1;
                                }
                            }
                        }
                        bool flag10 = botmcnt == 0;
                        if (flag10)
                        {
                            bool flag11 = fistbtm <= pnt;
                            if (flag11)
                            {
                                ans1[1] = pnt;
                            }
                            else
                            {
                                ans1[1] = fistbtm;
                            }
                        }
                        bool flag12 = peakcnt == 0;
                        if (flag12)
                        {
                            int j = ans1[1] - 1;
                            bool flag13 = j <= pnt;
                            if (flag13)
                            {
                                ans2[1] = pnt;
                            }
                            else
                            {
                                ans2[1] = j;
                                peak = ys[j];
                                int num6 = j - 1;
                                int num7 = pnt;
                                for (int i = num6; i >= num7; i += -1)
                                {
                                    bool flag14 = peak < ys[i];
                                    if (flag14)
                                    {
                                        ans2[1] = i;
                                        peak = ys[i];
                                    }
                                }
                            }
                        }
                        fistbtm = peakpnt + 1;
                        sndpeak = peakpnt + 2;
                        botmcnt = 0;
                        peakcnt = 0;
                        schcf = -1;
                        int num8 = peakpnt;
                        int num9 = pnt2 - 1;
                        for (int i = num8; i <= num9; i++)
                        {
                            if (x[i] < Convert.ToDouble(prm[6])) continue;
                            bool flag15 = schcf == -1;
                            if (flag15)
                            {
                                bool flag16 = ys[i] < ys[i + 1];
                                if (flag16)
                                {
                                    bool flag17 = botmcnt == 0;
                                    if (flag17)
                                    {
                                        fistbtm = i;
                                    }
                                    int num10 = i;
                                    int num11 = pnt2 - 1;
                                    int j;
                                    for (j = num10; j <= num11; j++)
                                    {
                                        bool flag18 = ys[j] > ys[j + 1];
                                        if (flag18)
                                        {
                                            break;
                                        }
                                    }
                                    bool flag19 = Math.Abs(unchecked(ys[i] - ys[j])) >= level;
                                    if (flag19)
                                    {
                                        botmcnt++;
                                        ans3 = (int[])CopyArray(ans3, new int[botmcnt + 1]);
                                        ans3[botmcnt] = i;
                                        schcf = 1;
                                    }
                                }
                            }
                            else
                            {
                                bool flag20 = ys[i] > ys[i + 1];
                                if (flag20)
                                {
                                    peakcnt++;
                                    ans4 = (int[])CopyArray(ans4, new int[peakcnt + 1]);
                                    ans4[peakcnt] = i;
                                    schcf = -1;
                                }
                            }
                        }
                        bool flag21 = botmcnt == 0;
                        if (flag21)
                        {
                            bool flag22 = fistbtm >= pnt2;
                            if (flag22)
                            {
                                ans3[1] = pnt2;
                            }
                            else
                            {
                                ans3[1] = fistbtm;
                            }
                        }
                        bool flag23 = peakcnt == 0;
                        if (flag23)
                        {
                            int j = ans3[1] + 1;
                            bool flag24 = j >= pnt2;
                            if (flag24)
                            {
                                ans4[1] = pnt2;
                            }
                            else
                            {
                                ans4[1] = j;
                                peak = ys[j];
                                int num12 = j + 1;
                                int num13 = pnt2;
                                for (int i = num12; i <= num13; i++)
                                {
                                    bool flag25 = peak < ys[i];
                                    if (flag25)
                                    {
                                        ans4[1] = i;
                                        peak = ys[i];
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        public static bool CASMSR5_NoSm(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref double[] ans)
        {
            double[] del = new double[2];
            double[] prms = new double[11];
            int[] ans2 = new int[1];
            int[] ans3 = new int[1];
            int[] ans4 = new int[1];
            int[] ans5 = new int[1];
            int peakpnt = Convert.ToInt32(prm[0]);
            double peak = y[peakpnt];
            ans[0] = 0.0;
            ans[1] = x[peakpnt];
            ans[2] = (double)peakpnt;
            prms[0] = 0.0;
            double smsr;
            int smsrpnt;
            checked
            {
                prms[1] = (double)(cnt - 1);
                prms[2] = prm[1];
                prms[3] = prm[2];
                prms[4] = prm[3];
                prms[5] = prm[4];
                prms[6] = prm[5];
                double[] ys = new double[cnt - 1];
                CA_Peak_BtomWL(ref x, ref y, ref cnt, ref prms, ref ans2, ref ans3, ref ans4, ref ans5, ref ys);

                del[0] = x[ans2[1]];
                del[1] = x[ans4[1]];
                smsr = y[0];
                smsrpnt = 0;
                int num = cnt - 1;
                for (int i = 1; i <= num; i++)
                {
                    bool flag = x[i] >= del[0];
                    if (flag)
                    {
                        break;
                    }
                    bool flag2 = smsr <= y[i];
                    if (flag2)
                    {
                        smsr = y[i];
                        smsrpnt = i;
                    }
                }
                int num2 = cnt - 1;
                for (int i = num2; i >= 0; i += -1)
                {
                    bool flag3 = x[i] <= del[1];
                    if (flag3)
                    {
                        break;
                    }
                    bool flag4 = smsr <= y[i];
                    if (flag4)
                    {
                        smsr = y[i];
                        smsrpnt = i;
                    }
                }
            }
            ans[0] = peak - smsr;
            //ans[1] = x[smsrpnt];
            //ans[2] = (double)smsrpnt;
            ans[1] = x[smsrpnt];
            ans[2] = smsr;
            return true;
        }
        //public static void CA_Peak_BtomWL_SMSR(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref int[] ans1, ref int[] ans2, ref int[] ans3, ref int[] ans4)
        //{
        //    int pnt = Convert.ToInt32(prm[0]);
        //    int pnt2 = Convert.ToInt32(prm[1]);
        //    int LeftInt= Convert.ToInt32(prm[4]);
        //    int RightInt = Convert.ToInt32(prm[5]);
        //    ans1 = (int[])CopyArray(ans1, new int[2]);
        //    ans2 = (int[])CopyArray(ans2, new int[2]);
        //    ans3 = (int[])CopyArray(ans3, new int[2]);
        //    ans4 = (int[])CopyArray(ans4, new int[2]);
        //    checked
        //    {
        //        bool flag = pnt2 - pnt < 5;
        //        if (!flag)
        //        {
        //            bool flag2 = cnt < 5;
        //            if (!flag2)
        //            {
        //                double level = prm[3];
        //                double noise = prm[2];
        //                double[] ys = new double[cnt - 1 + 1];

        //                WLave_SMSR(x, y, cnt, 0.1, ref ys);


        //                int peakpnt = 0;
        //                double peak = ys[0];
        //                int num = cnt - 1;
        //                for (int i = 1; i <= num; i++)
        //                {
        //                    bool flag3 = peak < ys[i];
        //                    if (flag3)
        //                    {
        //                        peak = ys[i];
        //                        peakpnt = i;
        //                    }
        //                }
        //                ans1[0] = peakpnt;
        //                ans2[0] = peakpnt;
        //                ans3[0] = peakpnt;
        //                ans4[0] = peakpnt;
        //                ans1[1] = peakpnt - 1;
        //                ans2[1] = peakpnt - 2;
        //                ans3[1] = peakpnt + 1;
        //                ans4[1] = peakpnt + 2;
        //                int fistbtm = peakpnt - 1;
        //                int sndpeak = peakpnt - 2;
        //                int botmcnt = 0;
        //                int peakcnt = 0;
        //                int schcf = -1;
        //                int num2 = peakpnt;
        //                int num3 = pnt + 1;
        //                for (int i = LeftInt; i >= num3; i += -1)
        //                {
        //                    bool flag4 = schcf == -1;
        //                    if (flag4)
        //                    {
        //                        bool flag5 = ys[i] < ys[i - 1];
        //                        if (flag5)
        //                        {
        //                            bool flag6 = botmcnt == 0;
        //                            if (flag6)
        //                            {
        //                                fistbtm = i;
        //                            }
        //                            int num4 = i;
        //                            int num5 = pnt + 1;
        //                            int j;
        //                            for (j = num4; j >= num5; j += -1)
        //                            {
        //                                bool flag7 = ys[j] > ys[j - 1];
        //                                if (flag7)
        //                                {
        //                                    break;
        //                                }
        //                            }
        //                            bool flag8 = Math.Abs(unchecked(ys[i] - ys[j])) >= level;
        //                            if (flag8)
        //                            {
        //                                botmcnt++;
        //                                ans1 = (int[])CopyArray(ans1, new int[botmcnt + 1]);
        //                                ans1[botmcnt] = i;
        //                                schcf = 1;
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        bool flag9 = ys[i] > ys[i - 1];
        //                        if (flag9)
        //                        {
        //                            peakcnt++;
        //                            ans2 = (int[])CopyArray(ans2, new int[peakcnt + 1]);
        //                            ans2[peakcnt] = i;
        //                            schcf = -1;
        //                        }
        //                    }
        //                }
        //                bool flag10 = botmcnt == 0;
        //                if (flag10)
        //                {
        //                    bool flag11 = fistbtm <= pnt;
        //                    if (flag11)
        //                    {
        //                        ans1[1] = pnt;
        //                    }
        //                    else
        //                    {
        //                        ans1[1] = fistbtm;
        //                    }
        //                }
        //                bool flag12 = peakcnt == 0;
        //                if (flag12)
        //                {
        //                    int j = ans1[1] - 1;
        //                    bool flag13 = j <= pnt;
        //                    if (flag13)
        //                    {
        //                        ans2[1] = pnt;
        //                    }
        //                    else
        //                    {
        //                        ans2[1] = j;
        //                        peak = ys[j];
        //                        int num6 = j - 1;
        //                        int num7 = pnt;
        //                        for (int i = num6; i >= num7; i += -1)
        //                        {
        //                            bool flag14 = peak < ys[i];
        //                            if (flag14)
        //                            {
        //                                ans2[1] = i;
        //                                peak = ys[i];
        //                            }
        //                        }
        //                    }
        //                }
        //                fistbtm = peakpnt + 1;
        //                sndpeak = peakpnt + 2;
        //                botmcnt = 0;
        //                peakcnt = 0;
        //                schcf = -1;
        //                int num8 = peakpnt;
        //                int num9 = pnt2 - 1;
        //                for (int i = num8; i <= num9; i++)
        //                {
        //                    bool flag15 = schcf == -1;
        //                    if (flag15)
        //                    {
        //                        bool flag16 = ys[i] < ys[i + 1];
        //                        if (flag16)
        //                        {
        //                            bool flag17 = botmcnt == 0;
        //                            if (flag17)
        //                            {
        //                                fistbtm = i;
        //                            }
        //                            int num10 = i;
        //                            int num11 = pnt2 - 1;
        //                            int j;
        //                            for (j = num10; j <= num11; j++)
        //                            {
        //                                bool flag18 = ys[j] > ys[j + 1];
        //                                if (flag18)
        //                                {
        //                                    break;
        //                                }
        //                            }
        //                            bool flag19 = Math.Abs(unchecked(ys[i] - ys[j])) >= level;
        //                            if (flag19)
        //                            {
        //                                botmcnt++;
        //                                ans3 = (int[])CopyArray(ans3, new int[botmcnt + 1]);
        //                                ans3[botmcnt] = i;
        //                                schcf = 1;
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        bool flag20 = ys[i] > ys[i + 1];
        //                        if (flag20)
        //                        {
        //                            peakcnt++;
        //                            ans4 = (int[])CopyArray(ans4, new int[peakcnt + 1]);
        //                            ans4[peakcnt] = i;
        //                            schcf = -1;
        //                        }
        //                    }
        //                }
        //                bool flag21 = botmcnt == 0;
        //                if (flag21)
        //                {
        //                    bool flag22 = fistbtm >= pnt2;
        //                    if (flag22)
        //                    {
        //                        ans3[1] = pnt2;
        //                    }
        //                    else
        //                    {
        //                        ans3[1] = fistbtm;
        //                    }
        //                }
        //                bool flag23 = peakcnt == 0;
        //                if (flag23)
        //                {
        //                    int j = ans3[1] + 1;
        //                    bool flag24 = j >= pnt2;
        //                    if (flag24)
        //                    {
        //                        ans4[1] = pnt2;
        //                    }
        //                    else
        //                    {
        //                        ans4[1] = j;
        //                        peak = ys[j];
        //                        int num12 = j + 1;
        //                        int num13 = pnt2;
        //                        for (int i = num12; i <= num13; i++)
        //                        {
        //                            bool flag25 = peak < ys[i];
        //                            if (flag25)
        //                            {
        //                                ans4[1] = i;
        //                                peak = ys[i];
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}
        private static void WLave_SMSR(double[] xg, double[] yg, int cnt, double noise, ref double[] ys)
        {

            int swid = 3;
            checked
            {
                int num = cnt - 1;
                int i;
                for (i = 0; i <= num; i++)
                {
                    bool flag = unchecked(xg[i] - xg[0]) > noise;
                    if (flag)
                    {
                        break;
                    }
                }
                bool flag2 = swid < i;
                if (flag2)
                {
                    swid = i;
                }
                bool flag3 = swid % 2 == 0;
                if (flag3)
                {
                    swid++;
                }
                int num2 = cnt - 1;
                for (i = 0; i <= num2; i++)
                {
                    ys[i] = yg[i];
                }
                int dir = 1;
                int j = 0;
                do
                {
                    //smooth3(ref ys, cnt, swid, 0, cnt - 1, dir);

                    double pk = ys[0];
                    int pkp = 0;
                    int num3 = cnt - 1;
                    for (i = 0; i <= num3; i++)
                    {
                        bool flag4 = pk < ys[i];
                        if (flag4)
                        {
                            pk = ys[i];
                            pkp = i;
                        }
                    }
                    bool findcf = false;
                    int pbsch = 1;
                    i = pkp;
                    int num4 = pkp;
                    int num5 = swid;
                    for (int k = num4; k >= num5; k += -1)
                    {
                        bool flag5 = pbsch == 1;
                        if (flag5)
                        {
                            bool flag6 = ys[k] < ys[k - 1];
                            if (flag6)
                            {
                                bool flag7 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                if (flag7)
                                {
                                    findcf = true;
                                    break;
                                }
                                i = k;
                                pbsch *= -1;
                            }
                        }
                        else
                        {
                            bool flag8 = ys[k] > ys[k - 1];
                            if (flag8)
                            {
                                bool flag9 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                if (flag9)
                                {
                                    findcf = true;
                                    break;
                                }
                                i = k;
                                pbsch *= -1;
                            }
                        }
                    }
                    bool flag10 = !findcf;
                    if (flag10)
                    {
                        pbsch = 1;
                        i = pkp;
                        int num6 = pkp;
                        int num7 = cnt - 1 - swid;
                        for (int k = num6; k <= num7; k++)
                        {
                            bool flag11 = pbsch == 1;
                            if (flag11)
                            {
                                bool flag12 = ys[k] < ys[k + 1];
                                if (flag12)
                                {
                                    bool flag13 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                    if (flag13)
                                    {
                                        findcf = true;
                                        break;
                                    }
                                    i = k;
                                    pbsch *= -1;
                                }
                            }
                            else
                            {
                                bool flag14 = ys[k] > ys[k + 1];
                                if (flag14)
                                {
                                    bool flag15 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                    if (flag15)
                                    {
                                        findcf = true;
                                        break;
                                    }
                                    i = k;
                                    pbsch *= -1;
                                }
                            }
                        }
                    }
                    bool flag16 = !findcf;
                    if (flag16)
                    {
                        break;
                    }
                    dir *= -1;
                    j++;
                }
                while (j <= 49);
                int num8 = Convert.ToInt32((double)(swid - 1) / 2.0) - 1;
                for (i = 0; i <= num8; i++)
                {
                    ys[i] = ys[Convert.ToInt32((double)(swid - 1) / 2.0)];
                }
                int num9 = cnt - 1;
                int num10 = cnt - 1 - Convert.ToInt32((double)(swid - 1) / 2.0) + 1;
                for (i = num9; i >= num10; i += -1)
                {
                    ys[i] = ys[cnt - 1 - Convert.ToInt32((double)(swid - 1) / 2.0)];
                }
            }
        }
        public static void CARMS2(double[] xg, double[] yyg, int cnt, double[] para, ref double[] ans)
        {
            double center = 0.0;
            double width = 0.0;
            double[] yg = new double[cnt];
            int num = cnt - 1;
            for (int i = 0; i < num; i++)
                yg[i] = Math.Pow(10.0, yyg[i] / 10.0);
            double level = Math.Pow(10.0, para[0] / 10.0);
            double y = 0.0;
            double xy = 0.0;
            int num2 = cnt - 1;
            for (int i = 0; i < num2; i++)
            {
                if (yg[i] >= level)
                {
                    y += yg[i];
                    xy += (xg[i] * yg[i]);
                }
            }
            if (y != 0.0)
            {
                center = xy / y;
            }
            else
            {
                center = 0.0;
            }
            double x2y = 0.0;
            int num3 = cnt - 1;
            for (int i = 0; i < num3; i++)
            {
                if (yg[i] >= level)
                {
                    x2y += (Math.Pow(xg[i] - center, 2) * yg[i]);
                }
            }
            if (y != 0.0)
            {
                double sigma = x2y / y;
                if (sigma < 0)
                {
                    width = 0.0;
                }
                else
                {
                    width = Math.Sqrt(sigma);
                }
            }
            else
                width = 0;
            ans[0] = width * para[1];
            ans[1] = center;
        }
        public static bool CABandWidth2(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref double[] ans)
        {
            ans[0] = 0.0;
            double level = prm[0];
            int peakpnt = Convert.ToInt32(prm[1]);
            int pnt = 1;
            int num = peakpnt;
            double X;
            double X2;
            checked
            {
                for (int i = 1; i <= num; i++)
                {
                    bool flag = y[i] > level;
                    if (flag)
                    {
                        pnt = i;
                        break;
                    }
                }
                int pnt2 = cnt - 1;
                int num2 = cnt - 1;
                int num3 = peakpnt;
                for (int i = num2; i >= num3; i += -1)
                {
                    bool flag2 = y[i] > level;
                    if (flag2)
                    {
                        pnt2 = i;
                        break;
                    }
                }
                X = KinjiX(ref level, ref x[pnt - 1], ref x[pnt], ref y[pnt - 1], ref y[pnt]);
                X2 = KinjiX(ref level, ref x[pnt2], ref x[pnt2 + 1], ref y[pnt2], ref y[pnt2 + 1]);
            }
            ans[0] = X2 - X;
            ans[1] = (X2 + X) / 2.0;
            return true;
        }
        public static bool CAENVELOPE(ref double[] xg, ref double[] yg, ref int cnt, ref double[] prm, ref double[] ans)
        {
            int[] mb = new int[1];
            int[] mp = new int[1];
            int[] pb = new int[1];
            int[] pp = new int[1];
            double[] sprm = new double[4];
            int[] lg = new int[1];
            bool CAENVELOPE = false;
            double level = prm[0];
            double level2 = prm[1];
            ans[0] = 0.0;
            ans[1] = 0.0;
            sprm[0] = 0.0;
            int peakcnt;
            bool flag3;
            checked
            {
                sprm[1] = (double)(cnt - 1);
                sprm[2] = prm[2];
                sprm[3] = prm[3];
                CA_Peak_Btom(ref xg, ref yg, ref cnt, ref sprm, ref mb, ref mp, ref pb, ref pp);
                lg = (int[])CopyArray(lg, new int[1]);
                peakcnt = 0;
                int num = UBound(mp, 1);
                for (int i = num; i >= 1; i += -1)
                {
                    bool flag = yg[mp[i]] >= level2;
                    if (flag)
                    {
                        lg = (int[])CopyArray(lg, new int[peakcnt + 1]);
                        lg[peakcnt] = mp[i];
                        peakcnt++;
                    }
                }
                lg = (int[])CopyArray(lg, new int[peakcnt + 1]);
                lg[peakcnt] = mp[0];
                peakcnt++;
                int num2 = UBound(pp, 1);
                for (int i = 1; i <= num2; i++)
                {
                    bool flag2 = yg[pp[i]] >= level2;
                    if (flag2)
                    {
                        lg = (int[])CopyArray(lg, new int[peakcnt + 1]);
                        lg[peakcnt] = pp[i];
                        peakcnt++;
                    }
                }
                flag3 = (peakcnt == 1);
            }
            if (flag3)
            {
                sprm[0] = level;
                sprm[1] = prm[4];
                CABandWidth2(ref xg, ref yg, ref cnt, ref sprm, ref ans);
            }
            else
            {
                bool flag4 = peakcnt == 2;
                if (flag4)
                {
                    int LP = pp[0];
                    bool flag5 = yg[lg[0]] >= level & yg[lg[1]] >= level;
                    double l;
                    double l2;
                    if (flag5)
                    {
                        l = xg[lg[0]];
                        l2 = xg[lg[1]];
                    }
                    else
                    {
                        bool flag6 = xg[lg[0]] - xg[lg[1]] != 0.0;
                        if (!flag6)
                        {
                            sprm[0] = level;
                            sprm[1] = prm[4];
                            CABandWidth2(ref xg, ref yg, ref cnt, ref sprm, ref ans);
                            return CAENVELOPE;
                        }
                        double a = (yg[lg[0]] - yg[lg[1]]) / (xg[lg[0]] - xg[lg[1]]);
                        double b = yg[lg[0]] - a * xg[lg[0]];
                        l = xg[LP];
                        bool flag7 = a != 0.0;
                        if (flag7)
                        {
                            l2 = (level - b) / a;
                        }
                        else
                        {
                            l2 = l;
                        }
                    }
                    ans[0] = Math.Abs(l - l2);
                    ans[1] = (l + l2) / 2.0;
                }
                else
                {
                    int LP = pp[0];
                    bool flag8 = yg[lg[0]] >= level;
                    double l;
                    if (flag8)
                    {
                        l = xg[lg[0]];
                    }
                    else
                    {
                        int j = 0;
                        int num3 = UBound(lg, 1);
                        int j2;
                        checked
                        {
                            for (int i = 0; i <= num3; i++)
                            {
                                bool flag9 = LP <= lg[i];
                                if (flag9)
                                {
                                    j = i;
                                    break;
                                }
                                bool flag10 = yg[lg[i]] >= level;
                                if (flag10)
                                {
                                    j = i;
                                    break;
                                }
                            }
                            double peakmax = yg[lg[0]];
                            j2 = 0;
                            int num4 = j - 1;
                            for (int i = 0; i <= num4; i++)
                            {
                                bool flag11 = peakmax < yg[lg[i]];
                                if (flag11)
                                {
                                    peakmax = yg[lg[i]];
                                    j2 = i;
                                }
                            }
                        }
                        bool flag12 = xg[lg[j]] - xg[lg[j2]] != 0.0;
                        double a;
                        double b;
                        if (flag12)
                        {
                            a = (yg[lg[j]] - yg[lg[j2]]) / (xg[lg[j]] - xg[lg[j2]]);
                            b = yg[lg[j]] - a * xg[lg[j]];
                        }
                        else
                        {
                            a = 0.0;
                            b = 0.0;
                        }
                        bool flag13 = a != 0.0;
                        if (flag13)
                        {
                            l = (level - b) / a;
                        }
                        else
                        {
                            l = (double)LP;
                        }
                    }
                    double l2;
                    checked
                    {
                        bool flag14 = yg[lg[peakcnt - 1]] >= level;
                        if (flag14)
                        {
                            l2 = xg[lg[peakcnt - 1]];
                        }
                        else
                        {
                            int j = 0;
                            int num5 = UBound(lg, 1);
                            for (int i = num5; i >= 0; i += -1)
                            {
                                bool flag15 = LP >= lg[i];
                                if (flag15)
                                {
                                    j = i;
                                    break;
                                }
                                bool flag16 = yg[lg[i]] >= level;
                                if (flag16)
                                {
                                    j = i;
                                    break;
                                }
                            }
                            double peakmax = yg[lg[peakcnt - 1]];
                            int j2 = peakcnt - 1;
                            int num6 = peakcnt - 1;
                            int num7 = j + 1;
                            for (int i = num6; i >= num7; i += -1)
                            {
                                bool flag17 = peakmax < yg[lg[i]];
                                if (flag17)
                                {
                                    peakmax = yg[lg[i]];
                                    j2 = i;
                                }
                            }
                            unchecked
                            {
                                bool flag18 = xg[lg[j]] - xg[lg[j2]] != 0.0;
                                double a;
                                double b;
                                if (flag18)
                                {
                                    a = (yg[lg[j]] - yg[lg[j2]]) / (xg[lg[j]] - xg[lg[j2]]);
                                    b = yg[lg[j]] - a * xg[lg[j]];
                                }
                                else
                                {
                                    a = 0.0;
                                    b = 0.0;
                                }
                                bool flag19 = a != 0.0;
                                if (flag19)
                                {
                                    l2 = (level - b) / a;
                                }
                                else
                                {
                                    l2 = (double)LP;
                                }
                            }
                        }
                    }
                    ans[0] = Math.Abs(l - l2);
                    ans[1] = (l + l2) / 2.0;
                }
            }
            CAENVELOPE = true;
            return CAENVELOPE;
        }
        public static bool CAHFP2(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref double[] ans)
        {
            double[] del = new double[2];
            double[] prms = new double[11];
            int[] ans2 = new int[1];
            int[] ans3 = new int[1];
            int[] ans4 = new int[1];
            int[] ans5 = new int[1];
            double maxtt = -1.0;
            int maxb = -1;
            int maxt = -1;
            int peakpnt = Convert.ToInt32(prm[2]);
            double peak = y[peakpnt];
            ans[0] = 0.0;
            ans[1] = x[peakpnt];
            ans[2] = (double)peakpnt;
            prms[0] = 0.0;
            checked
            {
                prms[1] = (double)(cnt - 1);
                prms[2] = prm[3];
                prms[3] = prm[4];
                CA_Peak_BtomWL(ref x, ref y, ref cnt, ref prms, ref ans2, ref ans3, ref ans4, ref ans5);
                int idx = -1;
                int num = ans2.Length - 1;
                for (int i = 0; i <= num; i++)
                {
                    bool flag = x[ans2[i]] < unchecked(prm[0] - prm[1]);
                    if (flag)
                    {
                        idx = i;
                        break;
                    }
                }
                bool flag2 = idx > 0;
                if (flag2)
                {
                    int i = idx;
                    for (; ; )
                    {
                        bool flag3 = i > ans2.Length - 1 | i > ans3.Length - 1;
                        if (flag3)
                        {
                            break;
                        }
                        unchecked
                        {
                            bool flag4 = y[ans3[i]] - y[ans2[i]] > maxtt;
                            if (flag4)
                            {
                                maxtt = y[ans3[i]] - y[ans2[i]];
                                maxb = ans2[i];
                                maxt = ans3[i];
                            }
                        }
                        i++;
                    }
                }
                idx = -1;
                int num2 = ans4.Length - 1;
                for (int i = 0; i <= num2; i++)
                {
                    bool flag5 = x[ans4[i]] > unchecked(prm[0] + prm[1]);
                    if (flag5)
                    {
                        idx = i;
                        break;
                    }
                }
                bool flag6 = idx > 0;
                if (flag6)
                {
                    int i = idx;
                    for (; ; )
                    {
                        bool flag7 = i > ans4.Length - 1 | i > ans5.Length - 1;
                        if (flag7)
                        {
                            break;
                        }
                        unchecked
                        {
                            bool flag8 = y[ans5[i]] - y[ans4[i]] > maxtt;
                            if (flag8)
                            {
                                maxtt = y[ans5[i]] - y[ans4[i]];
                                maxb = ans4[i];
                                maxt = ans5[i];
                            }
                        }
                        i++;
                    }
                }
                bool flag9 = maxtt >= 0.0;
                bool CAHFP2;
                if (flag9)
                {
                    ans[0] = maxtt;
                    ans[1] = x[maxt];
                    ans[2] = x[maxb];
                    CAHFP2 = true;
                }
                else
                {
                    CAHFP2 = false;
                }
                return CAHFP2;
            }
        }
        public static bool CAWLmode(double[] xg, double[] yg, int cnt, double[] prm, ref double[] ans)
        {
            int[] mb = new int[1];
            int[] mp = new int[1];
            int[] pb = new int[1];
            int[] pp = new int[1];
            double[] sprm = new double[]
            {
                0.0,
                (double)(checked(cnt - 1)),
                prm[1],
                prm[2]
            };
            CA_Peak_BtomWL(ref xg, ref yg, ref cnt, ref sprm, ref mb, ref mp, ref pb, ref pp);
            int peakp = Convert.ToInt32(prm[0]);
            double peakw = xg[peakp];
            double wl2 = 0.0;
            double wl3 = 0.0;
            bool flag = yg[mp[1]] - yg[mb[1]] >= prm[2];
            if (flag)
            {
                wl2 = xg[mp[1]];
            }
            bool flag2 = yg[pp[1]] - yg[pb[1]] >= prm[2];
            if (flag2)
            {
                wl3 = xg[pp[1]];
            }
            double wl4 = (wl2 + wl3) / 2.0;
            ans[0] = peakw - wl4;
            return true;
        }
        public static void CA_Peak_BtomWL(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref int[] ans1, ref int[] ans2, ref int[] ans3, ref int[] ans4)
        {
            int pnt = Convert.ToInt32(prm[0]);
            int pnt2 = Convert.ToInt32(prm[1]);
            ans1 = (int[])CopyArray(ans1, new int[2]);
            ans2 = (int[])CopyArray(ans2, new int[2]);
            ans3 = (int[])CopyArray(ans3, new int[2]);
            ans4 = (int[])CopyArray(ans4, new int[2]);
            checked
            {
                bool flag = pnt2 - pnt < 5;
                if (!flag)
                {
                    bool flag2 = cnt < 5;
                    if (!flag2)
                    {
                        double level = prm[3];
                        double noise = prm[2];
                        double[] ys = new double[cnt - 1 + 1];
                        WLave(x, y, cnt, 0.1, ref ys);
                        int peakpnt = 0;
                        double peak = ys[0];
                        int num = cnt - 1;
                        for (int i = 1; i <= num; i++)
                        {
                            bool flag3 = peak < ys[i];
                            if (flag3)
                            {
                                peak = ys[i];
                                peakpnt = i;
                            }
                        }
                        ans1[0] = peakpnt;
                        ans2[0] = peakpnt;
                        ans3[0] = peakpnt;
                        ans4[0] = peakpnt;
                        ans1[1] = peakpnt - 1;
                        ans2[1] = peakpnt - 2;
                        ans3[1] = peakpnt + 1;
                        ans4[1] = peakpnt + 2;
                        int fistbtm = peakpnt - 1;
                        int sndpeak = peakpnt - 2;
                        int botmcnt = 0;
                        int peakcnt = 0;
                        int schcf = -1;
                        int num2 = peakpnt;
                        int num3 = pnt + 1;
                        for (int i = num2; i >= num3; i += -1)
                        {
                            bool flag4 = schcf == -1;
                            if (flag4)
                            {
                                bool flag5 = ys[i] < ys[i - 1];
                                if (flag5)
                                {
                                    bool flag6 = botmcnt == 0;
                                    if (flag6)
                                    {
                                        fistbtm = i;
                                    }
                                    int num4 = i;
                                    int num5 = pnt + 1;
                                    int j;
                                    for (j = num4; j >= num5; j += -1)
                                    {
                                        bool flag7 = ys[j] > ys[j - 1];
                                        if (flag7)
                                        {
                                            break;
                                        }
                                    }
                                    bool flag8 = Math.Abs(unchecked(ys[i] - ys[j])) >= level;
                                    if (flag8)
                                    {
                                        botmcnt++;
                                        ans1 = (int[])CopyArray(ans1, new int[botmcnt + 1]);
                                        ans1[botmcnt] = i;
                                        schcf = 1;
                                    }
                                }
                            }
                            else
                            {
                                bool flag9 = ys[i] > ys[i - 1];
                                if (flag9)
                                {
                                    peakcnt++;
                                    ans2 = (int[])CopyArray(ans2, new int[peakcnt + 1]);
                                    ans2[peakcnt] = i;
                                    schcf = -1;
                                }
                            }
                        }
                        bool flag10 = botmcnt == 0;
                        if (flag10)
                        {
                            bool flag11 = fistbtm <= pnt;
                            if (flag11)
                            {
                                ans1[1] = pnt;
                            }
                            else
                            {
                                ans1[1] = fistbtm;
                            }
                        }
                        bool flag12 = peakcnt == 0;
                        if (flag12)
                        {
                            int j = ans1[1] - 1;
                            bool flag13 = j <= pnt;
                            if (flag13)
                            {
                                ans2[1] = pnt;
                            }
                            else
                            {
                                ans2[1] = j;
                                peak = ys[j];
                                int num6 = j - 1;
                                int num7 = pnt;
                                for (int i = num6; i >= num7; i += -1)
                                {
                                    bool flag14 = peak < ys[i];
                                    if (flag14)
                                    {
                                        ans2[1] = i;
                                        peak = ys[i];
                                    }
                                }
                            }
                        }
                        fistbtm = peakpnt + 1;
                        sndpeak = peakpnt + 2;
                        botmcnt = 0;
                        peakcnt = 0;
                        schcf = -1;
                        int num8 = peakpnt;
                        int num9 = pnt2 - 1;
                        for (int i = num8; i <= num9; i++)
                        {
                            bool flag15 = schcf == -1;
                            if (flag15)
                            {
                                bool flag16 = ys[i] < ys[i + 1];
                                if (flag16)
                                {
                                    bool flag17 = botmcnt == 0;
                                    if (flag17)
                                    {
                                        fistbtm = i;
                                    }
                                    int num10 = i;
                                    int num11 = pnt2 - 1;
                                    int j;
                                    for (j = num10; j <= num11; j++)
                                    {
                                        bool flag18 = ys[j] > ys[j + 1];
                                        if (flag18)
                                        {
                                            break;
                                        }
                                    }
                                    bool flag19 = Math.Abs(unchecked(ys[i] - ys[j])) >= level;
                                    if (flag19)
                                    {
                                        botmcnt++;
                                        ans3 = (int[])CopyArray(ans3, new int[botmcnt + 1]);
                                        ans3[botmcnt] = i;
                                        schcf = 1;
                                    }
                                }
                            }
                            else
                            {
                                bool flag20 = ys[i] > ys[i + 1];
                                if (flag20)
                                {
                                    peakcnt++;
                                    ans4 = (int[])CopyArray(ans4, new int[peakcnt + 1]);
                                    ans4[peakcnt] = i;
                                    schcf = -1;
                                }
                            }
                        }
                        bool flag21 = botmcnt == 0;
                        if (flag21)
                        {
                            bool flag22 = fistbtm >= pnt2;
                            if (flag22)
                            {
                                ans3[1] = pnt2;
                            }
                            else
                            {
                                ans3[1] = fistbtm;
                            }
                        }
                        bool flag23 = peakcnt == 0;
                        if (flag23)
                        {
                            int j = ans3[1] + 1;
                            bool flag24 = j >= pnt2;
                            if (flag24)
                            {
                                ans4[1] = pnt2;
                            }
                            else
                            {
                                ans4[1] = j;
                                peak = ys[j];
                                int num12 = j + 1;
                                int num13 = pnt2;
                                for (int i = num12; i <= num13; i++)
                                {
                                    bool flag25 = peak < ys[i];
                                    if (flag25)
                                    {
                                        ans4[1] = i;
                                        peak = ys[i];
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void WLave(double[] xg, double[] yg, int cnt, double noise, ref double[] ys)
        {

            int swid = 3;
            checked
            {
                int num = cnt - 1;
                int i;
                for (i = 0; i <= num; i++)
                {
                    bool flag = unchecked(xg[i] - xg[0]) > noise;
                    if (flag)
                    {
                        break;
                    }
                }
                bool flag2 = swid < i;
                if (flag2)
                {
                    swid = i;
                }
                bool flag3 = swid % 2 == 0;
                if (flag3)
                {
                    swid++;
                }
                int num2 = cnt - 1;
                for (i = 0; i <= num2; i++)
                {
                    ys[i] = yg[i];
                }
                int dir = 1;
                int j = 0;
                do
                {
                    smooth3(ref ys, cnt, swid, 0, cnt - 1, dir);
                    double pk = ys[0];
                    int pkp = 0;
                    int num3 = cnt - 1;
                    for (i = 0; i <= num3; i++)
                    {
                        bool flag4 = pk < ys[i];
                        if (flag4)
                        {
                            pk = ys[i];
                            pkp = i;
                        }
                    }
                    bool findcf = false;
                    int pbsch = 1;
                    i = pkp;
                    int num4 = pkp;
                    int num5 = swid;
                    for (int k = num4; k >= num5; k += -1)
                    {
                        bool flag5 = pbsch == 1;
                        if (flag5)
                        {
                            bool flag6 = ys[k] < ys[k - 1];
                            if (flag6)
                            {
                                bool flag7 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                if (flag7)
                                {
                                    findcf = true;
                                    break;
                                }
                                i = k;
                                pbsch *= -1;
                            }
                        }
                        else
                        {
                            bool flag8 = ys[k] > ys[k - 1];
                            if (flag8)
                            {
                                bool flag9 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                if (flag9)
                                {
                                    findcf = true;
                                    break;
                                }
                                i = k;
                                pbsch *= -1;
                            }
                        }
                    }
                    bool flag10 = !findcf;
                    if (flag10)
                    {
                        pbsch = 1;
                        i = pkp;
                        int num6 = pkp;
                        int num7 = cnt - 1 - swid;
                        for (int k = num6; k <= num7; k++)
                        {
                            bool flag11 = pbsch == 1;
                            if (flag11)
                            {
                                bool flag12 = ys[k] < ys[k + 1];
                                if (flag12)
                                {
                                    bool flag13 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                    if (flag13)
                                    {
                                        findcf = true;
                                        break;
                                    }
                                    i = k;
                                    pbsch *= -1;
                                }
                            }
                            else
                            {
                                bool flag14 = ys[k] > ys[k + 1];
                                if (flag14)
                                {
                                    bool flag15 = Math.Abs(unchecked(xg[i] - xg[k])) <= noise;
                                    if (flag15)
                                    {
                                        findcf = true;
                                        break;
                                    }
                                    i = k;
                                    pbsch *= -1;
                                }
                            }
                        }
                    }
                    bool flag16 = !findcf;
                    if (flag16)
                    {
                        break;
                    }
                    dir *= -1;
                    j++;
                }
                while (j <= 49);
                int num8 = Convert.ToInt32((double)(swid - 1) / 2.0) - 1;
                for (i = 0; i <= num8; i++)
                {
                    ys[i] = ys[Convert.ToInt32((double)(swid - 1) / 2.0)];
                }
                int num9 = cnt - 1;
                int num10 = cnt - 1 - Convert.ToInt32((double)(swid - 1) / 2.0) + 1;
                for (i = num9; i >= num10; i += -1)
                {
                    ys[i] = ys[cnt - 1 - Convert.ToInt32((double)(swid - 1) / 2.0)];
                }
            }
        }
        public static void smooth3(ref double[] dat, int cnt, int wid, int stpnt, int endpnt, int dir)
        {
            bool flag = wid <= 1;
            checked
            {
                if (!flag)
                {
                    bool flag2 = cnt < 2;
                    if (!flag2)
                    {
                        bool flag3 = cnt < wid;
                        if (!flag3)
                        {
                            bool flag4 = endpnt <= stpnt;
                            if (!flag4)
                            {
                                bool flag5 = endpnt - stpnt < 2;
                                if (!flag5)
                                {
                                    bool flag6 = endpnt - stpnt < wid;
                                    if (!flag6)
                                    {
                                        bool flag7 = wid % 2 == 0;
                                        int smWidth;
                                        if (flag7)
                                        {
                                            smWidth = wid + 1;
                                        }
                                        else
                                        {
                                            smWidth = wid;
                                        }
                                        double[] cwork = new double[cnt + smWidth + 1];
                                        double[] cwork2 = new double[cnt + smWidth + 1];
                                        int num = cnt - 1;
                                        for (int i = 0; i <= num; i++)
                                        {
                                            cwork[i] = dat[i];
                                        }
                                        int dec_width = smWidth - 1;
                                        int num2 = cwork.Length - 1;
                                        for (int j = 0; j <= num2; j++)
                                        {
                                            cwork2[j] = cwork[j];
                                        }
                                        bool flag8 = dir == 1;
                                        if (flag8)
                                        {
                                            int pnt = Convert.ToInt32(unchecked((double)dec_width / 2.0 + (double)stpnt));
                                            double terget = 0.0;
                                            int num3 = stpnt + dec_width;
                                            for (int j = stpnt; j <= num3; j++)
                                            {
                                                unchecked
                                                {
                                                    terget += cwork[j];
                                                }
                                            }
                                            cwork[pnt] = terget / (double)smWidth;
                                            int jj = 1;
                                            int num4 = stpnt + 1;
                                            int num5 = endpnt - dec_width;
                                            for (int j = num4; j <= num5; j++)
                                            {
                                                terget = unchecked(terget - cwork2[checked(j - 1)] + cwork2[checked(j + dec_width)]);
                                                cwork[jj + pnt] = terget / (double)smWidth;
                                                jj++;
                                            }
                                        }
                                        else
                                        {
                                            int pnt = Convert.ToInt32(unchecked((double)endpnt - (double)dec_width / 2.0));
                                            double terget = 0.0;
                                            int num6 = endpnt - dec_width;
                                            for (int j = endpnt; j >= num6; j += -1)
                                            {
                                                unchecked
                                                {
                                                    terget += cwork[j];
                                                }
                                            }
                                            cwork[pnt] = terget / (double)smWidth;
                                            int jj = 1;
                                            int num7 = endpnt - 1;
                                            int num8 = stpnt + dec_width;
                                            for (int j = num7; j >= num8; j += -1)
                                            {
                                                terget = unchecked(terget - cwork2[checked(j + 1)] + cwork2[checked(j - dec_width)]);
                                                cwork[pnt - jj] = terget / (double)smWidth;
                                                jj++;
                                            }
                                        }
                                        int num9 = cnt - 1;
                                        for (int i = 0; i <= num9; i++)
                                        {
                                            dat[i] = cwork[i];
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        public static void CA_Peak_Btom(ref double[] x, ref double[] y, ref int cnt, ref double[] prm, ref int[] ans1, ref int[] ans2, ref int[] ans3, ref int[] ans4)
        {
            int pnt = Convert.ToInt32(prm[0]);
            int pnt2 = Convert.ToInt32(prm[1]);
            double width = prm[2];
            double level = prm[3];
            ans1 = (int[])CopyArray(ans1, new int[1]);
            ans2 = (int[])CopyArray(ans2, new int[1]);
            ans3 = (int[])CopyArray(ans3, new int[1]);
            ans4 = (int[])CopyArray(ans4, new int[1]);
            double peak = y[pnt];
            int peakpnt = pnt;
            int num = pnt;
            int num2 = pnt2;
            checked
            {
                for (int i = num; i <= num2; i++)
                {
                    bool flag = peak < y[i];
                    if (flag)
                    {
                        peak = y[i];
                        peakpnt = i;
                    }
                }
                ans1[0] = peakpnt;
                ans2[0] = peakpnt;
                ans3[0] = peakpnt;
                ans4[0] = peakpnt;
                int botmcnt = 0;
                int peakcnt = 0;
                int schcf = -1;
                int num3 = peakpnt;
                int num4 = pnt + 1;
                for (int i = num3; i >= num4; i += -1)
                {
                    bool flag2 = schcf == -1;
                    if (flag2)
                    {
                        bool flag3 = y[i] < y[i - 1];
                        if (flag3)
                        {
                            int Wcnt = 0;
                            int num5 = i;
                            int num6 = pnt + 1;
                            int j;
                            for (j = num5; j >= num6; j += -1)
                            {
                                bool flag4 = Math.Abs(unchecked(x[i] - x[j])) >= width;
                                if (flag4)
                                {
                                    break;
                                }
                                Wcnt++;
                            }
                            bool findcf = true;
                            int num7 = i;
                            int num8 = i - Wcnt + 1;
                            for (j = num7; j >= num8; j += -1)
                            {
                                bool flag5 = i - Wcnt + 1 <= 1;
                                if (flag5)
                                {
                                    findcf = false;
                                    break;
                                }
                                bool flag6 = y[i] > y[j];
                                if (flag6)
                                {
                                    findcf = false;
                                    break;
                                }
                            }
                            bool flag7 = Math.Abs(unchecked(y[i] - y[checked(j + 1)])) < level;
                            if (flag7)
                            {
                                findcf = false;
                            }
                            bool flag8 = findcf;
                            if (flag8)
                            {
                                botmcnt++;
                                ans1 = (int[])CopyArray(ans1, new int[botmcnt + 1]);
                                ans1[botmcnt] = i;
                                schcf = 1;
                            }
                        }
                    }
                    else
                    {
                        bool flag9 = y[i] > y[i - 1];
                        if (flag9)
                        {
                            int Wcnt = 0;
                            int num9 = i;
                            int num10 = pnt + 1;
                            int j;
                            for (j = num9; j >= num10; j += -1)
                            {
                                bool flag10 = Math.Abs(unchecked(x[i] - x[j])) >= width;
                                if (flag10)
                                {
                                    break;
                                }
                                Wcnt++;
                            }
                            bool findcf = true;
                            int num11 = i;
                            int num12 = i - Wcnt + 1;
                            for (j = num11; j >= num12; j += -1)
                            {
                                bool flag11 = i - Wcnt + 1 <= 1;
                                if (flag11)
                                {
                                    findcf = false;
                                    break;
                                }
                                bool flag12 = y[i] < y[j];
                                if (flag12)
                                {
                                    findcf = false;
                                    break;
                                }
                            }
                            bool flag13 = Math.Abs(unchecked(y[i] - y[checked(j + 1)])) < level;
                            if (flag13)
                            {
                                findcf = false;
                            }
                            bool flag14 = findcf;
                            if (flag14)
                            {
                                peakcnt++;
                                ans2 = (int[])CopyArray(ans2, new int[peakcnt + 1]);
                                ans2[peakcnt] = i;
                                schcf = -1;
                            }
                        }
                    }
                }
                botmcnt = 0;
                peakcnt = 0;
                schcf = -1;
                int num13 = peakpnt;
                int num14 = pnt2 - 1;
                for (int i = num13; i <= num14; i++)
                {
                    bool flag15 = schcf == -1;
                    if (flag15)
                    {
                        bool flag16 = y[i] < y[i + 1];
                        if (flag16)
                        {
                            int Wcnt = 0;
                            int num15 = i;
                            int num16 = pnt2 - 1;
                            int j;
                            for (j = num15; j <= num16; j++)
                            {
                                bool flag17 = Math.Abs(unchecked(x[j] - x[i])) >= width;
                                if (flag17)
                                {
                                    break;
                                }
                                Wcnt++;
                            }
                            bool findcf = true;
                            int num17 = i;
                            int num18 = i + Wcnt - 2;
                            for (j = num17; j <= num18; j++)
                            {
                                bool flag18 = i + Wcnt - 1 >= UBound(y, 1);
                                if (flag18)
                                {
                                    findcf = false;
                                    break;
                                }
                                bool flag19 = y[i] > y[j];
                                if (flag19)
                                {
                                    findcf = false;
                                    break;
                                }
                            }
                            bool flag20 = Math.Abs(unchecked(y[i] - y[checked(j + 1)])) < level;
                            if (flag20)
                            {
                                findcf = false;
                            }
                            bool flag21 = findcf;
                            if (flag21)
                            {
                                botmcnt++;
                                ans3 = (int[])CopyArray(ans3, new int[botmcnt + 1]);
                                ans3[botmcnt] = i;
                                schcf = 1;
                            }
                        }
                    }
                    else
                    {
                        bool flag22 = y[i] > y[i + 1];
                        if (flag22)
                        {
                            int Wcnt = 0;
                            int num19 = i;
                            int num20 = pnt2 - 1;
                            int j;
                            for (j = num19; j <= num20; j++)
                            {
                                bool flag23 = Math.Abs(unchecked(x[j] - x[i])) >= width;
                                if (flag23)
                                {
                                    break;
                                }
                                Wcnt++;
                            }
                            bool findcf = true;
                            int num21 = i;
                            int num22 = i + Wcnt - 2;
                            for (j = num21; j <= num22; j++)
                            {
                                bool flag24 = i + Wcnt - 1 >= UBound(y, 1);
                                if (flag24)
                                {
                                    findcf = false;
                                    break;
                                }
                                bool flag25 = y[i] < y[j];
                                if (flag25)
                                {
                                    findcf = false;
                                    break;
                                }
                            }
                            bool flag26 = Math.Abs(unchecked(y[i] - y[checked(j + 1)])) < level;
                            if (flag26)
                            {
                                findcf = false;
                            }
                            bool flag27 = findcf;
                            if (flag27)
                            {
                                peakcnt++;
                                ans4 = (int[])CopyArray(ans4, new int[peakcnt + 1]);
                                ans4[peakcnt] = i;
                                schcf = -1;
                            }
                        }
                    }
                }
            }
        }

        public static bool CAS2_S0_LR(double[] xg, double[] yg, int cnt, double[] prm, ref double[] ans)
        {
            int[] mb = new int[1];
            int[] mp = new int[1];
            int[] pb = new int[1];
            int[] pp = new int[1];
            double[] sprm = new double[]
            {
                0.0,
                (double)(checked(cnt - 1)),
                prm[1],
                prm[2]
            };
            CA_Peak_BtomWL(ref xg, ref yg, ref cnt, ref sprm, ref mb, ref mp, ref pb, ref pp);
            ans[0] = (double)mp[1];
            ans[1] = (double)pp[1];
            ans[2] = (double)mb[1];
            ans[3] = (double)pb[1];
            return true;
        }

        public static bool CADGain(double[] xg, double[] yg, int cnt, double[] prm, ref double[] ans)
        {
            int[] mb = new int[1];
            int[] mp = new int[1];
            int[] pb = new int[1];
            int[] pp = new int[1];
            double[] sprm = new double[]
            {
                0.0,
                (double)(checked(cnt - 1)),
                prm[1],
                prm[2]
            };
            CA_Peak_BtomWL(ref xg, ref yg, ref cnt, ref sprm, ref mb, ref mp, ref pb, ref pp);
            int peakp = Convert.ToInt32(prm[0]);
            double peakw = xg[peakp];
            bool lcf = false;
            bool rcf = false;
            bool flag = yg[mp[1]] - yg[mb[1]] >= prm[2];
            if (flag)
            {
                lcf = true;
            }
            bool flag2 = yg[pp[1]] - yg[pb[1]] >= prm[2];
            if (flag2)
            {
                rcf = true;
            }
            bool flag3 = lcf && rcf;
            double s0;
            double s;
            double s2;
            checked
            {
                if (flag3)
                {
                    bool flag4 = Math.Abs(mp[1] - peakp) < Math.Abs(pp[1] - peakp);
                    if (flag4)
                    {
                        ans[0] = (double)pp[1];
                        ans[1] = (double)pb[1];
                    }
                    else
                    {
                        ans[0] = (double)mp[1];
                        ans[1] = (double)mb[1];
                    }
                }
                else
                {
                    bool flag5 = lcf;
                    if (flag5)
                    {
                        ans[0] = (double)mp[1];
                        ans[1] = (double)mb[1];
                    }
                    else
                    {
                        bool flag6 = rcf;
                        if (flag6)
                        {
                            ans[0] = (double)pp[1];
                            ans[1] = (double)pb[1];
                        }
                        else
                        {
                            bool flag7 = Math.Abs(mp[1] - peakp) < Math.Abs(pp[1] - peakp);
                            if (flag7)
                            {
                                ans[0] = (double)pp[1];
                                ans[1] = (double)pb[1];
                            }
                            else
                            {
                                ans[0] = (double)mp[1];
                                ans[1] = (double)mb[1];
                            }
                        }
                    }
                }
                ans[2] = (double)mp[1];
                ans[3] = (double)pp[1];
                s0 = yg[Convert.ToInt32(ans[1])];
                s = yg[peakp];
                s2 = yg[Convert.ToInt32(ans[0])];
            }
            s0 = Math.Pow(10.0, s0 / 10.0) * 1000000.0;
            s = Math.Pow(10.0, s / 10.0) * 1000000.0;
            s2 = Math.Pow(10.0, s2 / 10.0) * 1000000.0;
            bool flag8 = s0 != 0.0;
            double a;
            double b;
            double c;
            double d;
            if (flag8)
            {
                a = Math.Pow(s / s0, 0.5) - 1.0;
                b = Math.Pow(s / s0, 0.5) + 1.0;
                c = Math.Pow(s2 / s0, 0.5) - 1.0;
                d = Math.Pow(s2 / s0, 0.5) + 1.0;
            }
            else
            {
                a = 0.0;
                b = 0.0;
                c = 0.0;
                d = 0.0;
            }
            bool flag9 = b != 0.0;
            double aa;
            if (flag9)
            {
                aa = a / b;
            }
            else
            {
                aa = 0.0;
            }
            bool flag10 = d != 0.0;
            double bb;
            if (flag10)
            {
                bb = c / d;
            }
            else
            {
                bb = 0.0;
            }
            bool flag11 = prm[3] != 0.0 & aa > 0.0 & bb > 0.0;
            if (flag11)
            {
                ans[4] = 1.0 / prm[3] * (Math.Log(aa) - Math.Log(bb));
            }
            else
            {
                ans[4] = 0.0;
            }
            prm[7] = (double)pp[1];
            prm[8] = (double)pb[1];
            prm[9] = (double)mp[1];
            prm[10] = (double)mb[1];
            return true;
        }

        public bool CARMS2(ref double[] xg, ref double[] yyg, ref int cnt, ref double[] prm, ref double[] ans)
        {
            double center;
            double width;
            checked
            {
                double[] yg = new double[cnt + 1];
                int num = cnt - 1;
                for (int i = 0; i <= num; i++)
                {
                    yg[i] = Math.Pow(10.0, yyg[i] / 10.0);
                }
                double level = Math.Pow(10.0, prm[0] / 10.0);
                double y = 0.0;
                double xy = 0.0;
                int num2 = cnt - 1;
                for (int i = 0; i <= num2; i++)
                {
                    bool flag = yg[i] >= level;
                    unchecked
                    {
                        if (flag)
                        {
                            y += yg[i];
                            xy += xg[i] * yg[i];
                        }
                    }
                }
                bool flag2 = y != 0.0;
                if (flag2)
                {
                    center = xy / y;
                }
                else
                {
                    center = 0.0;
                }
                double x2y = 0.0;
                int num3 = cnt - 1;
                for (int i = 0; i <= num3; i++)
                {
                    bool flag3 = yg[i] >= level;
                    unchecked
                    {
                        if (flag3)
                        {
                            x2y += Math.Pow(xg[i] - center, 2.0) * yg[i];
                        }
                    }
                }
                bool flag4 = y != 0.0;
                if (flag4)
                {
                    double sigma = x2y / y;
                    bool flag5 = sigma < 0.0;
                    if (flag5)
                    {
                        width = 0.0;
                    }
                    else
                    {
                        width = Math.Sqrt(sigma);
                    }
                }
                else
                {
                    width = 0.0;
                }
            }
            ans[0] = width * prm[1];
            ans[1] = center;
            return true;
        }

        public static bool CAWpEL(double[] xg, double[] yg, int cnt, double[] prm, ref double[] ans, ref double[] ansg)
        {
            checked
            {
                double[] x = new double[cnt + 1];
                double[] y = new double[cnt + 1];
                double[,] a = new double[4, 4];
                double[] b = new double[4];
                bool CAWpEL = false;
                ans[0] = 0.0;
                int i = 0;
                int num = cnt - 1;
                for (int j = 0; j <= num; j++)
                {
                    bool flag = unchecked(xg[j] < prm[1] - prm[0] | xg[j] > prm[1] + prm[0]);
                    if (flag)
                    {
                        bool flag2 = yg[j] >= prm[2];
                        if (flag2)
                        {
                            x[i] = xg[j];
                            y[i] = yg[j];
                            i++;
                        }
                    }
                }
                int k = 3;
                lsmAtbl(ref x, ref y, ref a, ref b, ref i, ref k);
                bool flag3 = !matSweep(ref a, ref b, k);
                if (!flag3)
                {
                    int num2 = cnt - 1;
                    for (int j = 0; j <= num2; j++)
                    {
                        ansg[j] = lsmY(ref b, ref xg[j], ref k);
                    }
                    double maxP = ansg[0];
                    int maxI = 0;
                    int num3 = cnt - 1;
                    for (int j = 1; j <= num3; j++)
                    {
                        bool flag4 = maxP < ansg[j];
                        if (flag4)
                        {
                            maxP = ansg[j];
                            maxI = j;
                        }
                    }
                    ans[0] = xg[maxI];
                    ans[1] = ansg[maxI];
                    ans[2] = (double)maxI;
                    CAWpEL = true;
                }
                return CAWpEL;
            }
        }

        public static void lsmAtbl(ref double[] x, ref double[] y, ref double[,] a, ref double[] b, ref int n, ref int k)
        {
            checked
            {
                int num = k - 1;
                for (int i = 0; i <= num; i++)
                {
                    double xy = 0.0;
                    int num2 = n - 1;
                    for (int j = 0; j <= num2; j++)
                    {
                        unchecked
                        {
                            xy += Math.Pow(x[j], (double)i) * y[j];
                        }
                    }
                    b[i] = xy;
                    int num3 = i;
                    int num4 = k - 1;
                    for (int l = num3; l <= num4; l++)
                    {
                        double xx = 0.0;
                        int num5 = n - 1;
                        for (int j = 0; j <= num5; j++)
                        {
                            unchecked
                            {
                                xx += Math.Pow(x[j], (double)(checked(i + l)));
                            }
                        }
                        a[i, l] = xx;
                        a[l, i] = xx;
                    }
                }
            }
        }

        public static double lsmY(ref double[] b, ref double x, ref int k)
        {
            double w = 0.0;
            checked
            {
                int num = k - 1;
                for (int i = 0; i <= num; i++)
                {
                    unchecked
                    {
                        w += b[i] * Math.Pow(x, (double)i);
                    }
                }
                return w;
            }
        }

        public static bool matSweep(ref double[,] a, ref double[] b, int k)
        {
            bool matSweep = true;
            checked
            {
                try
                {
                    int num = k - 1;
                    for (int i = 0; i <= num; i++)
                    {
                        double t = a[i, i];
                        int num2 = i;
                        int num3 = k - 1;
                        for (int j = num2; j <= num3; j++)
                        {
                            bool flag = t == 0.0;
                            if (flag)
                            {
                                a[i, j] = 0.0;
                            }
                            else
                            {
                                a[i, j] /= t;
                            }
                        }
                        bool flag2 = t == 0.0;
                        if (flag2)
                        {
                            b[i] = 0.0;
                        }
                        else
                        {
                            b[i] /= t;
                        }
                        int num4 = k - 1;
                        for (int l = 0; l <= num4; l++)
                        {
                            bool flag3 = l != i;
                            if (flag3)
                            {
                                t = a[l, i];
                                int num5 = i;
                                int num6 = k - 1;
                                for (int j = num5; j <= num6; j++)
                                {
                                    unchecked
                                    {
                                        a[l, j] -= t * a[i, j];
                                    }
                                }
                                unchecked
                                {
                                    b[l] -= t * b[i];
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    matSweep = false;
                }
                return matSweep;
            }
        }

        public static int UBound(Array Array, int Rank = 1)
        {
            return Array.GetUpperBound(checked(Rank - 1));
        }
        public static Array CopyArray(Array arySrc, Array aryDest)
        {
            checked
            {
                Array result;
                if (arySrc == null)
                {
                    result = aryDest;
                }
                else
                {
                    int length = arySrc.Length;
                    if (length == 0)
                    {
                        result = aryDest;
                    }
                    else
                    {

                        int num = aryDest.Rank - 2;
                        if (length > aryDest.Length)
                        {
                            length = aryDest.Length;
                        }
                        if (arySrc.Rank > 1)
                        {
                            int rank = arySrc.Rank;
                            int length2 = arySrc.GetLength(rank - 1);
                            int length3 = aryDest.GetLength(rank - 1);
                            if (length3 == 0)
                            {
                                return aryDest;
                            }
                            int length4 = Math.Min(length2, length3);
                            int num2 = arySrc.Length / length2 - 1;
                            for (int j = 0; j <= num2; j++)
                            {
                                Array.Copy(arySrc, j * length2, aryDest, j * length3, length4);
                            }
                        }
                        else
                        {
                            Array.Copy(arySrc, aryDest, length);
                        }
                        result = aryDest;
                    }
                }
                return result;
            }
        }
        public static double KinjiX(ref double y, ref double X1, ref double X2, ref double Y1, ref double Y2)
        {
            bool flag = X2 - X1 != 0.0;
            double a;
            if (flag)
            {
                a = (Y2 - Y1) / (X2 - X1);
            }
            else
            {
                a = 0.0;
            }
            double b = Y2 - a * X2;
            bool flag2 = a != 0.0;
            double KinjiX;
            if (flag2)
            {
                KinjiX = (y - b) / a;
            }
            else
            {
                KinjiX = 0.0;
            }
            return KinjiX;
        }


        #endregion

        public static void FindNearNumber(DATAStation Dst, double TagetValue, ref double FrontPdSeed, ref double RearPdSeed)
        {
            List<EQPdSetting> Fronttmp = new List<EQPdSetting>();
            List<EQPdSetting> Reartmp = new List<EQPdSetting>();
            switch (Dst)
            {
                case DATAStation.RightStage:
                    {
                        Fronttmp = EquipSetting.RightStationFrontPdSeed;
                        Reartmp = EquipSetting.RightStationRearPdSeed;
                        break;
                    }
                case DATAStation.LeftStage:
                    {
                        Fronttmp = EquipSetting.LeftStationFrontPdSeed;
                        Reartmp = EquipSetting.LeftStationRearPdSeed;
                        break;
                    }
            }
            Dictionary<string, double> Frontsourcetmp = new Dictionary<string, double>();
            Dictionary<string, double> Rearsourcetmp = new Dictionary<string, double>();
            for (int i = 0; i < Fronttmp.Count; i++)
            {
                try
                {
                    Frontsourcetmp.Add(Fronttmp[i].CenterWl.ToString(), Fronttmp[i].PdSeed);
                }
                catch (Exception exp)
                {
                    LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
            }
            for (int i = 0; i < Reartmp.Count; i++)
            {
                try
                {
                    Rearsourcetmp.Add(Reartmp[i].CenterWl.ToString(), Reartmp[i].PdSeed);
                }
                catch (Exception exp)
                {
                    LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
            }
            Dictionary<string, double> FronttmpDic = new Dictionary<string, double>();
            for (int i = 0; i < Frontsourcetmp.Keys.ToArray().Length; i++)
            {
                FronttmpDic.Add(Frontsourcetmp.Keys.ToArray()[i], Math.Abs(Convert.ToDouble(Frontsourcetmp.Keys.ToArray()[i]) - TagetValue));
            }
            Dictionary<string, double> ReartmpDic = new Dictionary<string, double>();
            for (int i = 0; i < Rearsourcetmp.Keys.ToArray().Length; i++)
            {
                ReartmpDic.Add(Rearsourcetmp.Keys.ToArray()[i], Math.Abs(Convert.ToDouble(Rearsourcetmp.Keys.ToArray()[i]) - TagetValue));
            }
            List<double> tmp1 = new List<double>();
            List<double> tmp2 = new List<double>();
            for (int i = 0; i < FronttmpDic.Keys.ToArray().Length; i++)
            {
                tmp1.Add(FronttmpDic[FronttmpDic.Keys.ToArray()[i]]);
            }
            for (int i = 0; i < ReartmpDic.Keys.ToArray().Length; i++)
            {
                tmp2.Add(ReartmpDic[ReartmpDic.Keys.ToArray()[i]]);
            }
            tmp1.Sort();
            tmp2.Sort();
            List<double> FrontPD = new List<double>();
            List<double> FrontWl = new List<double>();
            List<double> RearPD = new List<double>();
            List<double> RearWl = new List<double>();
            for (int i = 0; i < FronttmpDic.Keys.ToArray().Length; i++)
            {
                if (FronttmpDic[FronttmpDic.Keys.ToArray()[i]] == tmp1[0])
                {
                    FrontPD.Add(Frontsourcetmp[FronttmpDic.Keys.ToArray()[i]]);
                    FrontWl.Add(Convert.ToDouble(FronttmpDic.Keys.ToArray()[i]));
                }
                if (FronttmpDic[FronttmpDic.Keys.ToArray()[i]] == tmp1[1])
                {
                    FrontPD.Add(Frontsourcetmp[FronttmpDic.Keys.ToArray()[i]]);
                    FrontWl.Add(Convert.ToDouble(FronttmpDic.Keys.ToArray()[i]));
                }
                if (FronttmpDic[FronttmpDic.Keys.ToArray()[i]] == tmp1[2])
                {
                    FrontPD.Add(Frontsourcetmp[FronttmpDic.Keys.ToArray()[i]]);
                    FrontWl.Add(Convert.ToDouble(FronttmpDic.Keys.ToArray()[i]));
                }
            }
            for (int i = 0; i < ReartmpDic.Keys.ToArray().Length; i++)
            {
                if (ReartmpDic[ReartmpDic.Keys.ToArray()[i]] == tmp2[0])
                {
                    RearPD.Add(Rearsourcetmp[ReartmpDic.Keys.ToArray()[i]]);
                    RearWl.Add(Convert.ToDouble(ReartmpDic.Keys.ToArray()[i]));
                }
                if (ReartmpDic[ReartmpDic.Keys.ToArray()[i]] == tmp2[1])
                {
                    RearPD.Add(Rearsourcetmp[ReartmpDic.Keys.ToArray()[i]]);
                    RearWl.Add(Convert.ToDouble(ReartmpDic.Keys.ToArray()[i]));
                }
                if (ReartmpDic[ReartmpDic.Keys.ToArray()[i]] == tmp2[2])
                {
                    RearPD.Add(Rearsourcetmp[ReartmpDic.Keys.ToArray()[i]]);
                    RearWl.Add(Convert.ToDouble(ReartmpDic.Keys.ToArray()[i]));
                }
            }
            double slope1 = 0;
            double offset1 = 0;
            var tuple1 = Tuple.Create(offset1, slope1);
            tuple1 = SimpleRegression.Fit(FrontWl.ToArray(), FrontPD.ToArray());
            double slope2 = 0;
            double offset2 = 0;
            var tuple2 = Tuple.Create(offset2, slope2);
            tuple2 = SimpleRegression.Fit(RearWl.ToArray(), RearPD.ToArray());
            FrontPdSeed = tuple1.Item2 * TagetValue + tuple1.Item1;
            RearPdSeed = tuple2.Item2 * TagetValue + tuple2.Item1;
            LogView.LogInfor(string.Format("工位{0} 前光Pd={1}  后光Pd={2}", new object[] { Dst, FrontPdSeed, RearPdSeed }),
                string.Format("Workstation {0} front light Pd ={1} rear light Pd ={2}", new object[] { Dst, FrontPdSeed, RearPdSeed }), Color.Black);
        }


        public static void GetFixturmChartData(DATAStation Wst, string COCID, WorkStation wst, int Index, string IDString, ref double[] WLTempData, ref double[] PowerTempData)
        {
            try
            {
                SpectrumConfig tSpectrumConfig = GlobalTool.EquipSetting.SpectrumConfigs.Find(e => e.SpectrumStation == Wst);
                if (tSpectrumConfig.OSA_Type == OSAType.AQ6370B)
                {
                    string[] dataX = OSADriver[Wst].GetResult(":TRACE:X? TRA").TrimEnd('\n').Split(',');
                    string[] dataY = OSADriver[Wst].GetResult(":TRACE:Y? TRA").TrimEnd('\n').Split(',');
                    List<double> WLdata = dataX.Select(x => Convert.ToDouble(x) * 1e9).ToList();
                    List<double> Powerdata = dataY.Select(x => Convert.ToDouble(x)).ToList();

                    WLTempData = WLdata.ToArray();
                    PowerTempData = Powerdata.ToArray();
                }
                else
                {
                    string title = OSADriver[Wst].GetRawTitle();
                    string Raw = OSADriver[Wst].GetRawData();
                    string[] data = Raw.TrimEnd('\n').Split('\n');
                    List<double> Powerdata = data.Select(x => Convert.ToDouble(x)).ToArray().ToList();
                    string[] dt = title.Trim().Split(',');
                    double start = Convert.ToDouble(dt[0]);
                    double end = Convert.ToDouble(dt[1]);
                    double points = Convert.ToDouble(dt[2]);
                    double step = (end - start) / points;
                    double[] xAxis = new double[(int)points];
                    List<double[]> wltemp = new List<double[]>();
                    List<double[]> ptemp = new List<double[]>();
                    for (int i = 0; i < points; i++)
                    {
                        xAxis[i] = start + step * i;
                    }
                    wltemp.Add(xAxis);
                    ptemp.Add(Powerdata.ToArray());
                    WLTempData = xAxis;
                    PowerTempData = Powerdata.ToArray();
                }


            }
            catch
            { WorkFlow.ActionTriggerPause("光谱仪通讯异常！", "Communication abnormality of spectrometer"); }


        }

        public static void SaveRawData(DATAStation wst, WorkStation FrontOrRear, string IDString, cPartInformation tmp)
        {
            if (ProductIni.IsSaveSingleTotalRawData == false) return;
            string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\RawData\\SingleTotalRawData\\";
            if (!Directory.Exists(MainPath)) Directory.CreateDirectory(MainPath);

            string[] ColArray = new string[20];
            DataGridView dgv = new DataGridView();

            new Task(new Action(() =>
            {
                try
                {
                    double temp = 0;
                    switch (wst)
                    {
                        case DATAStation.RightStage:
                            {
                                temp = GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA;
                                #region 右平台

                                #region LIV

                                if (tmp.RightLIVCurrentData != null && tmp.RightLIVCurrentData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-1");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-1");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-1");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-1");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-1");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-1");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-1");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightLIVCurrentData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightLIVCurrentData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList[i];
                                    }
                                }

                                if (tmp.RightLIVCurrentData2 != null && tmp.RightLIVCurrentData2.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-2");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-2");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-2");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-2");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-2");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-2");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-2");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightLIVCurrentData2.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightLIVCurrentData2.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData2[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList2[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList2[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData2[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList2[i];
                                    }
                                }

                                if (tmp.RightLIVCurrentData3 != null && tmp.RightLIVCurrentData3.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-3");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-3");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-3");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-3");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-3");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-3");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-3");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightLIVCurrentData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightLIVCurrentData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData3[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList3[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList3[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData3[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList3[i];
                                    }
                                }

                                if (tmp.RightLIVCurrentData4 != null && tmp.RightLIVCurrentData4.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-4");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-4");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-4");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-4");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-4");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-4");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-4");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightLIVCurrentData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightLIVCurrentData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData4[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData4[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList4[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData4[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList4[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData4[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList4[i];
                                    }
                                }

                                #endregion

                                #region EA

                                if (tmp.RightEAVoltData != null && tmp.RightEAVoltData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-1");
                                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-1");
                                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-1");
                                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-1");
                                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-1");
                                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-1");
                                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-1");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightEAVoltData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightEAVoltData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightEAVoltData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightEAPDData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightEAATTData[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightEACurrentData[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightEASeData[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightEARdData[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightEARearPDData[i];
                                    }
                                }

                                if (tmp.RightEAVoltData2 != null && tmp.RightEAVoltData2.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-2");
                                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-2");
                                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-2");
                                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-2");
                                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-2");
                                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-2");
                                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-2");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightEAVoltData2.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightEAVoltData2.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightEAVoltData2[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightEAPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightEAATTData2[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightEACurrentData2[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightEASeData2[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightEARdData2[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightEARearPDData2[i];
                                    }
                                }

                                if (tmp.RightEAVoltData3 != null && tmp.RightEAVoltData3.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-3");
                                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-3");
                                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-3");
                                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-3");
                                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-3");
                                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-3");
                                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-3");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightEAVoltData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightEAVoltData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightEAVoltData3[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightEAPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightEAATTData3[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightEACurrentData3[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightEASeData3[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightEARdData3[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightEARearPDData3[i];
                                    }
                                }

                                #endregion

                                #region SOA

                                if (tmp.RightSOACurrentData != null && tmp.RightSOACurrentData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-1");
                                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-1");
                                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-1");
                                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-1");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightSOACurrentData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightSOACurrentData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightSOACurrentData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightSOAPDData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSOARearPDData[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightSOAVoltData[i];

                                    }
                                }

                                if (tmp.RightSOACurrentData2 != null && tmp.RightSOACurrentData2.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-2");
                                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-2");
                                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-2");
                                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-2");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightSOACurrentData2.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightSOACurrentData2.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightSOACurrentData2[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightSOAPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSOARearPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightSOAVoltData2[i];

                                    }
                                }

                                if (tmp.RightSOACurrentData3 != null && tmp.RightSOACurrentData3.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-3");
                                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-3");
                                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-3");
                                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-3");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.RightSOACurrentData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.RightSOACurrentData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightSOACurrentData3[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightSOAPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSOARearPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightSOAVoltData3[i];

                                    }
                                }
                                #endregion

                                #region WL
                                if (tmp.RightFixtumWLData != null && tmp.RightFixtumWLData.Count > 0)
                                {
                                    for (int j = 0; j < tmp.RightFixtumWLData.Count; j++)
                                    {
                                        if (tmp.RightFixtumWLData[j] == null) continue;

                                        ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                        ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                        ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                        ColArray[3] = (dgv.Columns.Count + 4).ToString();

                                        dgv.Columns.Add(ColArray[0], OSARawDataName[0] + "-" + (j + 1));
                                        dgv.Columns.Add(ColArray[1], OSARawDataName[1] + "-" + (j + 1));

                                        dgv.Columns.Add(ColArray[2], "");

                                        while (true)
                                        {
                                            if (dgv.Rows.Count > tmp.RightFixtumWLData[j].Count) break;
                                            dgv.Rows.Add();
                                        }

                                        for (int i = 0; i < tmp.RightFixtumWLData[j].Count; i++)
                                        {
                                            dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightFixtumWLData[j][i];
                                            dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightFixtumPowerData[j][i];

                                        }
                                    }
                                }

                                #endregion

                                #region FFP

                                if (tmp.PosXData != null && tmp.PosXData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-H");
                                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-H");
                                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-H");
                                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-H");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.PosXData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.PosXData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.PosXData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.ReadValueXData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.IntegrationXData[i];

                                    }
                                }

                                if (tmp.PosYData != null && tmp.PosYData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-V");
                                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-V");
                                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-V");
                                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-V");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.PosYData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.PosYData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.PosYData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.ReadValueYData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.IntegrationYData[i];

                                    }
                                }

                                #endregion

                                #endregion

                                break;
                            }
                        case DATAStation.LeftStage:
                            {
                                temp = GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA;

                                #region 左平台

                                #region LIV

                                if (tmp.LeftLIVCurrentData != null && tmp.LeftLIVCurrentData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-1");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-1");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-1");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-1");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-1");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-1");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-1");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftLIVCurrentData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList[i];
                                    }
                                }

                                if (tmp.LeftLIVCurrentData2 != null && tmp.LeftLIVCurrentData2.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-2");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-2");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-2");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-2");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-2");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-2");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-2");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData2.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftLIVCurrentData2.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData2[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList2[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList2[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData2[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList2[i];
                                    }
                                }

                                if (tmp.LeftLIVCurrentData3 != null && tmp.LeftLIVCurrentData3.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-3");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-3");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-3");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-3");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-3");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-3");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-3");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftLIVCurrentData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData3[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList3[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList3[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData3[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList3[i];
                                    }
                                }

                                if (tmp.LeftLIVCurrentData4 != null && tmp.LeftLIVCurrentData4.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-4");
                                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-4");
                                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-4");
                                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-4");
                                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-4");
                                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-4");
                                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-4");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftLIVCurrentData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData4[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData4[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList4[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData4[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList4[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData4[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList4[i];
                                    }
                                }

                                #endregion

                                #region EA

                                if (tmp.LeftEAVoltData != null && tmp.LeftEAVoltData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-1");
                                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-1");
                                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-1");
                                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-1");
                                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-1");
                                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-1");
                                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-1");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftEAVoltData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftEAVoltData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftEAVoltData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftEAPDData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftEAATTData[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftEACurrentData[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftEASeData[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftEARdData[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftEARearPDData[i];
                                    }
                                }

                                if (tmp.LeftEAVoltData2 != null && tmp.LeftEAVoltData2.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-2");
                                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-2");
                                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-2");
                                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-2");
                                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-2");
                                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-2");
                                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-2");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftEAVoltData2.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftEAVoltData2.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftEAVoltData2[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftEAPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftEAATTData2[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftEACurrentData2[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftEASeData2[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftEARdData2[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftEARearPDData2[i];
                                    }
                                }

                                if (tmp.LeftEAVoltData3 != null && tmp.LeftEAVoltData3.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-3");
                                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-3");
                                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-3");
                                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-3");
                                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-3");
                                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-3");
                                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-3");

                                    dgv.Columns.Add(ColArray[7], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftEAVoltData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftEAVoltData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftEAVoltData3[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftEAPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftEAATTData3[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftEACurrentData3[i];
                                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftEASeData3[i];
                                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftEARdData3[i];
                                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftEARearPDData3[i];
                                    }
                                }

                                #endregion

                                #region SOA

                                if (tmp.LeftSOACurrentData != null && tmp.LeftSOACurrentData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-1");
                                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-1");
                                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-1");
                                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-1");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftSOACurrentData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftSOACurrentData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftSOACurrentData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftSOAPDData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSOARearPDData[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftSOAVoltData[i];

                                    }
                                }

                                if (tmp.LeftSOACurrentData2 != null && tmp.LeftSOACurrentData2.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-2");
                                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-2");
                                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-2");
                                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-2");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftSOACurrentData2.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftSOACurrentData2.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftSOACurrentData2[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftSOAPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSOARearPDData2[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftSOAVoltData2[i];

                                    }
                                }

                                if (tmp.LeftSOACurrentData3 != null && tmp.LeftSOACurrentData3.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-3");
                                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-3");
                                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-3");
                                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-3");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftSOACurrentData3.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftSOACurrentData3.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftSOACurrentData3[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftSOAPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSOARearPDData3[i];
                                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftSOAVoltData3[i];

                                    }
                                }
                                #endregion

                                #region WL
                                if (tmp.LeftFixtumWLData != null && tmp.LeftFixtumWLData.Count > 0)
                                {
                                    for (int j = 0; j < tmp.LeftFixtumWLData.Count; j++)
                                    {
                                        if (tmp.LeftFixtumWLData[j] == null) continue;

                                        ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                        ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                        ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                        ColArray[3] = (dgv.Columns.Count + 4).ToString();

                                        dgv.Columns.Add(ColArray[0], OSARawDataName[0] + "-" + (j + 1));
                                        dgv.Columns.Add(ColArray[1], OSARawDataName[1] + "-" + (j + 1));

                                        dgv.Columns.Add(ColArray[2], "");

                                        while (true)
                                        {
                                            if (dgv.Rows.Count > tmp.LeftFixtumWLData[j].Count) break;
                                            dgv.Rows.Add();
                                        }

                                        for (int i = 0; i < tmp.LeftFixtumWLData[j].Count; i++)
                                        {
                                            dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftFixtumWLData[j][i];
                                            dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftFixtumPowerData[j][i];

                                        }
                                    }
                                }

                                #endregion

                                #region FFP

                                if (tmp.LeftPosXData != null && tmp.LeftPosXData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-H");
                                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-H");
                                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-H");
                                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-H");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftPosXData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftPosXData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftPosXData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftReadValueXData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftIntegrationXData[i];

                                    }
                                }

                                if (tmp.LeftPosYData != null && tmp.LeftPosYData.Count > 0)
                                {
                                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-V");
                                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-V");
                                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-V");
                                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-V");

                                    dgv.Columns.Add(ColArray[4], "");

                                    while (true)
                                    {
                                        if (dgv.Rows.Count > tmp.LeftPosYData.Count) break;
                                        dgv.Rows.Add();
                                    }

                                    for (int i = 0; i < tmp.LeftPosYData.Count; i++)
                                    {
                                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftPosYData[i];
                                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftReadValueYData[i];
                                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftIntegrationYData[i];

                                    }
                                }

                                #endregion

                                #endregion

                                break;
                            }
                    }

                    using (StreamWriter sw = new StreamWriter(MainPath + (tmp.Index).ToString() + "_" + tmp.SN + "_" + FrontOrRear.ToString() + "_" + temp + "C_" + DateTime.Now.ToString("MMddHHmmss") + ".csv", false))
                    {
                        string strLine = string.Empty;
                        for (int j = 0; j < dgv.ColumnCount; j++)
                        {
                            strLine += dgv.Columns[j].HeaderText + ",";
                        }
                        sw.WriteLine(strLine);
                        //表的内容
                        for (int j = 0; j < dgv.Rows.Count; j++)
                        {
                            strLine = string.Empty;
                            int colCount = dgv.Columns.Count;
                            for (int k = 0; k < colCount; k++)
                            {
                                if (k > 0 && k < colCount)
                                    strLine += ",";
                                if (dgv.Rows[j].Cells[k].Value == null)
                                    strLine += "";
                                else
                                {
                                    string cell = dgv.Rows[j].Cells[k].Value.ToString().Trim();
                                    cell = cell.Replace("\"", "\"\"");
                                    strLine += cell;
                                }
                            }
                            sw.WriteLine(strLine);
                        }
                        sw.Close();
                    }
                }
                catch (Exception exp)
                {
                    LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }

            })).Start();
        }

        #region 插值
        public enum Trend
        {
            Up,
            Down,
            None
        }
        public static Trend GetTrend(List<double> maList)
        {
            int upCount = 0;
            int downCount = 0;
            for (int i = 1; i < maList.Count; i++)
            {
                if (maList[i] > maList[i - 1])
                {
                    upCount++;
                }
                else if (maList[i] < maList[i - 1])
                {
                    downCount++;
                }
            }
            if (upCount > downCount)
            {
                return Trend.Up;
            }
            else if (upCount < downCount)
            {
                return Trend.Down;
            }
            return Trend.None;
        }
        public static double CalculateMA(List<double> prices, int period)
        {
            double sum = 0;
            for (int i = 0; i < period; i++)
            {
                sum += prices[i];
            }
            return sum / period;
        }

        private static Trend TotalGetTrend(List<double> TagertLst)
        {
            int period = 3; // 移动平均周期

            List<double> maList = new List<double>();
            for (int i = 0; i < TagertLst.Count; i++)
            {
                if (i >= period)
                {
                    double ma = CalculateMA(TagertLst.GetRange(i - period + 1, period), period);
                    maList.Add(ma);
                }
            }
            Trend trend = GetTrend(maList);
            return trend;
        }
        public static double LinearInterpolationX(List<double> DataX, List<double> DataY, double fixX)
        {
            double RecY = 0;
            try
            {
                int fixIndex = 0;

                if (TotalGetTrend(DataX) == Trend.Down)//zxf 20241209
                {
                    for (int i = DataX.Count - 1; i > 0; i--)
                    {
                        if (DataX[i] >= fixX)
                        {
                            fixIndex = i; break;
                        }
                    }

                    if (fixIndex > 0 && fixIndex < DataX.Count - 1)
                    {
                        RecY = DataY[fixIndex + 1] + (fixX - DataX[fixIndex + 1]) * ((DataY[fixIndex] - DataY[fixIndex + 1]) / (DataX[fixIndex] - DataX[fixIndex + 1]));
                    }
                }
                else
                {
                    for (int i = 0; i < DataX.Count; i++)
                    {
                        if (DataX[i] >= fixX)
                        {
                            fixIndex = i; break;
                        }
                    }

                    if (fixIndex > 0)
                    {
                        RecY = DataY[fixIndex - 1] + (fixX - DataX[fixIndex - 1]) * ((DataY[fixIndex] - DataY[fixIndex - 1]) / (DataX[fixIndex] - DataX[fixIndex - 1]));
                    }
                }


            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.Message, ex.Message, Color.Red);
            }
            return Math.Round(RecY, 4);
        }
        #endregion

        #region LMT临时增加
        private static void RecordOSAMsg(string Msg)
        {
            try
            {
                string OSAMsgDir = SemightTestDir+"\\OSAMsg\\";
                System.IO.Directory.CreateDirectory(OSAMsgDir);
                using (System.IO.StreamWriter sw = new StreamWriter(OSAMsgDir + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + ".LOG",true))
                {
                    sw.WriteLine($"{timeGetTime()},{Msg}");
                }
            }
            catch
            { }
        }
        #endregion


        public static bool ExeSpectrumTest(DATAStation wst, WorkStation FrontOrRear, string COCOID, double Ith, List<double> Currentlst, List<double> Powerlst)
        {
            try
            {
                RecordOSAMsg("Start All SpectrumTest");
                string LDDev = wst == DATAStation.RightStage ? "Dev1" : "Dev4";
                string PdDev = wst == DATAStation.RightStage ? "Dev2" : "Dev5";
                string RearPdDev = wst == DATAStation.RightStage ? "Dev3" : "Dev6";
                string EADev = wst == DATAStation.RightStage ? "Dev7" : "Dev8";
                string SOADev = wst == DATAStation.RightStage ? "Dev9" : "Dev10";
                ISMU SmuTmp = wst == DATAStation.RightStage ? RightSMU : LeftSMU;

                if (wst == DATAStation.RightStage)
                {
                    try
                    {
                        GlobalTool.LogView.LogInfor("ExeSpectrumTest-EnableSwitchBox"  , "ExeSpectrumTest1-EnableSwitchBox"  , Color.Black);
                        GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.前光Pd通道, true);
                        GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFHPd通道, false);
                        GlobalTool.EnableSwitchBox(GlobalTool.EquipSetting.FFVPd通道, false);
                        RecordOSAMsg("EnableSwitchBox");
                    }
                    catch (Exception exp)
                    {
                        GlobalTool.LogView.LogInfor("ExeSpectrumTest1-" + exp.Message,
                   "ExeSpectrumTest1-" + exp.Message, Color.Red);
                    }
                }
                cPartInformation tmp = new cPartInformation();
                List<double[]> Wllist = new List<double[]>();
                List<double[]> Plist = new List<double[]>();
                Plist.Clear();
                Wllist.Clear();
                double BaisCurrent = 0;
                List<SpectrumParameter> TmpSpectrumParameter = wst == DATAStation.RightStage ? CurrentTestPlanParameter.RightSpectrumParameter : CurrentTestPlanParameter.LeftSpectrumParameter;
                MeasSequenceParameter TmpMeasSequence = wst == DATAStation.RightStage ? CurrentTestPlanParameter.RightStageMeasSequence : CurrentTestPlanParameter.LeftStageMeasSequence;
                List<bool> IsSpectrumEnable = new List<bool>();
                List<double> LstPeakWl = new List<double>();
                List<string> LstLpItem = new List<string>();
                List<double> NeedCalRange = new List<double>();
                for (int i = 0; i < TmpSpectrumParameter.Count; i++)
                {
                    RecordOSAMsg($"Start Spectrum  {"_" + i + 1} Test");
                    BaisCurrent = 0;
                    string SpectrumEnable = "OFF";
                    switch (i)
                    {
                        case 0:
                            {
                                SpectrumEnable = TmpMeasSequence.Spectrum1Enable;
                                break;
                            }
                        case 1:
                            {
                                SpectrumEnable = TmpMeasSequence.Spectrum2Enable;
                                break;
                            }
                        case 2:
                            {
                                SpectrumEnable = TmpMeasSequence.Spectrum3Enable;
                                break;
                            }
                        case 3:
                            {
                                SpectrumEnable = TmpMeasSequence.Spectrum4Enable;
                                break;
                            }
                        case 4:
                            {
                                SpectrumEnable = TmpMeasSequence.Spectrum5Enable;
                                break;
                            }
                    }
                    IsSpectrumEnable.Add(SpectrumEnable == "ON" ? true : false);
                    LstPeakWl.Add(0);                   
                    LstLpItem.Add("");
                    string StartTimeCT = timeGetTime().ToString();
                    if (SpectrumEnable.ToUpper() == "ON")
                    {
                        Thread.Sleep(TmpSpectrumParameter[i].DelayTime);
                        GlobalTool.LogView.LogInfor($"Before OSA PowerOn Delay: {TmpSpectrumParameter[i].DelayTime} ms",
                            $"Before OSA PowerOn Delay: {TmpSpectrumParameter[i].DelayTime} ms", Color.Black);
                        RecordOSAMsg($"Spectrum {i + 1} LD Start Config OSA ");
                        ConfigOSA(wst, TmpSpectrumParameter[i]);
                        RecordOSAMsg($"Spectrum {i + 1} LD Config OSA Complete ");
                        if (TmpSpectrumParameter[i].LDDriveSel.ToUpper() == "PO")
                        {
                            BaisCurrent= LinearInterpolationX(Powerlst, Currentlst, TmpSpectrumParameter[i].FixPower);
                            string powerStr = string.Join(",", Powerlst);
                            string currStr = string.Join(",", Currentlst);

                            LogView.LogInfor($"Power:{powerStr}", $"Power:{powerStr}",Color.Black);
                            LogView.LogInfor($"Current:{currStr}", $"Current:{currStr}", Color.Black);

                        }
                        else
                        {
                            BaisCurrent = TmpSpectrumParameter[i].IthKValue * Ith + TmpSpectrumParameter[i].IthBValue;
                        }
                        try
                        {
                            if (Currentlst.Count > 0)
                            {
                                if (BaisCurrent > Currentlst.Max())
                                {
                                    BaisCurrent = Currentlst.Max();
                                }
                                if (BaisCurrent < Currentlst.Min())
                                {
                                    BaisCurrent = Currentlst.Min();
                                }
                                string msg = string.Format("{0}光谱电流：{1}  安全区间：[{2}，{3}] ", new object[] { FrontOrRear, BaisCurrent, Currentlst.Min(), Currentlst.Max() });
                                string Enmsg = string.Format("{0} Spectral current: {1} Safe range: [{2}, {3}] ", new object[] { FrontOrRear, BaisCurrent, Currentlst.Min(), Currentlst.Max() });
                                LogView.LogInfor(msg, Enmsg,Color.Black);
                                RecordOSAMsg(Enmsg);
                            }
                        }
                        catch (Exception e)
                        {
                            LogView.LogInfor(e.Message, e.Message, Color.Red);
                        }
                       
                        #region NoUsed In LMT
                        try
                        {
                            if (TmpSpectrumParameter[i].EAEnable == "ON")
                            {
                                SmuTmp.StartVolt(EADev, "", TmpSpectrumParameter[i].EAVoltage);
                                System.Threading.Thread.Sleep(20);
                            }
                            else
                            {
                                SmuTmp.EndLd(EADev);
                            }
                            if (TmpSpectrumParameter[i].SOAEnable == "ON")
                            {
                                if (TmpSpectrumParameter[i].SOASourceType == eSourceType.Current.ToString())
                                    SmuTmp.MeasureVolt(SOADev, "", TmpSpectrumParameter[i].SOACurrent, 3, 1000);
                                else
                                    SmuTmp.StartVolt(SOADev, "", TmpSpectrumParameter[i].SOACurrent);
                            }
                            else
                            {
                                SmuTmp.EndLd(SOADev);
                            }
                        }
                        catch (Exception e)
                        {
                        }
                        #endregion
                        string EndTimeCT = timeGetTime().ToString();
                        try
                        {
                            string StrcTAnalysisStep = wst == DATAStation.RightStage ? "RightStationTestOSASetParameterTime" + (i + 1).ToString() : "LefttStationTestOSASetParameterTime" + (i + 1).ToString();
                            CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StrcTAnalysisStep);
                            FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(
                            cTAnalysisStep, StartTimeCT, EndTimeCT);
                        }
                        catch
                        { }

                        bool isBackward = GlobalTool.CurrentTestPlanParameter.Polarity == Polarity.Backward ? true : false;
                        double ldK = isBackward ? -1 : 1;//只涉及到LD的电流电压


                        RecordOSAMsg($"Spectrum {i+1} LD Start Current On ");
                        if (TmpSpectrumParameter[i].LDDriverMode.ToUpper() == "PULSE")
                        {
                            SmuTmp.StartPluseLd(LDDev, "", BaisCurrent * ldK, 3, TmpSpectrumParameter[i].PulseOnTime, TmpSpectrumParameter[i].PulseOffTime);
                        }
                        else
                        {
                            SmuTmp.StartLd(LDDev, "", BaisCurrent * ldK, 3);
                        }
                        RecordOSAMsg($"Spectrum {i + 1} LD Start Current  Complete");
                        Thread.Sleep(50);
                        RecordOSAMsg($"Spectrum {i + 1} Start Sweep");
                        StartTimeCT = timeGetTime().ToString();

                        Thread.Sleep(TmpSpectrumParameter[i].DelayTime2);
                        GlobalTool.LogView.LogInfor($"After OSA PowerOn Delay: {TmpSpectrumParameter[i].DelayTime2} ms",
                            $"After OSA PowerOn Delay: {TmpSpectrumParameter[i].DelayTime2} ms", Color.Black);

                        OSADriver[wst].SingleSweep();
                       
                        while (true)
                        {
                            if (OSADriver[wst].QueryCmdComplete())
                                break;
                        }
                        try
                        {
                            if (TmpSpectrumParameter[i].LDDriverMode.ToUpper() == "PULSE")
                            {
                                SmuTmp.EndPulseLd(LDDev);
                            }

                            SmuTmp.EndLd(SOADev);
                            SmuTmp.EndLd(LDDev);
                            System.Threading.Thread.Sleep(20);
                            SmuTmp.EndLd(EADev);
                            RecordOSAMsg($"Spectrum {i + 1} Sweep Over ");
                        }
                        catch
                        { }
                        EndTimeCT = timeGetTime().ToString();
                        try
                        {
                            string StrcTAnalysisStep = wst == DATAStation.RightStage ? "RightStationTestOSASweepTime" + (i + 1).ToString() : "LeftStationTestOSASweepTime" + (i + 1).ToString();
                            CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StrcTAnalysisStep);
                            FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(
                            cTAnalysisStep, StartTimeCT, EndTimeCT);
                        }
                        catch
                        { }
                        RecordOSAMsg($"Spectrum {i + 1} Sweep  Complete");
                        GlobalTool.LogView.LogInfor("ExeSpectrumTest  GetReslut", "ExeSpectrumTest1- GetReslut", Color.Black);
                        StartTimeCT = timeGetTime().ToString();
                        string[] result = OSADriver[wst].GetSweepResult().Split(',');
                        EndTimeCT = timeGetTime().ToString();
                        try
                        {
                            string StrcTAnalysisStep = wst == DATAStation.RightStage ? "RightStationTestOSAReadBackTime" + (i + 1).ToString() : "LeftStationTestOSAReadBackTime" + (i + 1).ToString();
                            CTAnalysisStep cTAnalysisStep = (CTAnalysisStep)Enum.Parse(typeof(CTAnalysisStep), StrcTAnalysisStep);
                            FrmMain.Instance.ucCTAnalysis1.UpdateWorkTime(
                            cTAnalysisStep, StartTimeCT, EndTimeCT);
                        }
                        catch
                        { }
                        RecordOSAMsg($"Spectrum {i + 1} Get Sweep Result ");
                        GlobalTool.LogView.LogInfor("ExeSpectrumTest-"+ result.Length, "ExeSpectrumTest1-"+ result.Length, Color.Black);

                        string LPP = wst == DATAStation.RightStage ? "LPPower" + (i + 1).ToString() : "LPPower" + (i + 1).ToString() + "_2";
                        string LP = wst == DATAStation.RightStage ? "Lp" + (i + 1).ToString() : "Lp" + (i + 1).ToString() + "_2";
                        string _SMSR = wst == DATAStation.RightStage ? "SMSR" + (i + 1).ToString() : "SMSR" + (i + 1).ToString() + "_2";
                        string Power = wst == DATAStation.RightStage ? "Power" + (i + 1).ToString() : "Power" + (i + 1).ToString() + "_2";
                        string Current = wst == DATAStation.RightStage ? "Current" + (i + 1).ToString() : "Current" + (i + 1).ToString() + "_2";
                        string SidePKWL = wst == DATAStation.RightStage ? "SidePKWL" + (i + 1).ToString() : "SidePKWL" + (i + 1).ToString() + "_2";
                        string Amp_at_SidePKWL = wst == DATAStation.RightStage ? "Amp_at_SidePKWL" + (i + 1).ToString() : "Amp_at_SidePKWL" + (i + 1).ToString() + "_2";

                        if (TmpSpectrumParameter[i].FPMode.ToUpper() == "OFF")
                        {
                            double PeakPower1 = 0;
                            double PKWL1 = 0;
                            double PKWL2 = 0;
                            double PeakPower2 = 0;
                            double SMSR = 0;
                            double spwth = 0;
                            SpectrumConfig tSpectrumConfig = GlobalTool.EquipSetting.SpectrumConfigs.Find(e => e.SpectrumStation == wst);
                            if (tSpectrumConfig == null) return false;
                            if (tSpectrumConfig.OSA_Type == OSAType.AQ6370B)
                            {
                                switch (TmpSpectrumParameter[i].SMSRMode.ToUpper())
                                {
                                    case "SMSR3":
                                        {
                                            PKWL1 = Convert.ToDouble(result[0]) * 1e9;
                                            PeakPower1 = Convert.ToDouble(result[1]);
                                            PKWL2 = Convert.ToDouble(result[2]) * 1e9;
                                            PeakPower2 = Convert.ToDouble(result[3]);
                                            SMSR = Convert.ToDouble(result[5]);
                                            break;
                                        }
                                    case "SMSR1":
                                        {
                                            PKWL1 = Convert.ToDouble(result[0]) * 1e9;
                                            PeakPower1 = Convert.ToDouble(result[1]);
                                            PKWL2 = Convert.ToDouble(result[2]) * 1e9;
                                            PeakPower2 = Convert.ToDouble(result[3]);
                                            SMSR = Convert.ToDouble(result[5]);
                                            break;
                                        }
                                }
                            }
                            else
                            {
                                PKWL1 = Convert.ToDouble(result[2]);
                                PeakPower1 = Convert.ToDouble(result[3]);

                                PKWL2 = Convert.ToDouble(result[4]);
                                PeakPower2 = Convert.ToDouble(result[5]);

                                SMSR = Convert.ToDouble(result[0]);
                            }



                            // ZXF 20250116
                            try
                            {
                                Algorithm_New.CalculationItem[Current] = BaisCurrent * ldK;
                                Algorithm_New.CalculationItem[Power] = TmpSpectrumParameter[i].LDDriveSel.ToUpper() == "PO" ? TmpSpectrumParameter[i].FixPower : 0;
                                Algorithm_New.CalculationItem[LP] = PKWL1;
                                Algorithm_New.CalculationItem[LPP] = PeakPower1;
                                Algorithm_New.CalculationItem[SidePKWL] = PKWL2;
                                Algorithm_New.CalculationItem[Amp_at_SidePKWL] = PeakPower2;
                                Algorithm_New.CalculationItem[_SMSR] = SMSR;
                                GlobalTool.UpdateReslutToView(wst, LPP, Algorithm_New.CalculationItem[LPP].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, LP, Algorithm_New.CalculationItem[LP].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, _SMSR, Algorithm_New.CalculationItem[_SMSR].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, Power, Algorithm_New.CalculationItem[Power].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, Current, Algorithm_New.CalculationItem[Current].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, SidePKWL, Algorithm_New.CalculationItem[SidePKWL].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, Amp_at_SidePKWL, Algorithm_New.CalculationItem[Amp_at_SidePKWL].ToString("0.000"));

                                LstPeakWl[LstPeakWl.Count - 1] = (PKWL1);
                                LstLpItem[LstLpItem.Count - 1] = LP;

                                if (TmpSpectrumParameter[i].NeedCalRang == "ON")
                                    NeedCalRange.Add(PKWL1);
                            }
                            catch
                            {  }
                        }
                        else
                        {
                            double FPMeanWL = 0;
                            double FPPeakWL = 0;
                            double FPSpecWidth = 0;
                            double FPPeakPower = 0;
                            double FPModeNo = 0;
                            double FPTotalPower = 0;
                            SpectrumConfig tSpectrumConfig = GlobalTool.EquipSetting.SpectrumConfigs.Find(e => e.SpectrumStation == DATAStation.LeftStage);
                            if (tSpectrumConfig == null) return false;
                            if (tSpectrumConfig.OSA_Type == OSAType.AQ6370B)
                            {
                                FPSpecWidth = Convert.ToDouble(result[0]) * 1e9;
                                FPPeakWL = Convert.ToDouble(result[1]) * 1e9;
                                FPPeakPower = Convert.ToDouble(result[2]);
                                FPMeanWL = Convert.ToDouble(result[3]) * 1e9;
                                FPTotalPower = Convert.ToDouble(result[4]);
                                FPModeNo = Convert.ToDouble(result[5]);
                            }

                            string _FPMeanWL = wst == DATAStation.RightStage ? "FPMeanWL" + (i + 1).ToString() : "FPMeanWL" + (i + 1).ToString() + "_2";
                            string _FPPeakWL = wst == DATAStation.RightStage ? "FPPeakWL" + (i + 1).ToString() : "FPPeakWL" + (i + 1).ToString() + "_2";
                            string _FPSpecWidth = wst == DATAStation.RightStage ? "FPSpecWidth" + (i + 1).ToString() : "FPSpecWidth" + (i + 1).ToString() + "_2";
                            string _FPPeakPower = wst == DATAStation.RightStage ? "FPPeakPower" + (i + 1).ToString() : "FPPeakPower" + (i + 1).ToString() + "_2";
                            string _FPModeNo = wst == DATAStation.RightStage ? "FPModeNo" + (i + 1).ToString() : "FPModeNo" + (i + 1).ToString() + "_2";
                            string _FPTotalPower = wst == DATAStation.RightStage ? "FPTotalPower" + (i + 1).ToString() : "FPTotalPower" + (i + 1).ToString() + "_2";
                            //string _SMSR = wst == DATAStation.RightStage ? "SMSR" + (i + 1).ToString() : "SMSR" + (i + 1).ToString() + "_2";

                            Algorithm_New.CalculationItem[_FPMeanWL] = FPMeanWL;
                            Algorithm_New.CalculationItem[_FPPeakWL] = FPPeakWL;
                            Algorithm_New.CalculationItem[_FPSpecWidth] = FPSpecWidth;
                            Algorithm_New.CalculationItem[_FPPeakPower] = FPPeakPower;
                            Algorithm_New.CalculationItem[_FPModeNo] = FPModeNo;
                            Algorithm_New.CalculationItem[_FPTotalPower] = FPTotalPower;
                            //Algorithm_New.CalculationItem[_SMSR] = SMSR;
                            GlobalTool.UpdateReslutToView(wst, _FPMeanWL, Algorithm_New.CalculationItem[_FPMeanWL].ToString("0.000"));
                            GlobalTool.UpdateReslutToView(wst, _FPPeakWL, Algorithm_New.CalculationItem[_FPPeakWL].ToString("0.000"));
                            GlobalTool.UpdateReslutToView(wst, _FPSpecWidth, Algorithm_New.CalculationItem[_FPSpecWidth].ToString("0.000"));
                            GlobalTool.UpdateReslutToView(wst, _FPPeakPower, Algorithm_New.CalculationItem[_FPPeakPower].ToString("0.000"));
                            GlobalTool.UpdateReslutToView(wst, _FPModeNo, Algorithm_New.CalculationItem[_FPModeNo].ToString("0.000"));
                            GlobalTool.UpdateReslutToView(wst, _FPTotalPower, Algorithm_New.CalculationItem[_FPTotalPower].ToString("0.000"));
                        }

                        double[] WLLIST = null;
                        double[] PowerLIST = null;                       
                        GetFixturmChartData(wst, COCOID, FrontOrRear, i, COCOID, ref WLLIST, ref PowerLIST);
                        Wllist.Add(WLLIST);
                        Plist.Add(PowerLIST);
                        CalOSAItem(Wllist[i], Plist[i], i, wst);


                        if (!TmpSpectrumParameter[i].IsForRaman)
                        {
                            //LMT重新计算smsr_by yxg 20251210
                            double wL_PeakMode = -9999;
                            float peak_dBm = -9999;
                            double wL_Sidemode = -9999;
                            float sidemode_dBm = -9999;
                            double sidemode = -9999;
                            CalSMSR_LMT(WLLIST, PowerLIST, ref wL_PeakMode, ref peak_dBm, ref wL_Sidemode, ref sidemode_dBm, ref sidemode);
                            try
                            {
                                Algorithm_New.CalculationItem[LP] = wL_PeakMode;
                                Algorithm_New.CalculationItem[LPP] = peak_dBm;
                                Algorithm_New.CalculationItem[SidePKWL] = wL_Sidemode;
                                Algorithm_New.CalculationItem[Amp_at_SidePKWL] = sidemode_dBm;
                                Algorithm_New.CalculationItem[_SMSR] = sidemode;
                                GlobalTool.UpdateReslutToView(wst, LPP, Algorithm_New.CalculationItem[LPP].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, LP, Algorithm_New.CalculationItem[LP].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, _SMSR, Algorithm_New.CalculationItem[_SMSR].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, Power, Algorithm_New.CalculationItem[Power].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, Current, Algorithm_New.CalculationItem[Current].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, SidePKWL, Algorithm_New.CalculationItem[SidePKWL].ToString("0.000"));
                                GlobalTool.UpdateReslutToView(wst, Amp_at_SidePKWL, Algorithm_New.CalculationItem[Amp_at_SidePKWL].ToString("0.000"));

                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        else
                        {
                            string RamanCenterWL = wst == DATAStation.RightStage ? "RamanCenterWL" + (i + 1).ToString() : "RamanCenterWL" + (i + 1).ToString() + "_2";
                            string RamanSpectrumWidth = wst == DATAStation.RightStage ? "RamanSpectrumWidth" + (i + 1).ToString() : "RamanSpectrumWidth" + (i + 1).ToString() + "_2";

                            double CENTER_WL = CalCenterWL_Raman(WLLIST, PowerLIST);
                            double SpectrumWidth = CalculateSpectrumWidth_Raman(WLLIST.ToList(), PowerLIST.ToList());
                            Algorithm_New.CalculationItem[RamanCenterWL] = CENTER_WL;
                            Algorithm_New.CalculationItem[RamanSpectrumWidth] = SpectrumWidth;
                            GlobalTool.UpdateReslutToView(wst, RamanCenterWL, Algorithm_New.CalculationItem[RamanCenterWL].ToString("0.000"));
                            GlobalTool.UpdateReslutToView(wst, RamanSpectrumWidth, Algorithm_New.CalculationItem[RamanSpectrumWidth].ToString("0.000"));

                        }

                        try
                        {
                            if (GlobalTool.IsAutoRun == false)
                            {
                                if (wst == DATAStation.RightStage)
                                {
                                    switch (i)
                                    {
                                        case 0:
                                            {
                                                ((FrmOSA_Right1)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA1)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });
                                                break;
                                            }
                                        case 1:
                                            {
                                                ((FrmOSA_Right2)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA2)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });
                                                break;
                                            }
                                        case 2:
                                            {
                                                ((FrmOSA_Right3)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA3)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });
                                                break;
                                            }
                                        case 3:
                                            {
                                                ((FrmOSA_Right4)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA4)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });
                                                break;
                                            }
                                        case 4:
                                            {
                                                ((FrmOSA_Right5)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.R_OSA5)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });
                                                break;
                                            }
                                    }
                                }
                                else
                                {
                                    switch (i)
                                    {
                                        case 0:
                                            {
                                                ((FrmOSA_Left1)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA1)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });

                                                break;
                                            }
                                        case 1:
                                            {
                                                ((FrmOSA_Left2)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA2)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });

                                                break;
                                            }
                                        case 2:
                                            {
                                                ((FrmOSA_Left3)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA3)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });

                                                break;
                                            }
                                        case 3:
                                            {
                                                ((FrmOSA_Left4)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA4)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });

                                                break;
                                            }
                                        case 4:
                                            {
                                                ((FrmOSA_Left5)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.L_OSA5)).OSAChart.UpdateMultiLinesChart(null, COCOID, new List<double[]>() { WLLIST }, new List<double[]>() { PowerLIST });

                                                break;
                                            }
                                    }
                                }
                            }
                        }
                        catch { }

                        //by yxg 20251111断电前移，扫描结束后立即下电
                        //try
                        //{
                        //    if (TmpSpectrumParameter[i].LDDriverMode.ToUpper() == "PULSE")
                        //    {
                        //        if (GlobalTool.EquipSetting.SMUType == eSMUType.SMU2013C_3026P)
                        //        {
                        //            GlobalTool.SendMatSwitchCommand(wst, eMatrixTestType.Normal, GlobalTool.CurrentTestPlanParameter);
                        //        }

                        //        SmuTmp.EndPulseLd(LDDev);
                        //    }

                        //    SmuTmp.EndLd(SOADev);
                        //    SmuTmp.EndLd(LDDev);
                        //    System.Threading.Thread.Sleep(20);
                        //    SmuTmp.EndLd(EADev);
                        //    RecordOSAMsg($"Spectrum {i + 1} Sweep Over ");
                        //}
                        //catch
                        //{ }
                    }
                    else
                    {
                        List<double> wltemp = new List<double>();
                        List<double> ptemp = new List<double>();
                        Wllist.Add(wltemp.ToArray());
                        Plist.Add(ptemp.ToArray());
                    }
                }

                try
                {
                    string _ModeHop1 = wst == DATAStation.RightStage ? "ModeHop1" : "ModeHop1" + "_2";
                    string _ModeHop2 = wst == DATAStation.RightStage ? "ModeHop2" : "ModeHop2" + "_2";
                    string _ModeHop3 = wst == DATAStation.RightStage ? "ModeHop3" : "ModeHop3" + "_2";

                    double lp1 = LstPeakWl[0];
                    double lp2 = LstPeakWl[1];
                    double lp3 = LstPeakWl[2];

                    lp1 = GetCompensationValue(LstLpItem[0], lp1, FrontOrRear);
                    lp2 = GetCompensationValue(LstLpItem[1], lp2, FrontOrRear);
                    lp3 = GetCompensationValue(LstLpItem[2], lp3, FrontOrRear);

                    Algorithm_New.CalculationItem[_ModeHop1] = lp2 - lp1;
                    Algorithm_New.CalculationItem[_ModeHop2] = lp3 - lp2;
                    Algorithm_New.CalculationItem[_ModeHop3] = lp3 - lp1;

                    GlobalTool.UpdateReslutToView(wst, _ModeHop1, Algorithm_New.CalculationItem[_ModeHop1].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(wst, _ModeHop2, Algorithm_New.CalculationItem[_ModeHop2].ToString("0.000"));
                    GlobalTool.UpdateReslutToView(wst, _ModeHop3, Algorithm_New.CalculationItem[_ModeHop3].ToString("0.000"));




                    string WL_Range = wst == DATAStation.RightStage ? "WL_Range" : "WL_Range" + "_2";
                    Algorithm_New.CalculationItem[WL_Range] = NeedCalRange.Max() - NeedCalRange.Min();
                    GlobalTool.UpdateReslutToView(wst, WL_Range, Algorithm_New.CalculationItem[WL_Range].ToString("0.000"));

                }
                catch
                { }

                #region 左平台数据
                if (WorkFlow.LeftATestInfor.Count > 0 && FrontOrRear == WorkStation.LeftStageA)
                {
                    var Info = WorkFlow.LeftATestInfor.Peek();
                    if (CurrentTestPlanParameter.IsAutoMidfiyPdSeed)
                    {
                        double FrontPd = 0;
                        double RearPd = 0;
                        FindNearNumber(wst, Algorithm_New.CalculationItem[wst == DATAStation.RightStage ? "Lp1" : "Lp1_2"], ref FrontPd, ref RearPd);

                        Info.LeftLIVPDData = Info.LeftLIVPDData.ToArray().Select(x => (x * FrontPd / WorkFlow.LeftPdSeed[0])).ToList();
                        Info.LeftSeList = Info.LeftSeList.ToArray().Select(x => (x * FrontPd / WorkFlow.LeftPdSeed[0])).ToList();
                        Info.LeftLIVRearPDData = Info.LeftLIVRearPDData.ToArray().Select(x => (x * RearPd / WorkFlow.LeftPdSeed[1])).ToList();
                        Info.LeftRearSeList = Info.LeftRearSeList.ToArray().Select(x => (x * RearPd / WorkFlow.LeftPdSeed[1])).ToList();

                        GlobalTool.LeftAlgorithm.WorkType = DATAStation.LeftStage;
                        GlobalTool.LeftAlgorithm.WstStation = WorkStation.LeftStageA;
                        GlobalTool.LeftAlgorithm.RearPowerData = Info.LeftLIVRearPDData;
                        GlobalTool.LeftAlgorithm.PowerData = Info.LeftLIVPDData;
                        GlobalTool.LeftAlgorithm.VoltageData = Info.LeftLIVVoltData;
                        GlobalTool.LeftAlgorithm.CurrentData = Info.LeftLIVCurrentData;
                        GlobalTool.LeftAlgorithm.SeList = Info.LeftSeList;
                        GlobalTool.LeftAlgorithm.BackSeList = Info.LeftRearSeList;
                        GlobalTool.LeftAlgorithm.RdList = Info.LeftRdList;
                        GlobalTool.LeftAlgorithm.BackRdList = Info.LeftRdList;

                        Ith = GlobalTool.LeftAlgorithm.LIVTestCalIth(1);

                        GlobalTool.LeftAlgorithm.LIVTestCalIth2(1);
                        GlobalTool.LeftAlgorithm.LIVTestCal(1);

                        new Task(new Action(() =>
                        {
                            if (ProductIni.IsSaveAutoPdSeedILRawData == false) return;

                            string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "RawData\\AutoPdSeedILRawData\\";
                            if (!Directory.Exists(MainPath))
                                Directory.CreateDirectory(MainPath);
                            string IndexCOC = Info.Index + "_" + COCOID + FrontOrRear + "_";

                            string saverawdatafilepath = MainPath + IndexCOC + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";
                            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                            {
                                sw.Write("IL,,,,,,BackIL\r\n");
                                sw.Write("If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm),,If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm)\r\n");
                            }
                            try
                            {
                                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                                {
                                    for (int i = 0; i < GlobalTool.LeftAlgorithm.CurrentData.Count; i++)
                                    {
                                        sw.Write(GlobalTool.LeftAlgorithm.CurrentData[i] + "," + GlobalTool.LeftAlgorithm.PowerData[i] + "," + GlobalTool.LeftAlgorithm.VoltageData[i] + "," + GlobalTool.LeftAlgorithm.SeList[i] + "," + GlobalTool.LeftAlgorithm.RdList[i] + ", , " + GlobalTool.LeftAlgorithm.CurrentData[i] + "," + GlobalTool.LeftAlgorithm.RearPowerData[i] + "," + GlobalTool.LeftAlgorithm.VoltageData[i] + "," + GlobalTool.LeftAlgorithm.BackSeList[i] + "," + GlobalTool.LeftAlgorithm.BackRdList[i] + "\r\n");
                                    }
                                }
                            }
                            catch
                            { }

                        })).Start();
                    }
                    Info.LeftFixtumPowerData.Clear();
                    Info.LeftFixtumWLData.Clear();
                    for (int i = 0; i < Wllist.Count; i++)
                    {
                        Info.LeftFixtumPowerData.Add(Plist[i].ToList());
                        Info.LeftFixtumWLData.Add(Wllist[i].ToList());
                    }
                    tmp = Info;
                }

                if (WorkFlow.LeftBTestInfor.Count > 0 && FrontOrRear == WorkStation.LeftStageB)
                {
                    var Info = WorkFlow.LeftBTestInfor.Peek();
                    if (CurrentTestPlanParameter.IsAutoMidfiyPdSeed)
                    {
                        double FrontPd = 0;
                        double RearPd = 0;
                        FindNearNumber(wst, Algorithm_New.CalculationItem[wst == DATAStation.RightStage ? "Lp1" : "Lp1_2"], ref FrontPd, ref RearPd);
                        Info.LeftLIVPDData = Info.LeftLIVPDData.ToArray().Select(x => (x * FrontPd / WorkFlow.LeftPdSeed[0])).ToList();
                        Info.LeftSeList = Info.LeftSeList.ToArray().Select(x => (x * FrontPd / WorkFlow.LeftPdSeed[0])).ToList();
                        Info.LeftLIVRearPDData = Info.LeftLIVRearPDData.ToArray().Select(x => (x * RearPd / WorkFlow.LeftPdSeed[1])).ToList();
                        Info.LeftRearSeList = Info.LeftRearSeList.ToArray().Select(x => (x * RearPd / WorkFlow.LeftPdSeed[1])).ToList();

                        GlobalTool.LeftAlgorithm.WorkType = DATAStation.LeftStage;
                        GlobalTool.LeftAlgorithm.WstStation = WorkStation.LeftStageB;
                        GlobalTool.LeftAlgorithm.RearPowerData = Info.LeftLIVRearPDData;
                        GlobalTool.LeftAlgorithm.PowerData = Info.LeftLIVPDData;
                        GlobalTool.LeftAlgorithm.VoltageData = Info.LeftLIVVoltData;
                        GlobalTool.LeftAlgorithm.CurrentData = Info.LeftLIVCurrentData;
                        GlobalTool.LeftAlgorithm.SeList = Info.LeftSeList;
                        GlobalTool.LeftAlgorithm.BackSeList = Info.LeftRearSeList;
                        GlobalTool.LeftAlgorithm.RdList = Info.LeftRdList;
                        GlobalTool.LeftAlgorithm.BackRdList = Info.LeftRdList;

                        Ith = GlobalTool.LeftAlgorithm.LIVTestCalIth(1);

                        GlobalTool.LeftAlgorithm.LIVTestCalIth2(1);
                        GlobalTool.LeftAlgorithm.LIVTestCal(1);


                        string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "RawData\\AutoPdSeedILRawData\\";
                        if (!Directory.Exists(MainPath))
                            Directory.CreateDirectory(MainPath);
                        string IndexCOC = Info.Index + "_" + COCOID + FrontOrRear + "_";

                        new Task(new Action(() =>
                        {
                            if (ProductIni.IsSaveAutoPdSeedILRawData == false) return;
                            string saverawdatafilepath = MainPath + IndexCOC + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";
                            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                            {
                                sw.Write("IL,,,,,,BackIL\r\n");
                                sw.Write("If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm),,If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm)\r\n");
                            }
                            try
                            {
                                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                                {
                                    for (int i = 0; i < GlobalTool.LeftAlgorithm.CurrentData.Count; i++)
                                    {
                                        sw.Write(GlobalTool.LeftAlgorithm.CurrentData[i] + "," + GlobalTool.LeftAlgorithm.PowerData[i] + "," + GlobalTool.LeftAlgorithm.VoltageData[i] + "," + GlobalTool.LeftAlgorithm.SeList[i] + "," + GlobalTool.LeftAlgorithm.RdList[i] + ", , " + GlobalTool.LeftAlgorithm.CurrentData[i] + "," + GlobalTool.LeftAlgorithm.RearPowerData[i] + "," + GlobalTool.LeftAlgorithm.VoltageData[i] + "," + GlobalTool.LeftAlgorithm.BackSeList[i] + "," + GlobalTool.LeftAlgorithm.BackRdList[i] + "\r\n");
                                    }
                                }
                            }
                            catch
                            { }
                        })).Start();
                    }
                    Info.LeftFixtumPowerData.Clear();
                    Info.LeftFixtumWLData.Clear();
                    for (int i = 0; i < Wllist.Count; i++)
                    {
                        Info.LeftFixtumPowerData.Add(Plist[i].ToList());
                        Info.LeftFixtumWLData.Add(Wllist[i].ToList());
                    }
                    tmp = Info;
                }


                #endregion

                #region 右平台数据
                if (WorkFlow.RightATestInfor.Count > 0 && FrontOrRear == WorkStation.RightStageA)
                {
                    var Info = WorkFlow.RightATestInfor.Peek();

                    if (CurrentTestPlanParameter.IsAutoMidfiyPdSeed)
                    {
                        double FrontPd = 0;
                        double RearPd = 0;
                        FindNearNumber(wst, Algorithm_New.CalculationItem[wst == DATAStation.RightStage ? "Lp1" : "Lp1_2"], ref FrontPd, ref RearPd);
                        Info.RightLIVPDData = Info.RightLIVPDData.ToArray().Select(x => (x * FrontPd / WorkFlow.RightPdSeed[0])).ToList();
                        Info.RightSeList = Info.RightSeList.ToArray().Select(x => (x * FrontPd / WorkFlow.RightPdSeed[0])).ToList();
                        Info.RightLIVRearPDData = Info.RightLIVRearPDData.ToArray().Select(x => (x * RearPd / WorkFlow.RightPdSeed[1])).ToList();
                        Info.RightRearSeList = Info.RightRearSeList.ToArray().Select(x => (x * RearPd / WorkFlow.RightPdSeed[1])).ToList();
                        GlobalTool.RightAlgorithm.WorkType = DATAStation.RightStage;
                        GlobalTool.RightAlgorithm.WstStation = WorkStation.RightStageA;
                        GlobalTool.RightAlgorithm.RearPowerData = Info.RightLIVRearPDData;
                        GlobalTool.RightAlgorithm.PowerData = Info.RightLIVPDData;
                        GlobalTool.RightAlgorithm.VoltageData = Info.RightLIVVoltData;
                        GlobalTool.RightAlgorithm.CurrentData = Info.RightLIVCurrentData;
                        GlobalTool.RightAlgorithm.SeList = Info.RightSeList;
                        GlobalTool.RightAlgorithm.BackSeList = Info.RightRearSeList;
                        GlobalTool.RightAlgorithm.RdList = Info.RightRdList;
                        GlobalTool.RightAlgorithm.BackRdList = Info.RightRdList;

                        Ith = GlobalTool.RightAlgorithm.LIVTestCalIth(1);
                        GlobalTool.RightAlgorithm.LIVTestCalIth2(1);

                        GlobalTool.RightAlgorithm.LIVTestCal(1);

                        new Task(new Action(() =>
                        {
                            if (ProductIni.IsSaveAutoPdSeedILRawData == false) return;

                            string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "RawData\\AutoPdSeedILRawData\\";
                            if (!Directory.Exists(MainPath))
                                Directory.CreateDirectory(MainPath);
                            string IndexCOC = WorkFlow.RightATestInfor.Peek().Index + "_" + COCOID + FrontOrRear + "_";
                            string saverawdatafilepath = MainPath + IndexCOC + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";
                            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                            {
                                sw.Write("IL,,,,,,BackIL\r\n");
                                sw.Write("If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm),,If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm)\r\n");
                            }
                            try
                            {
                                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                                {
                                    for (int i = 0; i < GlobalTool.RightAlgorithm.CurrentData.Count; i++)
                                    {
                                        sw.Write(GlobalTool.RightAlgorithm.CurrentData[i] + "," + GlobalTool.RightAlgorithm.PowerData[i] + "," + GlobalTool.RightAlgorithm.VoltageData[i] + "," + GlobalTool.RightAlgorithm.SeList[i] + "," + GlobalTool.RightAlgorithm.RdList[i] + ", , " + GlobalTool.RightAlgorithm.CurrentData[i] + "," + GlobalTool.RightAlgorithm.RearPowerData[i] + "," + GlobalTool.RightAlgorithm.VoltageData[i] + "," + GlobalTool.RightAlgorithm.BackSeList[i] + "," + GlobalTool.RightAlgorithm.BackRdList[i] + "\r\n");
                                    }
                                }
                            }
                            catch
                            { }

                        })).Start();
                    }
                    Info.RightFixtumPowerData.Clear();
                    Info.RightFixtumWLData.Clear();
                    for (int i = 0; i < Wllist.Count; i++)
                    {
                        Info.RightFixtumPowerData.Add(Plist[i].ToList());
                        Info.RightFixtumWLData.Add(Wllist[i].ToList());
                    }

                    tmp = Info;
                }

                if (WorkFlow.RightBTestInfor.Count > 0 && FrontOrRear == WorkStation.RightStageB)
                {
                    var Info = WorkFlow.RightBTestInfor.Peek();
                    if (CurrentTestPlanParameter.IsAutoMidfiyPdSeed)
                    {
                        double FrontPd = 0;
                        double RearPd = 0;
                        FindNearNumber(wst, Algorithm_New.CalculationItem[wst == DATAStation.RightStage ? "Lp1" : "Lp1_2"], ref FrontPd, ref RearPd);
                        Info.RightLIVPDData = Info.RightLIVPDData.ToArray().Select(x => (x * FrontPd / WorkFlow.RightPdSeed[0])).ToList();
                        Info.RightSeList = Info.RightSeList.ToArray().Select(x => (x * FrontPd / WorkFlow.RightPdSeed[0])).ToList();
                        Info.RightLIVRearPDData = Info.RightLIVRearPDData.ToArray().Select(x => (x * RearPd / WorkFlow.RightPdSeed[1])).ToList();
                        Info.RightRearSeList = Info.RightRearSeList.ToArray().Select(x => (x * RearPd / WorkFlow.RightPdSeed[1])).ToList();
                        GlobalTool.RightAlgorithm.WorkType = DATAStation.RightStage;
                        GlobalTool.RightAlgorithm.WstStation = WorkStation.RightStageB;
                        GlobalTool.RightAlgorithm.RearPowerData = Info.RightLIVRearPDData;
                        GlobalTool.RightAlgorithm.PowerData = Info.RightLIVPDData;
                        GlobalTool.RightAlgorithm.VoltageData = Info.RightLIVVoltData;
                        GlobalTool.RightAlgorithm.CurrentData = Info.RightLIVCurrentData;
                        GlobalTool.RightAlgorithm.SeList = Info.RightSeList;
                        GlobalTool.RightAlgorithm.BackSeList = Info.RightRearSeList;
                        GlobalTool.RightAlgorithm.RdList = Info.RightRdList;
                        GlobalTool.RightAlgorithm.BackRdList = Info.RightRdList;
                        Ith = GlobalTool.RightAlgorithm.LIVTestCalIth(1);
                        GlobalTool.RightAlgorithm.LIVTestCalIth2(1);

                        GlobalTool.RightAlgorithm.LIVTestCal(1);

                        new Task(new Action(() =>
                        {
                            if (ProductIni.IsSaveAutoPdSeedILRawData == false) return;

                            string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "RawData\\AutoPdSeedILRawData\\";
                            if (!Directory.Exists(MainPath))
                                Directory.CreateDirectory(MainPath);
                            string IndexCOC = WorkFlow.RightBTestInfor.Peek().Index + "_" + COCOID + FrontOrRear + "_";

                            string saverawdatafilepath = MainPath + IndexCOC + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + ".csv";
                            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                            {
                                sw.Write("IL,,,,,,BackIL\r\n");
                                sw.Write("If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm),,If(mA),Po(mW),Voltage(V),Se(W/A),Rd(ohm)\r\n");
                            }
                            try
                            {
                                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saverawdatafilepath, true))
                                {
                                    for (int i = 0; i < GlobalTool.RightAlgorithm.CurrentData.Count; i++)
                                    {
                                        sw.Write(GlobalTool.RightAlgorithm.CurrentData[i] + "," + GlobalTool.RightAlgorithm.PowerData[i] + "," + GlobalTool.RightAlgorithm.VoltageData[i] + "," + GlobalTool.RightAlgorithm.SeList[i] + "," + GlobalTool.RightAlgorithm.RdList[i] + ", , " + GlobalTool.RightAlgorithm.CurrentData[i] + "," + GlobalTool.RightAlgorithm.RearPowerData[i] + "," + GlobalTool.RightAlgorithm.VoltageData[i] + "," + GlobalTool.RightAlgorithm.BackSeList[i] + "," + GlobalTool.RightAlgorithm.BackRdList[i] + "\r\n");
                                    }
                                }
                            }
                            catch
                            { }

                        })).Start();
                    }
                    Info.RightFixtumPowerData.Clear();
                    Info.RightFixtumWLData.Clear();
                    for (int i = 0; i < Wllist.Count; i++)
                    {
                        Info.RightFixtumPowerData.Add(Plist[i].ToList());
                        Info.RightFixtumWLData.Add(Wllist[i].ToList());
                    }

                    tmp = Info;
                }


                #endregion

                new Task(new Action(() =>
                {
                    if (ProductIni.IsSaveWLRawData == false) return;
                    string MainPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "RawData\\WLRawData\\";
                    System.IO.Directory.CreateDirectory(MainPath);
                    string fileName = MainPath + COCOID + "_" + tmp.Index + "_" + FrontOrRear.ToString() + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss")+".csv";

                    WriteXYColumnsToCsv(fileName, Wllist, Plist);

                    //string ImagePath = fileName + ".png";
                    //Workbook wk = new Workbook(wst == DATAStation.LeftStage ? "C:\\LIV\\Config\\模板_左_Single.xlsx" : "C:\\LIV\\Config\\模板_右_Single.xlsx");
                    //Cells cells = wk.Worksheets[0].Cells;
                    //for (int i = 0; i < Wllist.Count; i++)
                    //{
                    //    for (int j = 0; j < Wllist[i].Length; j++)
                    //    {
                    //        int cellCol = 0;
                    //        switch (i)
                    //        {
                    //            case 0:
                    //                {
                    //                    cellCol = 2;
                    //                    break;
                    //                }
                    //            case 1:
                    //                {
                    //                    cellCol = 4;
                    //                    break;
                    //                }
                    //            case 2:
                    //                {
                    //                    cellCol = 6;
                    //                    break;
                    //                }
                    //            case 3:
                    //                {
                    //                    cellCol = 8;
                    //                    break;
                    //                }
                    //            case 4:
                    //                {
                    //                    cellCol = 10;
                    //                    break;
                    //                }
                    //        }
                    //        cells[2 + j, cellCol].PutValue(Wllist[i][j]);
                    //        cells[j + 2, cellCol + 1].PutValue(Plist[i][j]);
                    //    }
                    //}
                    //wk.Worksheets[0].AutoFitColumns(); //自适应宽
                    //wk.Save(fileName + ".xlsx"); //保存
                })).Start();

                SaveRawData(wst, FrontOrRear, COCOID, tmp);

            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor("光性能测试异常！请联系工程师排查-" + exp.Message,
                    "Abnormal optical performance test! Please contact the engineer to investigate-" + exp.Message, Color.Red);
                WorkFlow.ActionTriggerPause("光性能测试异常！请联系工程师排查！", "OSA Test error");
            }

            RecordOSAMsg("All SpectrumTest Over");
            return true;
        }


        public static void WriteXYColumnsToCsv(string csvPath, List<double[]> Xs, List<double[]> Ys)
        {
            if (Xs == null || Ys == null)
            {
               GlobalTool.LogView.LogInfor("Xs or Ys is null", "Xs or Ys is null", Color.Red);
                return;
            }

            if (Xs.Count != Ys.Count)
            {
                GlobalTool.LogView.LogInfor("Xs 与 Ys 数量必须一致", "The number of Xs and Ys must be consistent", Color.Red);
                return;
            }


            int pairCount = Xs.Count;

            // 计算最大行
            int maxRows = 0;
            for (int i = 0; i < pairCount; i++)
            {
                maxRows = Math.Max(maxRows, Math.Max(Xs[i].Length, Ys[i].Length));
            }

            using (StreamWriter writer = new StreamWriter(csvPath, true))
            {
                // ---- 写列标题 ----
                var header = new string[pairCount * 2];
                for (int i = 0; i < pairCount; i++)
                {
                    header[i * 2] = $"WAVE[nm]{i}";
                    header[i * 2 + 1] = $"λ Po{i}";
                }
                writer.WriteLine(string.Join(",", header));
                // ---- 写每一行 ----
                for (int row = 0; row < maxRows; row++)
                {
                    var rowValues = new string[pairCount * 2];

                    for (int i = 0; i < pairCount; i++)
                    {
                        rowValues[i * 2] = (row < Xs[i].Length) ? Xs[i][row].ToString() : "";
                        rowValues[i * 2 + 1] = (row < Ys[i].Length) ? Ys[i][row].ToString() : "";
                    }

                    writer.WriteLine(string.Join(",", rowValues));
                }
            }
            ;
            
        }

        #endregion

        #region UpdateReslut

        public static string GetUserTestNameKey(string TestItem)
        {
            try
            {
                List<string> keyList = GlobalTool.CalculationItemUserDefName.Where(q => q.Value == TestItem)
                               .Select(q => q.Key).ToList<string>(); //get all keys
                keyList = (from q in GlobalTool.CalculationItemUserDefName
                           where q.Value == TestItem
                           select q.Key).ToList<string>(); //get all keys

                if (keyList.Count <= 0) return "";
                var firstKey = GlobalTool.CalculationItemUserDefName.FirstOrDefault(q => q.Value == TestItem).Key; //get first key
                return firstKey.ToString();
            }
            catch (Exception ex)
            { }
            return "";
        }
        public static string UpdateReslutToView(DATAStation Wst, string ItemName, string ItemValue)
        {
            bool IsOk = true;
            string Rankstr = "A";
            string SNSTRING = "Tmp";
            try
            {
                //重新计算汇总数据
                if (IsRecalulateTotalSum)
                {
                    try
                    {
                        if (CalculationItemCondition.ContainsKey(ItemName))
                        {
                            double testvalue = Convert.ToDouble(ItemValue);
                            if (double.IsNaN(testvalue) || double.IsInfinity(testvalue))
                                testvalue = -9999;
                            ReCalculationItem[ItemName] = testvalue;
                        }
                    }
                    catch (Exception e)
                    {
                    }
                    return ItemValue;
                }

                if (EquipSetting.IsRDTestMode)
                {
                    try
                    {
                        var tmpspec = GlobalTool.LstProductSpec.Find(e => e.TestItemName == ItemName);
                        if (tmpspec != null)
                        {
                            string ItemValue1 = ItemValue;
                            if (!(Convert.ToDouble(ItemValue1) >= tmpspec.LowerSpec &&
                                  Convert.ToDouble(ItemValue1) <= tmpspec.UpperSpec))
                            {
                                Rankstr = "NG";
                            }
                        }
                    }
                    catch
                    {
                    }

                    switch (Wst)
                    {
                        case DATAStation.RightStage:
                            {
                                if (GlobalTool.RightUITestInfor.ContainsKey(ItemName))
                                {
                                    GlobalTool.RightUITestInfor[ItemName].Clear();
                                    GlobalTool.RightUITestInfor[ItemName].Add(ItemValue);
                                    GlobalTool.RightUITestInfor[ItemName].Add(Rankstr);
                                }

                                break;
                            }

                        case DATAStation.LeftStage:
                            {
                                if (GlobalTool.LeftUITestInfor.ContainsKey(ItemName))
                                {
                                    GlobalTool.LeftUITestInfor[ItemName].Clear();
                                    GlobalTool.LeftUITestInfor[ItemName].Add(ItemValue);
                                    GlobalTool.LeftUITestInfor[ItemName].Add(Rankstr);
                                }
                                break;
                            }

                    }

                    ReslutView[Wst].Invoke(new Action(() =>
                    {
                        for (int i = 0; i < ReslutView[Wst].RowCount; i++)
                        {
                            if (ReslutView[Wst].Rows[i].Cells[0].Value.ToString() == ItemName)
                            {
                                ReslutView[Wst].Rows[i].Cells[1].Value = ItemValue;
                                ReslutView[Wst].Rows[i].Cells[2].Value = Rankstr;
                                if (Rankstr == "NG")
                                {
                                    ReslutView[Wst].Rows[i].Cells[1].Style.ForeColor = Color.Red;
                                    ReslutView[Wst].Rows[i].Cells[2].Style.ForeColor = Color.Red;
                                }
                                else
                                {
                                    ReslutView[Wst].Rows[i].Cells[1].Style.ForeColor = Color.Black;
                                    ReslutView[Wst].Rows[i].Cells[2].Style.ForeColor = Color.Black;
                                }
                            }
                        }
                    }));
                    return ItemValue;
                }



                if (CalculationItemCondition.ContainsKey(ItemName))
                {
                    switch (Wst)
                    {
                        case DATAStation.RightStage:
                            {
                                RightCalculationItemRank[ItemName] = "A";
                                double testvalue = Convert.ToDouble(ItemValue);

                                TestItemCorrelation TmpCorre = CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                                if (TmpCorre != null)
                                {
                                    double B = 0;
                                    double K = 1;
                                    B = TmpCorre.ACorrelationB;
                                    K = TmpCorre.ACorrelationK;
                                    double K1 = 1;
                                    double B1 = 0;
                                    try
                                    {
                                        GlobleCorrelation Tmp1 = GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                                        if (Tmp1 != null)
                                        {
                                            B1 = Tmp1.CorrelationB;
                                            K1 = Tmp1.CorrelationK;
                                        }
                                    }
                                    catch
                                    { }

                                    if (testvalue != -9999)//by yxg 20250830
                                    {
                                        testvalue = (K1 * testvalue + B1) * K + B;
                                    }
                                    //testvalue = (K1 * testvalue + B1) * K + B;
                                }
                                ItemValue = testvalue.ToString();
                                Rankstr = RightCalculationItemRank[ItemName];
                                try
                                {
                                    var TMPRANGE = GlobalTool.TestItemMaxMinRange[GlobalTool.CalculationItemUserDefName[ItemName]];
                                    double MinValue = Convert.ToDouble(TMPRANGE.Split('~')[0]);
                                    double MaxValue = Convert.ToDouble(TMPRANGE.Split('~')[1]);
                                    if (testvalue > MinValue && testvalue < MaxValue)
                                    {
                                        Rankstr = "A";
                                    }
                                    else
                                    {
                                        if (WorkFlow.RightATestInfor.Count > 1)
                                            WorkFlow.RightATestInfor.Peek().NgInfo += ItemName + ";";
                                        Rankstr = "NG";
                                    }

                                }
                                catch (Exception EXP)
                                { }
                                break;
                            }
                        case DATAStation.LeftStage:
                            {
                                LeftCalculationItemRank[ItemName] = "A";

                                double testvalue = Convert.ToDouble(ItemValue);

                                TestItemCorrelation TmpCorre = CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);

                                if (TmpCorre != null)
                                {
                                    double B = 0;
                                    double K = 1;
                                    B = TmpCorre.ACorrelationB;
                                    K = TmpCorre.ACorrelationK;
                                    double K1 = 1;
                                    double B1 = 0;
                                    try
                                    {
                                        GlobleCorrelation Tmp1 = GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                                        if (Tmp1 != null)
                                        {
                                            B1 = Tmp1.CorrelationB;
                                            K1 = Tmp1.CorrelationK;
                                        }
                                    }
                                    catch
                                    { }

                                    if (testvalue != -9999)//by yxg 20250830
                                    {
                                        testvalue = (K1 * testvalue + B1) * K + B;
                                    }
                                    //testvalue = (K1 * testvalue + B1) * K + B;
                                }
                                ItemValue = testvalue.ToString();

                                Rankstr = LeftCalculationItemRank[ItemName];

                                break;
                            }
                    }


                }

                switch (Wst)
                {
                    case DATAStation.RightStage:
                        {
                            try
                            {
                                if (GlobalTool.CalculationItemUserDefName.ContainsKey(ItemName) == false)
                                {
                                    if (Enum.GetNames(typeof(TestItemName)).Contains(ItemName) == false)
                                    {
                                        if (Enum.GetNames(typeof(TestItemName)).Select(x => x + "_2").ToArray().Contains(ItemName) == false)
                                        {
                                            var testItem1 = GlobalTool.RightTestItemInfor.Find(e => e.ShowTestName == ItemName);
                                            if (testItem1 != null)
                                            {
                                                GlobalTool.RightTestItemInfor.Find(e => e.ShowTestName == ItemName).ShowTestValue = ItemValue;
                                                GlobalTool.RightTestItemInfor.Find(e => e.ShowTestName == ItemName).ShowRankStr = Rankstr;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var testItem1 = RightTestItemInfor.Find(e => e.ShowTestName == GlobalTool.CalculationItemUserDefName[ItemName]);
                                    if (testItem1 != null)
                                    {
                                        RightTestItemInfor.Find(e => e.ShowTestName == GlobalTool.CalculationItemUserDefName[ItemName]).ShowTestValue = ItemValue;
                                        RightTestItemInfor.Find(e => e.ShowTestName == GlobalTool.CalculationItemUserDefName[ItemName]).ShowRankStr = Rankstr;
                                    }
                                }
                                //  BsRightTestItemInfor.ResetBindings(false);
                            }
                            catch
                            { }
                            break;
                        }
                    case DATAStation.LeftStage:
                        {
                            try
                            {
                                if (GlobalTool.CalculationItemUserDefName.ContainsKey(ItemName) == false)
                                {
                                    if (Enum.GetNames(typeof(TestItemName)).Contains(ItemName) == false)
                                    {
                                        if (Enum.GetNames(typeof(TestItemName)).Select(x => x + "_2").ToArray().Contains(ItemName) == false)
                                        {
                                            var testItem1 = GlobalTool.LeftTestItemInfor.Find(e => e.ShowTestName == ItemName);
                                            if (testItem1 != null)
                                            {
                                                GlobalTool.LeftTestItemInfor.Find(e => e.ShowTestName == ItemName).ShowTestValue = ItemValue;
                                                GlobalTool.LeftTestItemInfor.Find(e => e.ShowTestName == ItemName).ShowRankStr = Rankstr;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var testItem1 = LeftTestItemInfor.Find(e => e.ShowTestName == GlobalTool.CalculationItemUserDefName[ItemName]);
                                    if (testItem1 != null)
                                    {
                                        LeftTestItemInfor.Find(e => e.ShowTestName == GlobalTool.CalculationItemUserDefName[ItemName]).ShowTestValue = ItemValue;
                                        LeftTestItemInfor.Find(e => e.ShowTestName == GlobalTool.CalculationItemUserDefName[ItemName]).ShowRankStr = Rankstr;
                                    }
                                }
                                // BsLeftTestItemInfor.ResetBindings(false);
                            }
                            catch
                            { }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {

            }

            return ItemValue;
        }

        public static double GetCompensationValue(string ItemName, double ItemValue, WorkStation Wst)
        {
            double K = 1;
            double B = 0;
            double K1 = 1;
            double B1 = 0;
            try
            {
                if (CalculationItemCondition.ContainsKey(ItemName))
                {
                    TestItemCorrelation TmpCorre = CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                    if (TmpCorre != null)
                    {
                        switch (Wst)
                        {
                            case WorkStation.RightStageA:
                            case WorkStation.LeftStageA:
                                {
                                    B = TmpCorre.ACorrelationB;
                                    K = TmpCorre.ACorrelationK;
                                    break;
                                }
                        }
                    }


                    GlobleCorrelation Tmp1 = GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                    if (Tmp1 != null)
                    {


                        switch (Wst)
                        {
                            case WorkStation.RightStageA:
                            case WorkStation.LeftStageA:
                                {
                                    B1 = Tmp1.CorrelationB;
                                    K1 = Tmp1.CorrelationK;
                                    break;
                                }

                        }
                    }
                }
            }
            catch
            { }

            return (K1 * ItemValue + B1) * K + B;
        }


        #endregion

        #region IO Operation

        public static bool ReadInPutStatus(InPutNameType InPutName)
        {
            bool ReturnStatus = false;
            try
            {
                if (EquipSetting == null) return false; 
                for (int i = 0; i < 2; i++)
                {
                    S_Di tmp = EquipSetting.InPutList.Find(e => e.DiName == InPutName);
                    if (tmp != null)
                    {
                        if (AxisContorl != null)
                        {
                            if (tmp.CanNode>0)
                            {
                                ushort res = 0;
                                CanIO.nmc_read_inbit((ushort)tmp.CardNo, (ushort)tmp.CanNode, (ushort)tmp.InPutNo, ref res);
                                ReturnStatus= res == 1 ? true:false;
                            }
                            else 
                            {
                                if (tmp.InPutNo > 15)
                                {
                                    short res = CanIO.dmc_read_inbit_append((ushort)tmp.CardNo, (ushort)tmp.InPutNo);
                                    ReturnStatus= res == 1 ? true : false;
                                }
                                else
                                {
                                    AxisContorl.GetIOValue(tmp.CardNo, tmp.InPutNo, ref ReturnStatus);
                                }
                            }
                        }
                    }
                }

                if (GlobalTool.SysIni.ThimbleActionByCyLine == false)
                {
                    if (InPutName == InPutNameType.Thimble_Cylinder_Down)
                        ReturnStatus = !ReturnStatus;
                }
            }
            catch
            { }
            return ReturnStatus;
        }
        public static bool ReadOutPutStatus(OutPutNameType OutPutName)
        {
            try
            {
                S_Do tmp = EquipSetting.OutPutList.Find(e => e.DoName == OutPutName);
                if (tmp != null)
                {
                    if (AxisContorl != null)
                    {
                        bool ReturnStatus = false;
                        if (tmp.CanNode>0)
                        {
                            ushort res = 0;
                            CanIO.nmc_read_outbit((ushort)tmp.CardNo, (ushort)tmp.CanNode, (ushort)tmp.OutPutNo, ref res);
                            ReturnStatus = res == 1 ? true : false;

                        }
                        else
                        {
                            if (tmp.OutPutNo>15)
                            {
                                short res = CanIO.dmc_read_outbit_append((ushort)tmp.CardNo, (ushort)tmp.OutPutNo);
                            }
                            else
                            {
                                ReturnStatus = AxisContorl.GetOutStatusValue(tmp.CardNo, tmp.OutPutNo);
                            }
                        }

                        return ReturnStatus;
                    }
                }
            }
            catch
            { }
            return false;
        }
        public static void SetOutPut(OutPutNameType OutPutName, bool SetStatus)
        {
            if (GlobalTool.SysIni.ThimbleActionByCyLine == false)
            {
                //if (OutPutName == OutPutNameType.Thimble_Cylinder)
                //{
                //    if (SetStatus)
                //    {
                //        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Thimble_Z), GlobalTool.SysIni.ThimbleUpPostion);
                //    }
                //    else
                //    {
                //        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Thimble_Z), GlobalTool.SysIni.ThimbleDownPostion);
                //    }

                //    DateTime starttime = DateTime.Now;

                //    while (SetStatus == false)
                //    {
                //        GlobalTool.AxisContorl.MoveAbs(GlobalTool.GetAxisIdByAxisName(AxisNameType.Thimble_Z), GlobalTool.SysIni.ThimbleDownPostion);
                //        Thread.Sleep(100);
                //        if (ReadInPutStatus(InPutNameType.Thimble_Cylinder_Down))
                //            break;
                //        if (DateTime.Now.Subtract(starttime).TotalSeconds > 20)
                //        {
                //            WorkFlow.ActionTriggerPause("顶针机构下降逾时！", "Top needle safety movement exceeds the time limit！");
                //            FrmMain.Instance.AxisAlarm = true;
                //            GlobalTool.LogView.LogInfor("顶针安全运动逾时！", "Top needle safety movement exceeds the time limit！", Color.Black);
                //            break;
                //        }
                //    }

                //    while (true)
                //    {
                //        bool MotionDone1 = false;
                //        GlobalTool.AxisContorl.MotionReady(GlobalTool.GetAxisIdByAxisName(AxisNameType.Thimble_Z), ref MotionDone1);
                //        if (MotionDone1)
                //        {
                //            break;
                //        }
                //    }

                //    return;
                //}
            }
            if (SetStatus == true)
            {
                if (OutPutName == OutPutNameType.Tool_A_Vaccuum)
                {
                    HardWareCount.Tool1CurrentCount++;
                }
                if (OutPutName == OutPutNameType.Tool_B_Vaccuum)
                {
                    HardWareCount.Tool2CurrentCount++;
                }
                if (OutPutName == OutPutNameType.Tool_C_Vaccuum)
                {
                    HardWareCount.Tool3CurrentCount++;
                }
            }
            S_Do tmp = EquipSetting.OutPutList.Find(e => e.DoName == OutPutName);
            if (tmp != null)
            {
                if (AxisContorl != null)
                {
                    bool ReturnStatus = false;
                    if (tmp.CanNode>0)
                    {
                        int value = SetStatus ? 0: 1;
                        CanIO.nmc_write_outbit((ushort)tmp.CardNo, (ushort)tmp.CanNode, (ushort)tmp.OutPutNo, (ushort)value);
                    }
                    else
                    {
                        if (tmp.OutPutNo>15)
                        {
                            int value = SetStatus ? 1 : 0;

                            CanIO.dmc_write_outbit_append((ushort)tmp.CardNo, (ushort)tmp.OutPutNo, (ushort)value);

                        }
                        else
                        {
                            ReturnStatus = AxisContorl.SetIOValue(tmp.CardNo, tmp.OutPutNo, SetStatus);
                        }
                    }
                }
            }
        }
        #endregion

        #region Light Operation
        private static Hardware.Composition.LightControllerProtocol ToLightControllerProtocol(eLightType type)
        {
            switch (type)
            {
                case eLightType.Mvotem:
                    return Hardware.Composition.LightControllerProtocol.Mvotem;
                case eLightType.CoolLens:
                    return Hardware.Composition.LightControllerProtocol.CoolLens;
                default:
                    return Hardware.Composition.LightControllerProtocol.Jiali;
            }
        }

        public sealed class LightSceneSetting
        {
            public LightSceneSetting(LightControllerName lightName, int lightValue)
            {
                LightName = lightName;
                LightValue = lightValue;
            }

            public LightControllerName LightName { get; private set; }
            public int LightValue { get; private set; }
        }

        public static bool OpenLightScene(string sceneName, params LightSceneSetting[] settings)
        {
            if (settings == null || settings.Length == 0) return false;
            var requests = settings.Select(setting =>
                new Hardware.Composition.LightSceneRequest(setting.LightName.ToString(), setting.LightValue)).ToList();
            Hardware.Composition.LightSceneOperation operation = LightScenes.TryOpenScene(sceneName, requests);
            if (operation.Succeeded && operation.Lease != null)
                operation.Lease.PromotePersistent();
            return operation.Succeeded;
        }

        public static bool IsLightConfigured(LightControllerName lightName)
        {
            return EquipSetting != null
                && EquipSetting.CameraLightConfiguration != null
                && EquipSetting.CameraLightConfiguration.Any(configuration => configuration.CameraName == lightName);
        }

        public static bool OpenOptionalLightScene(string sceneName, params LightSceneSetting[] settings)
        {
            if (settings == null || settings.Length == 0) return true;
            if (!settings.Any(setting => IsLightConfigured(setting.LightName))) return true;
            // Once a camera has one configured light, every light in its
            // declared scene is necessary; a missing sibling must fail the
            // scene rather than silently taking a partial exposure.
            return OpenLightScene(sceneName, settings);
        }

        public static bool TryTriggerWithLightScene(string sceneName, Action trigger, params LightSceneSetting[] settings)
        {
            if (settings == null || settings.Length == 0) return false;
            var requests = settings.Select(setting =>
                new Hardware.Composition.LightSceneRequest(setting.LightName.ToString(), setting.LightValue)).ToList();
            Hardware.Composition.LightSceneStatus status;
            return LightCaptureGate.TryTrigger(sceneName, requests, trigger, out status);
        }

        public static bool OpenLight(LightControllerName LightName, int LightValue)
        {
            return LightScenes.OpenLegacy(LightName.ToString(), LightValue);
        }
        public static bool CloseLight(LightControllerName LightName)
        {
            return LightScenes.CloseCamera(LightName.ToString());
        }
        public static int ReadLightValue(LightControllerName LightName)
        {
            Hardware.Composition.LightReadResult result = LightScenes.ReadCamera(LightName.ToString());
            return result.Succeeded ? Convert.ToInt16(result.Value) : 0;
        }

        public static void ShutdownLightControl()
        {
            LightScenes.Shutdown();
            LightControl.Clear();
        }
        #endregion

        #region Save Summary Data
        public static string JudgReslt(DATAStation Wst, ref string JustPlan1)
        {
            if (EquipSetting.IsRDTestMode)
            {
                string j = "A";
                string JudgStr1 = string.Empty;
                ReslutView[Wst].Invoke(new Action(() =>
                {
                    for (int i = 0; i < ReslutView[Wst].Rows.Count; i++)
                    {
                        try
                        {
                            var tmp = GlobalTool.CurrentRdTestPlan.TestItemList.Find(e => e.ItemName == ReslutView[Wst].Rows[i].Cells[0].Value.ToString());
                            if (tmp != null)
                            {
                                if (ReslutView[Wst].Rows[i].Cells[2].Value.ToString() == "NG")
                                {
                                    JudgStr1 += ReslutView[Wst].Rows[i].Cells[0].Value.ToString() + ",";
                                }
                            }
                        }
                        catch
                        { }
                    }
                }));
                if (string.IsNullOrEmpty(JudgStr1) == false)
                {
                    JudgStr1 = JudgStr1.Trim(',');
                    j = "NG";
                }
                JustPlan1 = JudgStr1;
                return j;
            }

            string f = "A";
            string JudgStr = string.Empty;

            List<string> lstrank = new List<string>();
            try
            {
                switch (Wst)
                {
                    case DATAStation.RightStage:
                        {
                            for (int i = 0; i < RightCalculationItemRank.Keys.ToArray().Length; i++)
                            {
                                if (CalculationItemCondition[RightCalculationItemRank.Keys.ToArray()[i]])
                                {
                                    lstrank.Add(RightCalculationItemRank[RightCalculationItemRank.Keys.ToArray()[i]]);
                                    JudgStr += RightCalculationItemRank[RightCalculationItemRank.Keys.ToArray()[i]];
                                }
                            }
                            break;
                        }
                    case DATAStation.LeftStage:
                        {
                            for (int i = 0; i < LeftCalculationItemRank.Keys.ToArray().Length; i++)
                            {
                                if (CalculationItemCondition[LeftCalculationItemRank.Keys.ToArray()[i]])
                                {
                                    lstrank.Add(LeftCalculationItemRank[LeftCalculationItemRank.Keys.ToArray()[i]]);
                                    JudgStr += LeftCalculationItemRank[LeftCalculationItemRank.Keys.ToArray()[i]];
                                }
                            }
                            break;
                        }
                }
            }
            catch
            { }
            #region Judg
            if (!lstrank.Contains("NG"))
            {
                if (lstrank.Contains("P"))
                {
                    f = RankName.P.ToString();
                }
                else
                {
                    if (lstrank.Contains("O"))
                    {
                        f = RankName.O.ToString();
                    }
                    else
                    {
                        if (lstrank.Contains("N"))
                        {
                            f = RankName.N.ToString();
                        }
                        else
                        {
                            if (lstrank.Contains("M"))
                            {
                                f = RankName.M.ToString();
                            }
                            else
                            {
                                if (lstrank.Contains("L"))
                                {
                                    f = RankName.L.ToString();
                                }
                                else
                                {
                                    if (lstrank.Contains("K"))
                                    {
                                        f = RankName.K.ToString();
                                    }
                                    else
                                    {
                                        if (lstrank.Contains("J"))
                                        {
                                            f = RankName.J.ToString();
                                        }
                                        else
                                        {
                                            if (lstrank.Contains("I"))
                                            {
                                                f = RankName.I.ToString();
                                            }
                                            else
                                            {
                                                if (lstrank.Contains("H"))
                                                {
                                                    f = RankName.H.ToString();
                                                }
                                                else
                                                {
                                                    if (lstrank.Contains("G"))
                                                    {
                                                        f = RankName.G.ToString();
                                                    }
                                                    else
                                                    {
                                                        if (lstrank.Contains("F"))
                                                        {
                                                            f = RankName.F.ToString();
                                                        }
                                                        else
                                                        {
                                                            if (lstrank.Contains("E"))
                                                            {
                                                                f = RankName.E.ToString();
                                                            }
                                                            else
                                                            {
                                                                if (lstrank.Contains("D"))
                                                                {
                                                                    f = RankName.D.ToString();
                                                                }
                                                                else
                                                                {
                                                                    if (lstrank.Contains("C"))
                                                                    {
                                                                        f = RankName.C.ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        if (lstrank.Contains("B"))
                                                                            f = RankName.B.ToString();
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                }


                            }
                        }
                    }
                }



            }
            else
            { f = "NG"; }
            #endregion
            JustPlan1 = JudgStr;
            return f;
        }
        public static Mutex Rightmutex = new Mutex();
        public static Mutex Leftmutex = new Mutex();
        private static void LeftSaveData(string Falg, int IndexID, RotationType RTYE)
        {
            try
            {
                if (EquipSetting.IsRDTestMode)
                {
                    List<object> ShowDatainfor = new List<object>();
                    ShowDatainfor.Add(Falg);
                    string Titile = "Rank,";
                    string DataInfor = Falg + ",";
                    ShowDatainfor.Clear();
                    Titile = string.Empty;
                    DataInfor = string.Empty;
                    ReslutView[DATAStation.LeftStage].Invoke(new Action(() =>
                    {
                        for (int i = 0; i < ReslutView[DATAStation.LeftStage].Rows.Count; i++)
                        {
                            Titile += "," + ReslutView[DATAStation.LeftStage].Rows[i].Cells[0].Value.ToString();
                            DataInfor += "," + ReslutView[DATAStation.LeftStage].Rows[i].Cells[1].Value.ToString();
                            ShowDatainfor.Add(ReslutView[DATAStation.LeftStage].Rows[i].Cells[1].Value.ToString());
                        }

                    }));
                    try
                    {

                        RDFrmDataShow.Instance.dataGridView4.BeginInvoke(new Action(() =>
                        {
                            if (RDFrmDataShow.Instance.dataGridView4.RowCount > 100)
                                RDFrmDataShow.Instance.dataGridView4.Rows.Clear();
                            RDFrmDataShow.Instance.dataGridView4.Rows.Insert(0, ShowDatainfor.ToArray());
                        }));

                    }
                    catch (Exception exp)
                    {
                        LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                    }

                    if (ProductIni.IsSaveSingleTotalRawData == false) return;

                    string SavePath1 = string.Empty;
                    string CurrentDate1 = "TotalSummaryData_" + DateTime.Now.ToString("yyyy-MM-dd");
                    string MainDirPlanPath1 = GlobalTool.RD_DataPath + "\\" + "SummaryData\\SingleSummary\\";
                    if (!Directory.Exists(MainDirPlanPath1))
                        Directory.CreateDirectory(MainDirPlanPath1);

                    var TotalSummaryDataPath1 = MainDirPlanPath1 + CurrentDate1 + "-L.csv";
                    try
                    {
                        if (System.IO.File.Exists(TotalSummaryDataPath1) == false)
                        {
                            using (System.IO.StreamWriter sw = new StreamWriter(TotalSummaryDataPath1, true, Encoding.Default))
                            {

                                sw.Write(Titile + Environment.NewLine);
                                sw.Close();
                            }
                        }
                        using (System.IO.StreamWriter sw = new StreamWriter(TotalSummaryDataPath1, true, Encoding.Default))
                        {

                            sw.Write(DataInfor + Environment.NewLine);
                            sw.Close();
                        }
                    }
                    catch
                    { }
                    return;
                }

            }
            catch (Exception e)
            {

            }

            try
            {
                List<object> ShowDatainfor = new List<object>();
                string Titile = string.Empty;
                for (int i = 0; i < GlobalTool.LeftTestItemInfor.Count; i++)
                {
                    ShowDatainfor.Add(GlobalTool.LeftTestItemInfor[i].ShowTestValue == null ? "" : GlobalTool.LeftTestItemInfor[i].ShowTestValue);

                    string ItemKey = GetUserTestNameKey(GlobalTool.LeftTestItemInfor[i].ShowTestName);
                    Titile += GlobalTool.LeftTestItemInfor[i].ShowTestName + (GlobalTool.CalculationItemUnit.ContainsKey(ItemKey) ? GlobalTool.CalculationItemUnit[ItemKey] : "") + ",";
                }
                try
                {
                    var FrmAllData = ((FrmAllDataDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.SumData));

                    if (FrmAllData != null)
                    {
                        FrmAllData.dgvLeftSumData.BeginInvoke(new Action(() =>
                        {
                            if (FrmAllData.dgvLeftSumData.RowCount > 100)
                                FrmAllData.dgvLeftSumData.Rows.Clear();
                            FrmAllData.dgvLeftSumData.Rows.Insert(0, ShowDatainfor.ToArray());
                            FrmAllData.dgvLeftSumData.Rows[FrmAllData.dgvLeftSumData.Rows.Count - 1].Cells[0].Style.ForeColor = Falg == "NG" ? Color.Red : Color.Black;
                        }));
                    }

                }
                catch
                { }

                if (ProductIni.IsSaveSingleTotalRawData == false) return;

                string SavePath = string.Empty;
                string CurrentDate = "TotalSummaryData_" + DateTime.Now.ToString("yyyy-MM-dd");
                string MainDir = STD_IFrameWork.cFrameWork.ApplicationData.FullName.ToString();


                string MainDirPlanPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "Summary\\SingleSummary\\";
                if (!Directory.Exists(MainDirPlanPath))
                    System.IO.Directory.CreateDirectory(MainDirPlanPath);
                try
                {
                    if (System.IO.File.Exists(MainDirPlanPath + CurrentDate + "-L.csv") == false)
                    {
                        using (System.IO.StreamWriter sw = new StreamWriter(MainDirPlanPath + CurrentDate + "-L.csv", true, Encoding.GetEncoding(936)))
                        {
                            sw.Write(Titile + Environment.NewLine);
                            sw.Close();
                        }
                    }
                    using (System.IO.StreamWriter sw = new StreamWriter(MainDirPlanPath + CurrentDate + "-L.csv", true, Encoding.GetEncoding(936)))
                    {
                        sw.Write(string.Join(",", ShowDatainfor.ToArray()) + Environment.NewLine);
                        sw.Close();
                    }
                }
                catch
                { }

            }
            catch (Exception exp)
            {
                LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }


        }
        private static object DgvObj = new object();
        private static void RightSaveData(string Falg, int IndexID, RotationType RTYE)
        {
            try
            {
                if (EquipSetting.IsRDTestMode)
                {
                    List<object> ShowDatainfor = new List<object>();
                    ShowDatainfor.Add(Falg);
                    string Titile = "Rank,";
                    string DataInfor = Falg + ",";
                    ShowDatainfor.Clear();
                    Titile = string.Empty;
                    DataInfor = string.Empty;
                    ReslutView[DATAStation.RightStage].Invoke(new Action(() =>
                    {
                        for (int i = 0; i < ReslutView[DATAStation.RightStage].Rows.Count; i++)
                        {
                            Titile += "," + ReslutView[DATAStation.RightStage].Rows[i].Cells[0].Value.ToString();
                            DataInfor += "," + ReslutView[DATAStation.RightStage].Rows[i].Cells[1].Value.ToString();
                            ShowDatainfor.Add(ReslutView[DATAStation.RightStage].Rows[i].Cells[1].Value.ToString());
                        }

                    }));
                    try
                    {
                        RDFrmDataShow.Instance.dataGridView1.BeginInvoke(new Action(() =>
                        {
                            if (RDFrmDataShow.Instance.dataGridView1.RowCount > 100)
                                RDFrmDataShow.Instance.dataGridView1.Rows.Clear();

                            RDFrmDataShow.Instance.dataGridView1.Rows.Insert(0, ShowDatainfor.ToArray());
                        }));
                    }
                    catch (Exception exp)
                    {
                        LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                    }

                    if (ProductIni.IsSaveSingleTotalRawData == false) return;

                    string SavePath1 = string.Empty;
                    string CurrentDate1 = "TotalSummaryData_" + DateTime.Now.ToString("yyyy-MM-dd");
                    string MainDirPlanPath1 = GlobalTool.RD_DataPath + "\\" + "SummaryData\\SingleSummary\\";
                    Directory.CreateDirectory(MainDirPlanPath1);

                    var TotalSummaryDataPath1 = MainDirPlanPath1 + CurrentDate1 + "-R.csv";
                    try
                    {
                        if (System.IO.File.Exists(TotalSummaryDataPath1) == false)
                        {
                            using (System.IO.StreamWriter sw = new StreamWriter(TotalSummaryDataPath1, true, Encoding.Default))
                            {

                                sw.Write(Titile + Environment.NewLine);
                                sw.Close();
                            }
                        }
                        using (System.IO.StreamWriter sw = new StreamWriter(TotalSummaryDataPath1, true, Encoding.Default))
                        {

                            sw.Write(DataInfor + Environment.NewLine);
                            sw.Close();
                        }
                    }
                    catch
                    { }
                    return;
                }
            }
            catch (Exception e)
            {

            }
            try
            {
                List<object> ShowDatainfor = new List<object>();
                string Titile = string.Empty;
                try
                {
                    for (int i = 0; i < GlobalTool.RightTestItemInfor.Count; i++)
                    {
                        ShowDatainfor.Add(GlobalTool.RightTestItemInfor[i].ShowTestValue == null ? "" : GlobalTool.RightTestItemInfor[i].ShowTestValue);
                        string ItemKey = GetUserTestNameKey(GlobalTool.RightTestItemInfor[i].ShowTestName);

                        Titile += GlobalTool.RightTestItemInfor[i].ShowTestName + (GlobalTool.CalculationItemUnit.ContainsKey(ItemKey) ? GlobalTool.CalculationItemUnit[ItemKey] : "") + ",";
                    }

                }
                catch (Exception exp)
                {
                    LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }

                try
                {
                    var FrmAllData = ((FrmAllDataDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.SumData));
                    if (FrmAllData != null)
                    {
                        FrmAllData.dgvRightSumData.BeginInvoke(new Action(() =>
                        {
                            if (FrmAllData.dgvRightSumData.RowCount > 100)
                            {
                                FrmAllData.dgvRightSumData.Rows.Clear();
                            }
                            FrmAllData.dgvRightSumData.Rows.Insert(0, ShowDatainfor.ToArray());
                            FrmAllData.dgvRightSumData.Rows[FrmAllData.dgvRightSumData.Rows.Count - 1].Cells[0].Style.ForeColor = Falg == "NG" ? Color.Red : Color.Black;
                        }));
                    }
                }
                catch
                { }

                if (ProductIni.IsSaveSingleTotalRawData == false) return;

                string SavePath = string.Empty;
                string CurrentDate = "TotalSummaryData_" + DateTime.Now.ToString("yyyy-MM-dd");

                string MainDirPlanPath = DataSavePathString + "\\" + DataSavePathString2 + "\\" + "Summary\\SingleSummary\\";
                if (!Directory.Exists(MainDirPlanPath))
                    System.IO.Directory.CreateDirectory(MainDirPlanPath);
                try
                {
                    if (System.IO.File.Exists(MainDirPlanPath + CurrentDate + "-R.csv") == false)
                    {
                        using (System.IO.StreamWriter sw = new StreamWriter(MainDirPlanPath + CurrentDate + "-R.csv", true, Encoding.GetEncoding(936)))
                        {
                            sw.Write(Titile + Environment.NewLine);
                            sw.Close();
                        }
                    }
                    using (System.IO.StreamWriter sw = new StreamWriter(MainDirPlanPath + CurrentDate + "-R.csv", true, Encoding.GetEncoding(936)))
                    {
                        sw.Write(string.Join(",", ShowDatainfor.ToArray()) + Environment.NewLine);
                        sw.Close();
                    }
                }
                catch
                { }
            }
            catch (Exception exp)
            {
                LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }

        public static void SaveSummaryData(DATAStation Wst, int IndexID, RotationType RTYE, string JusdReslut)
        {
            switch (Wst)
            {
                case DATAStation.RightStage:
                    {
                        GlobalTool.UpdateReslutToView(DATAStation.RightStage, "EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                        RightSaveData(JusdReslut, IndexID, RTYE);
                        break;
                    }
                case DATAStation.LeftStage:
                    {
                        GlobalTool.UpdateReslutToView(DATAStation.LeftStage, "EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
                        LeftSaveData(JusdReslut, IndexID, RTYE);
                        break;
                    }
            }
        }
        #endregion


       
        public static bool CheckConnection(DATAStation Wst)
        {
            return true;
        }

        public static double ReadAdc()
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    string AdcValue = "0";
                    double ReAdcValue = Convert.ToDouble(AdcValue) / 100;
                    ReAdcValue = 20 - (4 - ReAdcValue) / 0.032 + 0.7;

                    if (ReAdcValue > -100)
                    {
                        return ReAdcValue;
                    }
                }
                catch (Exception exp)
                {
                    LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
            }
            return 0;
        }

        public static bool GetEQAxisSafe()
        {
            bool IsMotionDone = true;
            try
            {
                foreach (AxisNameType axisName in Enum.GetValues(typeof(AxisNameType)))
                {
                    GlobalTool.AxisContorl.MotionReady(GetAxisIdByAxisName(axisName), ref IsMotionDone);
                    if (!IsMotionDone)
                    {
                        MyMessageBox.Show(string.Format("Pls Operation this Machine  after  Axis {0}  Motion Done！", new object[] { axisName }));
                        break;
                    }
                }
            }
            catch (Exception exp)
            {
                LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            return IsMotionDone;
        }
        public static int GetFileSize(string path)
        {
            System.IO.FileInfo fileInfo = null;
            try
            {
                fileInfo = new System.IO.FileInfo(path);
            }
            catch
            {
                return 0;
            }
            if (fileInfo != null && fileInfo.Exists)
            {
                return (int)System.Math.Ceiling(fileInfo.Length / 1024.0);
            }
            else
            {
                return 0;
            }
        }
        public static bool CheckOptics(DATAStation Dst)
        {
            switch (Dst)
            {
                case DATAStation.RightStage:
                    switch (GlobalTool.CurrentTestPlanParameter.OpticsSetR)
                    {
                        case "":
                        case "None":
                            return (!ReadInPutStatus(InPutNameType.RightOptics1, 3, 2, 20)) && (!ReadInPutStatus(InPutNameType.RightOptics2, 3, 2, 20));
                        case "10Percent":
                            return ReadInPutStatus(InPutNameType.RightOptics1, 3, 2, 20);
                        case "50Percent":
                            return ReadInPutStatus(InPutNameType.RightOptics2, 3, 2, 20);
                    }
                    break;
                case DATAStation.LeftStage:
                    switch (GlobalTool.CurrentTestPlanParameter.OpticsSetL)
                    {
                        case "":
                        case "None":
                            return (!ReadInPutStatus(InPutNameType.LeftOptics1, 3, 2, 20)) && (!ReadInPutStatus(InPutNameType.LeftOptics2, 3, 2, 20));
                        case "10Percent":
                            return ReadInPutStatus(InPutNameType.LeftOptics1, 3, 2, 20);
                        case "50Percent":
                            return ReadInPutStatus(InPutNameType.LeftOptics2, 3, 2, 20);
                    }
                    break;
            }

            return false;
        }
        public static bool ReadInPutStatus(InPutNameType InPutName, int ReadCount, int Limit, int delayMs)
        {
            List<bool> ReadStatus = new List<bool>();
            for (int i = 0; i < ReadCount; i++)
            {
                ReadStatus.Add(ReadInPutStatus(InPutName));
                Thread.Sleep(delayMs);
            }
            if (ReadStatus.FindAll(t => t == true).Count >= Limit)
                return true;
            return false;
        }

        public enum eNozzleActType
        {
            PickUp,
            PutDown
        }
        public static double GetNozzlePosByAxis(AxisNameType Axis, eNozzleActType actType, bool UseSysOffset, bool UseProductOffset)
        {
            double Pos = 0;
            try
            {
                switch (actType)
                {
                    case eNozzleActType.PickUp:
                        {
                            switch (Axis)
                            {
                                case AxisNameType.Carry_X1:
                                    Pos = GlobalTool.SysIni.ToolAPickPartXPos;
                                    if (UseSysOffset) Pos += GlobalTool.SysIni.ToolAPickOffset;
                                    if (UseProductOffset) Pos += GlobalTool.ProductIni.ToolAPickOffset;
                                    break;
                                case AxisNameType.Carry_X2:
                                    switch (GlobalTool.SysIni.UpCameraPostion)
                                    {
                                        case eUpCameraPostion.下料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                                                break;
                                            }
                                        case eUpCameraPostion.中间轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                                                break;
                                            }
                                        case eUpCameraPostion.上料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));

                                                break;
                                            }
                                    }
                                    if (UseSysOffset) Pos += GlobalTool.SysIni.ToolBPickOffset;
                                    if (UseProductOffset) Pos += GlobalTool.ProductIni.ToolBPickOffset;
                                    break;
                                case AxisNameType.Carry_X3:
                                    switch (GlobalTool.SysIni.UpCameraPostion)
                                    {
                                        case eUpCameraPostion.下料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3);
                                                break;
                                            }
                                        case eUpCameraPostion.中间轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2);
                                                break;
                                            }
                                        case eUpCameraPostion.上料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolCInDownCameraCenterPostition.X3 + Math.Abs(GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1 - GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1);

                                                break;
                                            }
                                    }
                                    if (UseSysOffset) Pos += GlobalTool.SysIni.ToolCPickOffset;
                                    if (UseProductOffset) Pos += GlobalTool.ProductIni.ToolCPickOffset;
                                    break;
                            }
                        }
                        break;
                    case eNozzleActType.PutDown:
                        {
                            switch (Axis)
                            {
                                case AxisNameType.Carry_X1:
                                    switch (GlobalTool.SysIni.UpCameraPostion)
                                    {
                                        case eUpCameraPostion.下料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X3));
                                                break;
                                            }
                                        case eUpCameraPostion.中间轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X2));
                                                break;
                                            }
                                        case eUpCameraPostion.上料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolAInDownCameraCenterPostition.X1 - (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewRightStationCirclePostition.X1));
                                                break;
                                            }
                                    }
                                    if (UseSysOffset) Pos += GlobalTool.SysIni.ToolAPlaceOffset;
                                    if (UseProductOffset) Pos += GlobalTool.ProductIni.ToolAPlaceOffset;
                                    break;
                                case AxisNameType.Carry_X2:
                                    switch (GlobalTool.SysIni.UpCameraPostion)
                                    {
                                        case eUpCameraPostion.下料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X3 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X3));
                                                break;
                                            }
                                        case eUpCameraPostion.中间轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X2 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X2));
                                                break;
                                            }
                                        case eUpCameraPostion.上料轴:
                                            {
                                                Pos = GlobalTool.SysIni.ToolBInDownCameraCenterPostition.X2 + (Math.Abs(GlobalTool.SysIni.UnLoadCameraInDownCameraCenterPostition.X1 - GlobalTool.SysIni.UnLoadCameraViewLeftStationCirclePostition.X1));
                                                break;
                                            }
                                    }
                                    if (UseSysOffset) Pos += GlobalTool.SysIni.ToolBPlaceOffset;
                                    if (UseProductOffset) Pos += GlobalTool.ProductIni.ToolBPlaceOffset;
                                    break;
                            }
                        }
                        break;
                }
            }
            catch (Exception exp)
            {
                LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            return Pos;
        }

        #region RDProcess


        public static int RCheckMonitorCount = 0;
        public static int RCheckNGCount = 0;
        public static int LCheckMonitorCount = 0;
        public static int LCheckNGCount = 0;

        private bool CheckMonitorUsed = false;

        public static void TestQueueExe(DateTime TestTime, int Index, string Sn, DATAStation Wst, RotationType Rtype = RotationType.A)
        {
            return;
        }
        #region FixPowerTest
        public static void ExeRdFixPowerTest(string _TestName, string Index, DATAStation Wst, string COCID, RotationType Rtype, FixPowerTestMode FixPowerPara, ref Dictionary<string, double> TestItemValue)
        {

            IStelightSMU.ISMU Smu = Wst == DATAStation.RightStage ? GlobalTool.RightSMU : GlobalTool.LeftSMU;
            string LDDev = Wst == DATAStation.RightStage ? "Dev1" : "Dev4";
            string PdDev = Wst == DATAStation.RightStage ? "Dev2" : "Dev5";
            string RearPdDev = Wst == DATAStation.RightStage ? "Dev3" : "Dev6";
            string EADev = Wst == DATAStation.RightStage ? "Dev7" : "Dev8";
            string SOADev = Wst == DATAStation.RightStage ? "Dev9" : "Dev10";

            if (FixPowerPara.IsFixLDType != Global.eFixPowerType.NA)
            {
                if (FixPowerPara.IsFixLDType == Global.eFixPowerType.Current)
                {
                    Smu.StartLd(LDDev, "", FixPowerPara.LDFixValue, FixPowerPara.LDVoltRang, FixPowerPara.LDCurRang);
                }
                else
                {
                    Smu.StartVolt(LDDev, "", FixPowerPara.LDFixValue, FixPowerPara.LDCurRang, FixPowerPara.LDVoltRang);

                }
            }

            if (FixPowerPara.IsFixEAType != Global.eFixPowerType.NA)
            {
                if (FixPowerPara.IsFixEAType == Global.eFixPowerType.Current)
                {
                    Smu.StartLd(EADev, "", FixPowerPara.EAFixValue, FixPowerPara.EAVoltRang, FixPowerPara.EACurRang);
                }
                else
                {
                    Smu.StartVolt(EADev, "", FixPowerPara.EAFixValue, FixPowerPara.EACurRang, FixPowerPara.EAVoltRang);

                }
            }
            if (FixPowerPara.IsFixSOAType != Global.eFixPowerType.NA)
            {
                if (FixPowerPara.IsFixSOAType == Global.eFixPowerType.Current)
                {
                    Smu.StartLd(SOADev, "", FixPowerPara.SOAFixValue, FixPowerPara.SOAVoltRang, FixPowerPara.SOACurRang);
                }
                else
                {
                    Smu.StartVolt(SOADev, "", FixPowerPara.SOAFixValue, FixPowerPara.SOACurRang, FixPowerPara.SOAVoltRang);

                }
            }

            System.Threading.Thread.Sleep(Convert.ToInt32(FixPowerPara.ReadingDelay * 1000));
            for (int i = 0; i < FixPowerPara.FixPowerTestItemList.Count; i++)
            {
                var item = FixPowerPara.FixPowerTestItemList[i];
                if (!item.IsUsed) continue;
                switch (Wst)
                {
                    case DATAStation.RightStage:
                        if (item.TestStation != Global.eWorkStation.Right) continue;
                        break;
                    case DATAStation.LeftStage:
                        if (item.TestStation != Global.eWorkStation.Left) continue;
                        break;
                }
                string stationName = item.TestStation == Global.eWorkStation.Right ?
                    CurrentRdTestPlan.TestGlobalParameter.RightStationName : CurrentRdTestPlan.TestGlobalParameter.LeftStationName;
                string TestItem = item.TestName;
                if (!string.IsNullOrEmpty(stationName))
                    TestItem = string.Format("{0}_{1}", new object[] { TestItem, stationName });


                double result = 0;
                switch (item.FixPowerTestType)
                {
                    case Global.FixPowerTestItemType.EA_Vbr:
                        {
                            result = Smu.ReadNormalVoltage(EADev);
                            break;
                        }
                    case Global.FixPowerTestItemType.LD_Vbr:
                        {
                            result = Smu.ReadNormalVoltage(LDDev);
                            break;
                        }
                    case Global.FixPowerTestItemType.SOA_Vbr:
                        {
                            result = Smu.ReadNormalVoltage(SOADev);
                            break;
                        }
                    case Global.FixPowerTestItemType.LD_Ibr:
                        {
                            double _R = Smu.ReadNormalCurrent(LDDev);
                            if (item.Unit.ToUpper() == "MA")
                                result = _R * 10E2;
                            if (item.Unit.ToUpper() == "UA")
                                result = _R * 10E5;
                            if (item.Unit.ToUpper() == "NA")
                                result = _R * 10E8;
                            break;
                        }
                    case Global.FixPowerTestItemType.SOA_Ibr:
                        {
                            double _R = Smu.ReadNormalCurrent(SOADev);
                            if (item.Unit.ToUpper() == "MA")
                                result = _R * 10E3;
                            if (item.Unit.ToUpper() == "UA")
                                result = _R * 10E6;
                            if (item.Unit.ToUpper() == "NA")
                                result = _R * 10E9;
                            break;
                        }
                    case Global.FixPowerTestItemType.EA_Ibr:
                        {
                            double _R = Smu.ReadNormalCurrent(EADev);
                            if (item.Unit.ToUpper() == "MA")
                                result = _R * 10E3;
                            if (item.Unit.ToUpper() == "UA")
                                result = _R * 10E6;
                            if (item.Unit.ToUpper() == "NA")
                                result = _R * 10E9;
                            break;
                        }
                }

                result = ItemCorrelation(TestItem, result);
                if (TestItemValue.ContainsKey(TestItem))
                    TestItemValue[TestItem] = Math.Round(result, 3);
                else
                    TestItemValue.Add(TestItem, Math.Round(result, 3));
                UpdateReslutToView(Wst, TestItem, result.ToString("0.000"));
            }

            Smu.SetOutputStatus(LDDev, 0);
            Smu.SetOutputStatus(PdDev, 0);
            Smu.SetOutputStatus(RearPdDev, 0);
            Smu.SetOutputStatus(EADev, 0);
            Smu.SetOutputStatus(SOADev, 0);
        }

        #endregion


        public static double ItemCorrelation(string ItemName, double Value)
        {
            return Value;
        }

        #region livTest


        public static List<double> CalculateDerivative(List<double> DataX, List<double> DataY)
        {
            List<double> DerList = new List<double>();
            try
            {
                if (DataX.Count >= 3 && Math.Abs(DataX[1] - DataX[0]) > 0)
                {
                    DerList.Add((DataY[1] - DataY[0]) / (DataX[1] - DataX[0]));
                    for (int i = 1; i < DataX.Count - 1; i++)
                    {
                        double der = (DataY[i + 1] - DataY[i - 1]) / (DataX[i + 1] - DataX[i - 1]);
                        DerList.Add(der);
                    }
                    DerList.Add((DataY[DataY.Count - 1] - DataY[DataY.Count - 2]) / (DataX[DataX.Count - 1] - DataX[DataX.Count - 2]));
                }
            }
            catch (Exception exp)
            {
            }
            return DerList;
        }


        #endregion











        #endregion

        public static void ToCalculateSwitch(TOCalculateType calculateType)
        {
            try
            {

            }
            catch (Exception e)
            {
                GlobalTool.LogView.LogInfor(e.Message, e.Message, System.Drawing.Color.Black);
            }

        }

        #region 负极切换板

        public static byte[] SendMsg1_1 = new byte[] { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
        public static byte[] SendMsg1_0 = new byte[] { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
        public static byte[] SendMsg2_1 = new byte[] { 0x01, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xFA };
        public static byte[] SendMsg2_0 = new byte[] { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x0A };
        public static byte[] SendMsg3_1 = new byte[] { 0x01, 0x05, 0x00, 0x02, 0xFF, 0x00, 0x2D, 0xFA };
        public static byte[] SendMsg3_0 = new byte[] { 0x01, 0x05, 0x00, 0x02, 0x00, 0x00, 0x6C, 0x0A };
        public static byte[] SendMsg4_1 = new byte[] { 0x01, 0x05, 0x00, 0x03, 0xFF, 0x00, 0x7C, 0x3A };
        public static byte[] SendMsg4_0 = new byte[] { 0x01, 0x05, 0x00, 0x03, 0x00, 0x00, 0x3D, 0xCA };


        public static void SwicthEANegative(DATAStation Wst, bool LDStatus, bool SOAStatus)
        {
            return;
            switch (Wst)
            {
                case DATAStation.RightStage:
                    {
                        RightSwicthEANegative(Wst, LDStatus, SOAStatus);
                        break;
                    }
                case DATAStation.LeftStage:
                    {
                        LeftSwicthEANegative(Wst, LDStatus, SOAStatus);
                        break;
                    }
            }
        }

        public static SerialPort EASwitchPort = null;
        private static object Obj = new object();
        public static void RightSwicthEANegative(DATAStation Wst, bool LDStatus, bool SOAStatus)
        {
            if (!EquipSetting.UseNegativeSwitch) return;

            if (EASwitchPort == null)
            {
                EASwitchPort = new SerialPort(EquipSetting.NegativeSwitchAdd, 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                EASwitchPort.ReadTimeout = -1;
                EASwitchPort.WriteTimeout = -1;
            }

            try
            {
                lock (Obj)
                {
                    if (!EASwitchPort.IsOpen)
                    {
                        EASwitchPort.Open();
                        if (!EASwitchPort.IsOpen)
                        {
                            string msgEr = string.Format("{0} 负极开关卡 串口 {1} 打开失败！请检查", new object[] { Wst, EquipSetting.LeftNegativeSwitchAdd });
                            string msgErEn = string.Format("{0} Negative switch card serial port {1} failed to open! Please check", new object[] { Wst, EquipSetting.LeftNegativeSwitchAdd });

                            WorkFlow.ActionTriggerPause(msgEr, msgErEn);
                            GlobalTool.LogView.LogInfor(msgEr, msgErEn, Color.Red);
                        }
                    }

                    var Msg1 = SendMsg1_0;
                    var Msg2 = SendMsg3_0;
                    var Msg3 = SendMsg2_0;
                    var Msg4 = SendMsg4_0;
                    if (LDStatus)
                    {
                        Msg1 = SendMsg1_1;
                        Msg2 = SendMsg2_1;
                        Msg3 = SendMsg3_0;
                        Msg4 = SendMsg4_0;
                    }
                    else if (SOAStatus)
                    {
                        Msg1 = SendMsg1_1;
                        Msg2 = SendMsg2_1;
                        Msg3 = SendMsg3_1;
                        Msg4 = SendMsg4_1;
                    }

                    EASwitchPort.Write(Msg1, 0, 8);
                    Thread.Sleep(10);
                    EASwitchPort.Write(Msg2, 0, 8);
                    Thread.Sleep(10);
                    EASwitchPort.Write(Msg3, 0, 8);
                    Thread.Sleep(10);
                    EASwitchPort.Write(Msg4, 0, 8);

                }
            }
            catch (Exception e)
            {
                WorkFlow.ActionTriggerPause(e.Message, e.Message);
                GlobalTool.LogView.LogInfor(e.Message, e.Message, System.Drawing.Color.Red);
                EASwitchPort = null;
            }
            Thread.Sleep(100);
            string msg = string.Format("{0} 负极开关切换到 {1}_{2}", new object[] { Wst, LDStatus, SOAStatus });
            string Enmsg = string.Format("Switch the negative switch to {0} {1}_ {2}", new object[] { Wst, LDStatus, SOAStatus });
            GlobalTool.LogView.LogInfor(msg, Enmsg, System.Drawing.Color.Black);
        }

        public static SerialPort LeftEASwitchPort = null;
        private static object LeftObj = new object();
        public static void LeftSwicthEANegative(DATAStation Wst, bool LDStatus, bool SOAStatus)
        {
            if (!EquipSetting.LeftUseNegativeSwitch) return;

            if (LeftEASwitchPort == null)
            {
                LeftEASwitchPort = new SerialPort(EquipSetting.LeftNegativeSwitchAdd, 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                LeftEASwitchPort.ReadTimeout = -1;
                LeftEASwitchPort.WriteTimeout = -1;
            }

            try
            {
                lock (LeftObj)
                {
                    if (!LeftEASwitchPort.IsOpen)
                    {
                        LeftEASwitchPort.Open();
                        if (!LeftEASwitchPort.IsOpen)
                        {
                            string msgEr = string.Format("{0} 负极开关卡 串口 {1} 打开失败！请检查", new object[] { Wst, EquipSetting.LeftNegativeSwitchAdd });
                            string EnmsgEr = string.Format("{0} Negative switch card serial port {1} failed to open! Please check", new object[] { Wst, EquipSetting.LeftNegativeSwitchAdd });

                            WorkFlow.ActionTriggerPause(msgEr, EnmsgEr);
                            GlobalTool.LogView.LogInfor(msgEr, EnmsgEr, Color.Red);
                        }
                    }

                    var Msg1 = SendMsg1_0;
                    var Msg2 = SendMsg3_0;
                    var Msg3 = SendMsg2_0;
                    var Msg4 = SendMsg4_0;
                    if (LDStatus)
                    {
                        Msg1 = SendMsg1_1;
                        Msg2 = SendMsg2_1;
                        Msg3 = SendMsg3_0;
                        Msg4 = SendMsg4_0;
                    }
                    else if (SOAStatus)
                    {
                        Msg1 = SendMsg1_1;
                        Msg2 = SendMsg2_1;
                        Msg3 = SendMsg3_1;
                        Msg4 = SendMsg4_1;
                    }

                    LeftEASwitchPort.Write(Msg1, 0, 8);
                    Thread.Sleep(10);
                    LeftEASwitchPort.Write(Msg2, 0, 8);
                    Thread.Sleep(10);
                    LeftEASwitchPort.Write(Msg3, 0, 8);
                    Thread.Sleep(10);
                    LeftEASwitchPort.Write(Msg4, 0, 8);
                }
            }
            catch (Exception e)
            {
                WorkFlow.ActionTriggerPause(e.Message, e.Message);
                GlobalTool.LogView.LogInfor(e.Message,e.Message, System.Drawing.Color.Red);
                LeftEASwitchPort = null;
            }
            Thread.Sleep(100);
            string msg = string.Format("{0} 负极开关切换到 {1}_{2}", new object[] { Wst, LDStatus, SOAStatus });
            string Enmsg = string.Format("Switch the negative switch to {0} {1}_ {2}", new object[] { Wst, LDStatus, SOAStatus });
            GlobalTool.LogView.LogInfor(msg, Enmsg, System.Drawing.Color.Black);
        }

        #endregion


        public static SerialPort PLimitWatchPort = null;
        private static object obj2 = new object();

        public static void SendCmdPLimitWatch(DATAStation Wst, bool SetVolt = false, double CurTemp_mA = 100)
        {
            if (!EquipSetting.UsePLimitMonitor) return;
            try
            {
                lock (obj2)
                {
                    if (PLimitWatchPort == null)
                    {
                        PLimitWatchPort = new SerialPort(EquipSetting.PLimitMonitorAdd, 115200, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                        PLimitWatchPort.ReadTimeout = -1;
                        PLimitWatchPort.WriteTimeout = -1;
                        PLimitWatchPort.DataReceived += PLimitWatchReceiveData;
                    }

                    if (!PLimitWatchPort.IsOpen)
                    {
                        PLimitWatchPort.Open();
                        if (!PLimitWatchPort.IsOpen)
                        {
                            string msgEr = string.Format("电流监控卡 串口 {0} 打开失败！请检查", new object[] { EquipSetting.PLimitMonitorAdd });
                            string EnmsgEr = string.Format("2Current monitoring card serial port {0} failed to open!Please check", new object[] { EquipSetting.PLimitMonitorAdd });
                            WorkFlow.ActionTriggerPause(msgEr, EnmsgEr);
                            GlobalTool.LogView.LogInfor(msgEr, EnmsgEr, Color.Red);
                        }
                    }

                    if (SetVolt)
                    {
                        double VoltRef = 0.4;

                        if (GlobalTool.PlimitCurVoltConvDic.Count <= 0)
                        {
                            try
                            {
                                PlimitCurVoltConvDic.Clear();
                                string[] temp = File.ReadAllLines("C:\\LIV\\Config\\PlimitCurVoltDic.csv");
                                for (int i = 1; i < temp.Length; i++)
                                {
                                    PlimitCurVoltConvDic.Add(Convert.ToDouble(temp[i].Split(',')[0]), Convert.ToDouble(temp[i].Split(',')[1]));
                                }
                            }
                            catch (Exception e)
                            {
                                LogView.LogInfor(e.Message, e.Message, Color.Red);
                            }
                        }

                        if (GlobalTool.PlimitCurVoltConvDic.Count > 0)
                        {
                            double[] array = GlobalTool.PlimitCurVoltConvDic.Keys.ToArray();
                            for (int i = 0; i < array.Length; i++)
                            {
                                if (array[i] >= CurTemp_mA)
                                {
                                    VoltRef = GlobalTool.PlimitCurVoltConvDic[array[i]];
                                    break;
                                }
                            }
                        }
                        Thread.Sleep(100);
                        string SetVoltCmd = string.Format("VOL:SET CH{0} {1}\n", new object[] { Wst == DATAStation.RightStage ? 2 : 1, VoltRef });

                        PLimitWatchPort.Write(SetVoltCmd);
                        Thread.Sleep(200);
                        GlobalTool.LogView.LogInfor(SetVoltCmd, SetVoltCmd, System.Drawing.Color.Black);
                    }

                    string ResetCmd = string.Format("*RST CH{0}\n", new object[] { Wst == DATAStation.RightStage ? 2 : 1 });
                    PLimitWatchPort.Write(ResetCmd);
                    Thread.Sleep(100);

                    //GlobalTool.LogView.LogInfor(ResetCmd, System.Drawing.Color.Black);
                    //if (PLimitWatchPort.IsOpen)
                    //{
                    //    PLimitWatchPort.Close();
                    //}
                }
            }
            catch (Exception e)
            {
                WorkFlow.ActionTriggerPause(e.Message, e.Message);
                GlobalTool.LogView.LogInfor(e.Message, e.Message, System.Drawing.Color.Red);
                if (PLimitWatchPort != null)
                {
                    PLimitWatchPort.Close();
                }
                PLimitWatchPort = null;
            }
        }

        public static void PLimitWatchReceiveData(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                Thread.Sleep(50);
                SerialPort _SerialPort = (SerialPort)sender;
                int _bytesToRead = _SerialPort.BytesToRead;
                byte[] data = new byte[_bytesToRead];
                _SerialPort.Read(data, 0, _bytesToRead);
                string dataStr = Encoding.Default.GetString(data, 0, data.Length).TrimEnd();
                if (!string.IsNullOrEmpty(dataStr))
                {
                    GlobalTool.LogView.LogInfor(dataStr, dataStr, System.Drawing.Color.Black);
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor(ex.Message, ex.Message, System.Drawing.Color.Red);
            }
        }


        #region NewSwitchBox
        public static System.IO.Ports.SerialPort SwitchSpHandler = null;
        public static System.IO.Ports.SerialPort SwitchSpHandler_LS = null;

        public static object SwtichObj = new object();
        public static object SwtichObj_LS = new object();

        public static void CloseAllChannel()
        {
            if (CurrentTestPlanParameter == null) return;
            if (EquipSetting.IsUsedSwitchBoard == false) return;
            if (SwitchSpHandler == null)
            {
                SwitchSpHandler = new SerialPort();
                SwitchSpHandler.PortName = EquipSetting.SwitchComStr;
                SwitchSpHandler.BaudRate = 115200;
                SwitchSpHandler.Open();
            }
            string SwitchCmd = "00 000A 10 10 00 00 01 4462\n00 000A 10 10 00 01 01 45F2\n00 000A 10 10 00 02 01 4502\n00 000A 10 10 00 03 01 4492\n00 000A 10 10 00 04 01 46A2\n00 000A 10 10 00 05 01 4732\n00 000A 10 10 00 06 01 47C2\n00 000A 10 10 00 07 01 4652\n00 000A 10 10 00 00 00 85A2\n00 000A 10 10 00 01 00 8432\n00 000A 10 10 00 02 00 84C2\n00 000A 10 10 00 03 00 8552\n00 000A 10 10 00 04 00 8762\n00 000A 10 10 00 05 00 86F2\n00 000A 10 10 00 06 00 8602\n00 000A 10 10 00 07 00 8792\n";
            string[] Cmds = SwitchCmd.Split('\n');
            for (int ii = 0; ii < Cmds.Length; ii++)
            {

                if (ii > 7)
                {
                    Thread.Sleep(200);
                    byte[] sendBuffer = null;
                    string sendData = Cmds[ii];
                    sendData = sendData.Replace(" ", "");
                    sendData = sendData.Replace("\r", "");
                    sendData = sendData.Replace("\n", "");
                    if (sendData.Length == 1)
                    {
                        sendData = "0" + sendData;
                    }
                    else if (sendData.Length % 2 != 0)
                    {
                        sendData = sendData.Remove(sendData.Length - 1, 1);
                    }

                    List<string> sendData16 = new List<string>();
                    for (int i = 0; i < sendData.Length; i += 2)
                    {
                        sendData16.Add(sendData.Substring(i, 2));
                    }
                    sendBuffer = new byte[sendData16.Count];
                    for (int i = 0; i < sendData16.Count; i++)
                    {
                        sendBuffer[i] = (byte)(Convert.ToInt32(sendData16[i], 16));
                    }
                    SwitchSpHandler.Write(sendBuffer, 0, sendBuffer.Length);
                }
            }
        }
        public static void EnableSwitchBox(int Channel, bool Status)
        {
            if (CurrentTestPlanParameter == null) return;
            if (EquipSetting.IsUsedSwitchBoard == false) return;
            if (SwitchSpHandler == null)
            {
                try
                {
                    SwitchSpHandler = new SerialPort();
                    SwitchSpHandler.PortName = EquipSetting.SwitchComStr;
                    SwitchSpHandler.BaudRate = 115200;
                    SwitchSpHandler.Open();
                }
                catch (Exception)
                {
                    return;
                }


            }
            lock (SwtichObj)
            {
                try
                {
                    Thread.Sleep(10);
                    string SwitchCmd = "00 000A 10 10 00 00 01 4462\n00 000A 10 10 00 01 01 45F2\n00 000A 10 10 00 02 01 4502\n00 000A 10 10 00 03 01 4492\n00 000A 10 10 00 04 01 46A2\n00 000A 10 10 00 05 01 4732\n00 000A 10 10 00 06 01 47C2\n00 000A 10 10 00 07 01 4652\n00 000A 10 10 00 00 00 85A2\n00 000A 10 10 00 01 00 8432\n00 000A 10 10 00 02 00 84C2\n00 000A 10 10 00 03 00 8552\n00 000A 10 10 00 04 00 8762\n00 000A 10 10 00 05 00 86F2\n00 000A 10 10 00 06 00 8602\n00 000A 10 10 00 07 00 8792\n";
                    string[] Cmds = SwitchCmd.Split('\n');
                    byte[] sendBuffer = null;
                    string sendData = Status ? Cmds[Channel - 1] : Cmds[Channel + 7];
                    sendData = sendData.Replace(" ", "");
                    sendData = sendData.Replace("\r", "");
                    sendData = sendData.Replace("\n", "");
                    if (sendData.Length == 1)
                    {
                        sendData = "0" + sendData;
                    }
                    else if (sendData.Length % 2 != 0)
                    {
                        sendData = sendData.Remove(sendData.Length - 1, 1);
                    }

                    List<string> sendData16 = new List<string>();
                    for (int i = 0; i < sendData.Length; i += 2)
                    {
                        sendData16.Add(sendData.Substring(i, 2));
                    }
                    sendBuffer = new byte[sendData16.Count];
                    for (int i = 0; i < sendData16.Count; i++)
                    {
                        sendBuffer[i] = (byte)(Convert.ToInt32(sendData16[i], 16));
                    }
                    SwitchSpHandler.Write(sendBuffer, 0, sendBuffer.Length);
                }
                catch
                { }

            }
        }

        public static void EnableSwitchBox_LS(int Channel, bool Status)
        {
            if (CurrentTestPlanParameter == null) return;
            if (EquipSetting.IsUsedSwitchBoard_LS == false) return;
            if (SwitchSpHandler_LS == null)
            {
                SwitchSpHandler_LS = new SerialPort();
                SwitchSpHandler_LS.PortName = EquipSetting.SwitchComStr_LS;
                SwitchSpHandler_LS.BaudRate = 115200;
                SwitchSpHandler_LS.Open();
            }
            lock (SwtichObj_LS)
            {
                try
                {
                    Thread.Sleep(10);
                    string SwitchCmd = "00 000A 10 10 00 00 01 4462\n00 000A 10 10 00 01 01 45F2\n00 000A 10 10 00 02 01 4502\n00 000A 10 10 00 03 01 4492\n00 000A 10 10 00 04 01 46A2\n00 000A 10 10 00 05 01 4732\n00 000A 10 10 00 06 01 47C2\n00 000A 10 10 00 07 01 4652\n00 000A 10 10 00 00 00 85A2\n00 000A 10 10 00 01 00 8432\n00 000A 10 10 00 02 00 84C2\n00 000A 10 10 00 03 00 8552\n00 000A 10 10 00 04 00 8762\n00 000A 10 10 00 05 00 86F2\n00 000A 10 10 00 06 00 8602\n00 000A 10 10 00 07 00 8792\n";
                    string[] Cmds = SwitchCmd.Split('\n');
                    byte[] sendBuffer = null;
                    string sendData = Status ? Cmds[Channel - 1] : Cmds[Channel + 7];
                    sendData = sendData.Replace(" ", "");
                    sendData = sendData.Replace("\r", "");
                    sendData = sendData.Replace("\n", "");
                    if (sendData.Length == 1)
                    {
                        sendData = "0" + sendData;
                    }
                    else if (sendData.Length % 2 != 0)
                    {
                        sendData = sendData.Remove(sendData.Length - 1, 1);
                    }

                    List<string> sendData16 = new List<string>();
                    for (int i = 0; i < sendData.Length; i += 2)
                    {
                        sendData16.Add(sendData.Substring(i, 2));
                    }
                    sendBuffer = new byte[sendData16.Count];
                    for (int i = 0; i < sendData16.Count; i++)
                    {
                        sendBuffer[i] = (byte)(Convert.ToInt32(sendData16[i], 16));
                    }
                    SwitchSpHandler_LS.Write(sendBuffer, 0, sendBuffer.Length);
                }
                catch
                { }

            }
        }

        #endregion


        public static void InitialLstView()
        {
            try
            {
                for (int i = 0; i < GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Count; i++)
                {
                    try
                    {
                        GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor[i].BinCode = GlobalTool.CurrentTestPlanParameter.RankTypeTable.Rows[0].ItemArray.ToArray()[i + 1].ToString();
                    }
                    catch
                    { }
                }
            }
            catch
            { }

            try
            {
                GlobalTool.AllRankTable = GlobalTool.CurrentTestPlanParameter.RankSpecTable;

                int RankCount = 0;
                try
                {
                    RankCount = Convert.ToInt32(GlobalTool.CurrentTestPlanParameter.RankTypeTable.Rows[0].ItemArray[0].ToString());
                }
                catch
                { }

                GlobalTool.RankInforDeltial.Clear();
                GlobalTool.EachRankTable.Clear();

                //提前获取老化后的测试项目
                GlobalTool.PostCalculationItemName.Clear();

                string[] readdata1 = GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray();
                for (int i = 0; i < readdata1.Length; i++)
                {
                    try
                    {
                        string[] infor = readdata1[i].Split(',');
                        if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID==false && GlobalTool.CurrentTestPlanParameter.IsOnlyForWafferToWafferCanCalDelta == false)//Brain 20250411
                        {
                            if (Enum.GetNames(typeof(BiItemName)).ToArray().Contains(infor[2]))
                            {
                                PostCalculationItemName.Add(infor[1]);
                                continue;
                            }
                        }                       
                    }
                    catch (Exception exp)
                    { }
                }
                for (int i = 0; i < Enum.GetNames(typeof(RankName)).Length; i++)
                {
                    if (Enum.GetNames(typeof(RankName))[i] == RankName.NoUsed.ToString()) continue;
                    if (Enum.GetNames(typeof(RankName))[i] == RankName.NG.ToString()) continue;
                    if (i > RankCount - 1) continue;
                    DataTable tab = new DataTable();
                    tab = GlobalTool.AllRankTable.DefaultView.ToTable(false,
                        new string[] { "项目" + (i + 1).ToString(), "判定" + (i + 1).ToString(), Enum.GetNames(typeof(RankName))[i] + "_下限", Enum.GetNames(typeof(RankName))[i] + "_上限" });
                    DataRow[] rows = tab.Select("判定" + (i + 1).ToString() + "=true");

                    DataTable t = tab.Clone();
                    t.Rows.Clear();
                    for (int n = 0; n < rows.Count(); n++)
                    {
                        if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID == false && GlobalTool.CurrentTestPlanParameter.IsOnlyForWafferToWafferCanCalDelta == false)//Brain 20250411
                        {
                            if (PostCalculationItemName.Contains(rows[n].ItemArray[0].ToString()))
                            {
                                continue;
                            }
                        }
                        t.Rows.Add(rows[n].ItemArray);
                    }
                    GlobalTool.EachRankTable.Add(((RankName)Enum.Parse(typeof(RankName), Enum.GetNames(typeof(RankName))[i])).ToString(), t);
                }
                for (int ii = 0; ii < GlobalTool.AllRankTable.Rows.Count; ii++)
                {
                    TestItemRankInfor tmpcfg = new TestItemRankInfor();
                    DataRow tmprow = GlobalTool.AllRankTable.Rows[ii];
                    if (tmprow.ItemArray.ToArray().Contains("True") || tmprow.ItemArray.ToArray().Contains(true))
                    {
                        if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID == false && GlobalTool.CurrentTestPlanParameter.IsOnlyForWafferToWafferCanCalDelta == false)//Brain 20250411
                        {
                            if (PostCalculationItemName.Contains(tmprow.ItemArray[2].ToString()))
                            {
                                continue;
                            }
                        }
                        tmpcfg._TestItem = tmprow["项目1"].ToString();
                    }
                    else
                        continue;
                    for (int i = 0; i < Enum.GetNames(typeof(RankName)).Length; i++)
                    {
                        if (Enum.GetNames(typeof(RankName))[i] == RankName.NoUsed.ToString()) continue;
                        if (Enum.GetNames(typeof(RankName))[i] == RankName.NG.ToString()) continue;
                        if (Convert.ToBoolean(tmprow["判定" + (i + 1).ToString()]))
                        {
                            string strRankName = Enum.GetNames(typeof(RankName))[i];
                            RankName rank;
                            Enum.TryParse<RankName>(strRankName, out rank);
                            tmpcfg._RankCfg.Add(new RankCfg()
                            {
                                RankName = rank,
                                MaxValue = Convert.ToDouble(tmprow[Enum.GetNames(typeof(RankName))[i] + "_上限"]),
                                MinValue = Convert.ToDouble(tmprow[Enum.GetNames(typeof(RankName))[i] + "_下限"]),
                            });
                        }
                    }
                    GlobalTool.RankInforDeltial.Add(tmpcfg);
                }

                GlobalTool.TestItemMaxMinRange.Clear();
                for (int i = 0; i < GlobalTool.RankInforDeltial.Count; i++)
                {
                    GlobalTool.TestItemMaxMinRange.Add(GlobalTool.RankInforDeltial[i]._TestItem, "");
                    double MaxValue = -99999;
                    double MinValue = 9999999999;
                    for (int n = 0; n < GlobalTool.RankInforDeltial[i]._RankCfg.Count; n++)
                    {
                        if (GlobalTool.RankInforDeltial[i]._RankCfg[n].MaxValue > MaxValue)
                            MaxValue = GlobalTool.RankInforDeltial[i]._RankCfg[n].MaxValue;
                        if (GlobalTool.RankInforDeltial[i]._RankCfg[n].MinValue < MinValue)
                            MinValue = GlobalTool.RankInforDeltial[i]._RankCfg[n].MinValue;

                    }
                    GlobalTool.TestItemMaxMinRange[GlobalTool.RankInforDeltial[i]._TestItem] = string.Format("{0}~{1}", new object[] { MinValue, MaxValue });
                }
            }
            catch (Exception exp)
            { }

            try
            {
                GlobalTool.StotageName.Clear();
                GlobalTool.StotageName.Add("NG");
                for (int i = 0; i < GlobalTool.EachRankTable.Keys.ToArray().Length; i++)
                {
                    if (GlobalTool.EachRankTable[GlobalTool.EachRankTable.Keys.ToArray()[i]].Rows.Count > 0)
                    {
                        GlobalTool.StotageName.Add(GlobalTool.SheetAreaCollectIni.LstRankBinBingInfor.Find(t => t._RankName == "项目" + (i + 1)).BinCode);
                    }
                }
            }
            catch
            { }

            try
            {

                GlobalTool.TotalTestItemInfor.Clear();
                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Index" });
                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadRowIndex" });
                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadColIndex" });
                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Station1" });
                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Station2" });
                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "SN" });


                GlobalTool.RightTestItemInfor.Clear();
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Index" });
              
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadRowIndex" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadColIndex" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadSlot" }); // zxf 20250111
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Station" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadType" }); // zxf 20250111
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadFixtureSN" }); // zxf 20250111
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "SN" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Tec" }); // zxf 20241204
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "PinPress" }); // zxf 20241204
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Operation" }); // zxf 20241230
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "StartTime" }); // zxf 20241230
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "EndTime" }); // zxf 20241230

                GlobalTool.LeftTestItemInfor.Clear();
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Index" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadRowIndex" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadColIndex" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadSlot" }); 
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Station" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadType" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "LoadFixtureSN" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "SN" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Tec" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "PinPress" });//add_by_yxg_20250606 
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Operation" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "StartTime" }); 
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "EndTime" });

                string[] nameArray = Enum.GetNames(typeof(NoneCalcItemName));
                for (int i = 0; i < nameArray.Length; i++)
                {
                    GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = nameArray[i] });
                    GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = nameArray[i] });
                    GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = nameArray[i] });
                }
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector1" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector2" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector3" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector4" });

                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector1" });//add_by_yxg_20250606
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector2" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector3" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "Vector4" });

                GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = "FailureCode" });
                GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = "FailureCode" });
                GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = "FailureCode" });

                GlobalTool.CalculationItemCondition.Clear();
                GlobalTool.CalculationItemUserDefName.Clear();
                GlobalTool.CalculationItemUnit.Clear();

                string[] readdata = GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray();
                for (int i = 0; i < readdata.Length; i++)
                {
                    try
                    {
                        string[] infor = readdata[i].Split(',');

                        if (GlobalTool.CalculationItemCondition.ContainsKey(infor[2]) == false)
                        {
                            GlobalTool.CalculationItemCondition.Add(infor[2], Convert.ToBoolean((infor[5])));
                        }

                        if (GlobalTool.CalculationItemUserDefName.ContainsKey(infor[2]) == false)
                        {

                            if (GlobalTool.CurrentTestPlanParameter.IsNeedtoQueryCoSID == false&& GlobalTool.CurrentTestPlanParameter.IsOnlyForWafferToWafferCanCalDelta == false)//Brain 20250411
                            {
                                if (Enum.GetNames(typeof(BiItemName)).ToArray().Contains(infor[2]))
                                {
                                  
                                    continue;
                                }
                            }                           
                            GlobalTool.CalculationItemUserDefName.Add(infor[2], infor[1] == null ? "" : infor[1]);
                            GlobalTool.CalculationItemUnit.Add(infor[2], infor[3] == null ? "" : infor[3]);
                        }
                    }
                    catch (Exception exp)
                    { }
                }

                Dictionary<string, string> NeedJudgeItem = new Dictionary<string, string>();
                for (int i = 0; i < GlobalTool.EachRankTable.Keys.ToArray().Length; i++)
                {
                    for (int j = 0; j < GlobalTool.EachRankTable[GlobalTool.EachRankTable.Keys.ToArray()[i]].Rows.Count; j++)
                    {
                        string ItemName = GlobalTool.EachRankTable[GlobalTool.EachRankTable.Keys.ToArray()[i]].Rows[j]["项目" + (i + 1).ToString()].ToString();
                        if (NeedJudgeItem.ContainsKey(ItemName) == false)
                            NeedJudgeItem.Add(ItemName, "A");
                    }
                }

                try
                {
                    for (int i = 0; i < NeedJudgeItem.Keys.ToArray().Length; i++)
                    {
                        GlobalTool.TotalTestItemInfor.Add(new TestItemInformation() { ShowTestName = NeedJudgeItem.Keys.ToArray()[i] });
                        string SemightName = GlobalTool.GetUserTestNameKey(NeedJudgeItem.Keys.ToArray()[i]);
                        if (Microsoft.VisualBasic.Strings.Right(SemightName, 2) == "_2")
                        {
                            GlobalTool.LeftTestItemInfor.Add(new TestItemInformation() { ShowTestName = NeedJudgeItem.Keys.ToArray()[i] });
                        }
                        else
                        {
                            GlobalTool.RightTestItemInfor.Add(new TestItemInformation() { ShowTestName = NeedJudgeItem.Keys.ToArray()[i] });
                        }
                    }
                }

                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }

                UpDataGridview();

                try
                {
                    GlobalTool.BsRightTestItemInfor.DataSource = GlobalTool.RightTestItemInfor;
                    ((FrmRightTestDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.RightRank)).dataGridView2.DataSource = null;
                    ((FrmRightTestDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.RightRank)).dataGridView2.DataSource = GlobalTool.BsRightTestItemInfor;


                    GlobalTool.BsLeftTestItemInfor.DataSource = GlobalTool.LeftTestItemInfor;
                    ((FrmLeftTestDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.LeftRank)).dataGridView2.DataSource = null;
                    ((FrmLeftTestDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.LeftRank)).dataGridView2.DataSource = GlobalTool.BsLeftTestItemInfor;

                    GlobalTool.BsTotalTestItemInfor.DataSource = GlobalTool.TotalTestItemInfor;
                    ((FrmDataShowTotoalDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.TotalRank)).dataGridView6.DataSource = null;
                    ((FrmDataShowTotoalDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.TotalRank)).dataGridView6.DataSource = GlobalTool.BsTotalTestItemInfor;


                    GlobalTool.BsLeftTestItemInfor.ResetBindings(false);
                    GlobalTool.BsRightTestItemInfor.ResetBindings(false);
                    GlobalTool.BsTotalTestItemInfor.ResetBindings(false);
                }
                catch (Exception exp)
                { }
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

        }
        //private static void UpDataGridview1()
        //{
        //    var DgvFrm = ((FrmAllDataDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.SumData));
        //    if (DgvFrm == null) return;

        //    DgvFrm.dgvRightSumData.Columns.Clear();
        //    DgvFrm.dgvLeftSumData.Columns.Clear();
        //    DgvFrm.dgvTotalSumData.Columns.Clear();

        //    DgvFrm.dgvTotalSumData.Columns.Add(GlobalTool.Col0, GlobalTool.Col0);
        //    DgvFrm.dgvTotalSumData.Columns.Add(GlobalTool.Col1, GlobalTool.Col1);
        //    DgvFrm.dgvTotalSumData.Columns.Add(GlobalTool.Col2, GlobalTool.Col2);
        //    DgvFrm.dgvTotalSumData.Columns.Add(GlobalTool.Col3, GlobalTool.Col3);
        //    DgvFrm.dgvTotalSumData.Columns.Add(GlobalTool.Col4, GlobalTool.Col4);
        //    DgvFrm.dgvTotalSumData.Columns.Add(GlobalTool.Col5, GlobalTool.Col5);

        //    try
        //    {
        //        for (int i = 0; i < GlobalTool.RightTestItemInfor.Count; i++)
        //        {
        //            string name = GlobalTool.RightTestItemInfor[i].ShowTestName;
        //            try
        //            {
        //                var showName1 = GlobalTool.GetUserTestNameKey(name);
        //                if (string.IsNullOrEmpty(showName1))
        //                {
        //                    DgvFrm.dgvRightSumData.Columns.Add(name, name);
        //                }
        //                else
        //                {
        //                    string showName2 = GlobalTool.CalculationItemUserDefName[showName1] + GlobalTool.CalculationItemUnit[showName1];
        //                    DgvFrm.dgvRightSumData.Columns.Add(showName2, showName2);
        //                }
        //            }
        //            catch (Exception exp)
        //            {
        //            }
        //        }

        //    }

        //    catch (Exception exp)
        //    {
        //        GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
        //    }

        //    try
        //    {
        //        for (int i = 0; i < GlobalTool.LeftTestItemInfor.Count; i++)
        //        {
        //            string name = GlobalTool.LeftTestItemInfor[i].ShowTestName;
        //            try
        //            {
        //                var showName1 = GlobalTool.GetUserTestNameKey(name);
        //                if (string.IsNullOrEmpty(showName1))
        //                {
        //                    DgvFrm.dgvLeftSumData.Columns.Add(name, name);
        //                }
        //                else
        //                {
        //                    string showName2 = GlobalTool.CalculationItemUserDefName[showName1] + GlobalTool.CalculationItemUnit[showName1];
        //                    DgvFrm.dgvLeftSumData.Columns.Add(showName2, showName2);
        //                }
        //            }
        //            catch (Exception exp)
        //            {
        //            }

        //        }
        //    }
        //    catch
        //    { }

        //    try
        //    {
        //        WorkFlow.IsDivergeROnly = WorkFlow.JudgeDivergeROnly(GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence);

        //        if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.SkipTestEnable.ToUpper() != "ON")
        //        {
        //            if (WorkFlow.IsDivergeROnly)
        //            {
        //                if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.FFP_H.ToUpper() == "ON" ||
        //                    GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.FFP_V.ToUpper() == "ON")
        //                {
        //                    var name1 = TestItemName.Fh.ToString();
        //                    var name2 = TestItemName.Fv.ToString();
        //                    var name3 = TestItemName.dFh.ToString();
        //                    var name4 = TestItemName.dFv.ToString();
        //                    var name5 = TestItemName.AR.ToString();
        //                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(name1))
        //                    {
        //                        name1 = GlobalTool.CalculationItemUserDefName[name1];
        //                        DgvFrm.dgvTotalSumData.Columns.Add(name1, name1);
        //                    }
        //                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(name2))
        //                    {
        //                        name2 = GlobalTool.CalculationItemUserDefName[name2];
        //                        DgvFrm.dgvTotalSumData.Columns.Add(name2, name2);
        //                    }
        //                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(name3))
        //                    {
        //                        name3 = GlobalTool.CalculationItemUserDefName[name3];
        //                        DgvFrm.dgvTotalSumData.Columns.Add(name3, name3);
        //                    }
        //                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(name4))
        //                    {
        //                        name4 = GlobalTool.CalculationItemUserDefName[name4];
        //                        DgvFrm.dgvTotalSumData.Columns.Add(name4, name4);
        //                    }
        //                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(name5))
        //                    {
        //                        name5 = GlobalTool.CalculationItemUserDefName[name5];
        //                        DgvFrm.dgvTotalSumData.Columns.Add(name5, name5);
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
        //                {
        //                    var name = Enum.GetNames(typeof(TestItemName))[i];
        //                    if (GlobalTool.CalculationItemUserDefName.ContainsKey(name) == false) continue;
        //                    var name1 = GlobalTool.CalculationItemUserDefName[name];
        //                    DgvFrm.dgvTotalSumData.Columns.Add(name1, name1);
        //                }
        //            }
        //        }

        //        if (GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.SkipTestEnable.ToUpper() != "ON")
        //        {
        //            for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
        //            {
        //                var name = Enum.GetNames(typeof(TestItemName))[i];
        //                //if (name == TestItemName.SERation.ToString()) continue; // zxf
        //                //if (name == TestItemName.PfRation.ToString()) continue;
        //                //if (name == TestItemName.DITH.ToString()) continue;
        //                if (GlobalTool.CalculationItemUserDefName.ContainsKey(name + "_2") == false) continue;
        //                var name1 = GlobalTool.CalculationItemUserDefName[name + "_2"];
        //                DgvFrm.dgvTotalSumData.Columns.Add(name1, name1);
        //            }
        //        }
        //    }
        //    catch (Exception exp)
        //    { }

        //}

        private static void UpDataGridview()
        {
            var DgvFrm = ((FrmAllDataDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.SumData));
            if (DgvFrm == null) return;

            List<DataGridViewTextBoxColumn> TotalColumnList = new List<DataGridViewTextBoxColumn>();
            List<DataGridViewTextBoxColumn> RightColumnList = new List<DataGridViewTextBoxColumn>();
            List<DataGridViewTextBoxColumn> LeftColumnList = new List<DataGridViewTextBoxColumn>();

            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col0, HeaderText = GlobalTool.Col0 });
            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col1, HeaderText = GlobalTool.Col1 });
            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col2, HeaderText = GlobalTool.Col2 });
            //TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col21, HeaderText = GlobalTool.Col21 });
            //TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col22, HeaderText = GlobalTool.Col22 });
            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col3, HeaderText = GlobalTool.Col3 });
            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col4, HeaderText = GlobalTool.Col4 });
            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = GlobalTool.Col5, HeaderText = GlobalTool.Col5 });

            try
            {
                for (int i = 0; i < GlobalTool.RightTestItemInfor.Count; i++)
                {
                    string name = GlobalTool.RightTestItemInfor[i].ShowTestName;
                    try
                    {
                        var showName1 = GlobalTool.GetUserTestNameKey(name);
                        if (string.IsNullOrEmpty(showName1))
                        {
                            RightColumnList.Add(new DataGridViewTextBoxColumn() { Name = name, HeaderText = name });
                        }
                        else
                        {
                            string showName2 = GlobalTool.CalculationItemUserDefName[showName1] + GlobalTool.CalculationItemUnit[showName1];
                            RightColumnList.Add(new DataGridViewTextBoxColumn() { Name = showName2, HeaderText = showName2 });
                        }
                    }
                    catch (Exception exp)
                    {
                    }
                }
            }

            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }

            try
            {
                for (int i = 0; i < GlobalTool.LeftTestItemInfor.Count; i++)
                {
                    string name = GlobalTool.LeftTestItemInfor[i].ShowTestName;
                    try
                    {
                        var showName1 = GlobalTool.GetUserTestNameKey(name);
                        if (string.IsNullOrEmpty(showName1))
                        {
                            LeftColumnList.Add(new DataGridViewTextBoxColumn() { Name = name, HeaderText = name });
                        }
                        else
                        {
                            string showName2 = GlobalTool.CalculationItemUserDefName[showName1] + GlobalTool.CalculationItemUnit[showName1];
                            LeftColumnList.Add(new DataGridViewTextBoxColumn() { Name = showName2, HeaderText = showName2 });
                        }
                    }
                    catch (Exception exp)
                    {
                    }
                }
            }
            catch
            { }

            try
            {
                WorkFlow.IsDivergeROnly = WorkFlow.JudgeDivergeROnly(GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence);
                if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.SkipTestEnable.ToUpper() != "ON")
                {
                    if (WorkFlow.IsDivergeROnly)
                    {
                        if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.FFP_H.ToUpper() == "ON" ||
                            GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.FFP_V.ToUpper() == "ON")
                        {
                            var name1 = TestItemName.Fh.ToString();
                            var name2 = TestItemName.Fv.ToString();
                            var name3 = TestItemName.dFh.ToString();
                            var name4 = TestItemName.dFv.ToString();
                            var name5 = TestItemName.AR.ToString();
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name1))
                            {
                                name1 = GlobalTool.CalculationItemUserDefName[name1];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name1, HeaderText = name1 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name2))
                            {
                                name2 = GlobalTool.CalculationItemUserDefName[name2];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name2, HeaderText = name2 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name3))
                            {
                                name3 = GlobalTool.CalculationItemUserDefName[name3];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name3, HeaderText = name3 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name4))
                            {
                                name4 = GlobalTool.CalculationItemUserDefName[name4];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name4, HeaderText = name4 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name5))
                            {
                                name5 = GlobalTool.CalculationItemUserDefName[name5];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name5, HeaderText = name5 });
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                        {
                            var name = Enum.GetNames(typeof(TestItemName))[i];
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name) == false) continue;

                            if (!CheckTestItemEnable(GlobalTool.CurrentTestPlanParameter, name)) continue;

                            var name1 = GlobalTool.CalculationItemUserDefName[name];
                            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name1, HeaderText = name1 });
                        }
                    }
                }
                WorkFlow.IsDivergeLOnly = WorkFlow.JudgeDivergeROnly(GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence);
                if (GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.SkipTestEnable.ToUpper() != "ON")
                {
                    if (WorkFlow.IsDivergeLOnly)
                    {
                        if (GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.FFP_H.ToUpper() == "ON" ||
                            GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.FFP_V.ToUpper() == "ON")
                        {
                            var name1 = TestItemName.Fh.ToString();
                            var name2 = TestItemName.Fv.ToString();
                            var name3 = TestItemName.dFh.ToString();
                            var name4 = TestItemName.dFv.ToString();
                            var name5 = TestItemName.AR.ToString();
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name1 + "_2"))
                            {
                                name1 = GlobalTool.CalculationItemUserDefName[name1 + "_2"];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name1, HeaderText = name1 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name2 + "_2"))
                            {
                                name2 = GlobalTool.CalculationItemUserDefName[name2 + "_2"];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name2, HeaderText = name2 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name3 + "_2"))
                            {
                                name3 = GlobalTool.CalculationItemUserDefName[name3 + "_2"];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name3, HeaderText = name3 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name4 + "_2"))
                            {
                                name4 = GlobalTool.CalculationItemUserDefName[name4 + "_2"];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name4, HeaderText = name4 });
                            }
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name5 + "_2"))
                            {
                                name5 = GlobalTool.CalculationItemUserDefName[name5 + "_2"];
                                TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name5, HeaderText = name5 });
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                        {
                            var name = Enum.GetNames(typeof(TestItemName))[i];
                            //if (name == TestItemName.SERation.ToString()) continue; // zxf
                            //if (name == TestItemName.PfRation.ToString()) continue;
                            //if (name == TestItemName.DITH.ToString()) continue;
                            if (GlobalTool.CalculationItemUserDefName.ContainsKey(name + "_2") == false) continue;

                            if (!CheckTestItemEnable(GlobalTool.CurrentTestPlanParameter, name + "_2")) continue;

                            var name1 = GlobalTool.CalculationItemUserDefName[name + "_2"];
                            TotalColumnList.Add(new DataGridViewTextBoxColumn() { Name = name1, HeaderText = name1 });
                        }

                    }
                }
            }
            catch (Exception exp)
            { }

            FrmRunStatusBar runningBar = new FrmRunStatusBar("加载测试项目", "正在加载测试项目，请稍等……");
            runningBar.BackColor = Color.White;
            runningBar.UserCustomEvent += (obj) =>
            {
                try
                {
                    DgvFrm.Invoke(new Action(() =>
                    {
                        DgvFrm.dgvTotalSumData.Columns.Clear();
                        DgvFrm.dgvRightSumData.Columns.Clear();
                        DgvFrm.dgvLeftSumData.Columns.Clear();

                        DgvAddList(DgvFrm.dgvTotalSumData, TotalColumnList);
                        DgvAddList(DgvFrm.dgvRightSumData, RightColumnList);
                        DgvAddList(DgvFrm.dgvLeftSumData, LeftColumnList);

                    }));
                }
                catch (Exception ex)
                {
                    //    MyMessageBox.Show(ex.Message);
                }
            };
            runningBar.ShowDialog();
        }

        public static void DgvAddList(DataGridView Dgv, List<DataGridViewTextBoxColumn> ColumnList)
        {
            if (Dgv != null)
            {
                List<DataGridViewTextBoxColumn> value = new List<DataGridViewTextBoxColumn>();
                int Span = 100;
                int count = (int)Math.Ceiling((double)ColumnList.Count / Span);
                Dgv.Invoke(new Action(() =>
                {
                    for (int i = 0; i < count; i++)
                    {
                        Application.DoEvents();
                        value.Clear();
                        for (int j = 0; j < Span; j++)
                        {
                            if (i * Span + j >= ColumnList.Count) break;
                            value.Add(ColumnList[i * Span + j]);
                        }
                        Dgv.Columns.AddRange(value.ToArray());
                    }
                }));
            }

        }


        public static bool IsRecalulateTotalSum = false;

        public static Dictionary<string, double> ReCalculationItem = new Dictionary<string, double>();

        public static void ReCalAlgorithm(ref cPartInformation tmp, DATAStation Wst)
        {
            ReCalculationItem.Clear();
            IsRecalulateTotalSum = true;

            try
            {
                Algorithm_New algTem = new Algorithm_New();
                algTem.InitialDataFormat(GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray());
                algTem.WorkType = Wst;
                string TestWstName = "A";
                var CalItemDic = new Dictionary<string, double>();
                switch (Wst)
                {
                    case DATAStation.RightStage:
                        {

                            CalItemDic = tmp.RightCalculationItem;
                            TestWstName = tmp.RightTestStationName;

                            algTem.WstStation = TestWstName == "A" ? WorkStation.RightStageA : WorkStation.RightStageB;


                            #region LIV   

                            if (tmp.RightLIVCurrentData != null && tmp.RightLIVCurrentData.Count > 0)
                            {
                                algTem.CurrentData = tmp.RightLIVCurrentData;
                                algTem.PowerData = tmp.RightLIVPDData;
                                algTem.RearPowerData = tmp.RightLIVRearPDData;
                                algTem.VoltageData = tmp.RightLIVVoltData;
                                algTem.LIV_EACurData = tmp.RightLIVEACurData;
                                algTem.RdList = tmp.RightRdList;
                                algTem.SeList = tmp.RightSeList;
                                algTem.BackRdList = tmp.RightRearRdList;
                                algTem.BackSeList = tmp.RightRearSeList;

                                algTem.LIVTestCalIth(1);
                                algTem.LIVTestCalIth2(1);
                                algTem.LIVTestCal(1);
                                algTem.LIVTestCalIthFine(1);

                            }

                            if (tmp.RightLIVCurrentData2 != null && tmp.RightLIVCurrentData2.Count > 0)
                            {
                                algTem.CurrentData = tmp.RightLIVCurrentData2;
                                algTem.PowerData = tmp.RightLIVPDData2;
                                algTem.RearPowerData = tmp.RightLIVRearPDData2;
                                algTem.VoltageData = tmp.RightLIVVoltData2;
                                algTem.LIV_EACurData = tmp.RightLIVEACurData2;
                                algTem.RdList = tmp.RightRdList2;
                                algTem.SeList = tmp.RightSeList2;
                                algTem.BackRdList = tmp.RightRearRdList2;
                                algTem.BackSeList = tmp.RightRearSeList2;
                                algTem.LIVTestCalIth(2);
                                algTem.LIVTestCalIth2(2);
                                algTem.LIVTestCal(2);
                            }

                            if (tmp.RightLIVCurrentData3 != null && tmp.RightLIVCurrentData3.Count > 0)
                            {
                                algTem.CurrentData = tmp.RightLIVCurrentData3;
                                algTem.PowerData = tmp.RightLIVPDData3;
                                algTem.RearPowerData = tmp.RightLIVRearPDData3;
                                algTem.VoltageData = tmp.RightLIVVoltData3;
                                algTem.LIV_EACurData = tmp.RightLIVEACurData3;
                                algTem.RdList = tmp.RightRdList3;
                                algTem.SeList = tmp.RightSeList3;
                                algTem.BackRdList = tmp.RightRearRdList3;
                                algTem.BackSeList = tmp.RightRearSeList3;
                                algTem.LIVTestCalIth(3);
                                algTem.LIVTestCalIth2(3);
                                algTem.LIVTestCal(3);
                            }

                            if (tmp.RightLIVCurrentData4 != null && tmp.RightLIVCurrentData4.Count > 0)
                            {
                                algTem.CurrentData = tmp.RightLIVCurrentData4;
                                algTem.PowerData = tmp.RightLIVPDData4;
                                algTem.RearPowerData = tmp.RightLIVRearPDData4;
                                algTem.VoltageData = tmp.RightLIVVoltData4;
                                algTem.LIV_EACurData = tmp.RightLIVEACurData4;
                                algTem.RdList = tmp.RightRdList4;
                                algTem.SeList = tmp.RightSeList4;
                                algTem.BackRdList = tmp.RightRearRdList4;
                                algTem.BackSeList = tmp.RightRearSeList4;
                                algTem.LIVTestCalIth(4);
                                algTem.LIVTestCalIth2(4);
                                algTem.LIVTestCal(4);
                            }

                            if (tmp.RightEACurrentData != null && tmp.RightEACurrentData.Count > 0)
                            {
                                algTem.PD_EACurrentData = tmp.RightEACurrentData;
                                algTem.PD_EAPowerData = tmp.RightEAPDData;
                                algTem.PD_EAPo_dBmData = tmp.RightEAPDData.Select(x => 10 * Math.Log10(x)).ToList();
                                algTem.PD_EARearPowerData = tmp.RightEARearPDData;
                                algTem.PD_EARmData = tmp.RightEARdData;
                                algTem.PD_EAAttData = tmp.RightEAATTData;
                                algTem.PD_EADexData = tmp.RightEASeData;
                                algTem.PD_EAVoltageData = tmp.RightEAVoltData;
                                algTem.EATestCal(1);
                            }

                            if (tmp.RightEACurrentData2 != null && tmp.RightEACurrentData2.Count > 0)
                            {
                                algTem.PD_EACurrentData = tmp.RightEACurrentData2;
                                algTem.PD_EAPowerData = tmp.RightEAPDData2;
                                algTem.PD_EAPo_dBmData = tmp.RightEAPDData2.Select(x => 10 * Math.Log10(x)).ToList();
                                algTem.PD_EARearPowerData = tmp.RightEARearPDData2;
                                algTem.PD_EARmData = tmp.RightEARdData2;
                                algTem.PD_EAAttData = tmp.RightEAATTData2;
                                algTem.PD_EADexData = tmp.RightEASeData2;
                                algTem.PD_EAVoltageData = tmp.RightEAVoltData2;
                                algTem.EATestCal(2);
                            }

                            if (tmp.RightEACurrentData3 != null && tmp.RightEACurrentData3.Count > 0)
                            {
                                algTem.PD_EACurrentData = tmp.RightEACurrentData3;
                                algTem.PD_EAPowerData = tmp.RightEAPDData3;
                                algTem.PD_EAPo_dBmData = tmp.RightEAPDData3.Select(x => 10 * Math.Log10(x)).ToList();
                                algTem.PD_EARearPowerData = tmp.RightEARearPDData3;
                                algTem.PD_EARmData = tmp.RightEARdData3;
                                algTem.PD_EAAttData = tmp.RightEAATTData3;
                                algTem.PD_EADexData = tmp.RightEASeData3;
                                algTem.PD_EAVoltageData = tmp.RightEAVoltData3;
                                algTem.EATestCal(3);
                            }

                            if (tmp.RightSOACurrentData != null && tmp.RightSOACurrentData.Count > 0)
                            {
                                algTem.SOA_CurrentData = tmp.RightSOACurrentData;
                                algTem.SOA_PowerData = tmp.RightSOAPDData;
                                algTem.SOA_RearPowerData = tmp.RightSOARearPDData;
                                algTem.SOA_VoltageData = tmp.RightSOAVoltData;
                                algTem.SOATestCal(1);
                            }

                            if (tmp.RightSOACurrentData2 != null && tmp.RightSOACurrentData2.Count > 0)
                            {
                                algTem.SOA_CurrentData = tmp.RightSOACurrentData2;
                                algTem.SOA_PowerData = tmp.RightSOAPDData2;
                                algTem.SOA_RearPowerData = tmp.RightSOARearPDData2;
                                algTem.SOA_VoltageData = tmp.RightSOAVoltData2;
                                algTem.SOATestCal(2);
                            }

                            if (tmp.RightSOACurrentData3 != null && tmp.RightSOACurrentData3.Count > 0)
                            {
                                algTem.SOA_CurrentData = tmp.RightSOACurrentData3;
                                algTem.SOA_PowerData = tmp.RightSOAPDData3;
                                algTem.SOA_RearPowerData = tmp.RightSOARearPDData3;
                                algTem.SOA_VoltageData = tmp.RightSOAVoltData3;
                                algTem.SOATestCal(3);
                            }

                            #endregion

                            #region OSA

                            if (tmp.RightFixtumWLData != null && tmp.RightFixtumWLData.Count > 0)
                            {
                                for (int i = 0; i < tmp.RightFixtumWLData.Count; i++)
                                {
                                    if (tmp.RightFixtumWLData[i] == null || tmp.RightFixtumWLData[i].Count <= 0) continue;
                                    CalOSAItem(tmp.RightFixtumWLData[i].ToArray(), tmp.RightFixtumPowerData[i].ToArray(), i, Wst);
                                }
                            }

                            #endregion

                            break;

                        }

                    case DATAStation.LeftStage:
                        {
                            CalItemDic = tmp.LeftCalculationItem;
                            TestWstName = tmp.LeftTestStationName;

                            algTem.WstStation = TestWstName == "A" ? WorkStation.LeftStageA : WorkStation.LeftStageB;

                            #region LIV   

                            if (tmp.LeftLIVCurrentData != null && tmp.LeftLIVCurrentData.Count > 0)
                            {
                                algTem.CurrentData = tmp.LeftLIVCurrentData;
                                algTem.PowerData = tmp.LeftLIVPDData;
                                algTem.RearPowerData = tmp.LeftLIVRearPDData;
                                algTem.VoltageData = tmp.LeftLIVVoltData;
                                algTem.LIV_EACurData = tmp.LeftLIVEACurData;
                                algTem.RdList = tmp.LeftRdList;
                                algTem.SeList = tmp.LeftSeList;
                                algTem.BackRdList = tmp.LeftRearRdList;
                                algTem.BackSeList = tmp.LeftRearSeList;
                                algTem.LIVTestCalIth(1);
                                algTem.LIVTestCalIth2(1);
                                algTem.LIVTestCal(1);
                                algTem.LIVTestCalIthFine(1);


                            }

                            if (tmp.LeftLIVCurrentData2 != null && tmp.LeftLIVCurrentData2.Count > 0)
                            {
                                algTem.CurrentData = tmp.LeftLIVCurrentData2;
                                algTem.PowerData = tmp.LeftLIVPDData2;
                                algTem.RearPowerData = tmp.LeftLIVRearPDData2;
                                algTem.VoltageData = tmp.LeftLIVVoltData2;
                                algTem.LIV_EACurData = tmp.LeftLIVEACurData2;
                                algTem.RdList = tmp.LeftRdList2;
                                algTem.SeList = tmp.LeftSeList2;
                                algTem.BackRdList = tmp.LeftRearRdList2;
                                algTem.BackSeList = tmp.LeftRearSeList2;

                                algTem.LIVTestCalIth2(2);
                                algTem.LIVTestCal(2);
                            }

                            if (tmp.LeftLIVCurrentData3 != null && tmp.LeftLIVCurrentData3.Count > 0)
                            {
                                algTem.CurrentData = tmp.LeftLIVCurrentData3;
                                algTem.PowerData = tmp.LeftLIVPDData3;
                                algTem.RearPowerData = tmp.LeftLIVRearPDData3;
                                algTem.VoltageData = tmp.LeftLIVVoltData3;
                                algTem.LIV_EACurData = tmp.LeftLIVEACurData3;
                                algTem.RdList = tmp.LeftRdList3;
                                algTem.SeList = tmp.LeftSeList3;
                                algTem.BackRdList = tmp.LeftRearRdList3;
                                algTem.BackSeList = tmp.LeftRearSeList3;

                                algTem.LIVTestCalIth2(3);
                                algTem.LIVTestCal(3);
                            }

                            if (tmp.LeftLIVCurrentData4 != null && tmp.LeftLIVCurrentData4.Count > 0)
                            {
                                algTem.CurrentData = tmp.LeftLIVCurrentData4;
                                algTem.PowerData = tmp.LeftLIVPDData4;
                                algTem.RearPowerData = tmp.LeftLIVRearPDData4;
                                algTem.VoltageData = tmp.LeftLIVVoltData4;
                                algTem.LIV_EACurData = tmp.LeftLIVEACurData4;
                                algTem.RdList = tmp.LeftRdList4;
                                algTem.SeList = tmp.LeftSeList4;
                                algTem.BackRdList = tmp.LeftRearRdList4;
                                algTem.BackSeList = tmp.LeftRearSeList4;

                                algTem.LIVTestCalIth2(4);
                                algTem.LIVTestCal(4);
                            }

                            if (tmp.LeftEACurrentData != null && tmp.LeftEACurrentData.Count > 0)
                            {
                                algTem.PD_EACurrentData = tmp.LeftEACurrentData;
                                algTem.PD_EAPowerData = tmp.LeftEAPDData;
                                algTem.PD_EAPo_dBmData = tmp.LeftEAPDData.Select(x => 10 * Math.Log10(x)).ToList();
                                algTem.PD_EARearPowerData = tmp.LeftEARearPDData;
                                algTem.PD_EARmData = tmp.LeftEARdData;
                                algTem.PD_EAAttData = tmp.LeftEAATTData;
                                algTem.PD_EADexData = tmp.LeftEASeData;
                                algTem.PD_EAVoltageData = tmp.LeftEAVoltData;
                                algTem.EATestCal(1);
                            }

                            if (tmp.LeftEACurrentData2 != null && tmp.LeftEACurrentData2.Count > 0)
                            {
                                algTem.PD_EACurrentData = tmp.LeftEACurrentData2;
                                algTem.PD_EAPowerData = tmp.LeftEAPDData2;
                                algTem.PD_EAPo_dBmData = tmp.LeftEAPDData2.Select(x => 10 * Math.Log10(x)).ToList();
                                algTem.PD_EARearPowerData = tmp.LeftEARearPDData2;
                                algTem.PD_EARmData = tmp.LeftEARdData2;
                                algTem.PD_EAAttData = tmp.LeftEAATTData2;
                                algTem.PD_EADexData = tmp.LeftEASeData2;
                                algTem.PD_EAVoltageData = tmp.LeftEAVoltData2;
                                algTem.EATestCal(2);
                            }

                            if (tmp.LeftEACurrentData3 != null && tmp.LeftEACurrentData3.Count > 0)
                            {
                                algTem.PD_EACurrentData = tmp.LeftEACurrentData3;
                                algTem.PD_EAPowerData = tmp.LeftEAPDData3;
                                algTem.PD_EAPo_dBmData = tmp.LeftEAPDData3.Select(x => 10 * Math.Log10(x)).ToList();
                                algTem.PD_EARearPowerData = tmp.LeftEARearPDData3;
                                algTem.PD_EARmData = tmp.LeftEARdData3;
                                algTem.PD_EAAttData = tmp.LeftEAATTData3;
                                algTem.PD_EADexData = tmp.LeftEASeData3;
                                algTem.PD_EAVoltageData = tmp.LeftEAVoltData3;
                                algTem.EATestCal(3);
                            }

                            if (tmp.LeftSOACurrentData != null && tmp.LeftSOACurrentData.Count > 0)
                            {
                                algTem.SOA_CurrentData = tmp.LeftSOACurrentData;
                                algTem.SOA_PowerData = tmp.LeftSOAPDData;
                                algTem.SOA_RearPowerData = tmp.LeftSOARearPDData;
                                algTem.SOA_VoltageData = tmp.LeftSOAVoltData;
                                algTem.SOATestCal(1);
                            }

                            if (tmp.LeftSOACurrentData2 != null && tmp.LeftSOACurrentData2.Count > 0)
                            {
                                algTem.SOA_CurrentData = tmp.LeftSOACurrentData2;
                                algTem.SOA_PowerData = tmp.LeftSOAPDData2;
                                algTem.SOA_RearPowerData = tmp.LeftSOARearPDData2;
                                algTem.SOA_VoltageData = tmp.LeftSOAVoltData2;
                                algTem.SOATestCal(2);
                            }

                            if (tmp.LeftSOACurrentData3 != null && tmp.LeftSOACurrentData3.Count > 0)
                            {
                                algTem.SOA_CurrentData = tmp.LeftSOACurrentData3;
                                algTem.SOA_PowerData = tmp.LeftSOAPDData3;
                                algTem.SOA_RearPowerData = tmp.LeftSOARearPDData3;
                                algTem.SOA_VoltageData = tmp.LeftSOAVoltData3;
                                algTem.SOATestCal(3);
                            }

                            #endregion

                            #region OSA

                            if (tmp.LeftFixtumWLData != null && tmp.LeftFixtumWLData.Count > 0)
                            {
                                for (int i = 0; i < tmp.LeftFixtumWLData.Count; i++)
                                {
                                    if (tmp.LeftFixtumWLData[i] == null || tmp.LeftFixtumWLData[i].Count <= 0) continue;
                                    CalOSAItem(tmp.LeftFixtumWLData[i].ToArray(), tmp.LeftFixtumPowerData[i].ToArray(), i, Wst);
                                }
                            }

                            #endregion
                            break;
                        }
                }

               
                //补偿
                foreach (var t in ReCalculationItem)
                {
                    string ItemName = t.Key;

                    double B = 0;
                    double K = 1;
                    double K1 = 1;
                    double B1 = 0;
                    try
                    {
                        TestItemCorrelation TmpCorre = CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                        if (TmpCorre != null)
                        {
                            if (TestWstName == "A")
                            {
                                B = TmpCorre.BCorrelationB;
                                K = TmpCorre.BCorrelationK;
                            }
                            else
                            {
                                B = TmpCorre.ACorrelationB;
                                K = TmpCorre.ACorrelationK;
                            }
                        }

                        GlobleCorrelation Tmp1 = GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[ItemName]);
                        if (Tmp1 != null)
                        {
                            if (TestWstName == "A")
                            {
                                B1 = Tmp1.BCorrelationB;
                                K1 = Tmp1.BCorrelationK;
                            }
                            else
                            {
                                B1 = Tmp1.CorrelationB;
                                K1 = Tmp1.CorrelationK;
                            }
                        }
                    }
                    catch
                    {
                    }

                    if (CalItemDic.ContainsKey(t.Key))
                    {
                        CalItemDic[t.Key] = (K1 * t.Value + B1) * K + B;
                    }
                  
                }
            }
            catch (Exception ex)
            { }

            IsRecalulateTotalSum = false;
        }

        public static void ReCalRationItem(ref cPartInformation tmp)
        {
            try
            {
                /* zxf
                if (GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA < GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA)
                {
                    tmp.RightCalculationItem[TestItemName.SERation.ToString()] = Math.Round(tmp.LeftCalculationItem[TestItemName.SE1.ToString() + "_2"] / tmp.RightCalculationItem[TestItemName.SE1.ToString()], 6);
                    tmp.RightCalculationItem[TestItemName.PfRation.ToString()] = Math.Round(tmp.LeftCalculationItem[TestItemName.Pf1.ToString() + "_2"] / tmp.RightCalculationItem[TestItemName.Pf1.ToString()], 6);
                    tmp.RightCalculationItem[TestItemName.DITH.ToString()] = Math.Round(tmp.LeftCalculationItem[TestItemName.Ith2P.ToString() + "_2"] - tmp.RightCalculationItem[TestItemName.Ith2P.ToString()], 6);
                }
                else
                {
                    tmp.RightCalculationItem[TestItemName.SERation.ToString()] = Math.Round(tmp.RightCalculationItem[TestItemName.SE1.ToString()] / tmp.LeftCalculationItem[TestItemName.SE1.ToString() + "_2"], 6);
                    tmp.RightCalculationItem[TestItemName.PfRation.ToString()] = Math.Round(tmp.RightCalculationItem[TestItemName.Pf1.ToString()] / tmp.LeftCalculationItem[TestItemName.Pf1.ToString() + "_2"], 6);
                    tmp.RightCalculationItem[TestItemName.DITH.ToString()] = Math.Round(tmp.RightCalculationItem[TestItemName.Ith2P.ToString()] - tmp.LeftCalculationItem[TestItemName.Ith2P.ToString() + "_2"], 6);
                }

                if (GlobalTool.CalculationItemUserDefName.ContainsKey(TestItemName.DITH.ToString()))
                {
                    TestItemCorrelation TmpCorre = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[TestItemName.DITH.ToString()]);
                    GlobleCorrelation TmpCorre1 = GlobalTool.GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[TestItemName.DITH.ToString()]);
                    double K1 = 1;
                    double B1 = 0;
                    double K = 1;
                    double B = 0;
                    if (TmpCorre1 != null)
                    {
                        if (tmp.RightTestStationName == "A")
                        {
                            K1 = TmpCorre1.CorrelationK;
                            B1 = TmpCorre1.CorrelationB;
                        }
                        else
                        {
                            K1 = TmpCorre1.BCorrelationK;
                            B1 = TmpCorre1.BCorrelationB;
                        }
                    }
                    if (TmpCorre != null)
                    {
                        if (tmp.RightTestStationName == "A")
                        {
                            K = TmpCorre.ACorrelationK;
                            B = TmpCorre.ACorrelationB;
                        }
                        else
                        {
                            K = TmpCorre.BCorrelationK;
                            B = TmpCorre.BCorrelationB;
                        }

                    }
                    tmp.RightCalculationItem[TestItemName.DITH.ToString()] = (K1 * tmp.RightCalculationItem[TestItemName.DITH.ToString()] + B1) * K + B;

                }
                if (GlobalTool.CalculationItemUserDefName.ContainsKey(TestItemName.SERation.ToString()))
                {
                    TestItemCorrelation TmpCorre = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[TestItemName.SERation.ToString()]);
                    GlobleCorrelation TmpCorre1 = GlobalTool.GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[TestItemName.SERation.ToString()]);
                    double K1 = 1;
                    double B1 = 0;
                    double K = 1;
                    double B = 0;
                    if (TmpCorre1 != null)
                    {
                        if (tmp.RightTestStationName == "A")
                        {
                            K1 = TmpCorre1.CorrelationK;
                            B1 = TmpCorre1.CorrelationB;
                        }
                        else
                        {
                            K1 = TmpCorre1.BCorrelationK;
                            B1 = TmpCorre1.BCorrelationB;
                        }
                    }
                    if (TmpCorre != null)
                    {
                        if (tmp.RightTestStationName == "A")
                        {
                            K = TmpCorre.ACorrelationK;
                            B = TmpCorre.ACorrelationB;
                        }
                        else
                        {
                            K = TmpCorre.BCorrelationK;
                            B = TmpCorre.BCorrelationB;
                        }
                    }
                    tmp.RightCalculationItem[TestItemName.SERation.ToString()] = (K1 * tmp.RightCalculationItem[TestItemName.SERation.ToString()] + B1) * K + B;

                }
                if (GlobalTool.CalculationItemUserDefName.ContainsKey(TestItemName.PfRation.ToString()))
                {
                    TestItemCorrelation TmpCorre = GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[TestItemName.PfRation.ToString()]);
                    GlobleCorrelation TmpCorre1 = GlobalTool.GlobleCorrelations.Find(e => e.TestItemName == GlobalTool.CalculationItemUserDefName[TestItemName.PfRation.ToString()]);
                    double K1 = 1;
                    double B1 = 0;
                    double K = 1;
                    double B = 0;
                    if (TmpCorre1 != null)
                    {
                        if (tmp.RightTestStationName == "A")
                        {
                            K1 = TmpCorre1.CorrelationK;
                            B1 = TmpCorre1.CorrelationB;
                        }
                        else
                        {
                            K1 = TmpCorre1.BCorrelationK;
                            B1 = TmpCorre1.BCorrelationB;
                        }
                    }
                    if (TmpCorre != null)
                    {
                        if (tmp.RightTestStationName == "A")
                        {
                            K = TmpCorre.ACorrelationK;
                            B = TmpCorre.ACorrelationB;
                        }
                        else
                        {
                            K = TmpCorre.BCorrelationK;
                            B = TmpCorre.BCorrelationB;
                        }
                    }
                    tmp.RightCalculationItem[TestItemName.PfRation.ToString()] = (K1 * tmp.RightCalculationItem[TestItemName.PfRation.ToString()] + B1) * K + B;

                }
                */
            }
            catch
            { }
        }

        public static string GetLocalFile(byte[] filewritebyte, string FileName, string filetype = ".xml")
        {
            try
            {
                System.IO.DirectoryInfo MainDir = new System.IO.DirectoryInfo(Application.StartupPath + "\\Temp");
                MainDir.Create();
                if (System.IO.File.Exists(MainDir + "\\" + FileName + filetype) == true)
                    System.IO.File.Delete(MainDir + "\\" + FileName + filetype);
                using (System.IO.FileStream fs = new System.IO.FileStream(MainDir + "\\" + FileName + filetype, System.IO.FileMode.OpenOrCreate))
                {
                    fs.Write(filewritebyte, 0, filewritebyte.Length);
                }
                return MainDir + "\\" + FileName + filetype;
            }
            catch
            { }
            return "";
        }

        public static bool UpDateReCalTestPlan(string TestPlanPath)
        {
            try
            {
                if (!IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref GlobalTool.CurrentTestPlanParameter, TestPlanPath))
                {
                    return false;
                }

                RelativeCorrelationCfg correlationTemp = new RelativeCorrelationCfg();
                if (!IAutomationDevice.mGlobal.ToTryLoad<RelativeCorrelationCfg>(ref correlationTemp, GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile))
                {
                    if (MyMessageBox.Show("测试项目校准文件获取失败，是否创建新文件？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        IAutomationDevice.mGlobal.TryToSave<RelativeCorrelationCfg>(correlationTemp, GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile);
                    }
                }

                GlobalTool.CurrentTestPlanParameter.RelativeCorrelation = correlationTemp;

                if (GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation == null || GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Count <= 0)
                {
                    for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                    {
                        GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Add(new TestItemCorrelation() { TestItemName = Enum.GetNames(typeof(TestItemName))[i] });
                    }
                    for (int i = 0; i < Enum.GetNames(typeof(TestItemName)).Length; i++)
                    {
                        GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.TotalItemCorrelation.Add(new TestItemCorrelation() { TestItemName = Enum.GetNames(typeof(TestItemName))[i] + "_2" });
                    }
                }

                if (GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting == null || GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Count <= 0)
                {
                    GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting = new List<PdSeedBindStation>()
                        {
                            new PdSeedBindStation(){Station = DATAStationAB.RightStageA},
                            new PdSeedBindStation(){Station = DATAStationAB.LeftStageA},
                        };
                }

                if (!IAutomationDevice.mGlobal.ToTryLoad<List<GlobleCorrelation>>(ref GlobalTool.GlobleCorrelations, GlobalTool.Path_GlobleCorrelations))
                {
                    //MyMessageBox.Show("全局补偿文件获取失败！路径：" + GlobalTool.Path_GlobleCorrelations);
                    GlobalTool.GlobleCorrelations = new List<GlobleCorrelation>();
                }

                return true;

            }
            catch (Exception exp)
            {
                MyMessageBox.Show(exp.Message); return false;
            }
        }


        public static string GetTestPlanByOracleDB(string barcode, string CodeEndStr)
        {
            string GetTestPlanName = "";
            if (!GlobalTool.EquipSetting.IsOracleDataBaseEnable) return GetTestPlanName;
            try
            {
                //数据库获取信息
                DbHelperOracle.connectionString = GlobalTool.EquipSetting.OracleDataBaseConStr;
                string sqlString = " SELECT CT_PARAMETER_CGW,CT_PARAMETER_CGW_BD,CT_PARAMETER_CGW_BY,CT_PARAMETER_CGW_BT,CT_PARAMETER_CGW_TR FROM yjuser.GDINFO " +
                                   "GD LEFT JOIN yjuser.SHEBZ SBZ ON GD.SHEBZID_FK = SBZ.SHEBZID " +
                                   "LEFT JOIN yjuser.SHEBEI SB ON SBZ.DEVICENO = SB.SHEBMC " +
                                   "WHERE GD.BIAOS = 'Y' AND SHEBBS = '正常' " +
                                   "AND SBZ.DEVICENO = :DEVICENO AND GD.WAFERNO = :WAFERNO ";

                OracleParameter[] ParaArray = new OracleParameter[]
                {
                        new OracleParameter(":DEVICENO",STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo),
                        new OracleParameter(":WAFERNO",barcode)
                };

                DataSet dt = DbHelperOracle.Query(sqlString, ParaArray);

                string CGW = "";
                string _BD = "";
                string _BT = "";
                string _BY = "";
                string _TR = "";
                if (dt.Tables[0].Rows.Count > 0)
                {
                    CGW = dt.Tables[0].Rows[0][0].ToString();
                    _BD = dt.Tables[0].Rows[0][1].ToString();
                    _BT = dt.Tables[0].Rows[0][2].ToString();
                    _BY = dt.Tables[0].Rows[0][3].ToString();
                    _TR = dt.Tables[0].Rows[0][4].ToString();
                }

                string msg = string.Format("查询【{0}】结果：[CGW]:{1},[_BD]:{2},[_BT]:{3},[_BY]:{4},[_TR]:{5}", new object[] { barcode, CGW, _BD, _BT, _BY, _TR });
                string Enmsg = string.Format("Query [{0}] Results：[CGW]:{1},[_BD]:{2},[_BT]:{3},[_BY]:{4},[_TR]:{5}", new object[] { barcode, CGW, _BD, _BT, _BY, _TR });

                GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Black);

                if (CodeEndStr.Contains("BD"))
                    GetTestPlanName = _BD;
                else if (CodeEndStr.Contains("BT"))
                    GetTestPlanName = _BT;
                else if (CodeEndStr.Contains("BY"))
                    GetTestPlanName = _BY;
                else if (CodeEndStr.Contains("TR"))
                    GetTestPlanName = _TR;
                else
                    GetTestPlanName = CGW;

            }
            catch (Exception ex)
            {
                string msg = string.Format("数据库查询【{0}】失败：{1}", new object[] { barcode, ex.Message });
                string Enmsg = string.Format(" Database query[{0}] failed: {1}", new object[] { barcode, ex.Message });
                WorkFlow.ActionTriggerPause(msg, Enmsg);
                GlobalTool.LogView.LogInfor(msg, Enmsg, Color.Red);
            }

            return GetTestPlanName;
        }

        #region 矩阵开关

        public static MatrixSwitch RightMatSwitch = null;
        public static MatrixSwitch LeftMatSwitch = null;

        public static void MatSwitchInitial(DATAStation Dst)
        {
            try
            {
                switch (Dst)
                {
                    case DATAStation.RightStage:
                        if (GlobalTool.EquipSetting.IsRightMatSwitchEnable)
                        {
                            if (RightMatSwitch == null)
                            {
                                RightMatSwitch = new MatrixSwitch();
                                RightMatSwitch.ConStr = GlobalTool.EquipSetting.RightMatSwitchAdd;
                            }
                            RightMatSwitch.InitialSwitch();
                            if (!RightMatSwitch.IsConnect)
                            {
                                string msg = string.Format("右平台矩阵开关初始化失败！{0}", new object[] { GlobalTool.EquipSetting.LeftMatSwitchAdd });
                                string eNmsg = string.Format("Right platform matrix switch initialization failed！{0}", new object[] { GlobalTool.EquipSetting.LeftMatSwitchAdd });

                                WorkFlow.ActionTriggerPause(msg, eNmsg);
                                GlobalTool.LogView.LogInfor(msg, eNmsg, System.Drawing.Color.Red);
                            }
                        }
                        break;
                    case DATAStation.LeftStage:
                        if (GlobalTool.EquipSetting.IsLeftMatSwitchEnable)
                        {
                            if (LeftMatSwitch == null)
                            {
                                LeftMatSwitch = new MatrixSwitch();
                                LeftMatSwitch.ConStr = GlobalTool.EquipSetting.LeftMatSwitchAdd;
                            }
                            LeftMatSwitch.InitialSwitch();
                            if (!LeftMatSwitch.IsConnect)
                            {
                                string msg = string.Format("左平台矩阵开关初始化失败！{0}", new object[] { GlobalTool.EquipSetting.LeftMatSwitchAdd });
                                string eNmsg = string.Format("Left platform matrix switch initialization failed！{0}", new object[] { GlobalTool.EquipSetting.LeftMatSwitchAdd });

                                WorkFlow.ActionTriggerPause(msg, eNmsg);
                                GlobalTool.LogView.LogInfor(msg, eNmsg, System.Drawing.Color.Red);
                            }
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                WorkFlow.ActionTriggerPause(e.Message, e.Message);
                GlobalTool.LogView.LogInfor(e.Message, e.Message, System.Drawing.Color.Red);
            }
        }

        public static void SendMatSwitchCommand(DATAStation Dst, eMatrixTestType MatTest, TestPlanParmeter TestPlan)
        {
            try
            {
                if (TestPlan == null)
                { GlobalTool.LogView.LogInfor("测试计划为空！", "TestPlan NULL！", System.Drawing.Color.Red); return; }

                MatrixSwitch.eMatrixIn PulseSourceP = MatrixSwitch.eMatrixIn.Reserved1;

                switch (Dst)
                {
                    case DATAStation.RightStage:
                        {
                            if (!GlobalTool.EquipSetting.IsRightMatSwitchEnable) return;

                            var keyArray = RightMatSwitch.WriteSwitchDic.Keys.ToArray();
                            for (int i = 0; i < keyArray.Length; i++)
                            {
                                RightMatSwitch.WriteSwitchDic[keyArray[i]] = false;
                            }

                            #region 查找Pin SW

                            int RightProbe = -1;
                            int MidProbe = -1;
                            int LeftProbe = -1;
                            int PogoPin = -1;

                            MatrixSwitch.eMatrixOut MatrixOut = EquipSetting.RightLeftProbe;

                            switch (TestPlan.RightProbeBinding.LeftProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        case eMatrixTestType.Pulse:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceP];
                                            break;
                                        default:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":

                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        default:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                    }

                                    break;
                            }

                            MatrixOut = EquipSetting.RightMidProbe;
                            switch (TestPlan.RightProbeBinding.MidProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        case eMatrixTestType.RO2:

                                            break;
                                        case eMatrixTestType.Pulse:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceP];
                                            break;
                                        default:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":

                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        default:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                    }

                                    break;
                            }

                            MatrixOut = EquipSetting.RightRightProbe;
                            switch (TestPlan.RightProbeBinding.RightProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        case eMatrixTestType.Pulse:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceP];
                                            break;
                                        default:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        default:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                    }

                                    break;
                            }

                            MatrixOut = EquipSetting.RightPogoPin;
                            switch (TestPlan.RightProbeBinding.PogoPin)
                            {
                                case "LD":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                    break;
                                case "EA":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                    }

                                    break;
                            }

                            if (MatTest == eMatrixTestType.RO1 || MatTest == eMatrixTestType.RO2) PogoPin = -1;

                            #endregion

                            #region TO

                            int TO1_P = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO1_P][EquipSetting.RightLD];
                            int TO1_N = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO1_N][EquipSetting.RightGND];
                            int TO2_P = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO2_P][EquipSetting.RightLD];
                            int TO2_N = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO2_N][EquipSetting.RightGND];

                            #endregion

                            #region PD

                            int PD1 = GlobalTool.EquipSetting.RightMatPd1;
                            int PD2 = GlobalTool.EquipSetting.RightMatPd2;
                            int PD3 = GlobalTool.EquipSetting.RightMatPd3;

                            #endregion

                            switch (MatTest)
                            {
                                case eMatrixTestType.Pulse:
                                case eMatrixTestType.Normal:
                                case eMatrixTestType.RO1:
                                case eMatrixTestType.RO2:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) RightMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) RightMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) RightMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) RightMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD1)) RightMatSwitch.WriteSwitchDic[PD1] = true;
                                    break;
                                case eMatrixTestType.FFH:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) RightMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) RightMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) RightMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) RightMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD2)) RightMatSwitch.WriteSwitchDic[PD2] = true;
                                    break;
                                case eMatrixTestType.FFV:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) RightMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) RightMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) RightMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) RightMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD3)) RightMatSwitch.WriteSwitchDic[PD3] = true;
                                    break;

                                case eMatrixTestType.TO1:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO1_P)) RightMatSwitch.WriteSwitchDic[TO1_P] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO1_N)) RightMatSwitch.WriteSwitchDic[TO1_N] = true;
                                    break;
                                case eMatrixTestType.TO2:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO2_P)) RightMatSwitch.WriteSwitchDic[TO2_P] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO2_N)) RightMatSwitch.WriteSwitchDic[TO2_N] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD1)) RightMatSwitch.WriteSwitchDic[PD1] = true;
                                    break;
                                case eMatrixTestType.Null:
                                    break;
                            }

                            // RightMatSwitch.SendToMatrixSwitch();

                            if (!RightMatSwitch.SendToMatrixSwitchWithCheck())
                            {
                                string msg = string.Format("右平台矩阵开关切换失败！请联系工程师检查！{0}-{1}", new object[] { Dst, MatTest });
                                string Enmsg = string.Format("Right platform matrix switch switching failed!Please contact the engineer for inspection！{0}-{1}", new object[] { Dst, MatTest });
                                WorkFlow.ActionTriggerPause(msg, Enmsg);
                                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                                GlobalTool.LogView.LogInfor(msg,Enmsg, System.Drawing.Color.Red);
                            }


                            break;
                        }

                    case DATAStation.LeftStage:
                        {
                            if (!GlobalTool.EquipSetting.IsLeftMatSwitchEnable) return;
                            var keyArray = LeftMatSwitch.WriteSwitchDic.Keys.ToArray();
                            for (int i = 0; i < keyArray.Length; i++)
                            {
                                LeftMatSwitch.WriteSwitchDic[keyArray[i]] = false;
                            }

                            #region 查找Pin SW

                            int RightProbe = -1;
                            int MidProbe = -1;
                            int LeftProbe = -1;
                            int PogoPin = -1;
                            MatrixSwitch.eMatrixOut MatrixOut = EquipSetting.LeftLeftProbe;

                            switch (TestPlan.LeftProbeBinding.LeftProbe)
                            {
                                case "LD":

                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        case eMatrixTestType.RO2:

                                            break;
                                        case eMatrixTestType.Pulse:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceP];
                                            break;
                                        default:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        default:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                            break;
                                    }
                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                    }

                                    break;
                            }

                            MatrixOut = EquipSetting.LeftMidProbe;
                            switch (TestPlan.LeftProbeBinding.MidProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        case eMatrixTestType.Pulse:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceP];
                                            break;
                                        default:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        default:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                            break;
                                    }
                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                    }

                                    break;
                            }

                            MatrixOut = EquipSetting.LeftRightProbe;
                            switch (TestPlan.LeftProbeBinding.RightProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        case eMatrixTestType.Pulse:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceP];
                                            break;
                                        default:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        default:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                    }

                                    break;
                            }

                            MatrixOut = EquipSetting.LeftPogoPin;
                            switch (TestPlan.LeftProbeBinding.PogoPin)
                            {
                                case "LD":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                    break;
                                case "EA":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                    break;
                                case "GND":
                                    switch (MatTest)
                                    {
                                        //case eMatrixTestType.Pulse:
                                        //    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][PulseSourceN];
                                        //    break;
                                        default:
                                            PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                    }
                                    break;
                            }

                            if (MatTest == eMatrixTestType.RO1 || MatTest == eMatrixTestType.RO2) PogoPin = -1;

                            #endregion

                            #region TO

                            int TO1_P = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO1_P][EquipSetting.LeftLD];
                            int TO1_N = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO1_N][EquipSetting.LeftGND];
                            int TO2_P = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO2_P][EquipSetting.LeftLD];
                            int TO2_N = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO2_N][EquipSetting.LeftGND];

                            #endregion

                            int PD1 = GlobalTool.EquipSetting.RightMatPd1;

                            switch (MatTest)
                            {
                                case eMatrixTestType.Normal:
                                case eMatrixTestType.Pulse:
                                case eMatrixTestType.RO1:
                                case eMatrixTestType.RO2:
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(PD1)) LeftMatSwitch.WriteSwitchDic[PD1] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) LeftMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) LeftMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) LeftMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) LeftMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    break;
                                case eMatrixTestType.TO1:
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO1_P)) LeftMatSwitch.WriteSwitchDic[TO1_P] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO1_N)) LeftMatSwitch.WriteSwitchDic[TO1_N] = true;
                                    break;
                                case eMatrixTestType.TO2:
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO2_P)) LeftMatSwitch.WriteSwitchDic[TO2_P] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO2_N)) LeftMatSwitch.WriteSwitchDic[TO2_N] = true;
                                    break;
                                case eMatrixTestType.Null:
                                    break;
                            }

                            //LeftMatSwitch.SendToMatrixSwitch();
                            if (!LeftMatSwitch.SendToMatrixSwitchWithCheck())
                            {
                                string msg = string.Format("左平台矩阵开关切换失败！请联系工程师检查！{0}-{1}", new object[] { Dst, MatTest });
                                string Enmsg = string.Format("Left platform matrix switch switching failed! Please contact the engineer for inspection！{0}-{1}", new object[] { Dst, MatTest });
                                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                                WorkFlow.ActionTriggerPause(msg, Enmsg);
                                GlobalTool.LogView.LogInfor(msg,Enmsg ,System.Drawing.Color.Red);
                            }

                            break;
                        }
                }
            }
            catch (Exception e)
            {
                WorkFlow.ActionTriggerPause(e.Message, e.Message);
                GlobalTool.LogView.LogInfor(e.Message, e.Message, System.Drawing.Color.Red);
            }

        }


        public static void SendMatSwitchCommand2(DATAStation Dst, eMatrixTestType MatTest, TestPlanParmeter TestPlan)
        {
            try
            {
                if (TestPlan == null)
                { GlobalTool.LogView.LogInfor("测试计划为空！", "TesPlan NULL！", System.Drawing.Color.Red); return; }

                switch (Dst)
                {
                    case DATAStation.RightStage:
                        {
                            if (!GlobalTool.EquipSetting.IsRightMatSwitchEnable) return;

                            var keyArray = RightMatSwitch.WriteSwitchDic.Keys.ToArray();
                            for (int i = 0; i < keyArray.Length; i++)
                            {
                                RightMatSwitch.WriteSwitchDic[keyArray[i]] = false;
                            }

                            #region 查找Pin SW

                            int RightProbe = -1;
                            int MidProbe = -1;
                            int LeftProbe = -1;
                            int PogoPin = -1;
                            MatrixSwitch.eMatrixOut MatrixOut = EquipSetting.RightLeftProbe;

                            switch (TestPlan.RightProbeBinding.LeftProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        default:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":

                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        default:
                                            LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    LeftProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                    break;
                            }

                            MatrixOut = EquipSetting.RightMidProbe;
                            switch (TestPlan.RightProbeBinding.MidProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        case eMatrixTestType.RO2:

                                            break;
                                        default:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":

                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        default:
                                            MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    MidProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                    break;
                            }

                            MatrixOut = EquipSetting.RightRightProbe;
                            switch (TestPlan.RightProbeBinding.RightProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        default:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                            break;
                                        default:
                                            RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    RightProbe = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                    break;
                            }

                            MatrixOut = EquipSetting.RightPogoPin;
                            switch (TestPlan.RightProbeBinding.PogoPin)
                            {
                                case "LD":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightLD];
                                    break;
                                case "EA":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightEA];
                                    break;
                                case "SOA":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightSOA];
                                    break;
                                case "GND":
                                    PogoPin = RightMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.RightGND];
                                    break;
                            }

                            if (MatTest == eMatrixTestType.RO1 || MatTest == eMatrixTestType.RO2) PogoPin = -1;

                            #endregion

                            #region TO

                            int TO1_P = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO1_P][EquipSetting.RightLD];
                            int TO1_N = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO1_N][EquipSetting.RightGND];
                            int TO2_P = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO2_P][EquipSetting.RightLD];
                            int TO2_N = RightMatSwitch.MatrixSwitchDic[EquipSetting.RightTO2_N][EquipSetting.RightGND];

                            #endregion

                            #region PD

                            int PD1 = GlobalTool.EquipSetting.RightMatPd1;
                            int PD2 = GlobalTool.EquipSetting.RightMatPd2;
                            int PD3 = GlobalTool.EquipSetting.RightMatPd3;

                            #endregion

                            switch (MatTest)
                            {
                                case eMatrixTestType.Normal:
                                case eMatrixTestType.RO1:
                                case eMatrixTestType.RO2:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) RightMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) RightMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) RightMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) RightMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD1)) RightMatSwitch.WriteSwitchDic[PD1] = true;
                                    break;
                                case eMatrixTestType.FFH:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) RightMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) RightMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) RightMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) RightMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD2)) RightMatSwitch.WriteSwitchDic[PD2] = true;
                                    break;
                                case eMatrixTestType.FFV:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) RightMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) RightMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) RightMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) RightMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD3)) RightMatSwitch.WriteSwitchDic[PD3] = true;
                                    break;

                                case eMatrixTestType.TO1:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO1_P)) RightMatSwitch.WriteSwitchDic[TO1_P] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO1_N)) RightMatSwitch.WriteSwitchDic[TO1_N] = true;
                                    break;
                                case eMatrixTestType.TO2:
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO2_P)) RightMatSwitch.WriteSwitchDic[TO2_P] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(TO2_N)) RightMatSwitch.WriteSwitchDic[TO2_N] = true;
                                    if (RightMatSwitch.WriteSwitchDic.ContainsKey(PD1)) RightMatSwitch.WriteSwitchDic[PD1] = true;
                                    break;
                                case eMatrixTestType.Null:
                                    break;
                            }

                            // RightMatSwitch.SendToMatrixSwitch();

                            if (!RightMatSwitch.SendToMatrixSwitchWithCheck())
                            {
                                string msg = string.Format("右平台矩阵开关切换失败！请联系工程师检查！{0}-{1}", new object[] { Dst, MatTest });
                                string eNmsg = string.Format("Right platform matrix switch switching failed! Please contact the engineer for inspection！{0}-{1}", new object[] { Dst, MatTest });
                                WorkFlow.ActionTriggerPause(msg, eNmsg);
                                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : eNmsg, STD_IFrameWork.eTitleType.AlrmError);
                                GlobalTool.LogView.LogInfor(msg, eNmsg,System.Drawing.Color.Red);
                            }


                            break;
                        }

                    case DATAStation.LeftStage:
                        {
                            if (!GlobalTool.EquipSetting.IsLeftMatSwitchEnable) return;
                            var keyArray = LeftMatSwitch.WriteSwitchDic.Keys.ToArray();
                            for (int i = 0; i < keyArray.Length; i++)
                            {
                                LeftMatSwitch.WriteSwitchDic[keyArray[i]] = false;
                            }

                            #region 查找Pin SW

                            int RightProbe = -1;
                            int MidProbe = -1;
                            int LeftProbe = -1;
                            int PogoPin = -1;
                            MatrixSwitch.eMatrixOut MatrixOut = EquipSetting.LeftLeftProbe;

                            switch (TestPlan.LeftProbeBinding.LeftProbe)
                            {
                                case "LD":

                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        case eMatrixTestType.RO2:

                                            break;
                                        default:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        default:
                                            LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                            break;
                                    }
                                    break;
                                case "GND":
                                    LeftProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                    break;
                            }

                            MatrixOut = EquipSetting.LeftMidProbe;
                            switch (TestPlan.LeftProbeBinding.MidProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        default:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        default:
                                            MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                            break;
                                    }
                                    break;
                                case "GND":
                                    MidProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                    break;
                            }

                            MatrixOut = EquipSetting.LeftRightProbe;
                            switch (TestPlan.LeftProbeBinding.RightProbe)
                            {
                                case "LD":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        case eMatrixTestType.RO2:
                                            break;
                                        default:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                            break;
                                    }

                                    break;
                                case "EA":
                                    RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    switch (MatTest)
                                    {
                                        case eMatrixTestType.RO1:
                                            break;
                                        case eMatrixTestType.RO2:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                            break;
                                        default:
                                            RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                            break;
                                    }

                                    break;
                                case "GND":
                                    RightProbe = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                    break;
                            }

                            MatrixOut = EquipSetting.LeftPogoPin;
                            switch (TestPlan.LeftProbeBinding.PogoPin)
                            {
                                case "LD":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftLD];
                                    break;
                                case "EA":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftEA];
                                    break;
                                case "SOA":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftSOA];
                                    break;
                                case "GND":
                                    PogoPin = LeftMatSwitch.MatrixSwitchDic[MatrixOut][EquipSetting.LeftGND];
                                    break;
                            }

                            if (MatTest == eMatrixTestType.RO1 || MatTest == eMatrixTestType.RO2) PogoPin = -1;

                            #endregion

                            #region TO

                            int TO1_P = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO1_P][EquipSetting.LeftLD];
                            int TO1_N = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO1_N][EquipSetting.LeftGND];
                            int TO2_P = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO2_P][EquipSetting.LeftLD];
                            int TO2_N = LeftMatSwitch.MatrixSwitchDic[EquipSetting.LeftTO2_N][EquipSetting.LeftGND];

                            #endregion

                            switch (MatTest)
                            {
                                case eMatrixTestType.Normal:
                                case eMatrixTestType.RO1:
                                case eMatrixTestType.RO2:
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(MidProbe)) LeftMatSwitch.WriteSwitchDic[MidProbe] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(LeftProbe)) LeftMatSwitch.WriteSwitchDic[LeftProbe] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(RightProbe)) LeftMatSwitch.WriteSwitchDic[RightProbe] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(PogoPin)) LeftMatSwitch.WriteSwitchDic[PogoPin] = true;
                                    break;
                                case eMatrixTestType.TO1:
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO1_P)) LeftMatSwitch.WriteSwitchDic[TO1_P] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO1_N)) LeftMatSwitch.WriteSwitchDic[TO1_N] = true;
                                    break;
                                case eMatrixTestType.TO2:
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO2_P)) LeftMatSwitch.WriteSwitchDic[TO2_P] = true;
                                    if (LeftMatSwitch.WriteSwitchDic.ContainsKey(TO2_N)) LeftMatSwitch.WriteSwitchDic[TO2_N] = true;
                                    break;
                                case eMatrixTestType.Null:
                                    break;
                            }

                            //LeftMatSwitch.SendToMatrixSwitch();
                            if (!LeftMatSwitch.SendToMatrixSwitchWithCheck())
                            {
                                string msg = string.Format("左平台矩阵开关切换失败！请联系工程师检查！{0}-{1}", new object[] { Dst, MatTest });
                                string Enmsg = string.Format("20/10000实时翻译 Left platform matrix switch switching failed!Please contact the engineer for inspection！{ 0}-{1}", new object[] { Dst, MatTest });
                                STD_IFrameWork.cFrameWork.SetTitleInfo(Properties.Settings.Default.DefaultLanguage == "" ? msg : Enmsg, STD_IFrameWork.eTitleType.AlrmError);
                                WorkFlow.ActionTriggerPause(msg, Enmsg);
                                GlobalTool.LogView.LogInfor(msg, Enmsg,System.Drawing.Color.Red);
                            }

                            break;
                        }
                }
            }
            catch (Exception e)
            {
                WorkFlow.ActionTriggerPause(e.Message, e.Message);
                GlobalTool.LogView.LogInfor(e.Message, e.Message, System.Drawing.Color.Red);
            }

        }


        #endregion


        #region 扫码枪流程 螺丝批流程

       

        /// <summary>
        ///上料螺丝批上位
        /// </summary>
        /// <returns></returns>
        public static bool LoadScrewHandlerUp()
        {
            if (!GlobalTool.EquipSetting.EnableSrcew)
                return true;
          
            SetOutPut(OutPutNameType.上料锁螺丝气缸电磁阀1, false);
            System.Threading.Thread.Sleep(10);
            SetOutPut(OutPutNameType.上料锁螺丝气缸电磁阀2, true);
            DateTime StartTime = DateTime.Now;
            bool lret = false;
            while (true)
            {
                if (DateTime.Now.Subtract(StartTime).TotalSeconds > 5)
                {
                    lret = false;
                    break;
                }
                lret = ((ReadInPutStatus(InPutNameType.上料锁螺丝气缸上位)) && !(ReadInPutStatus(InPutNameType.上料锁螺丝气缸下位)));
                if (lret)
                    break;
            }
        

            return lret;
        }
        /// <summary>
        /// 上料螺丝批下位
        /// </summary>
        /// <returns></returns>
        public static bool LoadScrewHandlerDown()
        { 
            SetOutPut(OutPutNameType.上料锁螺丝气缸电磁阀2, false);
            System.Threading.Thread.Sleep(10);
            SetOutPut(OutPutNameType.上料锁螺丝气缸电磁阀1, true);
            //System.Threading.Thread.Sleep(1000);
            DateTime StartTime = DateTime.Now;
            bool lret = false;// = ((ReadInPutStatus(InPutNameType.上料锁螺丝气缸上位)) && !(ReadInPutStatus(InPutNameType.上料锁螺丝气缸下位)));
            while (true)
            {
                if (DateTime.Now.Subtract(StartTime).TotalSeconds > 5)
                {
                    lret = false;
                    break;
                }
                lret = (!(ReadInPutStatus(InPutNameType.上料锁螺丝气缸上位)) && (ReadInPutStatus(InPutNameType.上料锁螺丝气缸下位)));
                if (lret)
                    break;
            }
            return lret;
        }

        /// <summary>
        /// 判断上料螺丝批是否在上位
        /// </summary>
        /// <returns></returns>
        public static bool CheckLoadScrewInUp()
        {
            bool upperSensor = ReadInPutStatus(InPutNameType.上料锁螺丝气缸上位) == true;
            bool lowerSensor = ReadInPutStatus(InPutNameType.上料锁螺丝气缸下位) == false;

            if (upperSensor==true&& lowerSensor==true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        ///下料螺丝批上位
        /// </summary>
        /// <returns></returns>
        public static bool UnLoadScrewHandlerUp()
        {
            SetOutPut(OutPutNameType.下料锁螺丝气缸电磁阀1, false);
            System.Threading.Thread.Sleep(10);
            SetOutPut(OutPutNameType.下料锁螺丝气缸电磁阀2, true);
            DateTime StartTime = DateTime.Now;
            bool lret = false;
            while (true)
            {
                if (DateTime.Now.Subtract(StartTime).TotalSeconds > 5)
                {
                    lret = false;
                    break;
                }
                lret = ReadInPutStatus(InPutNameType.下料锁螺丝气缸上位);
                if (lret)
                    break;
            }
            return lret;
        }
        /// <summary>
        /// 下料螺丝批下位
        /// </summary>
        /// <returns></returns>
        public static bool UnLoadScrewHandlerDown()
        {
            SetOutPut(OutPutNameType.下料锁螺丝气缸电磁阀2, false);
            System.Threading.Thread.Sleep(10);
            SetOutPut(OutPutNameType.下料锁螺丝气缸电磁阀1, true);
            DateTime StartTime = DateTime.Now;
            bool lret = false;
            while (true)
            {
                if (DateTime.Now.Subtract(StartTime).TotalSeconds > 5)
                {
                    lret = false;
                    break;
                }
                lret = ReadInPutStatus(InPutNameType.下料锁螺丝气缸下位);
                if (lret)
                    break;
            }
            return lret;
            //System.Threading.Thread.Sleep(1000);
            //return (!(ReadInPutStatus(InPutNameType.下料锁螺丝气缸上位))/* && (ReadInPutStatus(InPutNameType.下料锁螺丝气缸下位))*/);//先屏蔽下限位信号
        }

        /// <summary>
        /// 判断下料螺丝批是否在上位
        /// </summary>
        /// <returns></returns>
        public static bool CheckUnLoadScrewInUp()
        {
            bool upperSensor = ReadInPutStatus(InPutNameType.下料锁螺丝气缸上位) == true;
            bool lowerSensor = ReadInPutStatus(InPutNameType.下料锁螺丝气缸下位) == false;

            if (upperSensor == true && lowerSensor == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 等待螺丝批运行完成（1-上料螺丝批，2-下料螺丝批） zxf 20241123
        /// </summary>
        /// <param name="isLoad"></param>
        public static bool  WaitScrewDone(int screw)
        {
            System.Threading.Thread.Sleep(100);//等待状态切换
            bool Status = false;
            if (screw == 1)
            {
                HardWareCount.LoadSrewCount++;
                GlobalTool.WaitInputDone(InPutNameType.上料锁螺丝右电机1BUSY, false);
                GlobalTool.WaitInputDone(InPutNameType.上料锁螺丝左电机2BUSY, false);
                System.Threading.Thread.Sleep(100);
                LogView.LogInfor($"上料锁螺丝右电机1OK={GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝右电机1OK)}" +
                    $"上料锁螺丝左电机2OK={GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝左电机2OK)}", $"上料锁螺丝右电机1OK={GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝右电机1OK)}" +
                    $"上料锁螺丝左电机2OK={GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝左电机2OK)}", Color.Black);
                if (GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝右电机1OK) && GlobalTool.ReadInPutStatus(InPutNameType.上料锁螺丝左电机2OK))
                {
                    Status = true;
                }
            }
            else if (screw == 2)
            {
                HardWareCount.UnLoadSrewCount++;
                GlobalTool.WaitInputDone(InPutNameType.下料锁螺丝右电机3BUSY);
                GlobalTool.WaitInputDone(InPutNameType.下料锁螺丝左电机4BUSY);
                System.Threading.Thread.Sleep(100);
                LogView.LogInfor($"下料锁螺丝右电机3OK={GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝右电机3OK)}" +
                    $"下料锁螺丝左电机4OK={GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝左电机4OK)}", $"下料锁螺丝右电机3OK={GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝右电机3OK)}" +
                    $"下料锁螺丝左电机4OK={GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝左电机4OK)}", Color.Black);
                if (GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝右电机3OK) && GlobalTool.ReadInPutStatus(InPutNameType.下料锁螺丝左电机4OK))
                {
                    Status = true;
                }
            }
            return Status;
        }


        /// <summary>
        /// 等待输入信号完成
        /// </summary>
        /// <param name="timeOut">超时时间(单位：毫秒)</param>
        /// <returns>是否成功</returns>
        public static bool WaitInputDone(InPutNameType inputio, bool level = false, int timeOut = 60000)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (true)
            {
                Thread.Sleep(100);
                if (GlobalTool.ReadInPutStatus(inputio) == level)
                {
                    return true;
                }
                else if (stopwatch.ElapsedMilliseconds > timeOut)
                {
                    break;
                }
            }

            return false;
        }

        #endregion

        /// <summary>
        /// 吸嘴是否在安全位置（1-上料吸嘴，2-中转吸嘴，3-下料吸嘴）
        /// </summary>
        /// <param name="nozzle">1-上料吸嘴，2-中转吸嘴，3-下料吸嘴</param>
        /// <returns></returns>
        public static bool IsNozzleSafe(int nozzle)
        {
            double pos = 0, safePos = 0;
            switch (nozzle)
            {
                case 1:
                    AxisContorl.GetCommandPos(GetAxisIdByAxisName(AxisNameType.Tool_A_Z), ref pos);
                    safePos = SysIni.CarryZ1SafePostition;
                    break;
                case 2:
                    AxisContorl.GetCommandPos(GetAxisIdByAxisName(AxisNameType.Tool_B_Z), ref pos);
                    safePos = SysIni.CarryZ2SafePostition;
                    break;
                case 3:
                    AxisContorl.GetCommandPos(GetAxisIdByAxisName(AxisNameType.Tool_C_Z), ref pos);
                    safePos = SysIni.CarryZ3SafePostition;
                    break;

            }

            if (Math.Abs(pos - safePos) > 0.5) return false;
            return true;
        }

        #region 弹框

        public static string InputBox(string Caption, string Hint, string Default)
        {
            string ocr = "NG";
            FrmMain.Instance.Invoke(new Action(() =>
            {
                InputTextForm.Instance.textBox1.Text = "";
                if (InputTextForm.Instance.ShowDialog() == DialogResult.OK)
                {
                    ocr = InputTextForm.Instance.SN;

                }
            }));

            return ocr;

            /*
            //Caption = "Input Sn";
            Form InputForm = new Form();
            InputForm.TopMost = true;
            InputForm.ControlBox = false;
            InputForm.MinimizeBox = false;
            InputForm.MaximizeBox = false;
            InputForm.StartPosition = FormStartPosition.CenterScreen;
            InputForm.Width = 220;
            InputForm.Height = 150;
            //InputForm.Font.Name = "宋体";
            //InputForm.Font.Size = 10;

            InputForm.Text = Caption;

            Label lbl = new Label();
            lbl.Text = Hint;
            lbl.Left = 10;
            lbl.Top = 20;
            lbl.Parent = InputForm;
            lbl.AutoSize = true;

            TextBox tb = new TextBox();
            tb.Left = 30;
            tb.Top = 45;
            tb.Width = 160;
            tb.Parent = InputForm;
            tb.Text = Default;
            // tb.PasswordChar = '*';
            tb.SelectAll();

            Button btnok = new Button();
            btnok.Left = 30;
            btnok.Top = 80;
            btnok.Parent = InputForm;
            btnok.Text = "OK";

            InputForm.AcceptButton = btnok;//回车响应

            btnok.DialogResult = DialogResult.OK;

            Button btncancal = new Button();
            btncancal.Left = 120;
            btncancal.Top = 80;
            btncancal.Parent = InputForm;
            btncancal.Text = "NG";
            btncancal.DialogResult = DialogResult.Cancel;
            try
            {
                if (InputForm.ShowDialog() == DialogResult.OK)
                {
                    return tb.Text;
                }
                else
                {
                    return "NG";
                }
            }
            finally
            {
                InputForm.Dispose();
            }
            */
        }



        #endregion

        #region 门检查

        public static bool SetDoorStatus(bool Closed)
        {
            try
            {
                if (!GlobalTool.EquipSetting.IsCheckDoorAlarm) return true;

                if (Closed)
                {
                    SetOutPut(OutPutNameType.FrontDoorLock, true);
                    SetOutPut(OutPutNameType.RightDoorLock, true);
                    SetOutPut(OutPutNameType.LeftDoorLock, true);

                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Front_Left) != null)
                    {
                        var FDoorLeft = ReadInPutStatus(InPutNameType.Door_Front_Left, 3, 2, 20);
                        if (FDoorLeft)
                        {
                            MessageBox.Show($"Please close the [Front_Left_Door] first!");
                            return false;
                        }
                    }

                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Right) != null)
                    {
                        var RDoor = ReadInPutStatus(InPutNameType.Door_Right, 3, 2, 20);
                        if (RDoor)
                        {
                            MessageBox.Show($"Please close the [Right_Left_Door] first!");
                            return false;
                        }
                    }

                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Left) != null)
                    {
                        var LDoor = ReadInPutStatus(InPutNameType.Door_Left, 3, 2, 20);
                        if (LDoor)
                        {
                            MessageBox.Show($"Please close the [Left_Left_Door] first!");
                            return false;
                        }
                    }

                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Back) != null)
                    {
                        var RearDoor = ReadInPutStatus(InPutNameType.Door_Back, 3, 2, 20);
                        if (RearDoor)
                        {
                            MessageBox.Show($"Please close the [Back_Door] first!");
                            return false;
                        }
                    }

                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Front_Right) != null)
                    {
                        var FDoorRight = ReadInPutStatus(InPutNameType.Door_Front_Right, 3, 2, 20);
                        if (FDoorRight)
                        {
                            MessageBox.Show($"Please close the [Front_Right_Door] first!");
                            return false;
                        }
                    }
                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Left_Right) != null)
                    {
                        var LDoorRight = ReadInPutStatus(InPutNameType.Door_Left_Right, 3, 2, 20);
                        if (LDoorRight)
                        {
                            MessageBox.Show($"Please close the [Left_Right_Door] first!");
                            return false;
                        }
                    }

                    if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Right_Right) != null)
                    {
                        var RDoorRight = ReadInPutStatus(InPutNameType.Door_Right_Right, 3, 2, 20);
                        if (RDoorRight)
                        {
                            MessageBox.Show($"Please close the [Right_Right_Door] first!");
                            return false;
                        }
                    }

                    LogView.LogInfor("打开门锁！", "Lock the door", Color.Black);
                    Thread.Sleep(500);
                    return true;
                }
                else
                {
                    SetOutPut(OutPutNameType.FrontDoorLock, false);
                    SetOutPut(OutPutNameType.RightDoorLock, false);
                    SetOutPut(OutPutNameType.LeftDoorLock, false);
                    LogView.LogInfor("解除门锁！", "Unlock the door!", Color.Black);
                    Thread.Sleep(100);

                    return true;
                }
            }
            catch (Exception exp)
            {
                LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
            }
            return false;
        }
        /// <summary>
        /// true-门打开，false-门关闭
        /// </summary>
        /// <returns></returns>
        public static bool DoorOpenState()
        {

            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Front_Left) != null)
            {
                var FDoorLeft = ReadInPutStatus(InPutNameType.Door_Front_Left, 3, 2, 20);
                if (FDoorLeft)
                {
                    return FDoorLeft;
                }
            }

            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Right) != null)
            {
                var RDoor = ReadInPutStatus(InPutNameType.Door_Right, 3, 2, 20);
                if (RDoor)
                {
                    return RDoor;
                }
            }

            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Left) != null)
            {
                var LDoor = ReadInPutStatus(InPutNameType.Door_Left, 3, 2, 20);
                if (LDoor)
                {
                    return LDoor;
                }
            }

            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Back) != null)
            {
                var RearDoor = ReadInPutStatus(InPutNameType.Door_Back, 3, 2, 20);
                if (RearDoor)
                {
                    return RearDoor;
                }
            }

            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Front_Right) != null)
            {
                var FDoorRight = ReadInPutStatus(InPutNameType.Door_Front_Right, 3, 2, 20);
                if (FDoorRight)
                {
                    return FDoorRight;
                }
            }
            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Left_Right) != null)
            {
                var LDoorRight = ReadInPutStatus(InPutNameType.Door_Left_Right, 3, 2, 20);
                if (LDoorRight)
                {
                    return LDoorRight;
                }
            }

            if (GlobalTool.EquipSetting.InPutList.Find(e => e.DiName == InPutNameType.Door_Right_Right) != null)
            {
                var RDoorRight = ReadInPutStatus(InPutNameType.Door_Right_Right, 3, 2, 20);
                if (RDoorRight)
                {
                    return RDoorRight;
                }
            }

            return false;

        }

        public static void CheckDoorSafe()
        {
            return;
            //if (GlobalTool.SysIni.EnableDoor && GlobalTool.IsAutoRun)
            //{
            //    while (DoorOpenState())
            //    {
            //        Thread.Sleep(500);
            //    }
            //}
        }

        #endregion

        #region 视觉
       public static string unloadOCR = "";

        public static bool UnloadInspect()
        {
            if (GlobalTool.IsDryRunMode)
            {
                return true;
            }

            // NG fishbone material is physically sent to the waffle-pack
            // destination even when the normal recipe location is fishbone.
            UnLoadLoactionType locationType = WorkFlow.GoToNgBox
                ? UnLoadLoactionType.Waffle_Pack
                : GlobalTool.ProductIni.unLoadLoactionType;
            int pointLight = locationType == UnLoadLoactionType.Waffle_Pack
                ? GlobalTool.ProductIni.UnLoadCameraLightValue_WafflePack
                : GlobalTool.ProductIni.UnLoadCameraLightValue;
            int ringLight = locationType == UnLoadLoactionType.Waffle_Pack
                ? GlobalTool.ProductIni.UnLoadCameraRingLightValue_WafflePack
                : GlobalTool.ProductIni.UnLoadCameraRingLightValue;
            return GlobalTool.TryTriggerWithLightScene("UnLoadInspect", () =>
            {
                string command = locationType == UnLoadLoactionType.Waffle_Pack ? "Inspection1" : "Inspection";
                if (GlobalTool.EquipSetting.VisionCommucationMode == eCommiuncationMode.客户端)
                {
                    GlobalTool.UnLoadClient.Write(command);
                }
                else if (unloadOCR != string.Empty)
                {
                    GlobalTool.UnLoadSever.Write(command + "," + unloadOCR);
                    unloadOCR = string.Empty;
                }
                else
                {
                    GlobalTool.UnLoadSever.Write(command);
                }
            },
                new LightSceneSetting(LightControllerName.下料相机点光源, pointLight),
                new LightSceneSetting(LightControllerName.收纳光源, ringLight));
        }

        public static bool UnloadInspect(UnLoadLoactionType unLoadLoactionType)
        {
            if (GlobalTool.IsDryRunMode)
            {
                return true;
            }

            int pointLight = unLoadLoactionType == UnLoadLoactionType.Waffle_Pack
                ? GlobalTool.ProductIni.UnLoadCameraLightValue_WafflePack
                : GlobalTool.ProductIni.UnLoadCameraLightValue;
            int ringLight = unLoadLoactionType == UnLoadLoactionType.Waffle_Pack
                ? GlobalTool.ProductIni.UnLoadCameraRingLightValue_WafflePack
                : GlobalTool.ProductIni.UnLoadCameraRingLightValue;
            return GlobalTool.TryTriggerWithLightScene("UnLoadInspect-" + unLoadLoactionType, () =>
            {
                string command = unLoadLoactionType == UnLoadLoactionType.Waffle_Pack ? "Inspection1" : "Inspection";
                if (GlobalTool.EquipSetting.VisionCommucationMode == eCommiuncationMode.客户端)
                {
                    GlobalTool.UnLoadClient.Write(command);
                }
                else
                {
                    GlobalTool.UnLoadSever.Write(command);
                }
            },
                new LightSceneSetting(LightControllerName.下料相机点光源, pointLight),
                new LightSceneSetting(LightControllerName.收纳光源, ringLight));
        }

        public static void LoadInspect()
        {
            try
            {
                if (GlobalTool.IsDryRunMode)
                {
                    return ;
                }
                // 华夫盒：视觉流程2，鱼骨夹具：视觉流程1
                if (GlobalTool.EquipSetting.VisionCommucationMode == eCommiuncationMode.客户端)
                {
                    GlobalTool.LoadLocationClient.Write(GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack ? "Inspection" : "Inspection");
                }
                else
                {
                    GlobalTool.LoadLocationSever.Write(GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack ? "Inspection" : "Inspection");
                }
            }
            catch (Exception ex)
            {

            }
        }

        #endregion


      

        public static bool IsStartRecordTempture_RS = false;
        public static bool IsStartRecordTempture_LS = false;

        public static string CurrentPartSN_R = "";
        public static string CurrentPartSN_L = "";

        public static Thread TecAutoRunWatch_RS = null;
        public static Thread TecAutoRunWatch_LS = null;

        //public static void StartTecAutoRunWatch()
        //{
        //    TecAutoRunWatch_RS = new Thread(new ThreadStart(LMTRecordTempture_RS));
        //    TecAutoRunWatch_RS.IsBackground = true;
        //    TecAutoRunWatch_RS.Start();

        //    TecAutoRunWatch_LS = new Thread(new ThreadStart(LMTRecordTempture_LS));
        //    TecAutoRunWatch_LS.IsBackground = true;
        //    TecAutoRunWatch_LS.Start();
        //}
        public static void AbortTecAutoRunWatch()
        {
            try
            {
                if (TecAutoRunWatch_RS != null)
                {
                    TecAutoRunWatch_RS.Abort();
                }

                if (TecAutoRunWatch_LS != null)
                {
                    TecAutoRunWatch_LS.Abort();
                }
            }
            catch
            { }
        }
        public static System.Threading.ManualResetEvent TecAutoRunWatchResetEvent_RS = new ManualResetEvent(true);
        public static System.Threading.ManualResetEvent TecAutoRunWatchResetEvent_LS = new ManualResetEvent(true);

        [DllImport("winmm")]       
        static extern uint timeGetTime(); // 单位：ms
        public static bool IsStartWriteData_RS = false;
        public static bool IsStartWriteData_LS = false;

        public static void LMTRecordTempture_RS()
        {
            Stopwatch SW = new Stopwatch();
            SW.Start();
            string TemptureDir = SemightTestDir + "\\AutoRunTestRecord\\RightStation\\";
            System.IO.Directory.CreateDirectory(TemptureDir);
            string TemptureFile = TemptureDir + CurrentPartSN_R + "-" + DateTime.Now.ToString("yyyy-MM-dd") + "_R.csv";
            while (true)
            {
                if (SW.ElapsedMilliseconds > 30000)
                {
                    break;
                }
                IsStartWriteData_RS = IsStartRecordTempture_RS;
                if (IsStartRecordTempture_RS == false)
                {
                    break;
                }
                try
                {
                    System.Threading.Thread.Sleep(50);
                    using (StreamWriter sw = new StreamWriter(TemptureFile, true))
                    {
                        sw.WriteLine(timeGetTime() + "," + GlobalTool.TcmTempture[WorkStation.RightStageA]);
                    }

                }
                catch (Exception exp)
                {
                    IsStartRecordTempture_RS = false;
                }
            }
        }
        public static void LMTRecordTempture_LS()
        {

            Stopwatch SW = new Stopwatch();
            SW.Start();
            string TemptureDir = SemightTestDir + "\\AutoRunTestRecord\\LeftStation\\";
            System.IO.Directory.CreateDirectory(TemptureDir);
            string TemptureFile = TemptureDir + CurrentPartSN_L + "-" + DateTime.Now.ToString("yyyy-MM-dd") + "_L.csv";

            while (true)
            {
                if (SW.ElapsedMilliseconds > 30000)
                {
                    break;
                }
                IsStartWriteData_LS = IsStartRecordTempture_LS;
                if (IsStartRecordTempture_LS == false)
                {
                    break;
                }
                try
                {
                    System.Threading.Thread.Sleep(50);
                    using (StreamWriter sw = new StreamWriter(TemptureFile, true))
                    {
                        sw.WriteLine(timeGetTime() + "," + GlobalTool.TcmTempture[WorkStation.LeftStageA]);
                    }
                }
                catch (Exception exp)
                {
                    IsStartWriteData_LS = false;
                }
            }
        }
    }

    public class PartStatus
    {
        public TestOverStaus IsTestOver = TestOverStaus.InWaitTest;
        public string IDString = "";
        public bool TestReslut = false;
        public bool IsInCurrentStation = false;
        public bool IsBackVision = false;
        public eTestReslut ReslutTest = eTestReslut.Ilde;

    }
    public enum TestOverStaus
    {
        InTestProcessing,
        InWaitTest,
        InDataProcessing,
        OverTest,
        Ilde,
    }
    public enum eTestReslut
    {
        Ilde,
        Pass,
        Fail,
    }
    public class ChipRankInfo
    {
        public int ChipRankNum { set; get; }
        public int ChipRankRow { set; get; }
        public int ChipRankCol { set; get; }
    }

    public class CameraRecInformation
    {
        public bool IsPreRun { set; get; }//是否已经接受到数据
        public bool IsRecvieData { set; get; }//是否已经接受到数据
        public bool IsVisionReslut { set; get; }//相机检测结果
        public double OffSetX { set; get; }//接收到X方向的坐标信息
        public double OffSetY { set; get; }//接收到Y方向的坐标信息
        public double OffSetAngle { set; get; }//接收到角度的坐标信息
        public bool IsHaveChip { set; get; }//
        public double BarOffSetX { set; get; }
        public double BarOffSetY { set; get; }
        public double CellpPitch { set; get; }
        public bool BarResult { set; get; }
        private string _OCRSN = "????";
        public string OCRSN { set { _OCRSN = value; } get { return _OCRSN; } }
        public string OcrPictruePath { get; set; }
    }

    public class StatisticsInformation
    {
        public string StatisticsName { set; get; }
        public double CountNum { set; get; }
    }

    public class SheetAreaMapping
    {
        public double StartXPos { set; get; }
        public double StartYPos { set; get; }
        public double EndXPos { set; get; }
        public double EndYPos { set; get; }
        public Rectangle Rect
        {
            get
            {
                Rectangle rect1 = new Rectangle();
                rect1.X = (int)StartXPos;
                rect1.Y = (int)StartYPos;
                rect1.Width = (int)(EndXPos - StartXPos);
                rect1.Width = (int)(EndXPos - StartXPos);
                rect1.Height = (int)(EndYPos - StartYPos);
                return rect1;
            }
        }
    }
    public class BackFileConfig
    {
        public bool IsEnableBackUpFile { set; get; }
        public bool IsBackUpCSV { set; get; }
        public bool IsBackUpMDB { set; get; }
        public string BackFilePath { set; get; }
    }
    public class MDBTestCal
    {
        public string StelightName { get; set; }
        public string UserName { set; get; }
        public string Unit { set; get; }
        public int Index { set; get; }
        public bool IsSaveCSV { set; get; }
    }
    public class AlarmInfor
    {
        [DisplayName("时间")]
        public string Time { set; get; }
        [DisplayName("已发生次数")]
        public int Count { set; get; }
        [DisplayName("信息")]
        public string Msg { get; set; }

    }

    [Serializable]
    public class CalItemModel
    {
        private int Index { set; get; }
        public string ItemName { set; get; }
        public string ItemUnit { set; get; }
        public bool IsEnable { set; get; }

        public List<string> InputParList { set; get; }
        public List<string> InputParValueList { set; get; }

    }

    public class TestItemSpec
    {
        public string TestItemName { set; get; }
        public double UpperSpec { set; get; }
        public double LowerSpec { set; get; }
        public bool IsJudg { set; get; }

        public void ModifySpec(double upperSpec, double lowerSpec)
        {
            if (upperSpec > UpperSpec) UpperSpec = upperSpec;

            if (lowerSpec < LowerSpec) LowerSpec = lowerSpec;
        }
    }

    public class RdRawDataModel
    {
        public string TestName { set; get; }
        public Dictionary<string, double> KeyParasValue { set; get; }
        public Dictionary<string, List<string>> CurveDataDic { set; get; }
        public string CurvePath { set; get; }
        public StringBuilder CurveData { set; get; }
    }

    public enum eMatrixIn
    {
        LD,
        EA,
        SOA,
        GND,
    }

    public enum eMatrixTestType
    {
        Normal,
        FFH,
        FFV,
        RO1,
        RO2,
        TO1,
        TO2,
        Null,
        Pulse
    }
}
