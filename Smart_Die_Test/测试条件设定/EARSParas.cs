using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
  public  class EARSParas
    {
        public double IfRange { set; get; }
        public double VfRange { set; get; }
        public double IfStart { set; get; }
        public double IfStep { set; get; }
        public double IfStop { set; get; }
        public double SourceDelay { set; get; }
        public double NPLC { set; get; }

        public string SweepMode { set; get; } = "CW";
        public double PulseOnTime { set; get; }
        public double PulseOffTime { set; get; }

        public string TestName { set; get; }
    }

  public class EAIRParas
  {
      public double VfRange { set; get; }
      public double VfStart { set; get; }
      public double VfStep { set; get; }
      public double VfStop { set; get; }
      public double SourceDelay { set; get; }
      public double NPLC { set; get; }
      public double IfRange { set; get; }

  }


  public class EARoFixParas
  {
      public double IfRange { set; get; }
      public double VfRange { set; get; }
      public double Vr1 { set; get; }
      public double Vr2 { set; get; }
      public double WaitTime { set; get; }
  }
}
