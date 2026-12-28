using stelightStdSMUApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IStelightSMU
{
    public class SweepCurrentStruct_bak
    {
        [Category("01.扫描参数设置")]
        [DisplayName("04.前光pd的Range(mA)")]
        public double FrontPdRange { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("05.后光pd的Range(mA)")]
        public double RearPdRange { set; get; }
        public double StartCureent { set; get; }
        public double StepCurrent { set; get; }
        public double StopCurrent { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("06.Ld的Range(mA)")]
        public double MasterCurrentRange { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("07.测量电压的Range(V)")]
        public double MasterSensRange { set; get; }


        [Category("01.扫描参数设置")]
        [DisplayName("06.EA的Range(mA)")]
        public double ThirdSlaverSensRange { set; get; }


        public string MasterSessionName { set; get; }
        public string SlaverSessionName { set; get; }
        public string SecondSlaverSessionName { set; get; }

        public string ThirdSlaverSessionName { set; get; }
        public string FourthSlaverSessionName { set; get; }


        [Category("01.扫描参数设置")]
        [DisplayName("08.源测量NPLC时间(us)")]
        public double SourceNPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("09.前光测量PdNPLC时间(us)")]
        public double Pd1NPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("10.背光测量PdNPLC时间(us)")]
        public double Pd2NPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("11.脉冲扫描的低电平时间(us)")]
        public double PulseOffTime { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("12.脉冲扫描的高电平时间(us)")]
        public double PulseOnTime { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("13.源souceDelay时间(us)")]
        public double SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("14.前光SourceDelay时间(us)")]
        public double Pd1SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("15.后光SourceDelay时间(us)")]
        public double Pd2SourceDelay { set; get; }

        [Category("01.扫描参数设置")]
        [DisplayName("16.扫描模式 true list false swe")]
        public bool IsList { set; get; } = false;
        [Category("01.扫描参数设置")]
        [DisplayName("17.list 文件路径 ")]
        public string ListPath { set; get; }

        public int SenseMode { set; get; }

        public double CurLimit { set; get; }

        public int EALDOnTimeDelay_ms { set; get; } = 300;

        public double DFBLimitV { set; get; } = 3;
        public double EALimitI { set; get; } = 0.1;
        public double SOALimitV { set; get; } = 3;

        public double EASweepVoltOffset { set; get; } = 0;


        /// <summary>
        /// 0 n*Sweep(Point)  1 Sweep(Point*n)  2 Sweep(Point->n)
        /// </summary>
        public int SweepTestType { set; get; } = 0;//Brain 20250212
    }
    public class SweepCurrentStruct
    {
        [Category("01.扫描参数设置")]
        [DisplayName("04.前光pd的Range(mA)")]
        public double FrontPdRange { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("05.后光pd的Range(mA)")]
        public double RearPdRange { set; get; }
        public double StartCureent { set; get; }
        public double StepCurrent { set; get; }
        public double StopCurrent { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("06.Ld的Range(mA)")]
        public double MasterCurrentRange { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("07.测量电压的Range(V)")]
        public double MasterSensRange { set; get; }


        [Category("01.扫描参数设置")]
        [DisplayName("06.EA的Range(mA)")]
        public double ThirdSlaverSensRange { set; get; }


        public string MasterSessionName { set; get; }
        public string SlaverSessionName { set; get; }
        public string SecondSlaverSessionName { set; get; }

        public string ThirdSlaverSessionName { set; get; }
        public string FourthSlaverSessionName { set; get; }


        [Category("01.扫描参数设置")]
        [DisplayName("08.源测量NPLC时间(us)")]
        public double SourceNPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("09.前光测量PdNPLC时间(us)")]
        public double Pd1NPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("10.背光测量PdNPLC时间(us)")]
        public double Pd2NPLC { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("11.脉冲扫描的低电平时间(us)")]
        public double PulseOffTime { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("12.脉冲扫描的高电平时间(us)")]
        public double PulseOnTime { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("13.源souceDelay时间(us)")]
        public double SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("14.前光SourceDelay时间(us)")]
        public double Pd1SourceDelay { set; get; }
        [Category("01.扫描参数设置")]
        [DisplayName("15.后光SourceDelay时间(us)")]
        public double Pd2SourceDelay { set; get; }

        [Category("01.扫描参数设置")]
        [DisplayName("16.扫描模式 true list false swe")]
        public bool IsList { set; get; } = false;
        [Category("01.扫描参数设置")]
        [DisplayName("17.list 文件路径 ")]
        public string ListPath { set; get; }

        public int SenseMode { set; get; }

        public double CurLimit { set; get; }

        public int EALDOnTimeDelay_ms { set; get; } = 300;

        public double DFBLimitV { set; get; } = 3;
        public double EALimitI { set; get; } = 0.1;
        public double SOALimitV { set; get; } = 3;

        public double EASweepVoltOffset { set; get; } = 0;
        public int TestCount { set; get; } = 1;//Brain LMT
        public bool IsLMT { set; get; } = true;//Brain LMT

        public double StepOffset { get; set; } // zxf LMT

        public int BufferIndex { get; set; } // zxf LMT


        /// <summary>
        /// 0 n*Sweep(Point)  1 Sweep(Point*n)  2 Sweep(Point->n)
        /// </summary>
        public int SweepTestType { set; get; } = 0;//Brain 20250212

        public string OCR { set; get; }

        public RamanParameter Raman { get; set; } = new RamanParameter();//by yxg20251105 vektrex源表分段扫描的设置参数

        public double LDBiasCurrent { get; set; }//by yxg20260622 LDBias电流

        public bool  IsBackward { set; get; }=false;

        public SweepCurrentStruct Clone()
        {
            return new SweepCurrentStruct
            {
                FrontPdRange = FrontPdRange,
                RearPdRange = RearPdRange,
                StartCureent = StartCureent,
                StepCurrent = StepCurrent,
                StopCurrent = StopCurrent,

                MasterCurrentRange = MasterCurrentRange,
                MasterSensRange = MasterSensRange,
                ThirdSlaverSensRange = ThirdSlaverSensRange,

                MasterSessionName = MasterSessionName,
                SlaverSessionName = SlaverSessionName,
                SecondSlaverSessionName = SecondSlaverSessionName,
                ThirdSlaverSessionName = ThirdSlaverSessionName,
                FourthSlaverSessionName = FourthSlaverSessionName,

                SourceNPLC = SourceNPLC,
                Pd1NPLC = Pd1NPLC,
                Pd2NPLC = Pd2NPLC,

                PulseOffTime = PulseOffTime,
                PulseOnTime = PulseOnTime,

                SourceDelay = SourceDelay,
                Pd1SourceDelay = Pd1SourceDelay,
                Pd2SourceDelay = Pd2SourceDelay,

                IsList = IsList,
                ListPath = ListPath,

                SenseMode = SenseMode,
                CurLimit = CurLimit,

                EALDOnTimeDelay_ms = EALDOnTimeDelay_ms,

                DFBLimitV = DFBLimitV,
                EALimitI = EALimitI,
                SOALimitV = SOALimitV,

                EASweepVoltOffset = EASweepVoltOffset,

                TestCount = TestCount,
                IsLMT = IsLMT,

                StepOffset = StepOffset,
                BufferIndex = BufferIndex,

                SweepTestType = SweepTestType,

                OCR = OCR,

                Raman = Raman?.Clone(),
                LDBiasCurrent = LDBiasCurrent,
                IsBackward= IsBackward,

            };
        }
    }
    public class SweepVoltStruct
    {
        public override string ToString()
        {
            string res= $"OCR:{OCR},VoltBias:{VoltBias},StartVolt:{StartVolt},StepVolt:{StepVolt},StopVolt:{StopVolt},LDCurrentRange:{LDCurrentRange},LDVoltRange:{LDVoltRange},LDCurrentLimit:{LDCurrentLimit},PDRange:{PDRange},MPDRange:{MPDRange},LDSessionName:{LDSessionName},PDSessionName:{PDSessionName},MPDSessionName:{MPDSessionName},MPDBiasSessionName:{MPDBiasSessionName},NPLC:{NPLC},SourceDelay:{SourceDelay}";
            return res;
        }
        public string OCR { get; set; }
        public double VoltBias { get; set; }
        public double StartVolt { set; get; }
        public double StepVolt { set; get; }
        public double StopVolt { set; get; }
        public double LDCurrentRange { set; get; }
        public double LDVoltRange { set; get; }
        public double LDCurrentLimit { set; get; }
        public double PDRange { set; get; }
        public double MPDRange { set; get; }
        public string LDSessionName { set; get; }
        public string PDSessionName { set; get; }
        public string MPDSessionName { set; get; }
        public string MPDBiasSessionName { set; get; }
        public double NPLC { set; get; }
        public double SourceDelay { set; get; }

        public double PulseOnTime { set; get; }
        public double PulseOffTime { set; get; }

        public double CoolingTime { set; get; }
        public int TestCount { set; get; }
        public bool IsBackward { set; get; } = false;

    }
    /// <summary>
    /// RamanLivParameter
    /// </summary>
    public class RamanParameter
    {
        public RamanParameter()
        {
            LIV_pdrange1 = 10;
            LIV_on1 = 50;
            LIV_off1 = 250;
            LIV_delay1 = 12;
            LIV_aperture1 = 6;
            LIV_digi_delay1 = 20;
            LIV_digi_aperture1 = 14;
            LIV_segment1 = 800;
            LIV_CCOM1 = 2;
            LIV_RCOM1 = 1;
            LIV_RampMode = "DEFAULT";
            LIV_COMP_Volt1 = 10;

            LIV_pdrange2 = 10;
            LIV_on2 = 20;
            LIV_off2 = 280;
            LIV_delay2 = 13;
            LIV_aperture2 = 8;
            LIV_digi_delay2 = 14;
            LIV_digi_aperture2 = 2;
            LIV_CCOM2 = 3;
            LIV_RCOM2 = 3;
            LIV_segment2 = 1500;
            LIV_RampMode2 = "DEFAULT";
            LIV_COMP_Volt2 = 10;

            LIV_pdrange3 = 10;
            LIV_on3 = 10;
            LIV_off3 = 290;
            LIV_delay3 = 10;
            LIV_aperture3 = 3;
            LIV_digi_delay3 = 12;
            LIV_digi_aperture3 = 2;
            LIV_CCOM3 = 3;
            LIV_RCOM3 = 3;
            LIV_RampMode3 = "DEFAULT";
            LIV_COMP_Volt3 = 10;

            LIV_BackPoint = 4;
            LIV_SplicingType = "Single";
            LIV_EnableCorr = true;
        }
        public double LIV_pdrange1 { get; set; }
        public double LIV_on1 { get; set; }
        public double LIV_off1 { get; set; }
        public double LIV_delay1 { get; set; }
        public double LIV_aperture1 { get; set; }
        public double LIV_digi_delay1 { get; set; }
        public double LIV_digi_aperture1 { get; set; }
        public double LIV_segment1 { get; set; }
        public int LIV_CCOM1 { get; set; }
        public int LIV_RCOM1 { get; set; }
        public string LIV_RampMode { get; set; }
        public double LIV_COMP_Volt1 { get; set; }


        public double LIV_pdrange2 { get; set; }
        public double LIV_on2 { get; set; }
        public double LIV_off2 { get; set; }
        public double LIV_delay2 { get; set; }
        public double LIV_aperture2 { get; set; }
        public double LIV_digi_delay2 { get; set; }
        public double LIV_digi_aperture2 { get; set; }
        public double LIV_segment2 { get; set; }
        public int LIV_CCOM2 { get; set; }
        public int LIV_RCOM2 { get; set; }
        public string LIV_RampMode2 { get; set; }
        public double LIV_COMP_Volt2 { get; set; }


        public double LIV_pdrange3 { get; set; }
        public double LIV_on3 { get; set; }
        public double LIV_off3 { get; set; }
        public double LIV_delay3 { get; set; }
        public double LIV_aperture3 { get; set; }
        public double LIV_digi_delay3 { get; set; }
        public double LIV_digi_aperture3 { get; set; }
        public int LIV_CCOM3 { get; set; }
        public int LIV_RCOM3 { get; set; }
        public string LIV_RampMode3 { get; set; }
        public double LIV_COMP_Volt3 { get; set; }

        public int LIV_BackPoint { get; set; } = 0;
        public string LIV_SplicingType { get; set; } = "Single";
        public bool LIV_EnableCorr { get; set; } = true;

        public double LIV_dcp_offset { get; set; } = 0;
        public bool LIV_enableDCP { get; set; } = false;
        public RamanParameter Clone()
        {
            return (RamanParameter)MemberwiseClone();
        }
    }

    public class RamanOSAParameter
    {
        public bool EnableRoughScan { get; set; } = false;
        public double RoughSpan { get; set; } = 100;
        public double Resolution { get; set; }=0.1;
        public double SweepSpeed { get; set; } = 1;
        public string Sensitivity { get; set; }

    }

    public class cCurrentSourceSetting
    {
        public double CurrentLevelRange { set; get; }
        public double VoltLimit { set; get; }
        public double VoltLimitRange { set; get; }
        public double SourceDelay { set; get; }
        public double CurrentLev { set; get; }
    }
    public class cVoltSourceSetting
    {
        public double VoltLevelRange { set; get; }
        public double CurrentLimit { set; get; }
        public double CurrentLimitRange { set; get; }
        public double SourceDelay { set; get; }
        public double VoltLev { set; get; }
    }
    public class SingleSMUNConfig
    {
        public string DeviceName { get; set; }
        public string IpString { get; set; }
        public string Channel { get; set; }

        public string SYNCMode { set; get; }
        public string TriggerIOChannel { set; get; }

        public string InterSYNCMode { set; get; }

    }
    public class SMUConfigCollection
    {
        public int SMUSweepTimes { set; get; }
        public List<SingleSMUNConfig> SMU { set; get; }
        private List<SingleSMUNConfig> _SMU = new List<SingleSMUNConfig>();
        public double SMUCurLimit { set; get; } = 0.2;

    }
}
