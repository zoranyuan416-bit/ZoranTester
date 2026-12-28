using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
   public  class SOASweepParameter
    {
        public double IfRange { set; get; }
        public double IfStart { set; get; }
        public double IfStep { set; get; }
        public double IfStop { set; get; }
        public double SourceDelay { set; get; }
        public double NPLC { set; get; }
        public double VfRange { set; get; }

        public double PoRange { set; get; }
        public double RPoRange { set; get; }
        public double PdRevseVotage { set; get; }
        public double LDCurrent { set; get; }
        public double EAVolt { set; get; }

        public string TestName { set; get; }

    }
}
