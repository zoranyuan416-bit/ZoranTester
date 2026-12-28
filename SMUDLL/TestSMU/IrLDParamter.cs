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
    public class VfLDParamter
    {
        public double IfRange { set; get; }
        public double VfRange { set; get; }
        public double IfLevel { set; get; }
        public double WaitTime { set; get; }
    }

    public class IsolationParamter
    {
        public double ID_GN_Volt { set; get; }
        public double ID_EA_Volt { set; get; }
        public double IL_GN_LD_Volt { set; get; }
        public double IL_GN_EA_Volt { set; get; }

        public double IL_EA_LD_Volt { set; get; }
        public double IL_EA_EA_Volt { set; get; }

        public double WaitTime { set; get; }

        public double ID_Range { set; get; }
        public double IL_Range { set; get; }
    }
}
