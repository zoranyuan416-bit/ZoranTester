using IStelightSMU;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{

    public class SpectrumParameter
    {
        public string LDDriveSel { set; get; }
        public double FixPower { set; get; }
        public double IthKValue { set; get; }
        public double IthBValue { set; get; }
        public string LDDriverMode { set; get; }
        public double PulseOnTime { set; get; }
        public double PulseOffTime { set; get; }
        public double CenterWL { set; get; }
        public double Span { set; get; }
        public double RefLevel { set; get; }
        public double Resolution { set; get; }
        public string Sensitivity { set; get; }
        public double SweepPoints { set; get; }
        public string AverageTimes { set; get; }
        public string SweepSpeed { set; get; }

    
        public double ModeDiff { set; get; }
        public string SMSRMode { set; get; }
        public double SMSRMask { set; get; }
     
        public string EAEnable { set; get; }
        public string FPMode { set; get; } = "OFF";
        public double EAVoltage { set; get; }
        public string SOAEnable { set; get; } = "OFF";
        public double SOACurrent { set; get; }

        public string SOASourceType = "Current";
        public double SMSRMDiff { set; get; }
        private string _Threshold_Mode = "OFF";
        private string _RMS_Mode = "OFF";
        private string _Env_Mode = "OFF";
        public string Threshold_Mode { set { _Threshold_Mode = value; } get { return _Threshold_Mode; } }
        public string RMS_Mode { set { _RMS_Mode = value; } get { return _RMS_Mode; } }
        public string Env_Mode { set { _Env_Mode = value; } get { return _Env_Mode; } }
        public double ThreshValue { set; get; }
        public string ModeFit { set; get; } = "OFF";

        public string NeedCalRang { set; get; } = "ON";
        public bool IsForRaman { get; set; } = false;
        public int DelayTime { get; set; } = 0;//add by yxg 20260720  增加延时，每次光谱测试之间的等待间隔
        public int DelayTime2 { get; set; } = 0;//add by yxg 20260720  增加延时，用来控制Power on后延时再测量
        public RamanOSAParameter Raman { get; set; } = new RamanOSAParameter();


    }
}
