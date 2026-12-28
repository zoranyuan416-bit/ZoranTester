using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Smart_Die_Test
{
    [Serializable]
    public class VectorBitLink
    {
        public int BitNo { set; get; }
        public string BitDec { set; get; }//测试项名称
        public string FailureCode { get; set; }//失效代码
        public string FailureCodeDescription { get; set; }//失效代码描述
    }
    [Serializable]
    public class VectorParamneter
    {
        public string VectorName { set; get; }
        public List<VectorBitLink> BitLinkLst { set; get; } = new List<VectorBitLink>();
    }
    public class TestPlanParmeter
    {
        //
        public VfSweepParameter RightVfParameter { set; get; } = new VfSweepParameter();
        public VfSweepParameter LeftVfParameter { set; get; } = new VfSweepParameter();

        //加电极性配置   forward:正向加电   backward:反向加电
        public Polarity Polarity { set; get; } = Polarity.Forward;
        //TestRecipeRev SpecRev  SpecRevDate
        public string TestRecipeRev { set; get; } = "1.0.0.1";
        public string SpecRev { set; get; } = "1.0.0.1";
        public string SpecRevDate { set; get; } = DateTime.Now.ToString("yyyyMMddHHmmss");
        public LMTVrLDParamter RightLMTVrLDParamter { set; get; } = new LMTVrLDParamter();
        public LMTVrLDParamter LeftLMTVrLDParamter { set; get; } = new LMTVrLDParamter();

        public LMTMPDIVParamter RightLMTMPDForwardIV { set; get; } = new LMTMPDIVParamter();
        public LMTMPDIVParamter RightLMTMPDBackwardIV { set; get; } = new LMTMPDIVParamter();
        public LMTMPDIVParamter LeftLMTMPDForwardIV { set; get; } = new LMTMPDIVParamter();
        public LMTMPDIVParamter LeftLMTMPDBackwardIV { set; get; } = new LMTMPDIVParamter();

        public FailureCodeResponse FailureCode_R { set; get; } = new FailureCodeResponse();
        public FailureCodeResponse FailureCode_L { set; get; } = new FailureCodeResponse();
        public List<VectorParamneter> VectorParamneters { set; get; } = new List<VectorParamneter>();

        public ProbeBindingModel RightProbeBinding { set; get; } = new ProbeBindingModel();
        public ProbeBindingModel LeftProbeBinding { set; get; } = new ProbeBindingModel();

        public IrLDParamter RightIpdrEA { set; get; }
        public IrLDParamter RightIpdr2EA { set; get; }
        public EAIRParas RightIPDREA { set; get; }
        public VfLDParamter RightSvfLD { set; get; }
        public EAIRParas RightRoEA { set; get; }
        public EARoFixParas RightRoFixEA { set; get; }
        public EARoFixParas RightRo2FixEA { set; get; }
        public EARSParas RightRsEA { set; get; }
        public EARSParas RightRsSOA { set; get; }

        public IrLDParamter LeftIpdrEA { set; get; }
        public IrLDParamter LeftIpdr2EA { set; get; }
        public EAIRParas LeftIPDREA { set; get; }
        public VfLDParamter LeftSvfLD { set; get; }
        public EAIRParas LeftRoEA { set; get; }
        public EARoFixParas LeftRoFixEA { set; get; }
        public EARoFixParas LeftRo2FixEA { set; get; }
        public EARSParas LeftRsEA { set; get; }
        public EARSParas LeftRsSOA { set; get; }

        public MeasSequenceParameter RightStageMeasSequence { set; get; }
        public MeasSequenceParameter LeftStageMeasSequence { set; get; }
        public IfSweepParmater RightLIVSweep { set; get; }
        public IfSweepParmater LeftLIVSweep { set; get; }
        public IfSweepParmater2 RightLIVSweepFine { set; get; }
        public IfSweepParmater2 LeftLIVSweepFine { set; get; }

        public IfSweepParmater RightLIVSweep2 { set; get; }
        public IfSweepParmater LeftLIVSweep2 { set; get; }

        public IfSweepParmater RightLIVSweep3 { set; get; }
        public IfSweepParmater LeftLIVSweep3 { set; get; }

        public IfSweepParmater RightLIVSweep4 { set; get; }
        public IfSweepParmater LeftLIVSweep4 { set; get; }

        public IrLDParamter RightIrLD { set; get; }
        public IrLDParamter LeftIrLD { set; get; }
        public VfLDParamter RightVfLD { set; get; }
        public VfLDParamter LeftVfLD { set; get; }
        public EASweepParameter RightEA { set; get; }
        public EASweepParameter LeftEA { set; get; }

        public SOASweepParameter RightSOA { set; get; }
        public SOASweepParameter LeftSOA { set; get; }

        public EASweepAverage RightEASmoothParas { set; get; } = new EASweepAverage();
        public EASweepAverage LeftEASmoothParas { set; get; } = new EASweepAverage();

        public EASweepAverage RightEASmoothParas2 { set; get; } = new EASweepAverage();
        public EASweepAverage LeftEASmoothParas2 { set; get; } = new EASweepAverage();

        public EASweepAverage RightEASmoothParas3 { set; get; } = new EASweepAverage();
        public EASweepAverage LeftEASmoothParas3 { set; get; } = new EASweepAverage();

        public IfSweepAverage RightSOASmoothParas { set; get; } = new IfSweepAverage();
        public IfSweepAverage LeftSOASmoothParas { set; get; } = new IfSweepAverage();

        public IfSweepAverage RightSOASmoothParas2 { set; get; } = new IfSweepAverage();
        public IfSweepAverage LeftSOASmoothParas2 { set; get; } = new IfSweepAverage();

        public IfSweepAverage RightSOASmoothParas3 { set; get; } = new IfSweepAverage();
        public IfSweepAverage LeftSOASmoothParas3 { set; get; } = new IfSweepAverage();


        public IfSweepAverage RightIfSmoothParas2 { set; get; } = new IfSweepAverage();
        public IfSweepAverage LeftIfSmoothParas2 { set; get; } = new IfSweepAverage();

        public IfSweepAverage RightIfSmoothParas3 { set; get; } = new IfSweepAverage();
        public IfSweepAverage LeftIfSmoothParas3 { set; get; } = new IfSweepAverage();

        public IfSweepAverage RightIfSmoothParas4 { set; get; } = new IfSweepAverage();
        public IfSweepAverage LeftIfSmoothParas4 { set; get; } = new IfSweepAverage();

        public IfSweepGraphModel RightIfSweepGraph { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftIfSweepGraph { set; get; } = new IfSweepGraphModel();

        public IfSweepGraphModel RightIfSweepGraph2 { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftIfSweepGraph2 { set; get; } = new IfSweepGraphModel();

        public IfSweepGraphModel RightIfSweepGraph3 { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftIfSweepGraph3 { set; get; } = new IfSweepGraphModel();

        public IfSweepGraphModel RightIfSweepGraph4 { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftIfSweepGraph4 { set; get; } = new IfSweepGraphModel();

        public EASweepGraphModel RightEASweepGraph { set; get; } = new EASweepGraphModel();
        public EASweepGraphModel LeftEASweepGraph { set; get; } = new EASweepGraphModel();

        public EASweepGraphModel RightEASweepGraph2 { set; get; } = new EASweepGraphModel();
        public EASweepGraphModel LeftEASweepGraph2 { set; get; } = new EASweepGraphModel();
        public EASweepGraphModel RightEASweepGraph3 { set; get; } = new EASweepGraphModel();
        public EASweepGraphModel LeftEASweepGraph3 { set; get; } = new EASweepGraphModel();

        public IfSweepGraphModel RightSOASweepGraph { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftSOASweepGraph { set; get; } = new IfSweepGraphModel();

        public IfSweepGraphModel RightSOASweepGraph2 { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftSOASweepGraph2 { set; get; } = new IfSweepGraphModel();

        public IfSweepGraphModel RightSOASweepGraph3 { set; get; } = new IfSweepGraphModel();
        public IfSweepGraphModel LeftSOASweepGraph3 { set; get; } = new IfSweepGraphModel();






        public EASweepParameter RightEA2 { set; get; }
        public EASweepParameter LeftEA2 { set; get; }

        public SOASweepParameter RightSOA2 { set; get; }
        public SOASweepParameter LeftSOA2 { set; get; }


        public EASweepParameter RightEA3 { set; get; }
        public EASweepParameter LeftEA3 { set; get; }

        public SOASweepParameter RightSOA3 { set; get; }
        public SOASweepParameter LeftSOA3 { set; get; }

        public FFPSweepParameter FFP_V { set; get; }
        public FFPSweepParameter FFP_H { set; get; }

        public FFPSweepParameter Left_FFP_V { set; get; }
        public FFPSweepParameter Left_FFP_H { set; get; }

        public SpectrumParameterWide RightSpectrumWidSpan { set; get; }
        public SpectrumParameterWide LeftSpectrumWidSpan { set; get; }
        private List<SpectrumParameter> _RightSpectrumParameter = new List<SpectrumParameter>();
        public List<SpectrumParameter> RightSpectrumParameter { set { _RightSpectrumParameter = value; } get { return _RightSpectrumParameter; } }
        private List<SpectrumParameter> _LeftSpectrumParameter = new List<SpectrumParameter>();
        public List<SpectrumParameter> LeftSpectrumParameter { set { _LeftSpectrumParameter = value; } get { return _LeftSpectrumParameter; } }


        private IfSweepAverage _RightSoomthParameter = new IfSweepAverage();
        public IfSweepAverage RightSoomthParameter { set { _RightSoomthParameter = value; } get { return _RightSoomthParameter; } }
        private IfSweepAverage _LeftSoomthParameter = new IfSweepAverage();
        public IfSweepAverage LeftSoomthParameter { set { _LeftSoomthParameter = value; } get { return _LeftSoomthParameter; } }
        public bool IsAutoMidfiyPdSeed { set; get; }
        public string TestItemFilePath { set; get; }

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


        public string UnLoadCollectFilePath { set; get; }
        public bool IsAutoChangeLayOut { set; get; }
        public string LayoutFilePath { set; get; }

        public RelativeCorrelationCfg RelativeCorrelation { set; get; } = new RelativeCorrelationCfg();
        public string RankCfgFile { set; get; }
        public string TestItemCorrraltionFile { set; get; } = @"C:\LIV\Config\TestPlan\CoefficientFile\Demo.semight"; // 校准系数文件

        public double TecTemperature_LeftA { set; get; }
        public double TecTemperature_RightA { set; get; }


        public double Nominal_TecTemperature_LeftA { set; get; } = 0;//Brain 20250415
        public double Nominal_TecTemperature_RightA { set; get; } = 0;//Brain 20250415

        public double TecTemperature_LeftB { set; get; }
        public double TecTemperature_RightB { set; get; }
        public bool IsAutoSwitchTemptrue { set; get; }
        public bool IsEnableJudg { set; get; }


        public double RightStationAWL { set; get; } = 1310;
        public double RightStationBWL { set; get; } = 1310;
        public double LeftStationAWL { set; get; } = 1310;
        public double LeftStationBWL { set; get; } = 1310;

        public double PoLimitRWstA { set; get; } = 30;
        public double PoLimitRWstB { set; get; } = 30;
        public double PoLimitLWstA { set; get; } = 30;
        public double PoLimitLWstB { set; get; } = 30;

        public string OpticsSetR { set; get; } = "None";
        public string OpticsSetL { set; get; } = "None";


        public double RightLdIfScale { get; set; } = 20;
        public double RightLdIfDiv { get; set; } = 6;

        public double RightVfScale { get; set; } = 4;
        public double RightVfDiv { get; set; } = 0.5;

        public double RightPowerScale { set; get; } = 8;
        public double RightPowerDiv { set; get; } = 5;

        public double RightRdScale { set; get; } = 4;
        public double RightRdDiv { set; get; } = 5;
        public double RightSEScale { set; get; } = 5;
        public double RightSEDiv { set; get; } = 0.2;

        public double RightBkSEScale { set; get; } = 5;
        public double RightBkSEDiv { set; get; } = 0.2;

        public double RightBKPowerScale { set; get; } = 8;
        public double RightBKPowerDiv { set; get; } = 5;
        public double LeftLdIfScale { get; set; } = 4;
        public double LeftLdIfDiv { get; set; } = 0.5;

        public double LeftPowerScale { set; get; } = 8;
        public double LeftPowerDiv { set; get; } = 5;

        public double LeftVfScale { get; set; } = 4;
        public double LeftVfDiv { get; set; } = 0.5;

        public double LeftRdScale { set; get; } = 4;
        public double LeftRdDiv { set; get; } = 5;
        public double LeftSEScale { set; get; } = 5;
        public double LeftSEDiv { set; get; } = 0.2;

        public double LeftBkSEScale { set; get; } = 5;
        public double LeftBkSEDiv { set; get; } = 0.2;

        public double LeftBKPowerScale { set; get; } = 8;
        public double LeftBKPowerDiv { set; get; } = 5;

        public cAearSettingCollection SheetAreaCollectIni { set; get; }

        public List<string> TestItemList { set; get; }

        public List<string> RightTestItemList { set; get; }

        public List<string> LeftTestItemList { set; get; }

        public DataTable RankSpecTable { set; get; }
        public DataTable RankTypeTable { set; get; }

        public double ToATemperature { set; get; } = 25;
        public double ToBTemperature { set; get; } = 25;


        public string TestStep { get; set; } = "PreBITest-50C";
        public string TestStep_L { get; set; } = "PreBITest-50C";
        public string QueryOperation { set; get; } = "PreBITest-50C";
        public string QueryEachCOCDataOperation { set; get; } = "PreBITest-50C";
        public bool EnableQueryEachCOCData { set; get; } = false;

        public string ProductionFamilyName { set; get; } = "1310";
        public string OperationName_RS { set; get; } = "ALL";
        public string OperationName_LS { set; get; } = "ALL";
        public bool EnableFalureCode_RS { set; get; } = true;
        public bool EnableFalureCode_LS { set; get; } = true;

        public string PartNumber { get; set; }


        public bool OCRByDataBase { set; get; }
        public bool IsNeedtoQueryCoSID { set; get; } = false;
        //Force OCR manual check
        public bool IsNeedForceOCRManualCheck { set; get; } = false;

        public bool IsOnlyForWafferToWafferCanCalDelta { set; get; }

        public bool ForceInputOCR { set; get; } = false;

        public string CheckSNOperationName { set; get; } = "PreBITest-50C";
        public bool IsCheckSNList { set; get; } = false;
    }

}

    public class RankBinBingInfor
    {
        public string _RankName { set; get; }

        public string BinCode { set; get; }
    }

    public enum Polarity
    {
        Forward = 0,
        Backward = 1,
    }


