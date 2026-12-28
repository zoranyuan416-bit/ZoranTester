using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
   public  class SOASweepParameter
    {
        public double IfRange { set; get; } = 1000;
        public double IfStart { set; get; } = 0;
        public double IfStep { set; get; } = 0.2;
        public double IfStop { set; get; } = 100;
        public double SourceDelay { set; get; } = 0.2;
        public double NPLC { set; get; } = 0.2;

        public string DriveMode { set; get; }
        public double PulseOnTime { set; get; }
        public double PulseOffTime { set; get; }

        public double VfRange { set; get; } = 10;

        public double PoRange { set; get; } = 100;
        public double RPoRange { set; get; } = 10;
        public double PdRevseVotage { set; get; } = 0;
        public double LDCurrent { set; get; } = 0;
        public double EAVolt { set; get; } = 0;
        public string EAEnable { set; get; } = "false";
 
    }
}
