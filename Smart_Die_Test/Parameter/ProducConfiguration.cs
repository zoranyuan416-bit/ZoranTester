
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    [Serializable]
    public class ProducConfiguration
    {
        public string FishBoneTypeName { set; get; }//使用鱼骨参数名称
        public string FishBoneTypeName_UnLoad { set; get; }//使用鱼骨参数名称

        public string LoadWaffleTypeName { set; get; }//使用上料华夫盒参数名称
        public string UnLoadWaffleTypeName { set; get; }//使用下料华夫盒参数名称
        public string NGWaffleTypeName { set; get; }//使用NG料华夫盒参数名称
        public bool IsNeetContinuousProctuction { set; get; }
        public string CurrentTestPlanName { set; get; }
        public string CurrentVisionProjectName { set; get; }
        public bool IsAutoChangeVisionProject { set; get; }

        private OCRStation _ocrstation = OCRStation.RightCamera;
        public OCRStation ocrstation { set { _ocrstation = value; } get { return _ocrstation; } }

        private LoadLoactionType _loadLoactionType = LoadLoactionType.Waffle_Pack;
        public LoadLoactionType loadLoactionType { set { _loadLoactionType = value; } get { return _loadLoactionType; } }
        public bool EnableFishboneUnspecified_Load { get; set; } = false;


        private UnLoadLoactionType _unLoadLoactionType = UnLoadLoactionType.Fishbone;
        public UnLoadLoactionType unLoadLoactionType { set { _unLoadLoactionType = value; } get { return _unLoadLoactionType; } }
        public bool EnableFishboneUnspecified_UnLoad { get; set; } = false;
        
        public FixtureUnLoadType _fixtureUnLoadType = FixtureUnLoadType.Mixed_Placement;
        public FixtureUnLoadType fixtureUnLoadType { set { _fixtureUnLoadType = value; } get { return _fixtureUnLoadType; } }



        #region 取料参数
        /// <summary>
        /// 物料相机的工作高度
        /// </summary>
        public double MaterialCameraRoughZWorkPos { set; get; }
        public double ToolAθStandByPos { set; get; }
        /// <summary>
        /// 产品类型
        /// </summary>
        public ProductionLoadType ProductType { set; get; }
        public LoadLoactionType LoadProductType { set; get; }


        /// <summary>
        /// 物料相机的工作高度
        /// </summary>
        public double MaterialCameraPreciousZWorkPos { set; get; }
        /// <summary>
        /// 粗定位的放大倍率
        /// </summary>
        public double FristMagnification { set; get; }
        /// <summary>
        /// 细定位的放大倍率
        /// </summary>
        public double SecondMagnification { set; get; }

        /// <summary>
        /// 第一次定位光源亮度
        /// </summary>
        public int FristLocationLightValue { set; get; }
        /// <summary>
        /// 第二次定位光源亮度
        /// </summary>
        public int SecondLocationLightValue { set; get; }

        /// <summary>
        /// Gelpak行数
        /// </summary>
        public int GelPakRowCount { set; get; }
        /// <summary>
        /// Gelpak列数
        /// </summary>
        public int GelPakColCount { set; get; }
        /// <summary>
        /// Gelpak行距
        /// </summary>
        public double GelPakRowDistance { set; get; }
        /// <summary>
        /// Gelpak列距
        /// </summary>
        public double GelPakColDistance { set; get; }
       
        
        /// <summary>
        /// 斜角圆心到槽位距离X
        /// </summary>
        public double FixtureBevelCenterToSlotDistanceX { get; set; }

        /// <summary>
        /// 斜角圆心到槽位距离Y
        /// </summary>
        public double FixtureBevelCenterToSlotDistanceY { get; set; }

        /// <summary>
        /// 槽5旁边的圆的圆心到槽5中心X距离
        /// </summary>
        public double Circle3CentertoSlot5XDis { get; set; }

        /// <summary>
        /// 槽5旁边的圆的圆心到槽5中心Y距离
        /// </summary>
        public double Circle3CentertoSlot5YDis { get; set; }      
       
        /// <summary>
        /// 槽位宽度
        /// </summary>
        public double FixtureSlotWieth { get; set; }
        /// <summary>
        /// 槽位高度
        /// </summary>
        public double FixtureSlotHeight { get; set; }
        /// <summary>
        /// 槽列距
        /// </summary>
        public double FixtureSlotColumnDistance { get; set; }
        /// <summary>
        /// 上料夹具间隔
        /// </summary>
        public double FixtureLoadSpacing { get; set; }
        /// <summary>
        /// 下料夹具间隔
        /// </summary>
        public double FixtureUnLoadSpacing { get; set; }
        /// <summary>
        /// 夹具槽数
        /// </summary>
        public int FixtureSlotCount { get; set; }

        public double FirstFitureSolt1LoadXLoaction { get; set; }
        public double FirstFitureSolt1LoadYLoaction { get; set; }
        public double FirstFitureSolt1LoadθLoaction { get; set; }

        public double FirstFitureSolt6LoadXLoaction { get; set; }
        public double FirstFitureSolt6LoadYLoaction { get; set; }
        public double FirstFitureSolt6LoadθLoaction { get; set; }


        //激光测高
        public double LaserAltimeterLoadXLoactionBase { get; set; }//夹具平面基准
        public double LaserAltimeterLoadYLoactionBase { get; set; }
        public double LaserAltimeterUnLoadXLoactionBase { get; set; }
        public double LaserAltimeterUnLoadYLoactionBase { get; set; }
        public double LaserAltimeterLoadXLoaction1 { get; set; }//螺丝1位置
        public double LaserAltimeterLoadYLoaction1 { get; set; }
        public double LaserAltimeterUnLoadXLoaction1 { get; set; }
        public double LaserAltimeterUnLoadYLoaction1 { get; set; }
        public double LaserAltimeterLoadXLoaction2 { get; set; }//螺丝2位置
        public double LaserAltimeterLoadYLoaction2 { get; set; }
        public double LaserAltimeterUnLoadXLoaction2 { get; set; }
        public double LaserAltimeterUnLoadYLoaction2 { get; set; }
        public double LaserAltimeterLoadUpperLimit { get; set; }//测高上下限
        public double LaserAltimeterLoadLowerLimit { get; set; }
        public double LaserAltimeterUnLoadUpperLimit { get; set; }
        public double LaserAltimeterUnLoadLowerLimit { get; set; }

        public double LaserAltimeterLoadUpperLimit_Tight { get; set; }//测高上下限
        public double LaserAltimeterLoadLowerLimit_Tight { get; set; }
        public double LaserAltimeterUnLoadUpperLimit_Tight { get; set; }
        public double LaserAltimeterUnLoadLowerLimit_Tight { get; set; }

        public double LoadθScanBarcodePos { get; set; }
        public double LoadZScanBarcodePos { get; set; }
        public double LoadYScanBarcodePos { get; set; }
        public double LoadXScanBarcodePos { get; set; }

        public double LoadXScrewPos { get; set; }
        public double LoadYScrewPos { get; set; }
        public double CarryXScrewPos { get; set; }
        public double LoadθScrewPos { get; set; }


        public double UnLoadθScanBarcodePos { get; set; }
        public double UnLoadZScanBarcodePos { get; set; }
        public double UnLoadYScanBarcodePos { get; set; }
        public double UnLoadXScanBarcodePos { get; set; }

        public double UnLoadXScrewPos { get; set; }
        public double UnLoadYScrewPos { get; set; }
        public double CarryX3ScrewPos { get; set; }
        public double UnLoadθScrewPos { get; set; }

        public double SnapCameraZPos { get; set; }
        public double SnapCameraZPos_WafflePack { get; set; }

        /// <summary>
        /// 吸嘴在鱼骨夹具放Chip的高度(mm):
        /// </summary>
        public double UnLoadPutDieZPos { get; set; }
        #endregion

        #region 旋转平台A参数

        /// <summary>
        /// Ocr相机前平台的工作位置
        /// </summary>
        public double OcrCameraZAWorPos { set; get; }
        /// <summary>
        /// 右旋转平台Ocr相机后Z轴工作位置
        /// </summary>
        public double OcrCameraZBWorkPos { set; get; }

        /// <summary>
        /// Ocr相机前平台的工作位置
        /// </summary>
        public double OcrCameraRearZAWorPos { set; get; }
        /// <summary>
        /// 右旋转平台Ocr相机后Z轴工作位置
        /// </summary>
        public double OcrCameraRearZBWorkPos { set; get; }

        /// <summary>
        /// 右旋转探针平台前Z轴工作位置
        /// </summary>
        public double PinAWorkFrontPos { set; get; }
        /// <summary>
        /// 右旋转探针平台后Z轴工作位置
        /// </summary>
        public double PinAWorkRearPos { set; get; }


        /// <summary>
        /// 右旋转平台前耦合X轴工作位置
        /// </summary>
        public double RightFrontCouplingXWorkPos { set; get; }

        /// <summary>
        /// 右旋转平台前耦合Z工作位置
        /// </summary>
        public double RightFrontCouplingZWorkPos { set; get; }
        /// <summary>
        /// 右旋转平台后耦合X工作位置
        /// </summary>
        public double RightRearCouplingXWorkPos { set; get; }

        /// <summary>
        /// 右旋转平台后耦合Z工作位置
        /// </summary>
        public double RightRearCouplingZWorkPos { set; get; }

        #endregion

        #region 旋转平台B参数

        /// <summary>
        /// 左旋转平台探针前工作位置
        /// </summary>
        public double PinBWorkFrontPos { set; get; }
        /// <summary>
        /// 左旋转平台探针后工作位置
        /// </summary>
        public double PinBWorkRearPos { set; get; }


        /// <summary>
        /// 左旋转平台相机A工位高度
        /// </summary>
        public double LowCamerWorkAHight { set; get; }
        /// <summary>
        /// 左旋转平台相机B工位高度
        /// </summary>
        public double LowCamerWorkBHight { set; get; }



        /// <summary>
        /// 左旋转平台相机A工位高度
        /// </summary>
        public double LowRearCamerWorkAHight { set; get; }
        /// <summary>
        /// 左旋转平台相机B工位高度
        /// </summary>
        public double LowRearCamerWorkBHight { set; get; }


        /// <summary>
        /// 左旋转平台耦合X前工作位置
        /// </summary>
        public double LeftFrontCouplingXWorkPos { set; get; }


        /// <summary>
        /// 左旋转平台耦合Z前工作位置
        /// </summary>
        public double LeftFrontCouplingZWorkPos { set; get; }
        /// <summary>
        /// 左旋转平台耦合X后工作位置
        /// </summary>
        public double LeftRearCouplingXWorkPos { set; get; }

        /// <summary>
        /// 左旋转平台耦合Z后工作位置
        /// </summary>
        public double LeftRearCouplingZWorkPos { set; get; }

        #endregion

        #region 下料平台
        public double UnLoadXLoaction { get; set; }
        public double UnLoadYLoaction { get; set; }
        public double DownCameraViewToolCPos { get; set; } = 0;

        public double UnLoadCameraZ { get; set; }
        public double UnLoadFixtureCircleX1 { get; set; }
        public double UnLoadFixtureCircleY1 { get; set; }
        public double UnLoadFixtureCircleX2 { get; set; }
        public double UnLoadFixtureCircleY2 { get; set; }

        public double UnLoadFixtureCircleX1_Rotate { get; set; }
        public double UnLoadFixtureCircleY1_Rotate { get; set; }
        public double UnLoadFixtureCircleX2_Rotate { get; set; }
        public double UnLoadFixtureCircleY2_Rotate { get; set; }

        /// <summary>
        /// 鱼骨曝光
        /// </summary>
        public int UnLoadCameraExpTime { get; set; }

        /// <summary>
        /// 鱼骨点光
        /// </summary>
        public int UnLoadCameraLightValue { get; set; }

        /// <summary>
        /// 鱼骨环光
        /// </summary>
        public int UnLoadCameraRingLightValue { get; set; }

        /// <summary>
        /// 华夫盒曝光
        /// </summary>
        public int UnLoadCameraExpTime_WafflePack { get; set; }
        /// <summary>
        /// 华夫盒点光
        /// </summary>
        public int UnLoadCameraLightValue_WafflePack { get; set; }
        /// <summary>
        /// 华夫盒环光
        /// </summary>
        public int UnLoadCameraRingLightValue_WafflePack { get; set; }

        public string GelpakBin1 { get; set; }
        public string GelpakBin2 { get; set; }
        public string GelpakBin3 { get; set; }
        public string GelpakBin4 { get; set; }

        #endregion

        public double RightAOSAX { set; get; }
        public double RightAOSAZ { set; get; }
        public double RightBOSAX { set; get; }
        public double RightBOSAZ { set; get; }


        public double LeftAOSAX { set; get; }
        public double LeftAOSAZ { set; get; }
        public double LeftBOSAX { set; get; }
        public double LeftBOSAZ { set; get; }


        //public bool IsLeftSafeYEnable { set; get; } = false;
        //public double LeftOSASafeY { set; get; } = 0;

        //public bool IsRightSafeYEnable { set; get; } = false;
        //public double RightOSASafeY { set; get; } = 0;


        public int OCRStationLightValue { set; get; }
        public int OCRRearStationLightValue { set; get; }


        public int LeftStationALightValue { set; get; }
        public int LeftStationBLightValue { set; get; }


        public int PreLoadCameraBuleRingLightValue { set; get; }

        public int RoughLoadCameraExpTime { set; get; }
        public int PreLoadCameraExpTime { set; get; }

        public int RightFrontCameraExpTime { set; get; }
        public int RightRearCameraExpTime { set; get; }

        public int LeftFrontCameraExpTime { set; get; }
        public int LeftRearCameraExpTime { set; get; }

        public int DownCameraViewPartRingLightValue { set; get; }
        public int DownCameraViewPartSpotLightValue { set; get; }
        public int DownCameraViewPartExpValue { set; get; }


        public double DieSizeWidth { set; get; }
        public double DieSizeHeight { set; get; }

        public double DieSizeThick { set; get; }

        public double ToolAPickOffset { set; get; }
        public double ToolBPickOffset { set; get; }
        public double ToolCPickOffset { set; get; }

        public double ToolAPlaceOffset { set; get; }
        public double ToolBPlaceOffset { set; get; }
        public double ToolCPlaceOffset { set; get; }

        public double RightHoleOffsetBeforePutDown { set; get; }
        public double LeftHoleOffsetBeforePutDown { set; get; }

        public double RightAngleOffsetBeforeTest { set; get; }
        public double LeftAngleOffsetBeforeTest { set; get; }

        /// <summary>
        /// 送料载台Y偏移量（为使产品在视野中心）
        /// </summary>
        public double LeftBackToLoadOffsetY { set; get; }
        public double RightBackToLoadOffsetY { set; get; }




        private bool _IsSaveAutoPdSeedILRawData = true;
        private bool _IsSaveILRawData = true;
        private bool _IsSaveEARawData = true;
        private bool _IsSaveSOARawData = true;
        private bool _IsSaveSingleTotalRawData = true;
        private bool _IsSaveTotalRawData = true;
        private bool _IsSaveWLRawData = true;
        public bool IsSaveAutoPdSeedILRawData { set { _IsSaveAutoPdSeedILRawData = value; } get { return _IsSaveAutoPdSeedILRawData; } }
        public bool IsSaveILRawData { set { _IsSaveILRawData = value; } get { return _IsSaveILRawData; } }
        public bool IsSaveSingleTotalRawData { set { _IsSaveSingleTotalRawData = value; } get { return _IsSaveSingleTotalRawData; } }
        public bool IsSaveTotalRawData { set { _IsSaveTotalRawData = value; } get { return _IsSaveTotalRawData; } }
        public bool IsSaveWLRawData { set { _IsSaveWLRawData = value; } get { return _IsSaveWLRawData; } }


        public bool IsSaveEARawData { set { _IsSaveEARawData = value; } get { return _IsSaveEARawData; } }
        public bool IsSaveSOARawData { set { _IsSaveSOARawData = value; } get { return _IsSaveSOARawData; } }


        private bool _IsRefIth = false;
        public bool IsRefIth { set { _IsRefIth = value; } get { return _IsRefIth; } }


        public double RightFrontCouplingYWorkPos { set; get; }
        public double RightRearCouplingYWorkPos { set; get; }

        public double LeftFrontCouplingYWorkPos { set; get; }
        public double LeftRearCouplingYWorkPos { set; get; }

        public double RightAOSAY { set; get; }
        public double RightBOSAY { set; get; }
        public double LeftAOSAY { set; get; }
        public double LeftBOSAY { set; get; }


        public int MidDownCameraRingLightValue { set; get; }
        public int MidDownCameraSpotLightValue { set; get; }
        public int MidDownCameraExpValue { set; get; }
        public double MidDownCameraViewPos { set; get; }

        public DivergeRModel DivergeR_X { get; set; }
        public DivergeRModel DivergeR_Y { get; set; }

        public DivergeRModel DivergeL_X { get; set; }//by_yxg_20250529:增加左工位发散角
        public DivergeRModel DivergeL_Y { get; set; }//by_yxg_20250529:增加左工位发散角

        public double ToolR_PickPosZ { set; get; } = -9999;

        public double ToolR_PutPosZA { set; get; } = -9999;
        public double ToolR_PutPosZB { set; get; } = -9999;

        public double ToolM_PickPosZA { set; get; } = -9999;
        public double ToolM_PickPosZB { set; get; } = -9999;

        public double ToolM_PutPosZA { set; get; } = -9999;
        public double ToolM_PutPosZB { set; get; } = -9999;

        public double ToolL_PickPosZA { set; get; } = -9999;
        public double ToolL_PickPosZB { set; get; } = -9999;

        public int UnLoadAirTime { get; set; }
        /// <summary>
        /// A载台-X到工作位偏移量(mm):
        /// </summary>
        public double Right_WorkPosOffsetX { get; set; }
        /// <summary>
        /// A载台-Y到工作位偏移量(mm):
        /// </summary>
        public double Right_WorkPosOffsetY { get; set; }

        /// <summary>
        /// A载台-X到工作位偏移量(mm):
        /// </summary>
        public double Left_WorkPosOffsetX { get; set; }
        /// <summary>
        /// A载台-Y到工作位偏移量(mm):
        /// </summary>
        public double Left_WorkPosOffsetY { get; set; }

        /// <summary>
        /// 下料载台放置物料X偏移1-5(mm)
        /// </summary>
        public double UnloadCarrierOffsetX { get; set; }
        /// <summary>
        /// 下料载台放置物料Y偏移1-5(mm)
        /// </summary>
        public double UnloadCarrierOffsetY { get; set; }

        /// <summary>
        /// 下料载台放置物料X偏移6-10(mm)
        /// </summary>
        public double UnloadCarrierOffsetX6_10 { get; set; }
        /// <summary>
        /// 下料载台放置物料Y偏移6-10(mm)
        /// </summary>
        public double UnloadCarrierOffsetY6_10 { get; set; }

        /// <summary>
        /// 收纳信息
        /// </summary>
        public cAearSettingCollection SheetAreaCollectIni { set; get; }

    }
    [Serializable]
    public class RelativeCorrelationCfg
    {
        public List<TestItemCorrelation> TotalItemCorrelation { set; get; } = new List<TestItemCorrelation>();
        public List<PdSeedBindStation> PdSetting { get { return _PdSetting; } set { _PdSetting = value; } }
        private List<PdSeedBindStation> _PdSetting = new List<PdSeedBindStation>();
    }
    [Serializable]
    public class TestItemCorrelation
    {
        [System.ComponentModel.DisplayName("Item")] // 测试项目
        public string TestItemName { set; get; }
        private double _ACorrelationK = 1;
        [System.ComponentModel.DisplayName("Coeff._Right_K")] // A载台校准系数K
        // [System.ComponentModel.Browsable(false)]
        public double ACorrelationK { set { _ACorrelationK = value; } get { return _ACorrelationK; } }
        [System.ComponentModel.DisplayName("Coeff._Right_B")] // A载台校准补偿B
        //  [System.ComponentModel.Browsable(false)]
        public double ACorrelationB { set; get; }
        private double _BCorrelationK = 1;
        // [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DisplayName("Coeff._Left_K")] // B载台校准系数K
        public double BCorrelationK { set { _BCorrelationK = value; } get { return _BCorrelationK; } }
        //[System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DisplayName("Coeff._Left_B")] // B载台校准补偿B
        public double BCorrelationB { set; get; }
    }
    public class GlobleCorrelation
    {
        [System.ComponentModel.DisplayName("Items")] // 测试项目
        public string TestItemName { set; get; }
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DisplayName("A Coeff. K")] // A校准系数K
        public double CorrelationK { set; get; } = 1;
        [System.ComponentModel.DisplayName("A Coeff. B")] // A校准补偿B
        [System.ComponentModel.Browsable(false)]
        public double CorrelationB { set; get; } = 0;


        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DisplayName("B Coeff. K")] // B校准系数K
        public double BCorrelationK { set; get; } = 1;
        [System.ComponentModel.DisplayName("B Coeff. B")] // B校准补偿B
        [System.ComponentModel.Browsable(false)]
        public double BCorrelationB { set; get; } = 0;
    }


    [Serializable]
    public class DivergeRModel
    {
        public double DivergeStartOffset { set; get; }
        public double SearchRange { set; get; }

        public double SearchStep { set; get; } = 0.5;
        public string SearchMode { set; get; } = "等间距";
        public int GapTime { set; get; }
        public double SpeedRatio { set; get; } = 0.2;

        public double Pos { get; set; } = 180;

    }
}
