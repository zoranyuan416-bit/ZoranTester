using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
   public  class EASweepParameter
    {
        public double VfRange { set; get; }
        public double VfStart { set; get; }
        public double VfStep { set; get; }
        public double VfStop { set; get; }
        public double SourceDelay { set; get; }
        public double NPLC { set; get; }

        public string DriveMode { set; get; }
        public double PulseOnTime { set; get; }
        public double PulseOffTime { set; get; }

        public double IfRange { set; get; }
        public string SweepMode { set; get; } = "PD";
        public double PoRange { set; get; }
        public double BPoRange { set; get; }
        public double PdRevseVotage { set; get; }
        public double LDCurrent { set; get; }
        public double EACurrentClamp { set; get; }
        public string SOAEnable { set; get; } = "OFF";
        public double SOACurrent { set; get; } = 0;

       
        public string SOASourceType = "Current";

        public double EAVoltOffset { set; get; } = 0;
    }
}
