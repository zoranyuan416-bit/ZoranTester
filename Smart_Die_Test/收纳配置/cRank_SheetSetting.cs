using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public enum SheetName
    {
        Sheet1,
        Sheet2,
        Sheet3,
        Sheet4,
        GLPAK,
    }
    public enum RankName
    {
        A = 1,
        B = 2,
        C = 3,
        D = 4,
        E = 5,
        F = 6,
        G = 7,
        H = 8,
        I = 9,
        J = 10,
        K = 11,
        L = 12,
        M = 13,
        N = 14,
        O = 15,
        P = 16,
        NG = -1,
        NoUsed = -10
    }
    public enum eAreaNameType
    {
        区域1,
        区域2,
        区域3,
        区域4,
        区域5,
        区域6,
        区域7,
        区域8,
        NoUsed
    }
    public enum eAreaNameType_En
    {
        Area1,
        Area2,
        Area3,
        Area4,
        Area5,
        Area6,
        Area7,
        Area8,
        NoUsed
    }
    public enum SheetAreaName
    {
        Sheet1_区域1,
        Sheet1_区域2,
        Sheet1_区域3,
        Sheet1_区域4,
        Sheet1_区域5,
        Sheet1_区域6,
        Sheet1_区域7,
        Sheet1_区域8,

        Sheet2_区域1,
        Sheet2_区域2,
        Sheet2_区域3,
        Sheet2_区域4,
        Sheet2_区域5,
        Sheet2_区域6,
        Sheet2_区域7,
        Sheet2_区域8,


        Sheet3_区域1,
        Sheet3_区域2,
        Sheet3_区域3,
        Sheet3_区域4,
        Sheet3_区域5,
        Sheet3_区域6,
        Sheet3_区域7,
        Sheet3_区域8,


        Sheet4_区域1,
        Sheet4_区域2,
        Sheet4_区域3,
        Sheet4_区域4,
        Sheet4_区域5,
        Sheet4_区域6,
        Sheet4_区域7,
        Sheet4_区域8,


        GLPAK_区域1,
        GLPAK_区域2,
        GLPAK_区域3,
        GLPAK_区域4,
        GLPAK_区域5,
        GLPAK_区域6,
        GLPAK_区域7,
        GLPAK_区域8,
    }
    public class ArearRankUISettingCollection
    {
        private List<cSingleAreaRankSetting> _AreaRankUISettingCollection = new List<cSingleAreaRankSetting>();
        public List<cSingleAreaRankSetting> AreaRankUISettingCollection { set { _AreaRankUISettingCollection = value; } get { return _AreaRankUISettingCollection; } }
    }

    public class cAearSettingCollection
    {
        public List<RankBinBingInfor> LstRankBinBingInfor { set; get; } = new List<RankBinBingInfor>();
        private List<cSingleAearSetting> _Sheet1AearSettingCollection = new List<cSingleAearSetting>();
        private List<cSingleAearSetting> _Sheet2AearSettingCollection = new List<cSingleAearSetting>();
        private List<cSingleAearSetting> _Sheet3AearSettingCollection = new List<cSingleAearSetting>();
        private List<cSingleAearSetting> _Sheet4AearSettingCollection = new List<cSingleAearSetting>();
        private List<cSingleAearSetting> _Sheet5AearSettingCollection = new List<cSingleAearSetting>();
        private List<cSingleAearSetting> _SheetAearSettingCollection_NG = new List<cSingleAearSetting>();
        private List<cSingleAearSetting> _SheetAearSettingCollection_Load = new List<cSingleAearSetting>();

        public List<cSingleAearSetting> Sheet1AearSettingCollection { set { _Sheet1AearSettingCollection = value; } get { return _Sheet1AearSettingCollection; } }
        public List<cSingleAearSetting> Sheet2AearSettingCollection { set { _Sheet2AearSettingCollection = value; } get { return _Sheet2AearSettingCollection; } }
        public List<cSingleAearSetting> Sheet3AearSettingCollection { set { _Sheet3AearSettingCollection = value; } get { return _Sheet3AearSettingCollection; } }
        public List<cSingleAearSetting> Sheet4AearSettingCollection { set { _Sheet4AearSettingCollection = value; } get { return _Sheet4AearSettingCollection; } }

        /// <summary>
        /// 上料HafflePack
        /// </summary>
        public List<cSingleAearSetting> SheetAearSettingCollection_Load { set { _SheetAearSettingCollection_Load = value; } get { return _SheetAearSettingCollection_Load; } }

        /// <summary>
        /// 下料HafflePack OK
        /// </summary>
        public List<cSingleAearSetting> SheetAearSettingCollection_Unload { set { _Sheet5AearSettingCollection = value; } get { return _Sheet5AearSettingCollection; } }

        /// <summary>
        /// 下料HafflePack NG
        /// </summary>
        public List<cSingleAearSetting> SheetAearSettingCollection_NG { set { _SheetAearSettingCollection_NG = value; } get { return _SheetAearSettingCollection_NG; } }

        private List<cStotageSetting> _StotageSetting = new List<cStotageSetting>();
        public List<cStotageSetting> StotageSetting { get { return _StotageSetting; } set { _StotageSetting = value; } }
        public AllSheetInformation _AllSheetInformation { set; get; } = new AllSheetInformation();
    }
    public class cStotageSettingCollection
    {
        private List<cStotageSetting> _StotageSettingCollection = new List<cStotageSetting>();
        public List<cStotageSetting> StotageSettingCollection { get { return _StotageSettingCollection; } set { _StotageSettingCollection = value; } }
    }
    [Serializable]
    public class cSingleAreaRankSetting
    {
        public string SheetName { set; get; }
        public string AreaName { set; get; }

        public string RankName { set; get; }
        public int ContinuousColCount { set; get; }
        public int ContinuousRowCount { set; get; }
        public int Final { set; get; }
        public int TotalCount { set; get; }
        public int PreContinuousCount { set; get; }
        public int NextContinuousCount { set; get; }
    }
    public class cSingleAearSetting
    {
        public string SheetName { set; get; }
        public string AearName { set; get; }
        public double StartRowPos { set; get; }
        public double StartColPos { set; get; }
        public double StartRowPos_Rotate { set; get; }
        public double StartColPos_Rotate { set; get; }

        public double HeightZ { get; set; }
        public double RowPitch { set; get; }
        public double ColPith { set; get; }
        public int ColMaxCount { set; get; }
        public int RowMaxCount { set; get; }
    }
    public class cStotageSetting
    {
        public string AreaName { set; get; }
        public string SheetName { set; get; }
        public string RankName { set; get; }
    }
}
