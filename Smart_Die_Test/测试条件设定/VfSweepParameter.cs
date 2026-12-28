using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class VfSweepParameter
    {
        public double VfStart { set; get; } = 0;
        public double VfEnd { set; get; } = 1.5;
        public double VfStep { set; get; } = 0.01;
        public double VfRange { set; get; } = 6;
        public double IfRange { set; get; } = 10;

        public double IfLimit { set; get; } = 1000;

        public double SourceDelay { set; get; } = 0.2;
        public double NPLC { set; get; } = 1.1;
        public string SweepMode { set; get; } = "CW";
        public double PulseOnTime { set; get; } = 0.2;
        public double PulseOffTime { set; get; } = 0.2;
        public double CoolingDelay { set; get; } = 2;
        public int TestCount { set; get; } = 1;
        public double PdRange { set; get; } = 10;
        public double MpdRange { set; get; } = 10;
        public double MpdBias { set; get; } = 0;


    }
}
