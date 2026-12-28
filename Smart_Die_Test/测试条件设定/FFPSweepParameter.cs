using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{

    public class FFPSweepParameter
    {
        public string LDDriveSel { set; get; }
        public double FixPower { set; get; }
        public double IthKValue { set; get; }
        public double IthBValue { set; get; }
        public string LDDriverMode { set; get; }
        public double PulseOnTime { set; get; }
        public double PulseOffTime { set; get; }

        public string EAEnable { set; get; }
        public double EAVoltage { set; get; }
        public string SOAEnable { set; get; } = "OFF";
        public double SOACurrent { set; get; }

        public string SOASourceType = "Current";

        public double FFPGain { set; get; }
        public int ReadWait { set; get; }
        public double SourceDelay { set; get; } = 0.1;
        public int ReadNplc { set; get; } = 1;

        public double ReadAperture { set; get; } = 1;
        public double ReadRange { set; get; }
        public int SmoothWid { set; get; }
        public int SmoothCount { set; get; }
    }
}
