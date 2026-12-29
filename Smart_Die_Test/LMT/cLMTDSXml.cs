using MathNet.Numerics.LinearRegression;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Smart_Die_Test
{
    public class cLMTDSXml
    {
        public static cPartInformation CurrentPart = null;
        public static string Operator = "";
        public static string Operation = "";
        public static string Lot = "";
        public static string Wafer = "";
        public static List<MDBTestCal> testCals = new List<MDBTestCal>();
        public static Dictionary<string, List<string>> dicRanks = new Dictionary<string, List<string>>();
        private static void GetTestCals()
        {
            testCals.Clear();
            for (int i = 0; i < GlobalTool.CurrentTestPlanParameter.TestItemList.Count; i++)
            {
                string[] items = GlobalTool.CurrentTestPlanParameter.TestItemList[i].Split(',');
                try
                {
                    MDBTestCal tmpcal = new MDBTestCal
                    {
                        UserName = items[1].Replace(" ", ""),
                        StelightName = items[2],
                        Unit = items[3].Replace("[", "").Replace("]", "").Replace(" ", "").Replace("?", ""),
                    };

                    if (!GlobalTool.CheckTestItemEnable(GlobalTool.CurrentTestPlanParameter, items[2])) continue;
                    testCals.Add(tmpcal);
                }
                catch (Exception e)
                {
                }
            }
        }
        private static void GetRankTest()
        {
            dicRanks.Clear();
            string[] arrayRankName = Enum.GetNames(typeof(RankName));
            for (int i = 0; i < arrayRankName.Length; i++)
            {
                if (arrayRankName[i] == RankName.NoUsed.ToString()) continue;
                if (arrayRankName[i] == RankName.NG.ToString()) continue;
                DataTable tab = new DataTable();
                tab = GlobalTool.AllRankTable.DefaultView.ToTable(false,
                    new string[]
                    {
                                "项目" + (i + 1).ToString(), "判定" + (i + 1).ToString(),
                                arrayRankName[i] + "_下限", arrayRankName[i] + "_上限"
                    });

                DataRow[] rows = tab.Select("判定" + (i + 1).ToString() + "=true");
                DataTable t = tab.Clone();
                t.Rows.Clear();

                List<string> rankList = new List<string>();
                for (int n = 0; n < rows.Count(); n++)
                {
                    string key = rows[n].ItemArray[0].ToString();
                    t.Rows.Add(rows[n].ItemArray);
                    rankList.Add($"{key},{rows[n].ItemArray[1]},{rows[n].ItemArray[2]},{rows[n].ItemArray[3]}");

                }
                dicRanks.Add(arrayRankName[i], rankList);
            }
        }
        public static void SaveXml(RelativeCorrelationCfg relativeCorrelationCfg = null)
        {
            SaveXmlCore(relativeCorrelationCfg, false);
        }

        internal static void SaveXmlChecked(RelativeCorrelationCfg relativeCorrelationCfg)
        {
            SaveXmlCore(relativeCorrelationCfg, true);
        }

        private static void SaveXmlCore(RelativeCorrelationCfg relativeCorrelationCfg, bool requirePrimarySave)
        {
            //Brain 20250605
            //用vector判断是否NG//by yxg ver5.0.0.26
            bool Right_Isok = CurrentPart.FailureCode == string.Empty ? true : false;
            if (GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence.SkipTestEnable == "OFF")
            {
                try
                {
                    GetTestCals();
                    GetRankTest();
                    XmlDocument xmlDoc = new XmlDocument();
                    XmlDeclaration xmlDeclar;
                    xmlDeclar = xmlDoc.CreateXmlDeclaration("1.0", "utf-8", null);
                    xmlDoc.AppendChild(xmlDeclar);
                    XmlElement xmlMainElement = xmlDoc.CreateElement("", "Results", "");
                    xmlDoc.AppendChild(xmlMainElement);
                    //添加节点
                    XmlNode xmlMainRoot = xmlDoc.SelectSingleNode("Results");
                    XmlElement xe1 = xmlDoc.CreateElement("Result");
                    xe1.SetAttribute("startDateTime", CurrentPart.RightStartTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                    xe1.SetAttribute("endDateTime", CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));


                    xe1.SetAttribute("Result", Right_Isok==false? "Failed" : "Passed");
                    xmlMainRoot.AppendChild(xe1);
                    XmlNode xmlMain2Root = xmlDoc.SelectSingleNode("Result");
                    XmlElement xe1Header = xmlDoc.CreateElement("Header");
                    xe1Header.SetAttribute("Serialnumber", (string.IsNullOrEmpty(CurrentPart.SN) == false) ? CurrentPart.SN : "");
                    xe1Header.SetAttribute("Operation", (string.IsNullOrEmpty(CurrentPart.Operation) == false) ? CurrentPart.Operation : "");
                    xe1Header.SetAttribute("Teststation", STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo);
                    xe1Header.SetAttribute("Operator", (string.IsNullOrEmpty(GlobalTool.OpName) == false) ? GlobalTool.OpName : "TesterDemo");
                    xe1Header.SetAttribute("PARTNUMBER", (string.IsNullOrEmpty(CurrentPart.PartNumber) == false) ? CurrentPart.PartNumber : "");
                    xe1Header.SetAttribute("EndTime", CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                    xe1Header.SetAttribute("Starttime", CurrentPart.RightStartTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                    xe1Header.SetAttribute("Wafer", (string.IsNullOrEmpty(GlobalTool.Wafer) == false) ? CurrentPart.WaferID : "");
                    xe1Header.SetAttribute("Site", $"{(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}");
                    xe1Header.SetAttribute("Lotnumber", (string.IsNullOrEmpty(CurrentPart.MesLot) == false) ? CurrentPart.MesLot : "");
                    xe1Header.SetAttribute("MESLOT", (string.IsNullOrEmpty(CurrentPart.MesLot) == false) ? CurrentPart.MesLot : "");
                    xe1Header.SetAttribute("WAFERID", (string.IsNullOrEmpty(CurrentPart.WaferID) == false) ? CurrentPart.WaferID : "");
                    xe1Header.SetAttribute("WORKORDERNUMBER", GlobalTool.TypeString);
                    xe1Header.SetAttribute("BARID", "");
                    xe1Header.SetAttribute("FAILUREMODE", CurrentPart.FAILUREMODE);

                    xe1.AppendChild(xe1Header);

                    XmlElement xe1HeaderMisc = xmlDoc.CreateElement("HeaderMisc");
                    XmlElement itemElement = xmlDoc.CreateElement("Item");//YXG 20250802 增加属性记录产品是在左工位测试还是右工位测试
                    itemElement.SetAttribute("Description", "TestNest");
                    itemElement.InnerText = "Right";
                    xe1HeaderMisc.AppendChild(itemElement);

                    XmlElement xe1TestStep = xmlDoc.CreateElement("TestStep");
                    XmlElement xe1TestEqiupment = xmlDoc.CreateElement("TestEqiupment");
                    XmlElement xe1ErrorData = xmlDoc.CreateElement("ErrorData");
                    XmlElement xe1FailtureData = xmlDoc.CreateElement("FailtureData");
                    XmlElement xe1Configuration = xmlDoc.CreateElement("Configuration");
                    xe1.AppendChild(xe1HeaderMisc);
                    xe1.AppendChild(xe1TestStep);
                    xe1.AppendChild(xe1TestEqiupment);
                    xe1.AppendChild(xe1ErrorData);
                    xe1.AppendChild(xe1FailtureData);
                    xe1.AppendChild(xe1Configuration);
                    xe1TestStep.SetAttribute("endDateTime", CurrentPart.RightStartTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                    xe1TestStep.SetAttribute("startDateTime", CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                    xe1TestStep.SetAttribute("MicInfo", "");
                    xe1TestStep.SetAttribute("SampleRate", "");
                    xe1TestStep.SetAttribute("TestType", "");
                    if (GlobalTool.CurrentTestPlanParameter.Nominal_TecTemperature_RightA == 0)//Brain 20250415
                        xe1TestStep.SetAttribute("Temperature", GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA.ToString());
                    else
                        xe1TestStep.SetAttribute("Temperature", GlobalTool.CurrentTestPlanParameter.Nominal_TecTemperature_RightA.ToString());
                    xe1TestStep.SetAttribute("total_time", "");
                    xe1TestStep.SetAttribute("Status", "Done");
                    xe1TestStep.SetAttribute("Name", (string.IsNullOrEmpty(CurrentPart.Operation) == false) ? CurrentPart.Operation : "");

                    #region ReverseVoltage
                    List<string> _RightReverseRealCurrent = new List<string>();
                    _RightReverseRealCurrent = CurrentPart.RightReverseRealCurrent;
                    XmlElement reverse_Current = xmlDoc.CreateElement("Data");
                    reverse_Current.SetAttribute("Name", "ReverseVolt_Current");
                    reverse_Current.SetAttribute("Value", string.Join(",", _RightReverseRealCurrent));
                    reverse_Current.SetAttribute("Units", "A");
                    reverse_Current.SetAttribute("DataType", "Array");

                    List<string> _RightReverseRealVolt = new List<string>();
                    _RightReverseRealVolt = CurrentPart.RightReverseRealVolt;
                    XmlElement reverse_Volt = xmlDoc.CreateElement("Data");
                    reverse_Volt.SetAttribute("Name", "ReverseVolt_Volt");
                    reverse_Volt.SetAttribute("Value", string.Join(",", _RightReverseRealVolt));
                    reverse_Volt.SetAttribute("Units", "V");
                    reverse_Volt.SetAttribute("DataType", "Array");

                    xe1TestStep.AppendChild(reverse_Current);
                    xe1TestStep.AppendChild(reverse_Volt);
                    #endregion

                    #region LIV Raw Data
                    List<double> _RightLIVCurrentData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVCurrentData.Count; i++)
                    {
                        _RightLIVCurrentData.Add(Math.Round(CurrentPart.RightLIVCurrentData[i], 6));
                    }
                    XmlElement xe1LD_Current = xmlDoc.CreateElement("Data");
                    xe1LD_Current.SetAttribute("Name", "LD_Current");
                    xe1LD_Current.SetAttribute("Value", string.Join(",", _RightLIVCurrentData));
                    xe1LD_Current.SetAttribute("Units", "mA");
                    xe1LD_Current.SetAttribute("DataType", "Array");

                    List<double> _RightLIVVoltData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVVoltData.Count; i++)
                    {
                        _RightLIVVoltData.Add(Math.Round(CurrentPart.RightLIVVoltData[i], 6));
                    }

                    XmlElement xe1LD_Volt = xmlDoc.CreateElement("Data");
                    xe1LD_Volt.SetAttribute("Name", "LD_Voltage");
                    xe1LD_Volt.SetAttribute("Value", string.Join(",", _RightLIVVoltData));
                    xe1LD_Volt.SetAttribute("Units", "V");
                    xe1LD_Volt.SetAttribute("DataType", "Array");

                    List<double> _RightLIVPDData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVPDData.Count; i++)
                    {
                        _RightLIVPDData.Add(Math.Round(CurrentPart.RightLIVPDData[i], 6));
                    }
                    XmlElement xe1PD = xmlDoc.CreateElement("Data");
                    xe1PD.SetAttribute("Name", "PD");
                    xe1PD.SetAttribute("Value", string.Join(",", _RightLIVPDData));
                    xe1PD.SetAttribute("Units", "mW");
                    xe1PD.SetAttribute("DataType", "Array");

                    XmlElement xe1MPD_Current = xmlDoc.CreateElement("Data");
                    xe1MPD_Current.SetAttribute("Name", "MPD_Current");
                    List<double> _RightLIVRearPDData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVRearPDData.Count; i++)
                    {
                        _RightLIVRearPDData.Add(Math.Round(CurrentPart.RightLIVRearPDData[i], 6));
                    }
                    xe1MPD_Current.SetAttribute("Value", string.Join(",", _RightLIVRearPDData));
                    xe1MPD_Current.SetAttribute("Units", "mA");
                    xe1MPD_Current.SetAttribute("DataType", "Array");

                    xe1TestStep.AppendChild(xe1LD_Current);
                    xe1TestStep.AppendChild(xe1LD_Volt);
                    xe1TestStep.AppendChild(xe1PD);
                    xe1TestStep.AppendChild(xe1MPD_Current);

                    List<double> _RightLIVCurrentData_5Times = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVCurrentData_5Times.Count; i++)
                    {
                        _RightLIVCurrentData_5Times.Add(Math.Round(CurrentPart.RightLIVCurrentData_5Times[i], 6));
                    }
                    XmlElement xe1LD_Current_5Times = xmlDoc.CreateElement("Data");
                    xe1LD_Current_5Times.SetAttribute("Name", "LD_Current_Origin");
                    xe1LD_Current_5Times.SetAttribute("Value", string.Join(",", _RightLIVCurrentData_5Times));
                    xe1LD_Current_5Times.SetAttribute("Units", "mA");
                    xe1LD_Current_5Times.SetAttribute("DataType", "Array");

                    List<double> _RightLIVVoltData_5Times = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVVoltData_5Times.Count; i++)
                    {
                        _RightLIVVoltData_5Times.Add(Math.Round(CurrentPart.RightLIVVoltData_5Times[i], 6));
                    }
                    XmlElement xe1LD_Volt_5Times = xmlDoc.CreateElement("Data");
                    xe1LD_Volt_5Times.SetAttribute("Name", "LD_Voltage_Origin");
                    xe1LD_Volt_5Times.SetAttribute("Value", string.Join(",", _RightLIVVoltData_5Times));
                    xe1LD_Volt_5Times.SetAttribute("Units", "V");
                    xe1LD_Volt_5Times.SetAttribute("DataType", "Array");

                    List<double> _RightLIVPDData_5Times = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVPDData_5Times.Count; i++)
                    {
                        _RightLIVPDData_5Times.Add(Math.Round(CurrentPart.RightLIVPDData_5Times[i], 6));
                    }
                    XmlElement xe1PD_5Times = xmlDoc.CreateElement("Data");
                    xe1PD_5Times.SetAttribute("Name", "PD_Origin");
                    xe1PD_5Times.SetAttribute("Value", string.Join(",", _RightLIVPDData_5Times));
                    xe1PD_5Times.SetAttribute("Units", "mW");
                    xe1PD_5Times.SetAttribute("DataType", "Array");

                    List<double> _RightLIVRearPDData_5Times = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVRearPDData_5Times.Count; i++)
                    {
                        _RightLIVRearPDData_5Times.Add(Math.Round(CurrentPart.RightLIVRearPDData_5Times[i], 6));
                    }
                    XmlElement xe1MPD_Current_5Times = xmlDoc.CreateElement("Data");
                    xe1MPD_Current_5Times.SetAttribute("Name", "MPD_Current_Origin");
                    xe1MPD_Current_5Times.SetAttribute("Value", string.Join(",", _RightLIVRearPDData_5Times));
                    xe1MPD_Current_5Times.SetAttribute("Units", "mA");
                    xe1MPD_Current_5Times.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(xe1LD_Current_5Times);
                    xe1TestStep.AppendChild(xe1LD_Volt_5Times);
                    xe1TestStep.AppendChild(xe1PD_5Times);
                    xe1TestStep.AppendChild(xe1MPD_Current_5Times);
                    #endregion

                    #region LIV Volt Sweep
                    List<double> _RightLIVCurrentData_VfSweep = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVCurrentData_VfSweep.Count; i++)
                    {
                        _RightLIVCurrentData_VfSweep.Add(Math.Round(CurrentPart.RightLIVCurrentData_VfSweep[i], 6));
                    }
                    XmlElement xe1LD_Current_VfSweep = xmlDoc.CreateElement("Data");
                    xe1LD_Current_VfSweep.SetAttribute("Name", "LD_Current_VfSweep");
                    xe1LD_Current_VfSweep.SetAttribute("Value", string.Join(",", _RightLIVCurrentData_VfSweep));
                    xe1LD_Current_VfSweep.SetAttribute("Units", "mA");
                    xe1LD_Current_VfSweep.SetAttribute("DataType", "Array");

                    List<double> _RightLIVVoltData_VfSweep = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVVoltData_VfSweep.Count; i++)
                    {
                        _RightLIVVoltData_VfSweep.Add(Math.Round(CurrentPart.RightLIVVoltData_VfSweep[i], 6));
                    }

                    XmlElement xe1LD_Volt_VfSweep = xmlDoc.CreateElement("Data");
                    xe1LD_Volt_VfSweep.SetAttribute("Name", "LD_Voltage_VfSweep");
                    xe1LD_Volt_VfSweep.SetAttribute("Value", string.Join(",", _RightLIVVoltData_VfSweep));
                    xe1LD_Volt_VfSweep.SetAttribute("Units", "mV");
                    xe1LD_Volt_VfSweep.SetAttribute("DataType", "Array");

                    List<double> _RightLIVPDData_VfSweep = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVPDData_VfSweep.Count; i++)
                    {
                        _RightLIVPDData_VfSweep.Add(Math.Round(CurrentPart.RightLIVPDData_VfSweep[i], 6));
                    }
                    XmlElement xe1PD_VfSweep = xmlDoc.CreateElement("Data");
                    xe1PD_VfSweep.SetAttribute("Name", "PD_VfSweep");
                    xe1PD_VfSweep.SetAttribute("Value", string.Join(",", _RightLIVPDData_VfSweep));
                    xe1PD_VfSweep.SetAttribute("Units", "mW");
                    xe1PD_VfSweep.SetAttribute("DataType", "Array");

                    XmlElement xe1MPD_Current_VfSweep = xmlDoc.CreateElement("Data");
                    xe1MPD_Current_VfSweep.SetAttribute("Name", "MPD_Current_VfSweep");
                    List<double> _RightLIVRearPDData_VfSweep = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVRearPDData_VfSweep.Count; i++)
                    {
                        _RightLIVRearPDData_VfSweep.Add(Math.Round(CurrentPart.RightLIVRearPDData_VfSweep[i], 6));
                    }
                    xe1MPD_Current_VfSweep.SetAttribute("Value", string.Join(",", _RightLIVRearPDData_VfSweep));
                    xe1MPD_Current_VfSweep.SetAttribute("Units", "mA");
                    xe1MPD_Current_VfSweep.SetAttribute("DataType", "Array");

                    xe1TestStep.AppendChild(xe1LD_Current_VfSweep);
                    xe1TestStep.AppendChild(xe1LD_Volt_VfSweep);
                    xe1TestStep.AppendChild(xe1PD_VfSweep);
                    xe1TestStep.AppendChild(xe1MPD_Current_VfSweep);
                    #endregion

                    #region LIV Raw Data Fine
                    List<double> _RightLIVCurrentDataFine = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVCurrentDataFine.Count; i++)
                    {
                        _RightLIVCurrentDataFine.Add(Math.Round(CurrentPart.RightLIVCurrentDataFine[i], 6));
                    }
                    XmlElement xe1LD_CurrentFine = xmlDoc.CreateElement("Data");
                    xe1LD_CurrentFine.SetAttribute("Name", "LD_Current_Fine");
                    xe1LD_CurrentFine.SetAttribute("Value", string.Join(",", _RightLIVCurrentDataFine));
                    xe1LD_CurrentFine.SetAttribute("Units", "mA");
                    xe1LD_CurrentFine.SetAttribute("DataType", "Array");

                    List<double> _RightLIVVoltDataFine = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVVoltDataFine.Count; i++)
                    {
                        _RightLIVVoltDataFine.Add(Math.Round(CurrentPart.RightLIVVoltDataFine[i], 6));
                    }
                    XmlElement xe1LD_VoltFine = xmlDoc.CreateElement("Data");
                    xe1LD_VoltFine.SetAttribute("Name", "LD_Voltage_Fine");
                    xe1LD_VoltFine.SetAttribute("Value", string.Join(",", _RightLIVVoltDataFine));
                    xe1LD_VoltFine.SetAttribute("Units", "V");
                    xe1LD_VoltFine.SetAttribute("DataType", "Array");

                    List<double> _RightLIVPDFineData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVPDDataFine.Count; i++)
                    {
                        _RightLIVPDFineData.Add(Math.Round(CurrentPart.RightLIVPDDataFine[i], 6));
                    }
                    XmlElement xe1PDFine = xmlDoc.CreateElement("Data");
                    xe1PDFine.SetAttribute("Name", "PD_Fine");
                    xe1PDFine.SetAttribute("Value", string.Join(",", _RightLIVPDFineData));
                    xe1PDFine.SetAttribute("Units", "mW");
                    xe1PDFine.SetAttribute("DataType", "Array");

                    List<double> _RightLIVRearPDFineData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightLIVRearPDDataFine.Count; i++)
                    {
                        _RightLIVRearPDFineData.Add(Math.Round(CurrentPart.RightLIVRearPDDataFine[i], 6));
                    }
                    XmlElement xe1MPD_CurrentFine = xmlDoc.CreateElement("Data");
                    xe1MPD_CurrentFine.SetAttribute("Name", "MPD_Current_Fine");
                    xe1MPD_CurrentFine.SetAttribute("Value", string.Join(",", _RightLIVRearPDFineData));
                    xe1MPD_CurrentFine.SetAttribute("Units", "mA");
                    xe1MPD_CurrentFine.SetAttribute("DataType", "Array");

                    xe1TestStep.AppendChild(xe1LD_CurrentFine);
                    xe1TestStep.AppendChild(xe1LD_VoltFine);
                    xe1TestStep.AppendChild(xe1PDFine);
                    xe1TestStep.AppendChild(xe1MPD_CurrentFine);
                    #endregion

                    #region OSA

                    for (int i = 0; i < CurrentPart.RightFixtumPowerData.Count; i++)
                    {
                        if (CurrentPart.RightFixtumPowerData[i].Count > 0)
                        {
                            XmlElement xe1SpectrumPower = xmlDoc.CreateElement("Data");
                            xe1SpectrumPower.SetAttribute("Name", "SpectrumPower" + (i + 1));
                            List<double> _RightFixtumPowerData = new List<double>();
                            for (int n = 0; n < CurrentPart.RightFixtumPowerData[i].Count; n++)
                            {
                                _RightFixtumPowerData.Add(Math.Round(CurrentPart.RightFixtumPowerData[i][n], 6));
                            }
                            xe1SpectrumPower.SetAttribute("Value", string.Join(",", _RightFixtumPowerData));
                            xe1SpectrumPower.SetAttribute("Units", "db");
                            xe1SpectrumPower.SetAttribute("DataType", "Array");

                            XmlElement xe1Spectrum = xmlDoc.CreateElement("Data");
                            xe1Spectrum.SetAttribute("Name", "Spectrum" + (i + 1));

                            List<double> _RightFixtumWLData = new List<double>();
                            for (int n = 0; n < CurrentPart.RightFixtumWLData[i].Count; n++)
                            {
                                _RightFixtumWLData.Add(Math.Round(CurrentPart.RightFixtumWLData[i][n], 6));
                            }
                            xe1Spectrum.SetAttribute("Value", string.Join(",", _RightFixtumWLData));
                            xe1Spectrum.SetAttribute("Units", "nm");
                            xe1Spectrum.SetAttribute("DataType", "Array");

                            xe1TestStep.AppendChild(xe1SpectrumPower);
                            xe1TestStep.AppendChild(xe1Spectrum);
                        }
                    }

                    #endregion

                    #region FFV/FFH
                    XmlElement xe1FFVPower = xmlDoc.CreateElement("Data");
                    xe1FFVPower.SetAttribute("Name", "FFVPower");
                    List<double> _RightffvPowerData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightffvPowerData.Count; i++)
                    {
                        _RightffvPowerData.Add(Math.Round(CurrentPart.RightffvPowerData[i], 6));
                    }
                    xe1FFVPower.SetAttribute("Value", string.Join(",", _RightffvPowerData));
                    xe1FFVPower.SetAttribute("Units", "mw");
                    xe1FFVPower.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(xe1FFVPower);

                    List<double> _RightffvPosData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightffvPosData.Count; i++)
                    {
                        _RightffvPosData.Add(Math.Round(CurrentPart.RightffvPosData[i], 6));
                    }
                    XmlElement xe1FFVPos = xmlDoc.CreateElement("Data");
                    xe1FFVPos.SetAttribute("Name", "FFVPos");
                    xe1FFVPos.SetAttribute("Value", string.Join(",", _RightffvPosData));
                    xe1FFVPos.SetAttribute("Units", "degree");
                    xe1FFVPos.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(xe1FFVPos);

                    List<double> _RightffhPowerData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightffhPowerData.Count; i++)
                    {
                        _RightffhPowerData.Add(Math.Round(CurrentPart.RightffhPowerData[i], 6));
                    }

                    XmlElement xe1FFhPower = xmlDoc.CreateElement("Data");
                    xe1FFhPower.SetAttribute("Name", "FFHPower");
                    xe1FFhPower.SetAttribute("Value", string.Join(",", _RightffhPowerData));
                    xe1FFhPower.SetAttribute("Units", "mw");
                    xe1FFhPower.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(xe1FFhPower);

                    List<double> _RightffhPosData = new List<double>();
                    for (int i = 0; i < CurrentPart.RightffhPosData.Count; i++)
                    {
                        _RightffhPosData.Add(Math.Round(CurrentPart.RightffhPosData[i], 6));
                    }
                    XmlElement xe1FFhPos = xmlDoc.CreateElement("Data");
                    xe1FFhPos.SetAttribute("Name", "FFHPos");
                    xe1FFhPos.SetAttribute("Value", string.Join(",", CurrentPart.RightffhPosData));
                    xe1FFhPos.SetAttribute("Units", "degree");
                    xe1FFhPos.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(xe1FFhPos);
                    #endregion

                    #region MPD VI Sweep
                    List<string> _VF_MPD_Current = new List<string>();
                    for (int i = 0; i < CurrentPart.RightVF_MPD_Current.Count; i++)
                    {
                        _VF_MPD_Current.Add(Math.Round(CurrentPart.RightVF_MPD_Current[i], 6).ToString());
                    }
                    XmlElement vf_MPD_Current = xmlDoc.CreateElement("Data");
                    vf_MPD_Current.SetAttribute("Name", "VF_MPD_Current");
                    vf_MPD_Current.SetAttribute("Value", string.Join(",", _VF_MPD_Current));
                    vf_MPD_Current.SetAttribute("Units", "A");
                    vf_MPD_Current.SetAttribute("DataType", "Array");

                    List<string> _VF_MPD_Volt = new List<string>();
                    for (int i = 0; i < CurrentPart.RightVF_MPD_Volt.Count; i++)
                    {
                        _VF_MPD_Volt.Add(Math.Round(CurrentPart.RightVF_MPD_Volt[i], 6).ToString());
                    }
                    XmlElement vf_MPD_Volt = xmlDoc.CreateElement("Data");
                    vf_MPD_Volt.SetAttribute("Name", "VF_MPD_Volt");
                    vf_MPD_Volt.SetAttribute("Value", string.Join(",", _VF_MPD_Volt));
                    vf_MPD_Volt.SetAttribute("Units", "V");
                    vf_MPD_Volt.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(vf_MPD_Current);
                    xe1TestStep.AppendChild(vf_MPD_Volt);

                    List<string> _VR_MPD_Current = new List<string>();
                    for (int i = 0; i < CurrentPart.RightVR_MPD_Current.Count; i++)
                    {
                        _VR_MPD_Current.Add(Math.Round(CurrentPart.RightVR_MPD_Current[i], 6).ToString());
                    }
                    XmlElement vr_MPD_Current = xmlDoc.CreateElement("Data");
                    vr_MPD_Current.SetAttribute("Name", "VR_MPD_Current");
                    vr_MPD_Current.SetAttribute("Value", string.Join(",", _VR_MPD_Current));
                    vr_MPD_Current.SetAttribute("Units", "A");
                    vr_MPD_Current.SetAttribute("DataType", "Array");

                    List<string> _VR_MPD_Volt = new List<string>();
                    for (int i = 0; i < CurrentPart.RightVR_MPD_Volt.Count; i++)
                    {
                        _VR_MPD_Volt.Add(Math.Round(CurrentPart.RightVR_MPD_Volt[i], 6).ToString());
                    }
                    XmlElement vr_MPD_Volt = xmlDoc.CreateElement("Data");
                    vr_MPD_Volt.SetAttribute("Name", "VR_MPD_Volt");
                    vr_MPD_Volt.SetAttribute("Value", string.Join(",", _VR_MPD_Volt));
                    vr_MPD_Volt.SetAttribute("Units", "V");
                    vr_MPD_Volt.SetAttribute("DataType", "Array");
                    xe1TestStep.AppendChild(vr_MPD_Current);
                    xe1TestStep.AppendChild(vr_MPD_Volt);
                    #endregion

                    XmlElement LoadFixtureSN = xmlDoc.CreateElement("Data");
                    LoadFixtureSN.SetAttribute("Name", "LoadFixtureSN");
                    LoadFixtureSN.SetAttribute("Value", CurrentPart.FixtureBarcode == null ? "" : CurrentPart.FixtureBarcode.ToString().Replace("\n", "").Replace("\r", "").Replace("\r\n", ""));
                    LoadFixtureSN.SetAttribute("Units", "");
                    LoadFixtureSN.SetAttribute("DataType", "String");


                    XmlElement LoadSlot = xmlDoc.CreateElement("Data");
                    LoadSlot.SetAttribute("Name", "LoadSlot");
                    LoadSlot.SetAttribute("Value", CurrentPart.SlotNo.ToString());
                    LoadSlot.SetAttribute("Units", "");
                    LoadSlot.SetAttribute("DataType", "String");



                    XmlElement UnloadFixtureSN = xmlDoc.CreateElement("Data");
                    UnloadFixtureSN.SetAttribute("Name", "UnloadFixtureSN");
                    if (CurrentPart.UnLoadFixtureBarcode != null)
                        UnloadFixtureSN.SetAttribute("Value", CurrentPart.UnLoadFixtureBarcode.ToString().Replace("\n", "").Replace("\r", "").Replace("\r\n", ""));
                    UnloadFixtureSN.SetAttribute("Units", "");
                    UnloadFixtureSN.SetAttribute("DataType", "String");


                    XmlElement UnloadSlot = xmlDoc.CreateElement("Data");
                    UnloadSlot.SetAttribute("Name", "UnloadSlot");
                    UnloadSlot.SetAttribute("Value", CurrentPart.UnLoadSlotNo.ToString());
                    UnloadSlot.SetAttribute("Units", "");
                    UnloadSlot.SetAttribute("DataType", "String");


                    XmlElement RealTimeTemperature = xmlDoc.CreateElement("Data");
                    RealTimeTemperature.SetAttribute("Name", "RealTimeTemperature");
                    RealTimeTemperature.SetAttribute("Value", CurrentPart.Tc1.ToString());
                    RealTimeTemperature.SetAttribute("Units", "");
                    RealTimeTemperature.SetAttribute("DataType", "Numeric");



                    XmlElement PinForce = xmlDoc.CreateElement("Data");
                    PinForce.SetAttribute("Name", "PinForce");
                    PinForce.SetAttribute("Value", CurrentPart.PinPress.ToString());
                    PinForce.SetAttribute("Units", "");
                    PinForce.SetAttribute("DataType", "Numeric");


                    //Brain 20250321
                    XmlElement PROGREV = xmlDoc.CreateElement("Data");
                    PROGREV.SetAttribute("Name", "PROGREV");
                    PROGREV.SetAttribute("Value", CurrentPart.ProgRev.ToString());
                    PROGREV.SetAttribute("Units", "");
                    PROGREV.SetAttribute("DataType", "String");

                    //Brain 20250321
                    XmlElement PROGDATE = xmlDoc.CreateElement("Data");
                    PROGDATE.SetAttribute("Name", "PROGDATE");
                    PROGDATE.SetAttribute("Value", CurrentPart.ProgDate.ToString());
                    PROGDATE.SetAttribute("Units", "");
                    PROGDATE.SetAttribute("DataType", "String");

                    //Brain 20250321
                    XmlElement TESTRECIPENAME = xmlDoc.CreateElement("Data");
                    TESTRECIPENAME.SetAttribute("Name", "TESTRECIPENAME");
                    TESTRECIPENAME.SetAttribute("Value", CurrentPart.TestRecipeName.ToString());
                    TESTRECIPENAME.SetAttribute("Units", "");
                    TESTRECIPENAME.SetAttribute("DataType", "String");


                    //Brain 20250321
                    XmlElement TESTRECIPEREV = xmlDoc.CreateElement("Data");
                    TESTRECIPEREV.SetAttribute("Name", "TESTRECIPEREV");
                    TESTRECIPEREV.SetAttribute("Value", CurrentPart.TestRecipeRev.ToString());
                    TESTRECIPEREV.SetAttribute("Units", "");
                    TESTRECIPEREV.SetAttribute("DataType", "String");

                    //Brain 20250321
                    XmlElement SPECNAME = xmlDoc.CreateElement("Data");
                    SPECNAME.SetAttribute("Name", "SPECNAME");
                    SPECNAME.SetAttribute("Value", CurrentPart.SpecDocNo.ToString());
                    SPECNAME.SetAttribute("Units", "");
                    SPECNAME.SetAttribute("DataType", "String");


                    //Brain 20250321
                    XmlElement SPECREV = xmlDoc.CreateElement("Data");
                    SPECREV.SetAttribute("Name", "SPECREV");
                    SPECREV.SetAttribute("Value", CurrentPart.SpecRev.ToString());
                    SPECREV.SetAttribute("Units", "");
                    SPECREV.SetAttribute("DataType", "String");


                    //Brain 20250321
                    XmlElement FRONTPD_GAIN_RIGHTSTAGE = xmlDoc.CreateElement("Data");
                    FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("Name", "FRONTPD_GAIN_RIGHTSTAGE");
                    FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("Value", GetPdCoffValue(1, 1, GlobalTool.CurrentTestPlanParameter.RightStationAWL).ToString());
                    FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("Units", "mW/mA");
                    FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("DataType", "Numeric");

                    //Brain 20250321
                    XmlElement FRONTPD_GAIN_LEFTSTAGE = xmlDoc.CreateElement("Data");
                    FRONTPD_GAIN_LEFTSTAGE.SetAttribute("Name", "FRONTPD_GAIN_LEFTSTAGE");
                    FRONTPD_GAIN_LEFTSTAGE.SetAttribute("Value", GetPdCoffValue(3, 1, GlobalTool.CurrentTestPlanParameter.LeftStationAWL).ToString());
                    FRONTPD_GAIN_LEFTSTAGE.SetAttribute("Units", "mW/mA");
                    FRONTPD_GAIN_LEFTSTAGE.SetAttribute("DataType", "Numeric");



                    //Brain 20250321
                    XmlElement CORRELATION_COEFFT_POWER_RIGHTSTAGE = xmlDoc.CreateElement("Data");
                    CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Name", "CORRELATION_COEFFT_POWER_RIGHTSTAGE");
                    try
                    {
                        CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Value", GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(e => e.Station == DATAStationAB.RightStageA).FrontPDSeed.ToString());
                    }
                    catch
                    {
                        CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Value", "0");
                    }
                    CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Units", "mW/mA");
                    CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("DataType", "Numeric");


                    //Brain 20250321
                    XmlElement CORRELATION_COEFFT_POWER_LFETSTAGE = xmlDoc.CreateElement("Data");
                    CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Name", "CORRELATION_COEFFT_POWER_LFETSTAGE");
                    try
                    {
                        CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Value", GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(e => e.Station == DATAStationAB.LeftStageA).FrontPDSeed.ToString());
                    }
                    catch
                    {
                        CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Value", "0");
                    }
                    CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Units", "mW/mA");
                    CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("DataType", "Numeric");



                    try
                    {
                        //Brain 20250408--明天不更新
                        XmlElement xmlElementCompensatedTemperature = xmlDoc.CreateElement("Data");
                        xmlElementCompensatedTemperature.SetAttribute("Name", "CompensatedTemperature_RightStage");
                        xmlElementCompensatedTemperature.SetAttribute("Value", $"{GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA}");
                        xmlElementCompensatedTemperature.SetAttribute("Units", "C");
                        xmlElementCompensatedTemperature.SetAttribute("DataType", "Numeric");



                        XmlElement xmlElementCompensatedTemperature_Left = xmlDoc.CreateElement("Data");
                        xmlElementCompensatedTemperature_Left.SetAttribute("Name", "CompensatedTemperature_LeftStage");
                        xmlElementCompensatedTemperature_Left.SetAttribute("Value", $"{GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA}");
                        xmlElementCompensatedTemperature_Left.SetAttribute("Units", "C");
                        xmlElementCompensatedTemperature_Left.SetAttribute("DataType", "Numeric");

                        xe1TestStep.AppendChild(xmlElementCompensatedTemperature);
                        xe1TestStep.AppendChild(xmlElementCompensatedTemperature_Left);
                    }
                    catch
                    { }

                    xe1TestStep.AppendChild(LoadFixtureSN);
                    xe1TestStep.AppendChild(LoadSlot);
                    xe1TestStep.AppendChild(UnloadFixtureSN);
                    xe1TestStep.AppendChild(UnloadSlot);
                    xe1TestStep.AppendChild(RealTimeTemperature);
                    xe1TestStep.AppendChild(PinForce);


                    xe1TestStep.AppendChild(PROGREV);
                    xe1TestStep.AppendChild(PROGDATE);
                    xe1TestStep.AppendChild(TESTRECIPENAME);
                    xe1TestStep.AppendChild(TESTRECIPEREV);

                    xe1TestStep.AppendChild(SPECNAME);
                    xe1TestStep.AppendChild(SPECREV);

                    xe1TestStep.AppendChild(FRONTPD_GAIN_RIGHTSTAGE);
                    xe1TestStep.AppendChild(FRONTPD_GAIN_LEFTSTAGE);
                    xe1TestStep.AppendChild(CORRELATION_COEFFT_POWER_RIGHTSTAGE);
                    xe1TestStep.AppendChild(CORRELATION_COEFFT_POWER_LFETSTAGE);


                    try
                    {
                        //Brain 20250408 明天不更新
                        if (relativeCorrelationCfg != null)
                        {
                            for (int i = 0; i < relativeCorrelationCfg.TotalItemCorrelation.Count; i++)
                            {
                                var tmp = relativeCorrelationCfg.TotalItemCorrelation[i];
                                var tmp1 = testCals.Find(e => e.UserName == tmp.TestItemName);
                                if (tmp1 == null) continue;
                                //Brain 20250407
                                XmlElement xmlElementKRight = xmlDoc.CreateElement("Data");
                                xmlElementKRight.SetAttribute("Name", $"{tmp.TestItemName}_corr_K_Right");
                                xmlElementKRight.SetAttribute("Value", $"{tmp.ACorrelationK}");
                                xmlElementKRight.SetAttribute("Units", tmp1.Unit);
                                xmlElementKRight.SetAttribute("DataType", "Numeric");

                                XmlElement xmlElementBRight = xmlDoc.CreateElement("Data");
                                xmlElementBRight.SetAttribute("Name", $"{tmp.TestItemName}_corr_B_Right");
                                xmlElementBRight.SetAttribute("Value", $"{tmp.ACorrelationB}");
                                xmlElementBRight.SetAttribute("Units", tmp1.Unit);
                                xmlElementBRight.SetAttribute("DataType", "Numeric");

                                XmlElement xmlElementKLeft = xmlDoc.CreateElement("Data");
                                xmlElementKLeft.SetAttribute("Name", $"{tmp.TestItemName}_corr_K_Left");
                                xmlElementKLeft.SetAttribute("Value", $"{tmp.BCorrelationK}");
                                xmlElementKLeft.SetAttribute("Units", tmp1.Unit);
                                xmlElementKLeft.SetAttribute("DataType", "Numeric");

                                XmlElement xmlElementBLeft = xmlDoc.CreateElement("Data");
                                xmlElementBLeft.SetAttribute("Name", $"{tmp.TestItemName}_corr_B_Left");
                                xmlElementBLeft.SetAttribute("Value", $"{tmp.BCorrelationB}");
                                xmlElementBLeft.SetAttribute("Units", tmp1.Unit);
                                xmlElementBLeft.SetAttribute("DataType", "Numeric");

                                xe1TestStep.AppendChild(xmlElementKRight);
                                xe1TestStep.AppendChild(xmlElementBRight);
                                xe1TestStep.AppendChild(xmlElementKLeft);
                                xe1TestStep.AppendChild(xmlElementBLeft);
                            }
                        }
                    }
                    catch
                    { }

                    if (CurrentPart.RightCalculationItem != null)
                    {
                        for (int i = 0; i < CurrentPart.RightCalculationItem.Keys.ToArray().Length; i++)
                        {
                            var tmp = testCals.Find(e => e.StelightName == CurrentPart.RightCalculationItem.Keys.ToArray()[i]);
                            if (tmp != null)
                            {
                                double Reslut = 0;
                                XmlElement xe1TestItem = xmlDoc.CreateElement("Data");
                                xe1TestItem.SetAttribute("Name", tmp.UserName);
                                xe1TestItem.SetAttribute("Value", CurrentPart.RightCalculationItem[CurrentPart.RightCalculationItem.Keys.ToArray()[i]].ToString());
                                xe1TestItem.SetAttribute("Units", tmp.Unit);
                                xe1TestItem.SetAttribute("DataType",
                                    double.TryParse(CurrentPart.RightCalculationItem[CurrentPart.RightCalculationItem.Keys.ToArray()[i]].ToString(), out Reslut) ? "Numeric" : "String");
                                for (int n = 0; n < dicRanks[dicRanks.Keys.ToArray()[0]].Count; n++)
                                {
                                    if (dicRanks[dicRanks.Keys.ToArray()[0]][n].Split(',')[0]==(tmp.UserName))
                                    {
                                       
                                        string inf = dicRanks[dicRanks.Keys.ToArray()[0]][n];
                                        string Mininfo = inf.Split(',')[2];
                                        string Maxinfo = inf.Split(',')[3];
                                        xe1TestItem.SetAttribute("SpecMax", Maxinfo);
                                        xe1TestItem.SetAttribute("SpecMin", Mininfo);
                                    }
                                }
                                xe1TestStep.AppendChild(xe1TestItem);
                            }
                            else
                            { }
                        }
                    }


                    #region FailureCode相关数据

                    List<int> vectors = new List<int>();
                    vectors.Add(CurrentPart.VectorValue1);
                    vectors.Add(CurrentPart.VectorValue2);
                    vectors.Add(CurrentPart.VectorValue3);
                    vectors.Add(CurrentPart.VectorValue4);
                    for (int i = 0; i < vectors.Count; i++)
                    {
                        XmlElement xe1TestItem = xmlDoc.CreateElement("Data");
                        xe1TestItem.SetAttribute("Name", $"Vector{i + 1}");
                        xe1TestItem.SetAttribute("Value", vectors[i].ToString());
                        xe1TestItem.SetAttribute("Units", "");
                        xe1TestItem.SetAttribute("DataType", "Numeric");
                        xe1TestStep.AppendChild(xe1TestItem);
                    }
                    //by yxg 20251202 添加记录falureCode和failuredescription,和Version

                    XmlElement xe1FalureCodeItem = xmlDoc.CreateElement("Data");
                    xe1FalureCodeItem.SetAttribute("Name", "FailureCode");
                    xe1FalureCodeItem.SetAttribute("Value", CurrentPart.FailureCode.ToString());
                    xe1FalureCodeItem.SetAttribute("Units", "");
                    xe1FalureCodeItem.SetAttribute("DataType", "String");
                    xe1TestStep.AppendChild(xe1FalureCodeItem);

                    XmlElement xe1FailureDescItem = xmlDoc.CreateElement("Data");
                    xe1FailureDescItem.SetAttribute("Name", "FailureDesc");
                    xe1FailureDescItem.SetAttribute("Value", CurrentPart.FailureCodeDescription.ToString());
                    xe1FailureDescItem.SetAttribute("Units", "");
                    xe1FailureDescItem.SetAttribute("DataType", "String");
                    xe1TestStep.AppendChild(xe1FailureDescItem);

                    XmlElement xe1FailureTableVersionItem = xmlDoc.CreateElement("Data");
                    xe1FailureTableVersionItem.SetAttribute("Name", "FailureSettingTableVersion");
                    xe1FailureTableVersionItem.SetAttribute("Value", CurrentPart.FailureTableVersion.ToString());
                    xe1FailureTableVersionItem.SetAttribute("Units", "");
                    xe1FailureTableVersionItem.SetAttribute("DataType", "String");
                    xe1TestStep.AppendChild(xe1FailureTableVersionItem);

                    #endregion


                    if (Directory.Exists(GlobalTool.SysIni.TDSSavePath) == false) Directory.CreateDirectory(GlobalTool.SysIni.TDSSavePath);

                    xmlDoc.Save(
                        $"{GlobalTool.SysIni.TDSSavePath}\\" +
                     /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                        $",Operation={CurrentPart.Operation}" +
                        $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                        $",Serialnumber={CurrentPart.SN}" +
                        $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml"); // 保存的路径
                                                                                                                                                                                    //CurrentPart.EndTime.ToString("yyyy-MM-dd'T'HH:mm:ss")
                    GlobalTool.LogView.LogInfor("xmlDoc save ok " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
                     /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                        $",Operation={CurrentPart.Operation}" +
                        $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                        $",Serialnumber={CurrentPart.SN}" +
                        $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml", "xmlDoc Save Ok " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
                     /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                        $",Operation={CurrentPart.Operation}" +
                        $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                        $",Serialnumber={CurrentPart.SN}" +
                        $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml", System.Drawing.Color.Black);
                    Action saveBackup = () =>
                    {
                        if (System.String.IsNullOrEmpty(GlobalTool.SysIni.TDSBackUpSavePath) == true) return;
                        if (Directory.Exists(GlobalTool.SysIni.TDSBackUpSavePath) == false) Directory.CreateDirectory(GlobalTool.SysIni.TDSBackUpSavePath);

                        xmlDoc.Save(
                            $"{GlobalTool.SysIni.TDSBackUpSavePath}\\" +
                         /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                            $",Operation={CurrentPart.Operation}" +
                            $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                            $",Serialnumber={CurrentPart.SN}" +
                            $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml"); // 保存的路径
                    };
                    if (requirePrimarySave) saveBackup();
                    else Task.Run(() => { try { saveBackup(); } catch { } });
                }
                catch (Exception exp)
                {
                    if (requirePrimarySave) throw;
                    GlobalTool.LogView.LogInfor("xmlDoc save NG " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
     /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
        $",Operation={CurrentPart.Operation}" +
        $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
        $",Serialnumber={CurrentPart.SN}" +
        $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml" + exp.ToString(), "xmlDoc Save NG " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
     /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
        $",Operation={CurrentPart.Operation}" +
        $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
        $",Serialnumber={CurrentPart.SN}" +
        $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.RightEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml" + exp.ToString(), System.Drawing.Color.Black);
                }
            }

            if (GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence.SkipTestEnable == "OFF"&& Right_Isok)
            {
                SaveXmlLeftCore(relativeCorrelationCfg, requirePrimarySave);
            }
        }
        public static void SaveXmlLeft(RelativeCorrelationCfg relativeCorrelationCfg = null)
        {
            SaveXmlLeftCore(relativeCorrelationCfg, false);
        }

        private static void SaveXmlLeftCore(RelativeCorrelationCfg relativeCorrelationCfg, bool requirePrimarySave)
        {
            try
            {
                //用vector判断是否NG
                bool Left_Isok = CurrentPart.FailureCode_L == string.Empty ? true : false;

                GetTestCals();
                GetRankTest();
                XmlDocument xmlDoc = new XmlDocument();
                XmlDeclaration xmlDeclar;
                xmlDeclar = xmlDoc.CreateXmlDeclaration("1.0", "utf-8", null);
                xmlDoc.AppendChild(xmlDeclar);
                XmlElement xmlMainElement = xmlDoc.CreateElement("", "Results", "");
                xmlDoc.AppendChild(xmlMainElement);
                //添加节点
                XmlNode xmlMainRoot = xmlDoc.SelectSingleNode("Results");
                XmlElement xe1 = xmlDoc.CreateElement("Result");
                xe1.SetAttribute("startDateTime", CurrentPart.LeftStartTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                xe1.SetAttribute("endDateTime", CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));

                xe1.SetAttribute("Result", Left_Isok == false? "Failed" : "Passed");
                xmlMainRoot.AppendChild(xe1);
                XmlNode xmlMain2Root = xmlDoc.SelectSingleNode("Result");
                XmlElement xe1Header = xmlDoc.CreateElement("Header");
                xe1Header.SetAttribute("Serialnumber", (string.IsNullOrEmpty(CurrentPart.SN) == false) ? CurrentPart.SN : "");
                xe1Header.SetAttribute("Operation", (string.IsNullOrEmpty(CurrentPart.Operation_L) == false) ? CurrentPart.Operation_L : "");
                xe1Header.SetAttribute("Teststation", STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo);
                xe1Header.SetAttribute("Operator", (string.IsNullOrEmpty(GlobalTool.OpName) == false) ? GlobalTool.OpName : "TesterDemo");
                xe1Header.SetAttribute("PARTNUMBER", (string.IsNullOrEmpty(CurrentPart.PartNumber) == false) ? CurrentPart.PartNumber : "");
                xe1Header.SetAttribute("EndTime", CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                xe1Header.SetAttribute("Starttime", CurrentPart.LeftStartTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                xe1Header.SetAttribute("Wafer", (string.IsNullOrEmpty(GlobalTool.Wafer) == false) ? CurrentPart.WaferID : "");
                xe1Header.SetAttribute("Site", $"{(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}");
                xe1Header.SetAttribute("Lotnumber", (string.IsNullOrEmpty(CurrentPart.MesLot) == false) ? CurrentPart.MesLot : "");
                xe1Header.SetAttribute("MESLOT", (string.IsNullOrEmpty(CurrentPart.MesLot) == false) ? CurrentPart.MesLot : "");
                xe1Header.SetAttribute("WAFERID", (string.IsNullOrEmpty(CurrentPart.WaferID) == false) ? CurrentPart.WaferID : "");
                xe1Header.SetAttribute("WORKORDERNUMBER", GlobalTool.TypeString);
                xe1Header.SetAttribute("BARID", "");
                xe1Header.SetAttribute("FAILUREMODE", CurrentPart.FAILUREMODE_L);

                xe1.AppendChild(xe1Header);
                XmlElement xe1HeaderMisc = xmlDoc.CreateElement("HeaderMisc");
                XmlElement xe1TestStep = xmlDoc.CreateElement("TestStep");
                XmlElement xe1TestEqiupment = xmlDoc.CreateElement("TestEqiupment");
                XmlElement xe1ErrorData = xmlDoc.CreateElement("ErrorData");
                XmlElement xe1FailtureData = xmlDoc.CreateElement("FailtureData");
                XmlElement xe1Configuration = xmlDoc.CreateElement("Configuration");
                xe1.AppendChild(xe1HeaderMisc);

                XmlElement itemElement = xmlDoc.CreateElement("Item");//YXG 20250802 增加属性记录产品是在左工位测试还是右工位测试
                itemElement.SetAttribute("Description", "TestNest");
                itemElement.InnerText = "Left";
                xe1HeaderMisc.AppendChild(itemElement);

                xe1.AppendChild(xe1TestStep);
                xe1.AppendChild(xe1TestEqiupment);
                xe1.AppendChild(xe1ErrorData);
                xe1.AppendChild(xe1FailtureData);
                xe1.AppendChild(xe1Configuration);
                xe1TestStep.SetAttribute("endDateTime", CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                xe1TestStep.SetAttribute("startDateTime", CurrentPart.LeftStartTime.ToString("yyyy-MM-dd'T'HH:mm:ss"));
                xe1TestStep.SetAttribute("MicInfo", "");
                xe1TestStep.SetAttribute("SampleRate", "");
                xe1TestStep.SetAttribute("TestType", "");
                if (GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA == 0)//Brain 20250415
                    xe1TestStep.SetAttribute("Temperature", GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA.ToString());
                else
                    xe1TestStep.SetAttribute("Temperature", GlobalTool.CurrentTestPlanParameter.Nominal_TecTemperature_LeftA.ToString());
                xe1TestStep.SetAttribute("total_time", "");
                xe1TestStep.SetAttribute("Status", "Done");
                xe1TestStep.SetAttribute("Name", (string.IsNullOrEmpty(CurrentPart.Operation_L) == false) ? CurrentPart.Operation_L : "");


                #region ReverseVoltage
                List<string> _LeftReverseRealCurrent = new List<string>();
                _LeftReverseRealCurrent=CurrentPart.LeftReverseRealCurrent;
                XmlElement reverse_Current = xmlDoc.CreateElement("Data");
                reverse_Current.SetAttribute("Name", "ReverseVolt_Current");
                reverse_Current.SetAttribute("Value", string.Join(",", _LeftReverseRealCurrent));
                reverse_Current.SetAttribute("Units", "A");
                reverse_Current.SetAttribute("DataType", "Array");

                List<string> _LeftReverseRealVolt = new List<string>();
                _LeftReverseRealVolt = CurrentPart.LeftReverseRealVolt;
                XmlElement reverse_Volt = xmlDoc.CreateElement("Data");
                reverse_Volt.SetAttribute("Name", "ReverseVolt_Volt");
                reverse_Volt.SetAttribute("Value", string.Join(",", _LeftReverseRealVolt));
                reverse_Volt.SetAttribute("Units", "V");
                reverse_Volt.SetAttribute("DataType", "Array");

                xe1TestStep.AppendChild(reverse_Current);
                xe1TestStep.AppendChild(reverse_Volt);
                #endregion


                #region LIV DATA
                List<double> _LeftLIVCurrentData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVCurrentData.Count; i++)
                {
                    _LeftLIVCurrentData.Add(Math.Round(CurrentPart.LeftLIVCurrentData[i], 6));
                }
                XmlElement xe1LD_Current = xmlDoc.CreateElement("Data");
                xe1LD_Current.SetAttribute("Name", "LD_Current");
                xe1LD_Current.SetAttribute("Value", string.Join(",", _LeftLIVCurrentData));
                xe1LD_Current.SetAttribute("Units", "mA");
                xe1LD_Current.SetAttribute("DataType", "Array");


                List<double> _LeftLIVVoltData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVVoltData.Count; i++)
                {
                    _LeftLIVVoltData.Add(Math.Round(CurrentPart.LeftLIVVoltData[i], 6));
                }

                XmlElement xe1LD_Volt = xmlDoc.CreateElement("Data");
                xe1LD_Volt.SetAttribute("Name", "LD_Voltage");
                xe1LD_Volt.SetAttribute("Value", string.Join(",", _LeftLIVVoltData));
                xe1LD_Volt.SetAttribute("Units", "V");
                xe1LD_Volt.SetAttribute("DataType", "Array");

                List<double> _LeftLIVPDData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVPDData.Count; i++)
                {
                    _LeftLIVPDData.Add(Math.Round(CurrentPart.LeftLIVPDData[i], 6));
                }
                XmlElement xe1PD = xmlDoc.CreateElement("Data");
                xe1PD.SetAttribute("Name", "PD");
                xe1PD.SetAttribute("Value", string.Join(",", _LeftLIVPDData));
                xe1PD.SetAttribute("Units", "mW");
                xe1PD.SetAttribute("DataType", "Array");


                XmlElement xe1MPD_Current = xmlDoc.CreateElement("Data");
                xe1MPD_Current.SetAttribute("Name", "MPD_Current");
                List<double> _LeftLIVRearPDData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVRearPDData.Count; i++)
                {
                    _LeftLIVRearPDData.Add(Math.Round(CurrentPart.LeftLIVRearPDData[i], 6));
                }
                xe1MPD_Current.SetAttribute("Value", string.Join(",", _LeftLIVRearPDData));
                xe1MPD_Current.SetAttribute("Units", "mA");
                xe1MPD_Current.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(xe1LD_Current);
                xe1TestStep.AppendChild(xe1LD_Volt);
                xe1TestStep.AppendChild(xe1PD);
                xe1TestStep.AppendChild(xe1MPD_Current);

                List<double> _LeftLIVCurrentData_5Times = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVCurrentData_5Times.Count; i++)
                {
                    _LeftLIVCurrentData_5Times.Add(Math.Round(CurrentPart.LeftLIVCurrentData_5Times[i], 6));
                }
                XmlElement xe1LD_Current_5Times = xmlDoc.CreateElement("Data");
                xe1LD_Current_5Times.SetAttribute("Name", "LD_Current_Origin");
                xe1LD_Current_5Times.SetAttribute("Value", string.Join(",", _LeftLIVCurrentData_5Times));
                xe1LD_Current_5Times.SetAttribute("Units", "mA");
                xe1LD_Current_5Times.SetAttribute("DataType", "Array");

                List<double> _LeftLIVVoltData_5Times = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVVoltData_5Times.Count; i++)
                {
                    _LeftLIVVoltData_5Times.Add(Math.Round(CurrentPart.LeftLIVVoltData_5Times[i], 6));
                }
                XmlElement xe1LD_Volt_5Times = xmlDoc.CreateElement("Data");
                xe1LD_Volt_5Times.SetAttribute("Name", "LD_Voltage_Origin");
                xe1LD_Volt_5Times.SetAttribute("Value", string.Join(",", _LeftLIVVoltData_5Times));
                xe1LD_Volt_5Times.SetAttribute("Units", "V");
                xe1LD_Volt_5Times.SetAttribute("DataType", "Array");

                List<double> _LeftLIVPDData_5Times = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVPDData_5Times.Count; i++)
                {
                    _LeftLIVPDData_5Times.Add(Math.Round(CurrentPart.LeftLIVPDData_5Times[i], 6));
                }
                XmlElement xe1PD_5Times = xmlDoc.CreateElement("Data");
                xe1PD_5Times.SetAttribute("Name", "PD_Origin");
                xe1PD_5Times.SetAttribute("Value", string.Join(",", _LeftLIVPDData_5Times));
                xe1PD_5Times.SetAttribute("Units", "mW");
                xe1PD_5Times.SetAttribute("DataType", "Array");

                List<double> _LeftLIVRearPDData_5Times = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVRearPDData_5Times.Count; i++)
                {
                    _LeftLIVRearPDData_5Times.Add(Math.Round(CurrentPart.LeftLIVRearPDData_5Times[i], 6));
                }
                XmlElement xe1MPD_Current_5Times = xmlDoc.CreateElement("Data");
                xe1MPD_Current_5Times.SetAttribute("Name", "MPD_Current_Origin");
                xe1MPD_Current_5Times.SetAttribute("Value", string.Join(",", _LeftLIVRearPDData_5Times));
                xe1MPD_Current_5Times.SetAttribute("Units", "mA");
                xe1MPD_Current_5Times.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(xe1LD_Current_5Times);
                xe1TestStep.AppendChild(xe1LD_Volt_5Times);
                xe1TestStep.AppendChild(xe1PD_5Times);
                xe1TestStep.AppendChild(xe1MPD_Current_5Times);
                #endregion

                #region LIV Volt Sweep
                List<double> _LeftLIVCurrentData_VfSweep = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVCurrentData_VfSweep.Count; i++)
                {
                    _LeftLIVCurrentData_VfSweep.Add(Math.Round(CurrentPart.LeftLIVCurrentData_VfSweep[i], 6));
                }
                XmlElement xe1LD_Current_VfSweep = xmlDoc.CreateElement("Data");
                xe1LD_Current_VfSweep.SetAttribute("Name", "LD_Current_VfSweep");
                xe1LD_Current_VfSweep.SetAttribute("Value", string.Join(",", _LeftLIVCurrentData_VfSweep));
                xe1LD_Current_VfSweep.SetAttribute("Units", "mA");
                xe1LD_Current_VfSweep.SetAttribute("DataType", "Array");

                List<double> _LeftLIVVoltData_VfSweep = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVVoltData_VfSweep.Count; i++)
                {
                    _LeftLIVVoltData_VfSweep.Add(Math.Round(CurrentPart.LeftLIVVoltData_VfSweep[i], 6));
                }

                XmlElement xe1LD_Volt_VfSweep = xmlDoc.CreateElement("Data");
                xe1LD_Volt_VfSweep.SetAttribute("Name", "LD_Voltage_VfSweep");
                xe1LD_Volt_VfSweep.SetAttribute("Value", string.Join(",", _LeftLIVVoltData_VfSweep));
                xe1LD_Volt_VfSweep.SetAttribute("Units", "mV");
                xe1LD_Volt_VfSweep.SetAttribute("DataType", "Array");

                List<double> _LeftLIVPDData_VfSweep = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVPDData_VfSweep.Count; i++)
                {
                    _LeftLIVPDData_VfSweep.Add(Math.Round(CurrentPart.LeftLIVPDData_VfSweep[i], 6));
                }
                XmlElement xe1PD_VfSweep = xmlDoc.CreateElement("Data");
                xe1PD_VfSweep.SetAttribute("Name", "PD_VfSweep");
                xe1PD_VfSweep.SetAttribute("Value", string.Join(",", _LeftLIVPDData_VfSweep));
                xe1PD_VfSweep.SetAttribute("Units", "mW");
                xe1PD_VfSweep.SetAttribute("DataType", "Array");

                XmlElement xe1MPD_Current_VfSweep = xmlDoc.CreateElement("Data");
                xe1MPD_Current_VfSweep.SetAttribute("Name", "MPD_Current_VfSweep");
                List<double> _LeftLIVRearPDData_VfSweep = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVRearPDData_VfSweep.Count; i++)
                {
                    _LeftLIVRearPDData_VfSweep.Add(Math.Round(CurrentPart.LeftLIVRearPDData_VfSweep[i], 6));
                }
                xe1MPD_Current_VfSweep.SetAttribute("Value", string.Join(",", _LeftLIVRearPDData_VfSweep));
                xe1MPD_Current_VfSweep.SetAttribute("Units", "mA");
                xe1MPD_Current_VfSweep.SetAttribute("DataType", "Array");

                xe1TestStep.AppendChild(xe1LD_Current_VfSweep);
                xe1TestStep.AppendChild(xe1LD_Volt_VfSweep);
                xe1TestStep.AppendChild(xe1PD_VfSweep);
                xe1TestStep.AppendChild(xe1MPD_Current_VfSweep);
                #endregion

                #region LIV Raw Data Fine
                List<double> _LeftLIVCurrentDataFine = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVCurrentDataFine.Count; i++)
                {
                    _LeftLIVCurrentDataFine.Add(Math.Round(CurrentPart.LeftLIVCurrentDataFine[i], 6));
                }
                XmlElement xe1LD_CurrentFine = xmlDoc.CreateElement("Data");
                xe1LD_CurrentFine.SetAttribute("Name", "LD_Current_Fine");
                xe1LD_CurrentFine.SetAttribute("Value", string.Join(",", _LeftLIVCurrentDataFine));
                xe1LD_CurrentFine.SetAttribute("Units", "mA");
                xe1LD_CurrentFine.SetAttribute("DataType", "Array");

                List<double> _LeftLIVVoltDataFine = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVVoltDataFine.Count; i++)
                {
                    _LeftLIVVoltDataFine.Add(Math.Round(CurrentPart.LeftLIVVoltDataFine[i], 6));
                }
                XmlElement xe1LD_VoltFine = xmlDoc.CreateElement("Data");
                xe1LD_VoltFine.SetAttribute("Name", "LD_Voltage_Fine");
                xe1LD_VoltFine.SetAttribute("Value", string.Join(",", _LeftLIVVoltDataFine));
                xe1LD_VoltFine.SetAttribute("Units", "V");
                xe1LD_VoltFine.SetAttribute("DataType", "Array");

                List<double> _LeftLIVPDFineData  = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVPDDataFine.Count; i++)
                {
                    _LeftLIVPDFineData.Add(Math.Round(CurrentPart.LeftLIVPDDataFine[i], 6));
                }
                XmlElement xe1PDFine = xmlDoc.CreateElement("Data");
                xe1PDFine.SetAttribute("Name", "PD_Fine");
                xe1PDFine.SetAttribute("Value", string.Join(",", _LeftLIVPDFineData));
                xe1PDFine.SetAttribute("Units", "mW");
                xe1PDFine.SetAttribute("DataType", "Array");

                List<double> _LeftLIVRearPDFineData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftLIVRearPDDataFine.Count; i++)
                {
                    _LeftLIVRearPDFineData.Add(Math.Round(CurrentPart.LeftLIVRearPDDataFine[i], 6));
                }
                XmlElement xe1MPD_CurrentFine = xmlDoc.CreateElement("Data");
                xe1MPD_CurrentFine.SetAttribute("Name", "MPD_Current_Fine");
                xe1MPD_CurrentFine.SetAttribute("Value", string.Join(",", _LeftLIVRearPDFineData));
                xe1MPD_CurrentFine.SetAttribute("Units", "mA");
                xe1MPD_CurrentFine.SetAttribute("DataType", "Array");

                xe1TestStep.AppendChild(xe1LD_CurrentFine);
                xe1TestStep.AppendChild(xe1LD_VoltFine);
                xe1TestStep.AppendChild(xe1PDFine);
                xe1TestStep.AppendChild(xe1MPD_CurrentFine);
                #endregion

                #region OSA Data
                for (int i = 0; i < CurrentPart.LeftFixtumPowerData.Count; i++)
                {
                    if (CurrentPart.LeftFixtumPowerData[i].Count > 0)
                    {
                        XmlElement xe1SpectrumPower = xmlDoc.CreateElement("Data");
                        xe1SpectrumPower.SetAttribute("Name", "SpectrumPower" + (i + 1));
                        List<double> _LeftFixtumPowerData = new List<double>();
                        for (int n = 0; n < CurrentPart.LeftFixtumPowerData[i].Count; n++)
                        {
                            _LeftFixtumPowerData.Add(Math.Round(CurrentPart.LeftFixtumPowerData[i][n], 6));
                        }
                        xe1SpectrumPower.SetAttribute("Value", string.Join(",", _LeftFixtumPowerData));
                        xe1SpectrumPower.SetAttribute("Units", "db");
                        xe1SpectrumPower.SetAttribute("DataType", "Array");

                        XmlElement xe1Spectrum = xmlDoc.CreateElement("Data");
                        xe1Spectrum.SetAttribute("Name", "Spectrum" + (i + 1));

                        List<double> _LeftFixtumWLData = new List<double>();
                        for (int n = 0; n < CurrentPart.LeftFixtumWLData[i].Count; n++)
                        {
                            _LeftFixtumWLData.Add(Math.Round(CurrentPart.LeftFixtumWLData[i][n], 6));
                        }
                        xe1Spectrum.SetAttribute("Value", string.Join(",", _LeftFixtumWLData));
                        xe1Spectrum.SetAttribute("Units", "nm");
                        xe1Spectrum.SetAttribute("DataType", "Array");

                        xe1TestStep.AppendChild(xe1SpectrumPower);
                        xe1TestStep.AppendChild(xe1Spectrum);
                    }
                }

                #endregion

                #region FFP
                XmlElement xe1FFVPower = xmlDoc.CreateElement("Data");
                xe1FFVPower.SetAttribute("Name", "FFVPower");
                List<double> _LeftffvPowerData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftffvPowerData.Count; i++)
                {
                    _LeftffvPowerData.Add(Math.Round(CurrentPart.LeftffvPowerData[i], 6));


                }
                xe1FFVPower.SetAttribute("Value", string.Join(",", _LeftffvPowerData));
                xe1FFVPower.SetAttribute("Units", "mw");
                xe1FFVPower.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(xe1FFVPower);


                List<double> _LeftffvPosData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftffvPosData.Count; i++)
                {
                    _LeftffvPosData.Add(Math.Round(CurrentPart.LeftffvPosData[i], 6));


                }
                XmlElement xe1FFVPos = xmlDoc.CreateElement("Data");
                xe1FFVPos.SetAttribute("Name", "FFVPos");
                xe1FFVPos.SetAttribute("Value", string.Join(",", _LeftffvPosData));
                xe1FFVPos.SetAttribute("Units", "degree");
                xe1FFVPos.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(xe1FFVPos);

                List<double> _LeftffhPowerData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftffhPowerData.Count; i++)
                {
                    _LeftffhPowerData.Add(Math.Round(CurrentPart.LeftffhPowerData[i], 6));


                }

                XmlElement xe1FFhPower = xmlDoc.CreateElement("Data");
                xe1FFhPower.SetAttribute("Name", "FFHPower");
                xe1FFhPower.SetAttribute("Value", string.Join(",", _LeftffhPowerData));
                xe1FFhPower.SetAttribute("Units", "mw");
                xe1FFhPower.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(xe1FFhPower);


                List<double> _LeftffhPosData = new List<double>();
                for (int i = 0; i < CurrentPart.LeftffhPosData.Count; i++)
                {
                    _LeftffhPosData.Add(Math.Round(CurrentPart.LeftffhPosData[i], 6));


                }
                XmlElement xe1FFhPos = xmlDoc.CreateElement("Data");
                xe1FFhPos.SetAttribute("Name", "FFHPos");
                xe1FFhPos.SetAttribute("Value", string.Join(",", CurrentPart.LeftffhPosData));
                xe1FFhPos.SetAttribute("Units", "degree");
                xe1FFhPos.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(xe1FFhPos);

                #endregion

                #region MPD VI Sweep
                List<string> _VF_MPD_Current = new List<string>();
                for (int i = 0; i < CurrentPart.LeftVF_MPD_Current.Count; i++)
                {
                    _VF_MPD_Current.Add(Math.Round(CurrentPart.LeftVF_MPD_Current[i], 6).ToString());
                }
                XmlElement vf_MPD_Current = xmlDoc.CreateElement("Data");
                vf_MPD_Current.SetAttribute("Name", "VF_MPD_Current");
                vf_MPD_Current.SetAttribute("Value", string.Join(",", _VF_MPD_Current));
                vf_MPD_Current.SetAttribute("Units", "A");
                vf_MPD_Current.SetAttribute("DataType", "Array");

                List<string> _VF_MPD_Volt = new List<string>();
                for (int i = 0; i < CurrentPart.LeftVF_MPD_Volt.Count; i++)
                {
                    _VF_MPD_Volt.Add(Math.Round(CurrentPart.LeftVF_MPD_Volt[i], 6).ToString());
                }
                XmlElement vf_MPD_Volt = xmlDoc.CreateElement("Data");
                vf_MPD_Volt.SetAttribute("Name", "VF_MPD_Volt");
                vf_MPD_Volt.SetAttribute("Value", string.Join(",", _VF_MPD_Volt));
                vf_MPD_Volt.SetAttribute("Units", "V");
                vf_MPD_Volt.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(vf_MPD_Current);
                xe1TestStep.AppendChild(vf_MPD_Volt);

                List<string> _VR_MPD_Current = new List<string>();
                for (int i = 0; i < CurrentPart.LeftVR_MPD_Current.Count; i++)
                {
                    _VR_MPD_Current.Add(Math.Round(CurrentPart.LeftVR_MPD_Current[i], 6).ToString());
                }
                XmlElement vr_MPD_Current = xmlDoc.CreateElement("Data");
                vr_MPD_Current.SetAttribute("Name", "VR_MPD_Current");
                vr_MPD_Current.SetAttribute("Value", string.Join(",", _VR_MPD_Current));
                vr_MPD_Current.SetAttribute("Units", "A");
                vr_MPD_Current.SetAttribute("DataType", "Array");

                List<string> _VR_MPD_Volt = new List<string>();
                for (int i = 0; i < CurrentPart.LeftVR_MPD_Volt.Count; i++)
                {
                    _VR_MPD_Volt.Add(Math.Round(CurrentPart.LeftVR_MPD_Volt[i], 6).ToString());
                }
                XmlElement vr_MPD_Volt = xmlDoc.CreateElement("Data");
                vr_MPD_Volt.SetAttribute("Name", "VR_MPD_Volt");
                vr_MPD_Volt.SetAttribute("Value", string.Join(",", _VR_MPD_Volt));
                vr_MPD_Volt.SetAttribute("Units", "V");
                vr_MPD_Volt.SetAttribute("DataType", "Array");
                xe1TestStep.AppendChild(vr_MPD_Current);
                xe1TestStep.AppendChild(vr_MPD_Volt);
                #endregion


                XmlElement LoadFixtureSN = xmlDoc.CreateElement("Data");
                LoadFixtureSN.SetAttribute("Name", "LoadFixtureSN");
                LoadFixtureSN.SetAttribute("Value", CurrentPart.FixtureBarcode == null ? "" : CurrentPart.FixtureBarcode.ToString().Replace("\n", "").Replace("\r", "").Replace("\r\n", ""));
                LoadFixtureSN.SetAttribute("Units", "");
                LoadFixtureSN.SetAttribute("DataType", "String");


                XmlElement LoadSlot = xmlDoc.CreateElement("Data");
                LoadSlot.SetAttribute("Name", "LoadSlot");
                LoadSlot.SetAttribute("Value", CurrentPart.SlotNo.ToString());
                LoadSlot.SetAttribute("Units", "");
                LoadSlot.SetAttribute("DataType", "String");



                XmlElement UnloadFixtureSN = xmlDoc.CreateElement("Data");
                UnloadFixtureSN.SetAttribute("Name", "UnloadFixtureSN");
                if (CurrentPart.UnLoadFixtureBarcode != null)
                    UnloadFixtureSN.SetAttribute("Value", CurrentPart.UnLoadFixtureBarcode.ToString().Replace("\n", "").Replace("\r", "").Replace("\r\n", ""));
                UnloadFixtureSN.SetAttribute("Units", "");
                UnloadFixtureSN.SetAttribute("DataType", "String");


                XmlElement UnloadSlot = xmlDoc.CreateElement("Data");
                UnloadSlot.SetAttribute("Name", "UnloadSlot");
                UnloadSlot.SetAttribute("Value", CurrentPart.UnLoadSlotNo.ToString());
                UnloadSlot.SetAttribute("Units", "");
                UnloadSlot.SetAttribute("DataType", "String");


                XmlElement RealTimeTemperature = xmlDoc.CreateElement("Data");
                RealTimeTemperature.SetAttribute("Name", "RealTimeTemperature");
                RealTimeTemperature.SetAttribute("Value", CurrentPart.Tc2.ToString());
                RealTimeTemperature.SetAttribute("Units", "");
                RealTimeTemperature.SetAttribute("DataType", "Numeric");



                XmlElement PinForce = xmlDoc.CreateElement("Data");
                PinForce.SetAttribute("Name", "PinForce");
                PinForce.SetAttribute("Value", CurrentPart.PinPress2.ToString());
                PinForce.SetAttribute("Units", "");
                PinForce.SetAttribute("DataType", "Numeric");


                //Brain 20250321
                XmlElement PROGREV = xmlDoc.CreateElement("Data");
                PROGREV.SetAttribute("Name", "PROGREV");
                PROGREV.SetAttribute("Value", CurrentPart.ProgRev.ToString());
                PROGREV.SetAttribute("Units", "");
                PROGREV.SetAttribute("DataType", "String");

                //Brain 20250321
                XmlElement PROGDATE = xmlDoc.CreateElement("Data");
                PROGDATE.SetAttribute("Name", "PROGDATE");
                PROGDATE.SetAttribute("Value", CurrentPart.ProgDate.ToString());
                PROGDATE.SetAttribute("Units", "");
                PROGDATE.SetAttribute("DataType", "String");

                //Brain 20250321
                XmlElement TESTRECIPENAME = xmlDoc.CreateElement("Data");
                TESTRECIPENAME.SetAttribute("Name", "TESTRECIPENAME");
                TESTRECIPENAME.SetAttribute("Value", CurrentPart.TestRecipeName.ToString());
                TESTRECIPENAME.SetAttribute("Units", "");
                TESTRECIPENAME.SetAttribute("DataType", "String");


                //Brain 20250321
                XmlElement TESTRECIPEREV = xmlDoc.CreateElement("Data");
                TESTRECIPEREV.SetAttribute("Name", "TESTRECIPEREV");
                TESTRECIPEREV.SetAttribute("Value", CurrentPart.TestRecipeRev.ToString());
                TESTRECIPEREV.SetAttribute("Units", "");
                TESTRECIPEREV.SetAttribute("DataType", "String");

                //Brain 20250321
                XmlElement SPECNAME = xmlDoc.CreateElement("Data");
                SPECNAME.SetAttribute("Name", "SPECNAME");
                SPECNAME.SetAttribute("Value", CurrentPart.SpecDocNo.ToString());
                SPECNAME.SetAttribute("Units", "");
                SPECNAME.SetAttribute("DataType", "String");


                //Brain 20250321
                XmlElement SPECREV = xmlDoc.CreateElement("Data");
                SPECREV.SetAttribute("Name", "SPECREV");
                SPECREV.SetAttribute("Value", CurrentPart.SpecRev.ToString());
                SPECREV.SetAttribute("Units", "");
                SPECREV.SetAttribute("DataType", "String");


                //Brain 20250321
                XmlElement FRONTPD_GAIN_RIGHTSTAGE = xmlDoc.CreateElement("Data");
                FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("Name", "FRONTPD_GAIN_RIGHTSTAGE");
                FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("Value", GetPdCoffValue(1, 1, GlobalTool.CurrentTestPlanParameter.RightStationAWL).ToString());
                FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("Units", "mW/mA");
                FRONTPD_GAIN_RIGHTSTAGE.SetAttribute("DataType", "Numeric");

                //Brain 20250321
                XmlElement FRONTPD_GAIN_LEFTSTAGE = xmlDoc.CreateElement("Data");
                FRONTPD_GAIN_LEFTSTAGE.SetAttribute("Name", "FRONTPD_GAIN_LEFTSTAGE");
                FRONTPD_GAIN_LEFTSTAGE.SetAttribute("Value", GetPdCoffValue(3, 1, GlobalTool.CurrentTestPlanParameter.LeftStationAWL).ToString());
                FRONTPD_GAIN_LEFTSTAGE.SetAttribute("Units", "mW/mA");
                FRONTPD_GAIN_LEFTSTAGE.SetAttribute("DataType", "Numeric");



                //Brain 20250321
                XmlElement CORRELATION_COEFFT_POWER_RIGHTSTAGE = xmlDoc.CreateElement("Data");
                CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Name", "CORRELATION_COEFFT_POWER_RIGHTSTAGE");
                try
                {
                    CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Value", GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(e => e.Station == DATAStationAB.RightStageA).FrontPDSeed.ToString());
                }
                catch
                {
                    CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Value", "0");
                }
                CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("Units", "mW/mA");
                CORRELATION_COEFFT_POWER_RIGHTSTAGE.SetAttribute("DataType", "Numeric");


                //Brain 20250321
                XmlElement CORRELATION_COEFFT_POWER_LFETSTAGE = xmlDoc.CreateElement("Data");
                CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Name", "CORRELATION_COEFFT_POWER_LFETSTAGE");
                try
                {
                    CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Value", GlobalTool.CurrentTestPlanParameter.RelativeCorrelation.PdSetting.Find(e => e.Station == DATAStationAB.LeftStageA).FrontPDSeed.ToString());
                }
                catch
                {
                    CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Value", "0");
                }
                CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("Units", "mW/mA");
                CORRELATION_COEFFT_POWER_LFETSTAGE.SetAttribute("DataType", "Numeric");



                try
                {
                    //Brain 20250408--明天不更新
                    XmlElement xmlElementCompensatedTemperature = xmlDoc.CreateElement("Data");
                    xmlElementCompensatedTemperature.SetAttribute("Name", "CompensatedTemperature_RightStage");
                    xmlElementCompensatedTemperature.SetAttribute("Value", $"{GlobalTool.CurrentTestPlanParameter.TecTemperature_RightA}");
                    xmlElementCompensatedTemperature.SetAttribute("Units", "C");
                    xmlElementCompensatedTemperature.SetAttribute("DataType", "Numeric");



                    XmlElement xmlElementCompensatedTemperature_Left = xmlDoc.CreateElement("Data");
                    xmlElementCompensatedTemperature_Left.SetAttribute("Name", "CompensatedTemperature_LeftStage");
                    xmlElementCompensatedTemperature_Left.SetAttribute("Value", $"{GlobalTool.CurrentTestPlanParameter.TecTemperature_LeftA}");
                    xmlElementCompensatedTemperature_Left.SetAttribute("Units", "C");
                    xmlElementCompensatedTemperature_Left.SetAttribute("DataType", "Numeric");

                    xe1TestStep.AppendChild(xmlElementCompensatedTemperature);
                    xe1TestStep.AppendChild(xmlElementCompensatedTemperature_Left);
                }
                catch
                { }

                xe1TestStep.AppendChild(LoadFixtureSN);
                xe1TestStep.AppendChild(LoadSlot);
                xe1TestStep.AppendChild(UnloadFixtureSN);
                xe1TestStep.AppendChild(UnloadSlot);
                xe1TestStep.AppendChild(RealTimeTemperature);
                xe1TestStep.AppendChild(PinForce);


                xe1TestStep.AppendChild(PROGREV);
                xe1TestStep.AppendChild(PROGDATE);
                xe1TestStep.AppendChild(TESTRECIPENAME);
                xe1TestStep.AppendChild(TESTRECIPEREV);

                xe1TestStep.AppendChild(SPECNAME);
                xe1TestStep.AppendChild(SPECREV);

                xe1TestStep.AppendChild(FRONTPD_GAIN_RIGHTSTAGE);
                xe1TestStep.AppendChild(FRONTPD_GAIN_LEFTSTAGE);
                xe1TestStep.AppendChild(CORRELATION_COEFFT_POWER_RIGHTSTAGE);
                xe1TestStep.AppendChild(CORRELATION_COEFFT_POWER_LFETSTAGE);


                try
                {
                    //Brain 20250408 明天不更新
                    if (relativeCorrelationCfg != null)
                    {
                        for (int i = 0; i < relativeCorrelationCfg.TotalItemCorrelation.Count; i++)
                        {
                            var tmp = relativeCorrelationCfg.TotalItemCorrelation[i];
                            var tmp1 = testCals.Find(e => e.UserName == tmp.TestItemName);
                            if (tmp1 == null) continue;
                            //Brain 20250407
                            XmlElement xmlElementKRight = xmlDoc.CreateElement("Data");
                            xmlElementKRight.SetAttribute("Name", $"{tmp.TestItemName}_corr_K_Right");
                            xmlElementKRight.SetAttribute("Value", $"{tmp.ACorrelationK}");
                            xmlElementKRight.SetAttribute("Units", tmp1.Unit);
                            xmlElementKRight.SetAttribute("DataType", "Numeric");

                            XmlElement xmlElementBRight = xmlDoc.CreateElement("Data");
                            xmlElementBRight.SetAttribute("Name", $"{tmp.TestItemName}_corr_B_Right");
                            xmlElementBRight.SetAttribute("Value", $"{tmp.ACorrelationB}");
                            xmlElementBRight.SetAttribute("Units", tmp1.Unit);
                            xmlElementBRight.SetAttribute("DataType", "Numeric");



                            XmlElement xmlElementKLeft = xmlDoc.CreateElement("Data");
                            xmlElementKLeft.SetAttribute("Name", $"{tmp.TestItemName}_corr_K_Left");
                            xmlElementKLeft.SetAttribute("Value", $"{tmp.BCorrelationK}");
                            xmlElementKLeft.SetAttribute("Units", tmp1.Unit);
                            xmlElementKLeft.SetAttribute("DataType", "Numeric");

                            XmlElement xmlElementBLeft = xmlDoc.CreateElement("Data");
                            xmlElementBLeft.SetAttribute("Name", $"{tmp.TestItemName}_corr_B_Left");
                            xmlElementBLeft.SetAttribute("Value", $"{tmp.BCorrelationB}");
                            xmlElementBLeft.SetAttribute("Units", tmp1.Unit);
                            xmlElementBLeft.SetAttribute("DataType", "Numeric");




                            xe1TestStep.AppendChild(xmlElementKRight);
                            xe1TestStep.AppendChild(xmlElementBRight);
                            xe1TestStep.AppendChild(xmlElementKLeft);
                            xe1TestStep.AppendChild(xmlElementBLeft);
                        }
                    }
                }
                catch
                { }

                if (CurrentPart.LeftCalculationItem != null)
                {
                    for (int i = 0; i < CurrentPart.LeftCalculationItem.Keys.ToArray().Length; i++)
                    {
                        var tmp = testCals.Find(e => e.StelightName == CurrentPart.LeftCalculationItem.Keys.ToArray()[i]);
                        if (tmp != null)
                        {
                            double Reslut = 0;
                            XmlElement xe1TestItem = xmlDoc.CreateElement("Data");
                            string UserName = tmp.UserName;
                            if (UserName.EndsWith("_L"))
                            {
                                UserName = UserName.Substring(0, UserName.Length - 2);
                            }
                            xe1TestItem.SetAttribute("Name", UserName);//Brain 20250605
                            xe1TestItem.SetAttribute("Value", CurrentPart.LeftCalculationItem[CurrentPart.LeftCalculationItem.Keys.ToArray()[i]].ToString());
                            xe1TestItem.SetAttribute("Units", tmp.Unit);
                            xe1TestItem.SetAttribute("DataType",
                                double.TryParse(CurrentPart.LeftCalculationItem[CurrentPart.LeftCalculationItem.Keys.ToArray()[i]].ToString(), out Reslut) ? "Numeric" : "String");
                            for (int n = 0; n < dicRanks[dicRanks.Keys.ToArray()[0]].Count; n++)
                            {
                                if (dicRanks[dicRanks.Keys.ToArray()[0]][n].Split(',')[0]==(tmp.UserName))
                                {
                                    string inf = dicRanks[dicRanks.Keys.ToArray()[0]][n];
                                    string Mininfo = inf.Split(',')[2];
                                    string Maxinfo = inf.Split(',')[3];
                                    xe1TestItem.SetAttribute("SpecMax", Maxinfo);
                                    xe1TestItem.SetAttribute("SpecMin", Mininfo);
                                }
                            }
                            xe1TestStep.AppendChild(xe1TestItem);
                        }
                        else
                        { }
                    }
                }


                #region FailureCodeTable
                List<int> vectors = new List<int>();
                vectors.Add(CurrentPart.VectorValue1_L);
                vectors.Add(CurrentPart.VectorValue2_L);
                vectors.Add(CurrentPart.VectorValue3_L);
                vectors.Add(CurrentPart.VectorValue4_L);
                for (int i = 0; i < vectors.Count; i++)
                {
                    XmlElement xe1TestItem = xmlDoc.CreateElement("Data");
                    xe1TestItem.SetAttribute("Name", $"Vector{i + 1}");
                    xe1TestItem.SetAttribute("Value", vectors[i].ToString());
                    xe1TestItem.SetAttribute("Units", "");
                    xe1TestItem.SetAttribute("DataType", "Numeric");
                    xe1TestStep.AppendChild(xe1TestItem);
                }

                XmlElement xe1FalureCodeItem = xmlDoc.CreateElement("Data");
                xe1FalureCodeItem.SetAttribute("Name", "FailureCode");
                xe1FalureCodeItem.SetAttribute("Value", CurrentPart.FailureCode_L.ToString());
                xe1FalureCodeItem.SetAttribute("Units", "");
                xe1FalureCodeItem.SetAttribute("DataType", "String");
                xe1TestStep.AppendChild(xe1FalureCodeItem);

                XmlElement xe1FailureDescItem = xmlDoc.CreateElement("Data");
                xe1FailureDescItem.SetAttribute("Name", "FailureDesc");
                xe1FailureDescItem.SetAttribute("Value", CurrentPart.FailureCodeDescription_L.ToString());
                xe1FailureDescItem.SetAttribute("Units", "");
                xe1FailureDescItem.SetAttribute("DataType", "String");
                xe1TestStep.AppendChild(xe1FailureDescItem);

                XmlElement xe1FailureTableVersionItem = xmlDoc.CreateElement("Data");
                xe1FailureTableVersionItem.SetAttribute("Name", "FailureSettingTableVersion");
                xe1FailureTableVersionItem.SetAttribute("Value", CurrentPart.FailureTableVersion_L.ToString());
                xe1FailureTableVersionItem.SetAttribute("Units", "");
                xe1FailureTableVersionItem.SetAttribute("DataType", "String");
                xe1TestStep.AppendChild(xe1FailureTableVersionItem);
                #endregion


                if (Directory.Exists(GlobalTool.SysIni.TDSSavePath) == false) Directory.CreateDirectory(GlobalTool.SysIni.TDSSavePath);

                xmlDoc.Save(
                    $"{GlobalTool.SysIni.TDSSavePath}\\" +
                 /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                    $",Operation={CurrentPart.Operation_L}" +
                    $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                    $",Serialnumber={CurrentPart.SN}" +
                    $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml"); // 保存的路径
                //CurrentPart.EndTime.ToString("yyyy-MM-dd'T'HH:mm:ss")
                GlobalTool.LogView.LogInfor("xmlDoc save ok " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
                 /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                    $",Operation={CurrentPart.Operation_L}" +
                    $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                    $",Serialnumber={CurrentPart.SN}" +
                    $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml", "xmlDoc Save Ok " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
                 /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                    $",Operation={CurrentPart.Operation_L}" +
                    $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                    $",Serialnumber={CurrentPart.SN}" +
                    $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml", System.Drawing.Color.Black);
                Action saveBackup = () =>
                {
                    if (System.String.IsNullOrEmpty(GlobalTool.SysIni.TDSBackUpSavePath) == true) return;
                    if (Directory.Exists(GlobalTool.SysIni.TDSBackUpSavePath) == false) Directory.CreateDirectory(GlobalTool.SysIni.TDSBackUpSavePath);

                    xmlDoc.Save(
                        $"{GlobalTool.SysIni.TDSBackUpSavePath}\\" +
                     /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
                        $",Operation={CurrentPart.Operation_L}" +
                        $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
                        $",Serialnumber={CurrentPart.SN}" +
                        $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml"); // 保存的路径
                };
                if (requirePrimarySave) saveBackup();
                else Task.Run(() => { try { saveBackup(); } catch { } });
            }
            catch (Exception exp)
            {
                if (requirePrimarySave) throw;
                GlobalTool.LogView.LogInfor("xmlDoc save NG " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
 /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
    $",Operation={CurrentPart.Operation_L}" +
    $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
    $",Serialnumber={CurrentPart.SN}" +
    $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml" + exp.ToString(), "xmlDoc Save NG " + $"{GlobalTool.SysIni.TDSSavePath}\\" +
 /*Brain 20250102*/   $"Site={(string.IsNullOrWhiteSpace(CurrentPart.SiteNo) ? "250" : CurrentPart.SiteNo)}" + ",ProductFamily=CAS_COC" +
    $",Operation={CurrentPart.Operation_L}" +
    $",Partnumber={GlobalTool.CurrentTestPlanParameter.PartNumber}" +
    $",Serialnumber={CurrentPart.SN}" +
    $",Testdate={(GlobalTool.IsOffLine ? CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss") : CurrentPart.LeftEndTime.ToString("yyyy-MM-dd'T'HH.mm.ss"))}.xml" + exp.ToString(), System.Drawing.Color.Black);
            }
        }
        /// <summary>
        /// 获取Pd系数
        /// </summary>
        /// <param name="Index">1 RightA  2 RightB 3 LeftA  4 LeftB </param>
        /// <param name="BackorFront">1 Front 2 Back</param>
        /// <returns></returns>
        public static double GetPdCoffValue(int Index, int BackorFront, double WL)
        {
            try
            {
                List<EQPdSetting> TmpeqPdSetting = new List<EQPdSetting>();
                Dictionary<string, double> Tmp = new Dictionary<string, double>();
                if (Index == 1 && BackorFront == 1)
                {
                    string json = JsonConvert.SerializeObject(GlobalTool.EquipSetting.RightStationFrontPdSeed);
                    TmpeqPdSetting = JsonConvert.DeserializeObject<List<EQPdSetting>>(json);
                }
                if (Index == 1 && BackorFront == 2)
                {
                    string json = JsonConvert.SerializeObject(GlobalTool.EquipSetting.RightStationRearPdSeed);
                    TmpeqPdSetting = JsonConvert.DeserializeObject<List<EQPdSetting>>(json);
                }

                if (Index == 3 && BackorFront == 1)
                {
                    string json = JsonConvert.SerializeObject(GlobalTool.EquipSetting.LeftStationFrontPdSeed);
                    TmpeqPdSetting = JsonConvert.DeserializeObject<List<EQPdSetting>>(json);
                }
                for (int i = 0; i < TmpeqPdSetting.Count; i++)
                {
                    try
                    {
                        Tmp.Add(TmpeqPdSetting[i].CenterWl.ToString(), TmpeqPdSetting[i].PdSeed);
                    }
                    catch
                    { }
                }
                double CenterWL = WorkFlow.FindNearNumber(Tmp, WL);
                if (TmpeqPdSetting.Find(t => t.CenterWl.ToString() == Math.Round(WL, 0).ToString()) == null)
                {
                    double FPD = 0;
                    FindNearNumber((Index == 1 || Index == 2) ? DATAStation.RightStage : DATAStation.LeftStage, WL, ref FPD);
                    return FPD;
                }
                else
                {
                    if ((Index == 1 || Index == 2))
                    {
                        EQPdSetting TT = GlobalTool.EquipSetting.RightStationFrontPdSeed.Find(t => t.CenterWl.ToString() == WL.ToString());
                        return TT.PdSeed;
                    }
                    else
                    {
                        EQPdSetting TT = GlobalTool.EquipSetting.LeftStationFrontPdSeed.Find(t => t.CenterWl.ToString() == WL.ToString());
                        return TT.PdSeed;

                    }
                }

            }
            catch (Exception exp)
            {
                // MyMessageBox.Show("获取波长PD系数异常！" + exp.Message);
            }
            return 0;
        }
        public static void FindNearNumber(DATAStation Dst, double TagetValue, ref double FrontPdSeed)
        {
            List<EQPdSetting> Fronttmp = new List<EQPdSetting>();
            List<EQPdSetting> Reartmp = new List<EQPdSetting>();
            switch (Dst)
            {
                case DATAStation.RightStage:
                    {
                        Fronttmp = GlobalTool.EquipSetting.RightStationFrontPdSeed;
                        Reartmp = GlobalTool.EquipSetting.RightStationRearPdSeed;
                        break;
                    }
                case DATAStation.LeftStage:
                    {
                        Fronttmp = GlobalTool.EquipSetting.LeftStationFrontPdSeed;
                        Reartmp = GlobalTool.EquipSetting.LeftStationRearPdSeed;
                        break;
                    }
            }
            Dictionary<string, double> Frontsourcetmp = new Dictionary<string, double>();
            Dictionary<string, double> Rearsourcetmp = new Dictionary<string, double>();
            for (int i = 0; i < Fronttmp.Count; i++)
            {
                try
                {
                    Frontsourcetmp.Add(Fronttmp[i].CenterWl.ToString(), Fronttmp[i].PdSeed);
                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
            }
            for (int i = 0; i < Reartmp.Count; i++)
            {
                try
                {
                    Rearsourcetmp.Add(Reartmp[i].CenterWl.ToString(), Reartmp[i].PdSeed);
                }
                catch (Exception exp)
                {
                    GlobalTool.LogView.LogInfor(exp.ToString(), exp.ToString(), Color.Red);
                }
            }
            Dictionary<string, double> FronttmpDic = new Dictionary<string, double>();
            for (int i = 0; i < Frontsourcetmp.Keys.ToArray().Length; i++)
            {
                FronttmpDic.Add(Frontsourcetmp.Keys.ToArray()[i], Math.Abs(Convert.ToDouble(Frontsourcetmp.Keys.ToArray()[i]) - TagetValue));
            }
            Dictionary<string, double> ReartmpDic = new Dictionary<string, double>();
            for (int i = 0; i < Rearsourcetmp.Keys.ToArray().Length; i++)
            {
                ReartmpDic.Add(Rearsourcetmp.Keys.ToArray()[i], Math.Abs(Convert.ToDouble(Rearsourcetmp.Keys.ToArray()[i]) - TagetValue));
            }
            List<double> tmp1 = new List<double>();
            List<double> tmp2 = new List<double>();
            for (int i = 0; i < FronttmpDic.Keys.ToArray().Length; i++)
            {
                tmp1.Add(FronttmpDic[FronttmpDic.Keys.ToArray()[i]]);
            }
            for (int i = 0; i < ReartmpDic.Keys.ToArray().Length; i++)
            {
                tmp2.Add(ReartmpDic[ReartmpDic.Keys.ToArray()[i]]);
            }
            tmp1.Sort();
            tmp2.Sort();
            List<double> FrontPD = new List<double>();
            List<double> FrontWl = new List<double>();
            List<double> RearPD = new List<double>();
            List<double> RearWl = new List<double>();
            for (int i = 0; i < FronttmpDic.Keys.ToArray().Length; i++)
            {
                if (FronttmpDic[FronttmpDic.Keys.ToArray()[i]] == tmp1[0])
                {
                    FrontPD.Add(Frontsourcetmp[FronttmpDic.Keys.ToArray()[i]]);
                    FrontWl.Add(Convert.ToDouble(FronttmpDic.Keys.ToArray()[i]));
                }
                if (FronttmpDic[FronttmpDic.Keys.ToArray()[i]] == tmp1[1])
                {
                    FrontPD.Add(Frontsourcetmp[FronttmpDic.Keys.ToArray()[i]]);
                    FrontWl.Add(Convert.ToDouble(FronttmpDic.Keys.ToArray()[i]));
                }
                if (FronttmpDic[FronttmpDic.Keys.ToArray()[i]] == tmp1[2])
                {
                    FrontPD.Add(Frontsourcetmp[FronttmpDic.Keys.ToArray()[i]]);
                    FrontWl.Add(Convert.ToDouble(FronttmpDic.Keys.ToArray()[i]));
                }
            }
            for (int i = 0; i < ReartmpDic.Keys.ToArray().Length; i++)
            {
                if (ReartmpDic[ReartmpDic.Keys.ToArray()[i]] == tmp2[0])
                {
                    RearPD.Add(Rearsourcetmp[ReartmpDic.Keys.ToArray()[i]]);
                    RearWl.Add(Convert.ToDouble(ReartmpDic.Keys.ToArray()[i]));
                }
                if (ReartmpDic[ReartmpDic.Keys.ToArray()[i]] == tmp2[1])
                {
                    RearPD.Add(Rearsourcetmp[ReartmpDic.Keys.ToArray()[i]]);
                    RearWl.Add(Convert.ToDouble(ReartmpDic.Keys.ToArray()[i]));
                }
                if (ReartmpDic[ReartmpDic.Keys.ToArray()[i]] == tmp2[2])
                {
                    RearPD.Add(Rearsourcetmp[ReartmpDic.Keys.ToArray()[i]]);
                    RearWl.Add(Convert.ToDouble(ReartmpDic.Keys.ToArray()[i]));
                }
            }
            double slope1 = 0;
            double offset1 = 0;
            var tuple1 = Tuple.Create(offset1, slope1);
            tuple1 = SimpleRegression.Fit(FrontWl.ToArray(), FrontPD.ToArray());
            double slope2 = 0;
            double offset2 = 0;
            var tuple2 = Tuple.Create(offset2, slope2);
            tuple2 = SimpleRegression.Fit(RearWl.ToArray(), RearPD.ToArray());
            FrontPdSeed = tuple1.Item2 * TagetValue + tuple1.Item1;
            GlobalTool.LogView.LogInfor(string.Format("工位{0} 前光Pd={1} ", new object[] { Dst, FrontPdSeed }),
                string.Format("Workstation {0} front light Pd ={1}", new object[] { Dst, FrontPdSeed }), Color.Black);
        }
    }

    public static class FailureCodeXmlHelper
    {
        public static void SerializeToXmlFile(string filePath, FailureCodeResponse response)
        {
            if (response == null)
                return;
            XmlSerializer serializer = new XmlSerializer(typeof(FailureCodeResponse));
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    serializer.Serialize(fs, response);
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor("Serialize FailureCodeResponse to XML failed: " + ex.Message, "Serialize FailureCodeResponse to XML Failed", Color.Red);    
            }

        }

        public static FailureCodeResponse DeserializeFromXmlFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                GlobalTool.LogView.LogInfor(filePath + " 文件不存在", filePath + " File Not Found", Color.Red);
                return null;
            }
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(FailureCodeResponse));
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    return (FailureCodeResponse)serializer.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor("Serialize FailureCodeResponse to XML failed: " + ex.Message, "Serialize FailureCodeResponse to XML Failed", Color.Red);
                return null;
            }

        }
    }
}
