using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class IfSweepAverage
    {

        #region Unused
        public int PoWid { set; get; } = 5;
        public int RearPoWid { set; get; } = 5;
        public int VfWid { set; get; } = 5;
        public int SeWid { set; get; } = 5;
        public int RearSeWid { set; get; } = 5;
        public int RdWid { set; get; } = 5;
        public int RearRdTimes { set; get; } = 3;
        public int RearRdWid { set; get; } = 5;
        public int EACurWid { set; get; } = 5;
        public int RdDiff { set; get; } = 5;

        #endregion
      
        public int PoTimes { set; get; } = 3;
        public double PoWidth { set; get; } = 1;
        public int VfTimes { set; get; } = 3;
        public double VfWidth { set; get; } = 3;
        public int SeTimes { set; get; } = 3;
        public double SeWidth { set; get; } = 1;
        public double SeIth { set; get; } = 0.5;
        public int RdTimes { set; get; } = 3;
        public double RdWidth { set; get; } = 1;
        public double RdDel { set; get; } = 5;
        public int RearPoTimes { set; get; } = 3;
        public double RearPoWidth { set; get; } = 5;
        public int RearSeTimes { set; get; } = 3;
        public double BSeWidth { set; get; } = 1;
        public double BSeIth { set; get; } = 0.5;
        public int EACurTimes { set; get; } = 3;
        public double EACurWidth { set; get; } = 3;

    }

    public class EASweepAverage
    {
        #region Unused
        public int LDRdTimes { set; get; } = 3;
        public int LDRdWid { set; get; } = 5;
        public int PoWid { set; get; } = 5;
        public int EACurWid { set; get; } = 5;
        public int SeWid { set; get; } = 5;
        public int RearPoWid { set; get; } = 5;

        public int EARdWid { set; get; } = 5;
        public int AttWid { set; get; } = 5;
        #endregion

        public int PoTimes { set; get; } = 3;
        public double PoWidth { set; get; } = 0.1;
        public int EACurTimes { set; get; } = 3;
        public double EACurWidth { set; get; } = 0.1;
        public int SeTimes { set; get; } = 3;
        public double SeWidth { set; get; } = 0.1;

        public int RearPoTimes { set; get; } = 3;
        public double RearPoWidth { set; get; } = 0.1;

        public int EARdTimes { set; get; } = 3;
        public double EARdWidth { set; get; } = 0.1;
        public int AttTimes { set; get; } = 3;
        public double AttWidth { set; get; } = 0.1;

    }

}
