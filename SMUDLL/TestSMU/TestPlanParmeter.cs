using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Smart_Die_Test
{
   [Serializable]
    public class TestPlanParmeter
    {
        public bool IsRDTestMode { set; get; }
        public string TestPlanPath { set; get; } = "";
        public MeasSequenceParameter RightStageMeasSequence { set; get; }
        public MeasSequenceParameter LeftStageMeasSequence { set; get; }
        public IfSweepParmater RightLIVSweep { set; get; }
        public IfSweepParmater LeftLIVSweep { set; get; }



        public IfSweepParmater RightKink_ConTrastLIVSweep { set; get; }
        public IfSweepParmater LeftKink_ConTrastLIVSweep { set; get; }


        public IrLDParamter RightIrLD { set; get; }
        public IrLDParamter LeftIrLD { set; get; }
        public VfLDParamter RightVfLD { set; get; }
        public VfLDParamter LeftVfLD { set; get; }


        public IsolationParamter RightIsolation { set; get; }
        public IsolationParamter LeftIsolation { set; get; }

        public EASweepParameter RightEA { set; get; }
        public EASweepParameter LeftEA { set; get; }

        public SOASweepParameter RightSOA { set; get; }
        public SOASweepParameter LeftSOA { set; get; }

        public EAIRParas RightEAIRParas { set; get; }
        public EAIRParas LeftEAIRParas { set; get; }

        public EnumCavityTestLogic EnumCavityTestLogic = EnumCavityTestLogic.单腔测试;

        public SpectrumParameter RightSpectrumWidSpan { set; get; }
        public SpectrumParameter LeftSpectrumWidSpan { set; get; }
        private List<SpectrumParameter> _RightSpectrumParameter = new List<SpectrumParameter>();
        public List<SpectrumParameter> RightSpectrumParameter { set { _RightSpectrumParameter = value; } get { return _RightSpectrumParameter; } }
        private List<SpectrumParameter> _LeftSpectrumParameter = new List<SpectrumParameter>();
        public List<SpectrumParameter> LeftSpectrumParameter { set { _LeftSpectrumParameter = value; } get { return _LeftSpectrumParameter; } }


        public string TotalSummaryPath { get; set; }
        public string MappingSummaryPath { get; set; }


        private IfSweepAverage _RightSoomthParameter = new IfSweepAverage();
        public IfSweepAverage RightSoomthParameter { set { _RightSoomthParameter = value; } get { return _RightSoomthParameter; } }
        private IfSweepAverage _LeftSoomthParameter = new IfSweepAverage();
        public IfSweepAverage LeftSoomthParameter { set { _LeftSoomthParameter = value; } get { return _LeftSoomthParameter; } }
        public bool IsAutoMidfiyPdSeed { set; get; }
        public string TestItemFilePath { set; get; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("01.右平台A目标温度(C)")]
        public double HighTestATargetTemperature
        { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("02.右平台B后目标温度(C)")]
        public double HighTestBTargetTemperature
        { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("03.左平台A目标温度(C)")]
        public double LowTestATargetTemperature
        { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("04.左平台B目标温度(C)")]
        public double LowTestBTargetTemperature
        { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("05.右平台A稳定时间(s)")]
        public double HighTestAStableTime { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("06.右平台B稳定时间(s)")]
        public double HighTestBStableTime
        { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("07.左平台A稳定时间(s)")]
        public double LowTestAStableTime { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("08.左平台B稳定时间(s)")]
        public double LowTestBStableTime
        { get; set; }
        [Category("全局设置")]
        [Browsable(true)]
        [DisplayName("09.冷水机目标温度(C) 范围：5～30")]
        public float PunpTemperature { get; set; }
        public bool IsUpdatePffb { set; get; }

        public int CavityTestInterval { set; get; }
        public List<SheetMappingModel> SheetMapExport { set; get; }
    }

    [Serializable]
    public class SheetMappingModel
    {
        [DisplayName("收纳名称")]
        public string SheetName { set; get; }
        [DisplayName("输出右腔")]
        public bool ExportRight { set; get; }
        [DisplayName("输出左腔")]
        public bool ExportLeft { set; get; }

    }

    public enum EnumCavityTestLogic
    {
        单腔测试,
        双腔测试,
        左腔测试
    }

}
