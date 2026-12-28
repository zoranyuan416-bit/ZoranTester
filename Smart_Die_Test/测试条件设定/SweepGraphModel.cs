using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class IfSweepGraphModel
    {
        public double LdCurScale { set; get; } = 20;
        public double LdCurDiv { set; get; } = 6;
        public double VfScale { set; get; } = 3;
        public double VfDiv { set; get; } = 1;
        public double PoScale { set; get; } = 5;
        public double PoDiv { set; get; } = 6;
        public double SeScale { set; get; } = 5;
        public double SeDiv { set; get; } = 0.2;
        public double RdScale { set; get; } = 5;
        public double RdDiv { set; get; } = 0.2;
        public double RearPoScale { set; get; } = 5;
        public double RearPoDiv { set; get; } = 2;
        public double RearSeScale { set; get; } = 5;
        public double RearSeDiv { set; get; } = 0.2;
        public double EACurScale { set; get; } = 5;
        public double EACurDiv { set; get; } = 6;
    }

    public class EASweepGraphModel
    {
        public double VfScale { set; get; } = 5;
        public double VfDiv { set; get; } = 1;

        public double EACurScale { set; get; } = 5;
        public double EACurDiv { set; get; } = 4;

        public double PoScale { set; get; } = 6;
        public double PoDiv { set; get; } = 5;

        public double DexScale { set; get; } = 1;
        public double DexDiv { set; get; } = 0.02;

        public double EARmScale { set; get; } = 10;
        public double EARmDiv { set; get; } = 10;

        public double AttScale { set; get; } = 5;
        public double AttDiv { set; get; } = -5;

    }

}
