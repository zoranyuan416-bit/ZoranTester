using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    [Serializable]
    public class cPartInformation
    {
        //public Dictionary<string, List<int>> Vector { set; get; }//Brain
        //public Dictionary<string, List<int>> Vector2 { set; get; }//Brain
        public string PartNum { set; get; } = "";
        public string BarID { set; get; } = "";
        public string MesLot { set; get; } = "";
        public string Workorder { set; get; } = "";
        public string Operation { set; get; } = "PreTest";
        public string Operation_L { set; get; } = "PreTest";
        public string LoadTime { set; get; } = "";
        public string UnLoadTime { set; get; } = "";
        int Rank { set; get; }

        /// <summary>
        /// 上料夹具行号
        /// </summary>
        public int SuppyRow { set; get; }
        public int SuppyCol { set; get; }
        public string unLoadLoactionType { set; get; } = "";//Brain 20250707
        public string loadLoactionType { set; get; } = "";//Brain 20250707

        /// <summary>
        /// 上料夹具索引
        /// </summary>
        public int LoadVehicle { get; set; }

        /// <summary>
        /// 上料Slot
        /// </summary>
        public int SlotNo { get; set; }
        public string FixtureBarcode { set; get; } = "";
        public string FishboneHight { get; set; } = "";//YXG 20250707
        public string RightTestStationName { set; get; } = "";
        /// <summary>
        /// ocr
        /// </summary>
        public string SN { set; get; }
        /// <summary>
        /// 记录机器自动识别的SN
        /// </summary>
        public string AutoSN { get; set; }
        public string OcrPicturePath { get; set; } = "";
        public eTestReslut RightTestReslut { set { _RightTestReslut = value; } get { return _RightTestReslut; } }
        public eTestReslut LeftTestReslut { set { _LeftTestReslut = value; } get { return _LeftTestReslut; } }
        public eTestReslut TotalReslut { set; get; }

        public string RightRank { set; get; } = "";
        public string LeftRank { set; get; } = "";
        public string TotalRank { set; get; } = "";
        public string TotalPlaceRank { set; get; } = "NG";
        public string TotalBinCode { set; get; } = "";
        public string JustPlan { set; get; } = "";
        public string NgInfo { set; get; } = "";
        /// <summary>
        /// 探针压力
        /// </summary>
        public double PinPress { get; set; }
        public double PinPress2 { get; set; }
        public Dictionary<string, double> RightCalculationItem { set; get; }
        public Dictionary<string, double> LeftCalculationItem { set; get; }

        public DateTime TestStartTime { set; get; } = DateTime.Now;
        public DateTime RightStartTime { set; get; } = DateTime.Now;
        public DateTime RightEndTime { set; get; } = DateTime.Now;
        public DateTime StartTime { set; get; } = DateTime.Now;
        public DateTime EndTime { set; get; } = DateTime.Now;


        public DateTime LeftStartTime { set; get; } = DateTime.Now;
        public DateTime LeftEndTime { set; get; } = DateTime.Now;
        public int UnLoadSlotNo { get; set; }
        public string UnLoadFixtureBarcode { set; get; } = "";
        public string UnLoadFishboneHight { get; set; }

        private eTestReslut _RightTestReslut = eTestReslut.Fail;
        private eTestReslut _LeftTestReslut = eTestReslut.Fail;
    
        public string SiteNo { get; set; }
        public int LoadIndex { get; set; }

        public string UnLoadIndex { get; set; } = "";
        public int Index { set; get; }
     
        public string LeftTestStationName { set; get; } = "";

        public List<double> RightRoughIth { set; get; }
        public List<double> LeftRoughIth { set; get; }


        public List<double> RightEARsVolts { set; get; } = new List<double>();
        public List<double> RightEARsCurrent { set; get; } = new List<double>();

        public List<double> RightEARoVolts { set; get; }
        public List<double> RightEARoCurrent { set; get; }

        public List<double> RightEAIPDRVolts { set; get; }
        public List<double> RightEAIPDRCurrent { set; get; }


        public List<double> LeftEARsVolts { set; get; } = new List<double>();
        public List<double> LeftEARsCurrent { set; get; } = new List<double>();

        public List<double> LeftEARoVolts { set; get; }
        public List<double> LeftEARoCurrent { set; get; }

        public List<double> LeftEAIPDRVolts { set; get; }
        public List<double> LeftEAIPDRCurrent { set; get; }

        #region Sweep1
        public List<double> RightLIVCurrentDataFine { set; get; } = new List<double>();
        public List<double> RightLIVVoltDataFine { set; get; } = new List<double>();
        public List<double> RightLIVPDDataFine { set; get; } = new List<double>();
        public List<double> RightLIVRearPDDataFine { set; get; } = new List<double>();
        public List<double> LeftLIVCurrentDataFine { set; get; } = new List<double>();
        public List<double> LeftLIVVoltDataFine { set; get; } = new List<double>();
        public List<double> LeftLIVPDDataFine { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDDataFine { set; get; } = new List<double>();

        public List<double> RightLIVPDData { set; get; } = new List<double>();

        public List<double> RightLIVRoughPDData { set; get; } = new List<double>();


        public List<double> RightLIVCurrentData_VfSweep { set; get; } = new List<double>();
        public List<double> RightLIVVoltData_VfSweep { set; get; } = new List<double>();
        public List<double> RightLIVPDData_VfSweep { set; get; } = new List<double>();
        public List<double> RightLIVRearPDData_VfSweep { set; get; } = new List<double>();

        public List<double> RightLIVCurrentData_5Times { set; get; } = new List<double>();
        public List<double> RightLIVVoltData_5Times { set; get; } = new List<double>();
        public List<double> RightLIVPDData_5Times { set; get; } = new List<double>();
        public List<double> RightLIVRearPDData_5Times { set; get; } = new List<double>();


        public List<string> RightReverseRealVolt { set; get; } = new List<string>();
        public List<string> RightReverseRealCurrent { set; get; } = new List<string>();

        public List<double> RightVF_MPD_Volt = new List<double>();
        public List<double> RightVF_MPD_Current = new List<double>();
        public List<double> RightVR_MPD_Volt = new List<double>();
        public List<double> RightVR_MPD_Current = new List<double>();


        public List<double> RightLIVCurrentData { set; get; } = new List<double>();

        public List<double> RightLIVVoltData { set; get; } = new List<double>();

        public List<double> RightLIVRearPDData { set; get; } = new List<double>();

        public List<double> RightLIVEACurData { set; get; } = new List<double>();

        public List<double> RightRdList { set; get; } = new List<double>();
        public List<double> RightSeList { set; get; } = new List<double>();
        public List<double> RightRearRdList { set; get; } = new List<double>();
        public List<double> RightRearSeList { set; get; } = new List<double>();

        public List<double> RightEAPDData { set; get; } = new List<double>();
        public List<double> RightEARearPDData { set; get; } = new List<double>();
        public List<double> RightEACurrentData { set; get; } = new List<double>();
        public List<double> RightEAVoltData { set; get; } = new List<double>();
        public List<double> RightEASeData { set; get; } = new List<double>();
        public List<double> RightLDRdData { set; get; } = new List<double>();
        public List<double> RightEARdData { set; get; } = new List<double>();
        public List<double> RightEAATTData { set; get; } = new List<double>();

        public List<double> RightSOAPDData { set; get; } = new List<double>();
        public List<double> RightSOARearPDData { set; get; } = new List<double>();
        public List<double> RightSOACurrentData { set; get; } = new List<double>();
        public List<double> RightSOAVoltData { set; get; } = new List<double>();


        public List<double> LeftLIVPDData { set; get; } = new List<double>();
        public List<double> LeftLIVRoughPDData { set; get; } = new List<double>();

        public List<double> LeftLIVCurrentData { set; get; } = new List<double>();
        public List<double> LeftLIVVoltData { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDData { set; get; } = new List<double>();
        public List<double> LeftLIVEACurData { set; get; } = new List<double>();


        public List<double> LeftLIVCurrentData_5Times { set; get; } = new List<double>();
        public List<double> LeftLIVVoltData_5Times { set; get; } = new List<double>();
        public List<double> LeftLIVPDData_5Times { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDData_5Times { set; get; } = new List<double>();

        public List<double> LeftLIVCurrentData_VfSweep { set; get; } = new List<double>();
        public List<double> LeftLIVVoltData_VfSweep { set; get; } = new List<double>();
        public List<double> LeftLIVPDData_VfSweep { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDData_VfSweep { set; get; } = new List<double>();

        public List<string> LeftReverseRealVolt { set; get; } = new List<string>();
        public List<string> LeftReverseRealCurrent { set; get; } = new List<string>();

        public List<double> LeftVF_MPD_Volt = new List<double>();
        public List<double> LeftVF_MPD_Current = new List<double>();
        public List<double> LeftVR_MPD_Volt = new List<double>();
        public List<double> LeftVR_MPD_Current = new List<double>();
        public List<double> LeftRdList { set; get; } = new List<double>();
        public List<double> LeftSeList { set; get; } = new List<double>();
        public List<double> LeftRearRdList { set; get; } = new List<double>();
        public List<double> LeftRearSeList { set; get; } = new List<double>();

        public List<double> LeftEAPDData { set; get; } = new List<double>();
        public List<double> LeftEARearPDData { set; get; } = new List<double>();
        public List<double> LeftEACurrentData { set; get; } = new List<double>();
        public List<double> LeftEAVoltData { set; get; } = new List<double>();

        public List<double> LeftEASeData { set; get; } = new List<double>();
        public List<double> LeftLDRdData { set; get; } = new List<double>();
        public List<double> LeftEARdData { set; get; } = new List<double>();
        public List<double> LeftEAATTData { set; get; } = new List<double>();

        public List<double> LeftSOAPDData { set; get; } = new List<double>();
        public List<double> LeftSOARearPDData { set; get; } = new List<double>();
        public List<double> LeftSOACurrentData { set; get; } = new List<double>();
        public List<double> LeftSOAVoltData { set; get; } = new List<double>();

        #endregion

        #region Sweep2

        public List<double> RightLIVPDData2 { set; get; } = new List<double>();
        public List<double> RightLIVRoughPDData2 { set; get; } = new List<double>();
        public List<double> RightLIVCurrentData2 { set; get; } = new List<double>();
        public List<double> RightLIVVoltData2 { set; get; } = new List<double>();
        public List<double> RightLIVRearPDData2 { set; get; } = new List<double>();
        public List<double> RightLIVEACurData2 { set; get; } = new List<double>();

        public List<double> RightRdList2 { set; get; } = new List<double>();
        public List<double> RightSeList2 { set; get; } = new List<double>();
        public List<double> RightRearRdList2 { set; get; } = new List<double>();
        public List<double> RightRearSeList2 { set; get; } = new List<double>();

        public List<double> RightEAPDData2 { set; get; } = new List<double>();
        public List<double> RightEARearPDData2 { set; get; } = new List<double>();
        public List<double> RightEACurrentData2 { set; get; } = new List<double>();
        public List<double> RightEAVoltData2 { set; get; } = new List<double>();
        public List<double> RightEASeData2 { set; get; } = new List<double>();
        public List<double> RightLDRdData2 { set; get; } = new List<double>();
        public List<double> RightEARdData2 { set; get; } = new List<double>();
        public List<double> RightEAATTData2 { set; get; } = new List<double>();

        public List<double> RightSOAPDData2 { set; get; } = new List<double>();
        public List<double> RightSOARearPDData2 { set; get; } = new List<double>();
        public List<double> RightSOACurrentData2 { set; get; } = new List<double>();
        public List<double> RightSOAVoltData2 { set; get; } = new List<double>();


        public List<double> LeftLIVPDData2 { set; get; } = new List<double>();
        public List<double> LeftLIVRoughPDData2 { set; get; } = new List<double>();

        public List<double> LeftLIVCurrentData2 { set; get; } = new List<double>();
        public List<double> LeftLIVVoltData2 { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDData2 { set; get; } = new List<double>();
        public List<double> LeftLIVEACurData2 { set; get; } = new List<double>();

        public List<double> LeftRdList2 { set; get; } = new List<double>();
        public List<double> LeftSeList2 { set; get; } = new List<double>();
        public List<double> LeftRearRdList2 { set; get; } = new List<double>();
        public List<double> LeftRearSeList2 { set; get; } = new List<double>();

        public List<double> LeftEAPDData2 { set; get; } = new List<double>();
        public List<double> LeftEARearPDData2 { set; get; } = new List<double>();
        public List<double> LeftEACurrentData2 { set; get; } = new List<double>();
        public List<double> LeftEAVoltData2 { set; get; } = new List<double>();

        public List<double> LeftEASeData2 { set; get; } = new List<double>();
        public List<double> LeftLDRdData2 { set; get; } = new List<double>();
        public List<double> LeftEARdData2 { set; get; } = new List<double>();

        public List<double> LeftEAATTData2 { set; get; } = new List<double>();

        public List<double> LeftSOAPDData2 { set; get; } = new List<double>();
        public List<double> LeftSOARearPDData2 { set; get; } = new List<double>();
        public List<double> LeftSOACurrentData2 { set; get; } = new List<double>();
        public List<double> LeftSOAVoltData2 { set; get; } = new List<double>();

        #endregion

        #region Sweep3

        public List<double> RightLIVPDData3 { set; get; } = new List<double>();
        public List<double> RightLIVRoughPDData3 { set; get; } = new List<double>();
        public List<double> RightLIVCurrentData3 { set; get; } = new List<double>();
        public List<double> RightLIVVoltData3 { set; get; } = new List<double>();
        public List<double> RightLIVRearPDData3 { set; get; } = new List<double>();
        public List<double> RightLIVEACurData3 { set; get; } = new List<double>();

        public List<double> RightRdList3 { set; get; } = new List<double>();
        public List<double> RightSeList3 { set; get; } = new List<double>();
        public List<double> RightRearRdList3 { set; get; } = new List<double>();
        public List<double> RightRearSeList3 { set; get; } = new List<double>();

        public List<double> RightEAPDData3 { set; get; } = new List<double>();
        public List<double> RightEARearPDData3 { set; get; } = new List<double>();
        public List<double> RightEACurrentData3 { set; get; } = new List<double>();
        public List<double> RightEAVoltData3 { set; get; } = new List<double>();
        public List<double> RightEASeData3 { set; get; } = new List<double>();
        public List<double> RightLDRdData3 { set; get; } = new List<double>();
        public List<double> RightEARdData3 { set; get; } = new List<double>();
        public List<double> RightEAATTData3 { set; get; } = new List<double>();

        public List<double> RightSOAPDData3 { set; get; } = new List<double>();
        public List<double> RightSOARearPDData3 { set; get; } = new List<double>();
        public List<double> RightSOACurrentData3 { set; get; } = new List<double>();
        public List<double> RightSOAVoltData3 { set; get; } = new List<double>();


        public List<double> LeftLIVPDData3 { set; get; } = new List<double>();
        public List<double> LeftLIVRoughPDData3 { set; get; } = new List<double>();

        public List<double> LeftLIVCurrentData3 { set; get; } = new List<double>();
        public List<double> LeftLIVVoltData3 { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDData3 { set; get; } = new List<double>();
        public List<double> LeftLIVEACurData3 { set; get; } = new List<double>();

        public List<double> LeftRdList3 { set; get; } = new List<double>();
        public List<double> LeftSeList3 { set; get; } = new List<double>();
        public List<double> LeftRearRdList3 { set; get; } = new List<double>();
        public List<double> LeftRearSeList3 { set; get; } = new List<double>();

        public List<double> LeftEAPDData3 { set; get; } = new List<double>();
        public List<double> LeftEARearPDData3 { set; get; } = new List<double>();
        public List<double> LeftEACurrentData3 { set; get; } = new List<double>();
        public List<double> LeftEAVoltData3 { set; get; } = new List<double>();

        public List<double> LeftEASeData3 { set; get; } = new List<double>();
        public List<double> LeftLDRdData3 { set; get; } = new List<double>();
        public List<double> LeftEARdData3 { set; get; } = new List<double>();
        public List<double> LeftEAATTData3 { set; get; } = new List<double>();

        public List<double> LeftSOAPDData3 { set; get; } = new List<double>();
        public List<double> LeftSOARearPDData3 { set; get; } = new List<double>();
        public List<double> LeftSOACurrentData3 { set; get; } = new List<double>();
        public List<double> LeftSOAVoltData3 { set; get; } = new List<double>();

        #endregion

        #region LIV Sweep4

        public List<double> RightLIVPDData4 { set; get; } = new List<double>();
        public List<double> RightLIVRoughPDData4 { set; get; } = new List<double>();
        public List<double> RightLIVCurrentData4 { set; get; } = new List<double>();
        public List<double> RightLIVVoltData4 { set; get; } = new List<double>();
        public List<double> RightLIVRearPDData4 { set; get; } = new List<double>();
        public List<double> RightLIVEACurData4 { set; get; } = new List<double>();

        public List<double> RightRdList4 { set; get; } = new List<double>();
        public List<double> RightSeList4 { set; get; } = new List<double>();
        public List<double> RightRearRdList4 { set; get; } = new List<double>();
        public List<double> RightRearSeList4 { set; get; } = new List<double>();


        public List<double> LeftLIVPDData4 { set; get; } = new List<double>();
        public List<double> LeftLIVRoughPDData4 { set; get; } = new List<double>();

        public List<double> LeftLIVCurrentData4 { set; get; } = new List<double>();
        public List<double> LeftLIVVoltData4 { set; get; } = new List<double>();
        public List<double> LeftLIVRearPDData4 { set; get; } = new List<double>();
        public List<double> LeftLIVEACurData4 { set; get; } = new List<double>();

        public List<double> LeftRdList4 { set; get; } = new List<double>();
        public List<double> LeftSeList4 { set; get; } = new List<double>();
        public List<double> LeftRearRdList4 { set; get; } = new List<double>();
        public List<double> LeftRearSeList4 { set; get; } = new List<double>();

        #endregion

        public List<double> RightffhPowerData { get; set; } = new List<double>();
        public List<double> RightffhPosData { get; set; } = new List<double>();
        public List<double> RightffvPowerData { get; set; } = new List<double>();
        public List<double> RightffvPosData { get; set; } = new List<double>();

        public List<double> LeftffhPowerData { get; set; } = new List<double>();//add--还有mtdr中没加进去
        public List<double> LeftffhPosData { get; set; } = new List<double>();//add
        public List<double> LeftffvPowerData { get; set; } = new List<double>();//add
        public List<double> LeftffvPosData { get; set; } = new List<double>();//add


        public List<double> PosXData = new List<double>();
        public List<double> ReadValueXData = new List<double>();
        public List<double> FitValueXData = new List<double>();
        public List<double> IntegrationXData = new List<double>();

        public List<double> PosYData = new List<double>();
        public List<double> ReadValueYData = new List<double>();
        public List<double> FitValueYData = new List<double>();
        public List<double> IntegrationYData = new List<double>();

        public List<double> LeftPosXData = new List<double>();
        public List<double> LeftReadValueXData = new List<double>();
        public List<double> LeftFitValueXData = new List<double>();
        public List<double> LeftIntegrationXData = new List<double>();

        public List<double> LeftPosYData = new List<double>();
        public List<double> LeftReadValueYData = new List<double>();
        public List<double> LeftFitValueYData = new List<double>();
        public List<double> LeftIntegrationYData = new List<double>();


        private List<List<double>> _RightFixtumPowerData = new List<List<double>>();
        private List<List<double>> _RightFixtumWLData = new List<List<double>>();
        private List<double> _RightFixtumWidePowerData = new List<double>();
        private List<double> _RightFixtumWideWLData = new List<double>();
        private List<List<double>> _LeftFixtumPowerData = new List<List<double>>();
        private List<List<double>> _LeftFixtumWLData = new List<List<double>>();
        private List<double> _LeftFixtumWidePowerData = new List<double>();
        private List<double> _LeftFixtumWideWLData = new List<double>();


        public List<List<double>> RightFixtumPowerData { get { return _RightFixtumPowerData; } set { _RightFixtumPowerData = value; } }
        public List<List<double>> RightFixtumWLData { get { return _RightFixtumWLData; } set { _RightFixtumWLData = value; } }

        public List<double> RightFixtumWidePowerData { get { return _RightFixtumWidePowerData; } set { _RightFixtumWidePowerData = value; } }
        public List<double> RightFixtumWideWLData { get { return _RightFixtumWideWLData; } set { _RightFixtumWideWLData = value; } }
        public List<List<double>> LeftFixtumPowerData { get { return _LeftFixtumPowerData; } set { _LeftFixtumPowerData = value; } }
        public List<List<double>> LeftFixtumWLData { get { return _LeftFixtumWLData; } set { _LeftFixtumWLData = value; } }
        public List<double> LeftFixtumWidePowerData { get { return _LeftFixtumWidePowerData; } set { _LeftFixtumWidePowerData = value; } }
        public List<double> LeftFixtumWideWLData { get { return _LeftFixtumWideWLData; } set { _LeftFixtumWideWLData = value; } }

        public string StorageName { set; get; } = "";
        public string StorageArea { set; get; } = "";
        public string StoragePostion { set; get; } = "";
        public int StorageCol { set; get; }
        public int StorageRow { set; get; }
        public int StorageIndex { set; get; }
        public double Tc1 { set; get; }
        public double Tc2 { set; get; }

        public bool IsLost { set; get; }

        // zxf 20250116
        public string SerialNumber { set; get; } = "";
        public string TestLevel { set; get; } = "";
        public string Elnum { set; get; } = "1";
        public string TesterID { set; get; } = "";
        public string SpecDocNo { set; get; } = "";
        public string ProgRev { set; get; } = "";
        public string ProgDate { set; get; } = "";
        public string OperatorID { set; get; } = "";
        public string PartNumber { set; get; } = "";
        public string ProductFamily { set; get; } = "";
        public string TestRecipeName { set; get; } = "";
        public string TestRecipeRev { set; get; } = "";
        public string SpecRev { set; get; } = "";
        public string AssemblyLot { set; get; } = "";
        public string WaferID { set; get; } = "";
        public string DiscDate { set; get; } = "";
        public string DiscTime { set; get; } = "";
        public string Fixt_temp { set; get; } = "";
        #region LMT FailureTable

        //右平台
        public string FAILUREMODE { get; set; } = "";//yxg 20251127
        public string FailureCode { get; set; } = "";
        public string FailureCodeDescription { get; set; } = "";
        public int VectorValue1 { set; get; } = 1;
        public int VectorValue2 { set; get; } = 1;
        public int VectorValue3 { set; get; } = 1;
        public int VectorValue4 { set; get; } = 1;
        public string FailureTableVersion { get; set; } = "";


        //左平台
        public string FAILUREMODE_L { get; set; } = "";//yxg 20251127
        public string FailureCode_L { get; set; } = "";
        public string FailureCodeDescription_L { get; set; } = "";
        public int VectorValue1_L { set; get; } = 1;
        public int VectorValue2_L { set; get; } = 1;
        public int VectorValue3_L { set; get; } = 1;
        public int VectorValue4_L { set; get; } = 1;
        public string FailureTableVersion_L { get; set; } = "";


        #endregion
    }


    [Serializable]
    public class cPartInformationForMdb
    {

        int Rank { set; get; }
        public int SuppyRow { set; get; }
        public int SuppyCol { set; get; }
        private eTestReslut _RightTestReslut = eTestReslut.Fail;
        private eTestReslut _LeftTestReslut = eTestReslut.Fail;
        public int Index { set; get; }
        public string RightTestStationName { set; get; }
        public string LeftTestStationName { set; get; }
        public string SN { set; get; }


        public string TotalRank { set; get; }
        public string TotalBinCode { set; get; }

        public string JustPlan { set; get; }

        public Dictionary<string, double> RightCalculationItem { set; get; }
        public Dictionary<string, double> LeftCalculationItem { set; get; }


        public string StorageName { set; get; }
        public string StorageArea { set; get; }
        public string StoragePostion { set; get; }
        public int StorageCol { set; get; }
        public int StorageRow { set; get; }
        public double Tc1 { set; get; }
        public double Tc2 { set; get; }
    }


    public class RawDataModel
    {
        public string Description { set; get; }
        public DATAStation Wst { set; get; }
        public eTestType TestType { set; get; }
        public string SnStr { set; get; }
        public string LDDev { set; get; }
        public string PDDev { set; get; }
        public string BPDDev { set; get; }
        public string EADev { set; get; }
        public string SOADev { set; get; }

        //LIV
        public double LIV_EAVolt { set; get; }
        public double LIV_SOACur { set; get; }
        public List<double> LIV_EACurData { set; get; }
        public List<double> LIV_CurData { set; get; }
        public List<double> LIV_VoltData { set; get; }
        public List<double> LIV_FrontPdData { set; get; }
        public List<double> LIV_RearPdData { set; get; }
        public List<double> LIV_SeData { set; get; }
        public List<double> LIV_RdData { set; get; }
        public List<double> LIV_BackSeData { set; get; }
        public List<double> LIV_BackRdData { set; get; }

        //EA
        public double EA_LDCur { set; get; }
        public double EA_SOACur { set; get; }
        public List<double> EA_CurData { set; get; }
        public List<double> EA_VoltData { set; get; }
        public List<double> EA_FrontPdData { set; get; }
        public List<double> EA_RearPdData { set; get; }

        //SOA
        public double SOA_LDCur { set; get; }
        public double SOA_EAVolt { set; get; }
        public List<double> SOA_CurData { set; get; }
        public List<double> SOA_VoltData { set; get; }
        public List<double> SOA_FrontPdData { set; get; }
        public List<double> SOA_RearPdData { set; get; }

        //WL
        public double Spectrum_LDCur { set; get; }
        public double Spectrum_EAVolt { set; get; }
        public double Spectrum_SOACur { set; get; }
        public List<double[]> Spectrum_WLData { set; get; }
        public List<double[]> Spectrum_PowerData { set; get; }

    }


    public enum eTestType
    {
        LIV,
        EA_PD,
        EA_FC,
        SOA,
        Spectrum
    }
    public class TestItemInformation
    {
        [DisplayName("TestItem")]
        public string ShowTestName { set; get; }
        [DisplayName("TestValue")]
        public string ShowTestValue { set; get; }
        [DisplayName("Rank")]
        public string ShowRankStr { set; get; }
    }
}
