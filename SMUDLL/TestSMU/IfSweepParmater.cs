using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
  public  class IfSweepParmater
    {
      public double IfRange { set; get; }
      public double IfStart { set; get; }
      public double IfStep { set; get; }
      public double IfStop { set; get; }
      public double SourceDelay { set; get; }
      public double NPLC { set; get; }
      public double VfRange { set; get; }
      public string SweepMode { set; get; }
      public double PulseOnTime { set; get; }
      public double PulseOffTime { set; get; }
      public double PoRange { set; get; }     
      public double RPoRange { set; get; }

      public bool IsList { set; get; }
      public string ListFilePath { set; get; }

      public double PdRevseVotage { set; get; }

      public string EAEnable { set; get; }
      public double EAVoltage { set; get; }
        public string SOAEnable { set; get; } = "OFF";
        public double SOACurrent { set; get; }

       
        public string SOASourceType = "Current";

        public string TestName { set; get; }
    }
}
