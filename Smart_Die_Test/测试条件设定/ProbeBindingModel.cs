using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class ProbeBindingModel
    {
        public string LeftProbe { set; get; } = "EA";
        public string MidProbe { set; get; } = "LD";
        public string RightProbe { set; get; } = "SOA";
        public string PogoPin { set; get; } = "GND";

    }

}
