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
        public double IfRange { set; get; }
        public string SweepMode { set; get; }
        public double PoRange { set; get; }
        public double PdRevseVotage { set; get; }
        public double LDCurrent { set; get; }
        public double EACurrentClamp { set; get; }
        public string SOAEnable { set; get; } = "OFF";
        public double SOACurrent { set; get; }

        public string TestName { set; get; }

        public string SOASourceType = "Current";
    }
}
