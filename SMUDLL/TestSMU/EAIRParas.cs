using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
  public  class EAIRParas
    {

        public double VfRange { set; get; }
        public double VfStart { set; get; }
        public double VfStep { set; get; }
        public double VfStop { set; get; }
        public double SourceDelay { set; get; }
        public double NPLC { set; get; }
        public double IfRange { set; get; }

        public string TestName { set; get; }
    }
}
