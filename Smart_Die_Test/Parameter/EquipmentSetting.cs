
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public enum OSAType
    {
        AQ6370B,
        MS9740A
    }
    public enum eSMUType
    {
        None,
        SMU3002,
        NI,
        Keithley,
        SMU3022F,
        SMU3022F_Ex,
        Ke260x,
        Ke260x_Trig,
        Ke260x_3022F,
        Ke260x2_3022F,
        Ke260x_260x2_3022F,
        Ke260x_Vektrex_3022F,
        SMU2013C,
        SMU2013C_3026P,
        Vektrex_7510_Trig3022
    }
    public class EQPdSetting
    {
        [DisplayName("波长(nm)")]
        public double CenterWl { set; get; }
        [DisplayName("Pd 校准系数")]
        public double PdSeed { set; get; }
        [DisplayName("Pd 校准补偿")]
        public double PdOffset { set; get; }
    }
    public class PdSeedBindStation
    {
        [Category("PD校准配置")]
        [DisplayName("00.波段")]
        [Browsable(false)]
        public string CenterWl { set; get; }
        [Category("PD校准配置")]
        [DisplayName("00.Pd Stage")] // 00.Pd绑定站别
        public DATAStationAB Station { set; get; }
        [Category("PD校准配置")]
        [DisplayName("02.Coeff._PD_K")] // 02.FrontPD校准系数
        public double FrontPDSeed { get { return _FrontPDSeed; } set { _FrontPDSeed = value; } }
        public double _FrontPDSeed = 1;

        [Category("PD校准配置")]
        [DisplayName("03.Coeff._PD_B")] // 03.FrontPD校准Offset
       // [Browsable(false)]
        public double FrontPdOffset { set; get; } = 0;
        [Category("PD校准配置")]
        [DisplayName("04.Coeff._RearPD_K")] // 04.RearPD校准系数
        public double RearPDSeed { get { return _RearPDSeed; } set { _RearPDSeed = value; } }
        public double _RearPDSeed = 1;
        [Category("PD校准配置")]
        [DisplayName("05.Coeff._RearPD_B")] // 05.RearPD校准Offset
       // [Browsable(false)]
        public double RearPdOffset { set; get; } = 0;
    }
    public enum eCommiuncationMode
    {
        服务端,
        客户端,
    }
    public class SpectrumConfig
    {
        [Category("光谱仪设置/Spectrometer settings")]
        [DisplayName("00.使用站别/Use station type")]
        [Browsable(true)]
        public DATAStation SpectrumStation { get; set; }

        [Category("光谱仪设置/Spectrometer settings")]
        [DisplayName("01.是否启用光谱仪/Enable spectrometer")]
        [Browsable(true)]
        public bool IsUseSpectrum { get; set; }
        [Category("光谱仪设置/Spectrometer settings")]
        [DisplayName("02.光谱仪型号/Spectrometer model")]
        [Browsable(true)]
        public OSAType OSA_Type { get; set; }
        [Category("光谱仪设置/Spectrometer settings")]
        [DisplayName("03.光谱的地址/Spectral address")]
        [Browsable(true)]
        public string IPAddress { get; set; }
        [Browsable(true)]
        [Category("光谱仪设置/Spectrometer settings")]
        [DisplayName("04.光谱仪的通讯端口/Communication port of spectrometer")]
        public int Port { get; set; }
    }

    [Serializable]
    public class EquipmentSetting
    {

        [Category("00.源表选择/SMU Choice")]
        [Browsable(true)]
        [DisplayName("01.SMU Type/源表类型")]
        public eSMUType SMUType { set { _SMUType = value; } get { return _SMUType; } }
        public eSMUType _SMUType = eSMUType.SMU3002;
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("00.通信模式")]
        [Browsable(true)]
        public eCommiuncationMode VisionCommucationMode { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("01.相机通信IP")]
        public string CamereIP { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("02.参数通信端口")]
        public int ParameterPort { get; set; } = 8009;
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("03.上料相机通信端口")]
        public int LoadCamerePort { get; set; }
        //[Category("01.视觉配置")]
        //[DisplayName("04.上料相机(辅助)通信端口")]
        //public int RoughLoadCamerePort { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("05.右前相机通信端口")]
        public int OCRCamerePort { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("06.左前识别相机通信端口")]
        public int LowTestCamerePort { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("07.下料相机通信端口")]
        public int UnLoadCamerePort { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [Browsable(false)]
        [DisplayName("08.右后相机通信端口")]
        public int RightRearCamerePort { get; set; }
        [Category("01.视觉配置/Vision Configuration")]
        [Browsable(false)]
        [DisplayName("09.左后相机通信端口")]
        public int LeftRearCamerePort { get; set; }

        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("10.下相机通信端口")]
        public int DownCameraPort { get; set; }


        [Category("02.报警检测/Alarm Detection")]
        [DisplayName("01.是否启用真空 氮气 压缩空气检测")]
        public bool IsCheckVac_Air_N { get; set; }

        [Category("02.报警检测/Alarm Detection")]
        [DisplayName("02.是否启用 露点及冷水箱检测")]
        public bool IsCheckDewPoint { get; set; }
        [Category("02.报警检测/Alarm Detection")]
        [DisplayName("03.漏液检查是否取反")]
        public bool SingalRevse { get; set; } = false;

        [Category("02.报警检测/Alarm Detection")]
        [DisplayName("04.是否启用门报警")]
        public bool IsCheckDoorAlarm { get; set; }

        [Category("02.报警检测/Alarm Detection")]
        [DisplayName("05.Debug mode")]
        public bool IsDebugMode 
        {
            get 
            { 
                return isDebugEnabled;
            }
            set
            {
                isDebugEnabled = value;
                //GlobalTool.SetOutPut(OutPutNameType.DebugMode, isDebugEnabled);
            } 
        }
        bool isDebugEnabled = true;

        [Category("03.左平台相机Z轴")]
        [Browsable(false)]
        [DisplayName("01.串口设定")]
        public string LowTestZAdrr { get; set; }
        [Category("04.可变镜头模组")]
        [Browsable(false)]
        [DisplayName("01.串口设定")]
        public string LensCOMAddr { get; set; }
        private List<S_Di> _InPutList = new List<S_Di>();
        private List<S_Do> _OutPutList = new List<S_Do>();
        //private List<S_Di_Frm> _InPutListFrm = new List<S_Di_Frm>();
        [Category("03.输入输出配置/I/O configuration")]
        [DisplayName("01.输入配置")]
        public List<S_Di> InPutList { get { return _InPutList; } set { _InPutList = value; } }
        [Category("03.输入输出配置/I/O configuration")]
        [DisplayName("02.输出配置")]
        public List<S_Do> OutPutList { get { return _OutPutList; } set { _OutPutList = value; } }
        //[Category("01.输入输出配置")]
        //[DisplayName("03.监控输入配置")]
        //public List<S_Di_Frm> InPutListFrm { get { return _InPutListFrm; } set { _InPutListFrm = value; } }

        private List<SpectrumConfig> _SpectrumConfigs = new List<SpectrumConfig>();
        [Category("04.光谱仪设定/Spectrometer setting")]
        [DisplayName("01.光谱仪设定")]
        public List<SpectrumConfig> SpectrumConfigs { get { return _SpectrumConfigs; } set { _SpectrumConfigs = value; } }
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("11.视觉电脑的用户名称")]
        public string ViosnComptureName { get; set; } = "Admin";
        [Category("01.视觉配置/Vision Configuration")]
        [DisplayName("12.视觉电脑的用户密码")]
        public string ViosnCompturePwd { get; set; } = "123";

        [Category("05.TEC Setting")]
        [Browsable(true)]
        [DisplayName("01.TEC")]
        public List<TECEquiment> TECEquipment { get { return _TECEquipment; } set { _TECEquipment = value; } }
        private List<TECEquiment> _TECEquipment = new List<TECEquiment>();

        #region Tec
        private double _TecRange = 0.2;
        [Category("05.TEC Setting")]
        [DisplayName("02.TEC控制范围")]
        public double TECRange
        { get { return _TecRange; } set { _TecRange = value; } }


        private bool _IsWatchTec = true;
        [Category("05.TEC Setting")]
        [DisplayName("03.TEC监控")]
        public bool IsWatchTec
        { get { return _IsWatchTec; } set { _IsWatchTec = value; } }

        [Category("05.TEC Setting")]
        [DisplayName("04.启动检测时间(s)")]
        public double TimeCheckTecSafe { set; get; }

        [Category("05.TEC Setting")]
        [DisplayName("05.检测范围")]
        public double RangeCheckTecSafe { set; get; }

        [Category("05.TEC Setting")]
        [DisplayName("06.Delay")]
        public double TecDelay { set; get; } = 100; // 单位ms

        #endregion

        [Category("06.探针压力监测/ Probe pressure monitoring")]
        [DisplayName("02.启用探针压力")]
        public bool IsMonitorPress { get; set; }

        [Category("06.探针压力监测/ Probe pressure monitoring")]
        [DisplayName("01.串口设定")]
        public string MonitorCOMStr { get; set; }
        [Category("06.探针压力监测/ Probe pressure monitoring")]
        [DisplayName("03.RightStationChannel")]
        public int RightPinChannel { get; set; } = 1;
        [Category("06.探针压力监测/ Probe pressure monitoring")]
        [DisplayName("04.LeftStationChannel")]
        public int LeftPinChannel { get; set; } = 2;

        [Category("05.Pd Setting")]
        [Browsable(false)]
        [DisplayName("01.右平台前光 Pd 校准")]
        public List<EQPdSetting> RightStationFrontPdSeed { set; get; }
        [Category("05.Pd Setting")]
        [Browsable(false)]
        [DisplayName("02.右平台背光 Pd 校准")]
        public List<EQPdSetting> RightStationRearPdSeed { set; get; }
        [Category("05.Pd Setting")]
        [Browsable(false)]
        [DisplayName("03.左平台前光 Pd 校准")]
        public List<EQPdSetting> LeftStationFrontPdSeed { set; get; }
        [Category("05.Pd Setting")]
        [Browsable(false)]
        [DisplayName("04.左平台背光 Pd 校准")]
        public List<EQPdSetting> LeftStationRearPdSeed { set; get; }
        [Category("07.光源控制器配置/Light source controller configuration")]
        [DisplayName("01.控制器配置")]
        public List<LightControllerConfig> LightControllerConfiguration { set { _LightControllerConfiguration = value; } get { return _LightControllerConfiguration; } }
        [Category("07.光源控制器配置/Light source controller configuration")]
        [DisplayName("02.相机光源配置")]
        public List<CameraLightConfig> CameraLightConfiguration { set { _CameraLightConfiguration = value; } get { return _CameraLightConfiguration; } }
        private List<CameraLightConfig> _CameraLightConfiguration = new List<CameraLightConfig>();
        private List<LightControllerConfig> _LightControllerConfiguration = new List<LightControllerConfig>();

        [Category("08.轴卡设定/Axis configuration")]
        [Browsable(true)]
        [EditorAttribute(typeof(SelectDirDialog), typeof(UITypeEditor))]
        [DisplayName("01.配置1参数路径")]
        public string ConfigFile1 { set; get; } = @"C:\LIV\Config\DMC3000_0#.ini";
        [Category("08.轴卡设定/Axis configuration")]
        [Browsable(true)]
        [EditorAttribute(typeof(SelectDirDialog), typeof(UITypeEditor))]
        [DisplayName("02.配置2参数路径")]
        public string ConfigFile2 { set; get; } = @"C:\LIV\Config\DMC3000_1#.ini";
        [Category("08.轴卡设定/Axis configuration")]
        [Browsable(true)]
        [EditorAttribute(typeof(SelectDirDialog), typeof(UITypeEditor))]
        [DisplayName("03.配置2参数路径")]
        public string ConfigFile3 { set; get; } = @"C:\LIV\Config\DMC3000_2#.ini";

        [Category("08.冷却机配置")]
        [Browsable(false)]
        [DisplayName("01.冷却机设定")]
        public string PunpCOMAddr { get; set; }
        [Category("08.冷却机配置")]
        [Browsable(false)]
        [DisplayName("02.启用冷水机")]
        public bool IsUsePunp { get; set; }
        [Category("08.Ith")]
        [DisplayName("01.Ith使用Rough算法")]
        [Browsable(false)]
        public bool IsUseRoughIth { get; set; }


        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("00.XmlAutoLoadexePath")]
        public string ExecutablePath { set; get; }


        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("01.使用温湿度仪器")]
        public bool IsEnablePr3008 { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("02.温湿度仪器串口")]
        public string Pr3008Port { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("03.温湿度仪器地址")]
        public ushort Pr3008MoudBusAdress { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("04.启动温度报警")]
        public bool IsPr3008TemptrueAlarm { set; get; }
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("05.温度报警值上限")]
        public double Pr3008AlarmUpValue { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("06.温度报警值下限")]
        public double Pr3008AlarmDownValue { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("07.启动湿度报警")]
        public bool IsPr3008HumiTemptrueAlarm { set; get; }
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("08.湿度报警值上限")]
        public double Pr3008HumiAlarmUpValue { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("09.湿度报警值下限")]
        public double Pr3008HumiAlarmDownValue { set; get; }
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("10.温湿度记录周期(s)")]
        public int Pr3008InterValue { set; get; } = 10;
        [Browsable(true)]
        [Category("09.机台配置/Machine configuration")]
        [DisplayName("11.热忱温度记录周期(s)")]
        public int TecInterValue { set; get; } = 10;
        [Category("10.温湿度Log 数据库表/Temperature and Humidity Log Database Table")]
        [DisplayName("本地数据库链接信息")]
        public string LocalDataBaseConnectString { get; set; }


        [Browsable(true)]
        [Category("13.PLimit配置/PLimit configuration")]
        [DisplayName("01.启用PLimit监控")]
        public bool UsePLimitMonitor { get; set; }

        [Browsable(true)]
        [Category("13.PLimit配置/PLimit configuration")]
        [DisplayName("02.PLimit监控地址")]
        public string PLimitMonitorAdd { get; set; }


        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("1.启用切换版")]
        public bool IsUsedSwitchBoard { get; set; } = false;
        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("2.切换版配置")]
        public string SwitchComStr { get; set; }
        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("3.前光Pd通道")]
        public int 前光Pd通道 { get; set; } = 1;
        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("4.FFV Pd通道")]
        public int FFVPd通道 { get; set; } = 2;
        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("5.FFH Pd通道")]
        public int FFHPd通道 { get; set; } = 3;

        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("6.MPD Volt Channel")]
        public int MPDVoltChannel { get; set; } = 5;

        [Category("14.机台切换版配置/Machine Switching Version Configuration")]
        [DisplayName("7.LD Volt Channel")]
        public int LDVoltChannel { get; set; } = 6;


        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("1.启用切换版")]
        public bool IsUsedSwitchBoard_LS { get; set; } = false;
        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("2.切换版配置")]
        public string SwitchComStr_LS { get; set; }
        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("3.前光Pd通道")]
        public int 前光Pd通道_LS { get; set; } = 1;
        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("4.FFV Pd通道")]
        public int FFVPd通道_LS { get; set; } = 2;
        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("5.FFH Pd通道")]
        public int FFHPd通道_LS { get; set; } = 3;

        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("6.MPD Volt Channel")]
        public int MPDVoltChannel_LS { get; set; } = 5;

        [Category("14_1.左机台切换版配置/Machine Switching Version Configuration LS")]
        [DisplayName("7.LD Volt Channel")]
        public int LDVoltChannel_LS { get; set; } = 6;



        [Category("15.机台扫码MES服务/ Machine scanning MES service")]
        [DisplayName("1.启用MES服务")]
        public bool IsOracleDataBaseEnable { get; set; } = false;
        [Category("15.机台扫码MES服务/ Machine scanning MES service")]
        [DisplayName("2.数据库地址")]
        public string OracleDataBaseConStr { get; set; } = "Password=amtf;User ID=yjcustomer;Connection Lifetime=15;" +
                                                    "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=172.17.5.208)(PORT=1521)))" +
                                                    "(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=yjsys)))";
        #region 激光测高仪器
        [Category("16.激光测高仪配置/Laser Altimeter configuration")]
        [DisplayName("01.LoadSensor")]
        public HLG2 HLG_LoadSensor { get; set; } = new HLG2();
        [Category("16.激光测高仪配置/Laser Altimeter configuration")]
        [DisplayName("02.UnloadSensor")]
        public HLG2 HLG_UnloadSensor { get; set; } = new HLG2();
        #endregion

        #region 右平台矩阵开关

        [Category("20.右平台矩阵开关")]
        [DisplayName("01.启用切换")]
        [Browsable(false)]
        public bool IsRightMatSwitchEnable { get; set; }

      
        [Category("20.右平台矩阵开关")]
        [DisplayName("02.右平台矩阵开关地址")]
        [Browsable(false)]
        public string RightMatSwitchAdd { get; set; }
        [Browsable(false)]
        [Category("20.右平台矩阵开关")]
        [DisplayName("03.右LD通道")]
        public MatrixSwitch.eMatrixIn RightLD { get; set; } = MatrixSwitch.eMatrixIn.SMU1;
        [Browsable(false)]
        [Category("20.右平台矩阵开关")]
        [DisplayName("04.右EA通道")]
        public MatrixSwitch.eMatrixIn RightEA { get; set; } = MatrixSwitch.eMatrixIn.SMU2;
        [Category("20.右平台矩阵开关")]
        [DisplayName("05.右SOA通道")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixIn RightSOA { get; set; } = MatrixSwitch.eMatrixIn.SMU3;

        [Category("20.右平台矩阵开关")]
        [DisplayName("06.右负极通道")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixIn RightGND { get; set; } = MatrixSwitch.eMatrixIn.GND;

        [Category("20.右平台矩阵开关")]
        [DisplayName("07.右左探针")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightLeftProbe { get; set; } = MatrixSwitch.eMatrixOut.Probe1;

        [Category("20.右平台矩阵开关")]
        [DisplayName("08.右中探针")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightMidProbe { get; set; } = MatrixSwitch.eMatrixOut.Probe2;


        [Category("20.右平台矩阵开关")]
        [DisplayName("09.右右探针")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightRightProbe { get; set; } = MatrixSwitch.eMatrixOut.Probe3;


        [Category("20.右平台矩阵开关")]
        [DisplayName("10.右弹簧针负极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightPogoPin { get; set; } = MatrixSwitch.eMatrixOut.PogoPin;

        [Category("20.右平台矩阵开关")]
        [DisplayName("11.右前TO-正极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightTO1_P { get; set; } = MatrixSwitch.eMatrixOut.TO1_P;

        [Category("20.右平台矩阵开关")]
        [DisplayName("12.右前TO-负极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightTO1_N { get; set; } = MatrixSwitch.eMatrixOut.TO1_N;

        [Category("20.右平台矩阵开关")]
        [DisplayName("13.右后TO-正极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightTO2_P { get; set; } = MatrixSwitch.eMatrixOut.TO2_P;

        [Category("20.右平台矩阵开关")]
        [DisplayName("14.右后TO-负极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut RightTO2_N { get; set; } = MatrixSwitch.eMatrixOut.TO2_N;

        [Category("20.右平台矩阵开关")]
        [DisplayName("15.右前光-Pd开关号")]
        [Browsable(false)]
        public int RightMatPd1 { get; set; } = 49;
        [Category("20.右平台矩阵开关")]
        [DisplayName("16.右FFH-Pd开关号")]
        [Browsable(false)]
        public int RightMatPd2 { get; set; } = 50;
        [Category("20.右平台矩阵开关")]
        [DisplayName("17.右FFV-Pd开关号")]
        [Browsable(false)]
        public int RightMatPd3 { get; set; } = 51;

        #endregion

        #region 左平台矩阵开关

        [Category("21.左平台矩阵开关")]
        [DisplayName("01.启用切换")]
        [Browsable(false)]
        public bool IsLeftMatSwitchEnable { get; set; }

        [Category("21.左平台矩阵开关")]
        [DisplayName("02.左平台矩阵开关地址")]
        [Browsable(false)]
        public string LeftMatSwitchAdd { get; set; }

        [Category("21.左平台矩阵开关")]
        [DisplayName("03.左LD通道")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixIn LeftLD { get; set; } = MatrixSwitch.eMatrixIn.SMU1;
        [Category("21.左平台矩阵开关")]
        [DisplayName("04.左EA通道")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixIn LeftEA { get; set; } = MatrixSwitch.eMatrixIn.SMU2;
        [Category("21.左平台矩阵开关")]
        [DisplayName("05.左SOA通道")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixIn LeftSOA { get; set; } = MatrixSwitch.eMatrixIn.SMU3;

        [Category("21.左平台矩阵开关")]
        [DisplayName("06.左负极通道")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixIn LeftGND { get; set; } = MatrixSwitch.eMatrixIn.GND;

        [Category("21.左平台矩阵开关")]
        [DisplayName("07.左-左探针")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftLeftProbe { get; set; } = MatrixSwitch.eMatrixOut.Probe1;

        [Category("21.左平台矩阵开关")]
        [DisplayName("08.左-中探针")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftMidProbe { get; set; } = MatrixSwitch.eMatrixOut.Probe2;


        [Category("21.左平台矩阵开关")]
        [DisplayName("09.左-右探针")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftRightProbe { get; set; } = MatrixSwitch.eMatrixOut.Probe3;


        [Category("21.左平台矩阵开关")]
        [DisplayName("10.右弹簧针负极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftPogoPin { get; set; } = MatrixSwitch.eMatrixOut.PogoPin;

        [Category("21.左平台矩阵开关")]
        [DisplayName("11.右TO1-正极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftTO1_P { get; set; } = MatrixSwitch.eMatrixOut.TO1_P;

        [Category("21.左平台矩阵开关")]
        [DisplayName("12.右TO1-负极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftTO1_N { get; set; } = MatrixSwitch.eMatrixOut.TO1_N;

        [Category("21.左平台矩阵开关")]
        [DisplayName("13.右TO2-正极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftTO2_P { get; set; } = MatrixSwitch.eMatrixOut.TO2_P;

        [Category("21.左平台矩阵开关")]
        [DisplayName("14.右TO2-负极")]
        [Browsable(false)]
        public MatrixSwitch.eMatrixOut LeftTO2_N { get; set; } = MatrixSwitch.eMatrixOut.TO2_N;


        #endregion

        [Browsable(true)]
        [Category("11.扫码枪设定/Scan code gun setting")]
        [DisplayName("01.Enable Scan Barcode Fun")]
        public bool EnableScanFun { get; set; } = false;

        [Browsable(true)]
        [Category("11.扫码枪设定/Scan code gun setting")]
        [DisplayName("02. Load Scan Barcode Ip")]
        public string LoadScanPort { get; set; } = "192.168.170.181";
        [Browsable(true)]
        [Category("11.扫码枪设定/Scan code gun setting")]
        [DisplayName("03. UnLoad Scan Barcode Ip")]
        public string UnLoadScanPort { get; set; } = "192.168.170.182";


        [Browsable(false)]
        [Category("11.设备类型")]
        [DisplayName("01.DFB or EML")]
        public string EquipmentType { get; set; } = "DFB";

        [Browsable(false)]
        [Category("15.研发模式")]
        [DisplayName("01.使用研发计划配置")]
        public bool IsRDTestMode { get; set; } = false;

        [Browsable(false)]
        [Category("16.负极切换配置")]
        [DisplayName("01.启用右平台负极切换")]
        public bool UseNegativeSwitch { get; set; }

        [Browsable(false)]
        [Category("16.负极切换配置")]
        [DisplayName("02.右平台负极切换开关地址")]
        public string NegativeSwitchAdd { get; set; }

        [Browsable(false)]
        [Category("16.负极切换配置")]
        [DisplayName("03.启用左平台负极切换")]
        public bool LeftUseNegativeSwitch { get; set; }

        [Browsable(false)]
        [Category("16.负极切换配置")]
        [DisplayName("04.左平台负极切换开关地址")]
        public string LeftNegativeSwitchAdd { get; set; }


        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("01.Enable Srcew Fun")]
        public bool EnableSrcew { get; set; } = false;

        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("02. Load Srcew  Ip")]
        public string LoadScrewIp { get; set; } = "127.0.01";
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("02. Load Srcew  Ip2")]
        public string LoadScrewIp2 { get; set; } = "127.0.01";
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("02. Load Srcew  Port")]
        public int LoadScrewPort { get; set; } = 1502;
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("02. Load Srcew  Port2")]
        public int LoadScrewPort2 { get; set; } = 1502;
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("03. UnLoad Srcew  Ip")]
        public string UnLoadScrewIp { get; set; } = "127.0.01";
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("03. UnLoad Srcew  Ip2")]
        public string UnLoadScrewIp2 { get; set; } = "127.0.01";
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("04. UnLoad Srcew  Port")]
        public int UnLoadScrewPort { get; set; } = 1502;
        [Browsable(true)]
        [Category("12.螺丝批设定/Screwdriver setting")]
        [DisplayName("04. UnLoad Srcew  Port2")]
        public int UnLoadScrewPort2 { get; set; } = 1502;
        [Browsable(false)]
        [Category("13.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("01. Api Url")]
        public string ApiUrl { get; set; } = "httos://navatdsani li lumentuminc: net/ani/Generic/1.0/GFTDATA?n crteria=";
        [Browsable(false)]
        [Category("13.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("02. Api Query PreTestSN")]
        public string QueryPreTestDataCmd { get; set; } = "SELECT PARAMETERNAME,PARAMETERVALUE FROM TDSMFG.COC1310 PARAMETER V WHERE ";
        [Browsable(false)]
        [Category("13.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("03. Api Query PreTestData")]
        public string QueryPreTestEachCosDataCmd { get; set; } = "SELECT SERIALNUMBER,OPERATIONNAME,ASSEMBLYLOT,STARTTIME,UNLOADFIXTURESN,THRSH_DC, IOP_DC, PEAKWL_AT_IOP, MPDI_1600MA FROM TDSDATA.TESTDATA_1310_V v1 WHERE SERIALNUMBER in ([SNS])  AND OPERATIONNAME in ([OPERATIONNAME ]) AND  STARTTIME = (SELECT MAX(STARTTIME) FROM TDSDATA.TESTDATA_1310_V v2 WHERE v2.serialnumber = v1.serialnumber and v2.operationname = v1.operationname)";
        [Browsable(false)]
        [Category("13.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("04. Api Token")]
        public string ApiToken { get; set; } = "SELECT * FROM TDSMFG.COC1310_PARAMETER_V WHERE SERIALNUMBER = '[PARTSN]' AND OPERATIONNAME = '[TESTSTEP]' AND PARAMETERNAME in ('Thrsh_dc', 'Iop_dc', 'PeakWL_at_Iop3')";

        
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("01.Api_TDS")]
        public string Api_TDS { get; set; } = "https://navatdsapi.li.lumentuminc.net/api/NavaTDS/";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("02.Token_TDS")]
        public string Token_TDS { get; set; } = "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZSI6IkhSU0NPQzAxIiwiR1VJRCI6ImMwMTdmOWM1LTk2N2UtNDcwZC04MzY5LTdjNWQyOTFiN2MxMSJ9.v-vA_IZWHMpIxyl7D-py6_jOi_2sabgNmwAqt4Mnkj4hR4VwROkjG8RjfwACJeehsVVKkPiWQUqcAM_zPCE2bQ";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("03.Api_FailureCode")]
        public string Api_FailureCode { get; set; } = "https://navatdsapi.li.lumentuminc.net/api/KaizenTDS/GetCOCFailurecode_Post";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("04.Token_FailureCode")]
        public string Token_FailureCode { get; set; } = "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJVc2VyTmFtZSI6IkhSU0NPQzAxIiwiR1VJRCI6ImMwMTdmOWM1LTk2N2UtNDcwZC04MzY5LTdjNWQyOTFiN2MxMSJ9.v-vA_IZWHMpIxyl7D-py6_jOi_2sabgNmwAqt4Mnkj4hR4VwROkjG8RjfwACJeehsVVKkPiWQUqcAM_zPCE2bQ";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("05.Api_Lot")]
        public string Api_Lot { get; set; } = "http://patappmesprd03h.li.lumentuminc.net:1310/api/";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("06.Token_Lot")]
        public string Token_Lot { get; set; } = "Kvij208g7GUXfwLNprFdf5QsGph9cwyfkrsmw9_YuDQ";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("07.Api_SnList")]
        public string Api_SnList { get; set; } = $"http://patappmesprd03h:98/CamInterfaceSvc.svc/ContainerStatus";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("08.Token_SnList")]
        public string Token_SnList { get; set; } = "KvFBprCqq0cuLzipm44SB3pJjPRymmICjviZqAmLV7Y";
        [Category("17.LMT WebApi Config/LMT WebApi Config")]
        [DisplayName("09.OCR_Pattern")]
        public string OCR_Pattern { get; set; } = @"^[A-Z0-9]{3}[A-Z0-9]{3}$";

        [Category("18.AAVS/AAVS")]
        [DisplayName("01.Enable AAVS")]
        public bool EnableAAVS { get; set; }=false;


        [Category("18User automatic logout time")]
        [DisplayName("01.Logout time(Minutes)")]
        public double LogoutTime { get; set; } = 30;
    }


    [Serializable]
    public class CameraLightConfig
    {
        [DisplayName("相机光源名称/Camera light source name")]
        public LightControllerName CameraName { set; get; }
        [DisplayName("指定控制器名称/Specify controller name")]
        public string LightControllerName { set; get; }
        [DisplayName("光源通道/Light source channel")]
        public int Channel { set; get; }

        public override string ToString()
        {
            return LightControllerName;
        }
    }
    public class LightControllerConfig
    {
        [DisplayName("控制器名称/Controller Name")]
        public string LightControllerName { set; get; }
        private eLightType _LightControllerType = eLightType.Mvotem;
        [DisplayName("控制器类型/controller type")]
        public eLightType LightControllerType { set { _LightControllerType = value; } get { return _LightControllerType; } }
        [DisplayName("控制器地址/control address")]
        public string ControllerAdrr { set; get; }

        public override string ToString()
        {
            return LightControllerName;
        }
    }


    public class S_Di
    {
        public int InPutNo { get; set; }
        public int CardNo { get; set; }
        public int CanNode { get; set; } = -1;
        public InPutNameType DiName { get; set; }
        public string DiDec { get; set; }
        public string EnDiDec { get; set; }
       
        public override string ToString()
        {
            return string.Format("Card:[{0}] Channel:[{1}] Desp.:[{2}]", new object[] { CardNo, InPutNo, DiName });
        }
    }

    public class S_Do
    {
        public int OutPutNo { get; set; }
        public int CardNo { get; set; }
        public int CanNode { get; set; } = -1;
        public OutPutNameType DoName { get; set; }
        public string DoDec { get; set; }
        public string EnDec { get; set; }
        public override string ToString()
        {
            return string.Format("Card:[{0}] Channel:[{1}] Desp.:[{2}]", new object[] { CardNo, OutPutNo, DoName });
        }
    }

    [Serializable]
    public class TECEquiment
    {
        [Category("TEC Setting")]
        [DisplayName("01.TECCOMAddr")]
        public string TECCOMAddr
        { get; set; }
        private List<TecOffset> _Offset = new List<TecOffset>();
        [Category("TEC Setting")]

        [DisplayName("02.TEC_Offset")]
        public List<TecOffset> Offset { set { _Offset = value; } get { return _Offset; } }
        [Category("TEC Setting")]
        [DisplayName("03.TEC_BingStation")]
        [Browsable(true)]//Brain 20241125
        public WorkStation BingStation { set; get; }
        

    }
    public class TecOffset
    {
        [Category("TEC Setting")]
        [Browsable(true)]
        [DisplayName("01.补偿温度上限_Compensation temperature upper limit")]
        public double RangeMaxValue { set; get; }
        [Category("TEC Setting")]
        [DisplayName("02.补偿温度下限_Compensation temperature lower limit")]
        public double RangeMinValue { set; get; }
        [Category("TEC Setting")]
        [DisplayName("03.补偿温度_compensation temperature")]
        public double Offset { set; get; }
        [Category("TEC Setting")]
        [DisplayName("04.是否启用吹气功能_Enable the blowing function")]
        public bool IsNeedAirWork { set; get; }
        [Category("TEC Setting")]
        [Browsable(true)]//Brain 20241125
        [DisplayName("05.Tec输出模式_Tec output mode")]
        public eOutPutMode OutPutMode { set; get; }       

        [Category("TEC Setting")]
        [DisplayName("06.Tec PID 启用_Tec PID Enable")]
        public bool IsSetPID { set; get; }

        [Category("TEC Setting")]
        [DisplayName("07.Tec PID P值_Tec PID P Value")]
        public double PValue { set; get; }

        [Category("TEC Setting")]
        [DisplayName("08.Tec PID I值_Tec PID I Value")]
        public double IValue { set; get; }
        [Category("TEC Setting")]
        [DisplayName("09.Tec PID D值_Tec PID D Value")]
        public double DValue { set; get; }

        [Category("TEC Setting")]
        [DisplayName("10.Tec PID调整间隔 启用_Tec PID adjustment interval enabled")]
        public bool IsSetPIDInterVal { set; get; }
        [Category("TEC Setting")]
        [DisplayName("11.PID调整间隔_PID adjustment interval")]
        public double InterValTime { set; get; }

        public override string ToString()
        {
            return string.Format("Rang {0}~{1},Offset {2}", new object[] { RangeMinValue, RangeMaxValue, Offset });
        }
    }

    public enum eOutPutMode
    {
        Cooling_Mode = 0,
        Heating_Mode = 1,
        Bidirectional_Mode = 2,
    }
    public enum eLightType
    {
        Mvotem,
        CoolLens,
        JIALI
    }
}
