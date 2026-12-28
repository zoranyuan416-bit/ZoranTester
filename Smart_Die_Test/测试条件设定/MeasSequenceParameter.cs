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
        public string IfSweepEnable { set; get; } = "OFF";
        public string IfSweepEnable2 { set; get; } = "OFF";
        public string IfSweepEnable3 { set; get; } = "OFF";
        public string IfSweepEnable4 { set; get; } = "OFF";

        public string VfSweepEnable { set; get; } = "OFF";

        public string SpectrumWideEnable { set; get; } = "OFF";
        public string Spectrum1Enable { set; get; } = "OFF";
        public string Spectrum2Enable { set; get; } = "OFF";
        public string Spectrum3Enable { set; get; } = "OFF";
        public string Spectrum4Enable { set; get; } = "OFF";
        public string Spectrum5Enable { set; get; } = "OFF";

        public string EMLEnale { set; get; } = "OFF";
        public string SOAEnale { set; get; } = "OFF";

        public string EMLEnale2 { set; get; } = "OFF";
        public string SOAEnale2 { set; get; } = "OFF";

        public string EMLEnale3 { set; get; } = "OFF";
        public string SOAEnale3 { set; get; } = "OFF";

        public string FFP_V { set; get; } = "OFF";
        public string FFP_H { set; get; } = "OFF";

        public string SkipTestEnable { set; get; } = "OFF";

        public string VfLDEnable { set; get; } = "OFF";
        public string IrLDEnable { set; get; } = "OFF";
        public string SVfLDEnable { set; get; } = "OFF";
        public string IpdrEAEnable { set; get; } = "OFF";
        public string Ipdr2EAEnable { set; get; } = "OFF";
        public string RSEAEnable { set; get; } = "OFF";
        public string RSSOAEnable { set; get; } = "OFF";
        public string ROEAEnable { set; get; } = "OFF";
        public string RO2EAEnable { set; get; } = "OFF";
        public string LMTReverseVoltEnable { set; get; } = "OFF";//Brain 20241124//YXG 20250803 更改名称VbrEAEnable→LMTReverseVolt

        public string LMTVrEnable { set; get; } = "OFF";//Brain 20241124

        public string LMTMPDForwardVIEnable { get; set; } = "OFF";
        public string LMTMPDBackwardVIEnable { get; set; } = "OFF";


    }
}
