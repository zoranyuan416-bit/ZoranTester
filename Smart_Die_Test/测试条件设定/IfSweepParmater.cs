using IStelightSMU;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class IfSweepParmater
    {
        public double IfRange { set; get; }
        public double IfStart { set; get; }
        public double IfStep { set; get; }
        public double IfStop { set; get; }
        public double SourceDelay { set; get; }
        public double NPLC { set; get; }

        public double StepOffset { get; set; } = 0.1;
        public int SweepType { set; get; } = 0;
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

        public int TestCount = 2;
        public bool IsForRaman { get; set; } = false;
        public RamanParameter Raman { get; set; }=new RamanParameter();

        public double LDBiasCurrent { get; set; } = 1;//mA，liv扫描前后的 电流level
    }

    public class IfSweepParmater2
    {
        public bool Enable { set; get; }
        public double SweepRange { set; get; } = 20;
        public double Step { set; get; } = 0.5;
        public double SourceDelay { set; get; } = 0.2;
        public double NPLC { set; get; } = 1.1;
        public double IfRange { set; get; } = 1000;
        public double VfRange { set; get; } = 6;
        /// <summary>
        /// 冷却时间，单位为秒，UI上显示为ms，输入时需要除以1000转换为秒
        /// </summary>
        public double CoolingDelay { set; get; } = 2;
        public double PulseOnTime { set; get; } = 0.2;
        public double PulseOffTime { set; get; } = 24.5;
        public int TestCount { get; set; } = 1;
        public double PoRange { set; get; } = 10;
        public double RPoRange { set; get; } = 10;

    }
}
