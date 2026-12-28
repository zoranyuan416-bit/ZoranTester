using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public enum eSourceType
    {
        Voltage,
        Current,
    }
    public class MeasSequenceParameter
    {
        public string IfSweepEnable { set; get; }
        public string VfLDEnable { set; get; }
        public string IrLDEnable { set; get; }
        public string SpectrumWideEnable { set; get; }
        public string Spectrum1Enable { set; get; }
        public string Spectrum2Enable { set; get; }
        public string Spectrum3Enable { set; get; }
        public string Spectrum4Enable { set; get; }
        public string Spectrum5Enable { set; get; }
        public string Spectrum6Enable { set; get; }
        public string Spectrum7Enable { set; get; }
        public string Spectrum8Enable { set; get; }

        public string EMLEnale { set; get; }
        public string SOAEnale { set; get; } = "OFF";

        public string EAIREnable { set; get; }

        public string IsolationEnable { set; get; }
        public string Kink_Contrast { set; get; }
    }
}
