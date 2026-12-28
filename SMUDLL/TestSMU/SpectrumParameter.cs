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

        public string TestName { set; get; }

    }
}
