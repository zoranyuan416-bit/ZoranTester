using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
   public class IrLDParamter
    {
       public double IrRange { set; get; }
       public double VrRange { set; get; }
       public double VrLevel { set; get; }
       public double WaitTime { set; get; }
    }

    public class LMTVrLDParamter
    {
        public double VrDcLim { set; get; } = 0.01;
        public double IrLimit { set; get; } = 0.02;
        public double VrRange { set; get; } = 6;
        public double VrStartLevel { set; get; } = -0.5;
        public double VrStepLevel { set; get; } = -0.1;
        public double VrEndLevel { set; get; } = -5;
        public int WaitTime { set; get; } = 10;
    }

    public class LMTMPDIVParamter
    {
        public double IRange { set; get; } = 0.02;
        public double VRange { set; get; } = 6;
        public double VStartLevel { set; get; } = 0;
        public double VStepLevel { set; get; } =1;
        public double VEndLevel { set; get; } = 0.25;
    }
    public class VfLDParamter
    {
        public double IfRange { set; get; } = 1;
        public double VfRange { set; get; } = 6;
        public double IfLevel { set; get; } = 200;
        public double WaitTime { set; get; }
        public double LimitV { get; set; } = 2.5;//YXG 20250730

        public double OpenLim { get; set; } = 160;//YXG 20250805 If the measure back current < 160mA(200mA*0.8) set 1 else set 0
        public double ShortLim { get; set; } = 0.2;//YXG 20250805 If the measure back volt < 0.2V set 1 else set 0

    }
}
