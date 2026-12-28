using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class 实测曲线CSV格式文件输出 : Form
    {
        private string MdbFile = string.Empty;

        public 实测曲线CSV格式文件输出(string waferNo, string TypNo, string LotNo, string FileTime, int TotalCount, int StartCount, int EndCount, string _MdbFile)
        {
            InitializeComponent();
            label8.Text = waferNo;
            label9.Text = TypNo;
            label10.Text = LotNo;
            label11.Text = FileTime;
            label12.Text = TotalCount.ToString();
            textBox1.Text = StartCount.ToString();
            textBox2.Text = EndCount.ToString();
            MdbFile = _MdbFile;
        }
        private string SaveRowDataPath = string.Empty;

        private void 实测曲线CSV格式文件输出_Load(object sender, EventArgs e)
        {
            textBox3.Text = GlobalTool.DataSavePathString;
        }

        private bool SaveRawData(cPartInformation tmp, string savePath)
        {

            try
            {
                string[] ColArray = new string[20];
                DataGridView dgv = new DataGridView();

                string[] LIVRawDataName = new[] { "If[mA]", "PoFront[mW]", "SEFront[W/A]", "PoBack[mW]", "SEBack[W/A]", "Vf[V]", "Rd[ohm]" };
                string[] EARawDataName = new[] { "Voltage[V]", "FrontPower[mW]", "ATT[dB]", "Current[mA]", "Dex[W/V]", "EA_Rm[ohm]", "BackPower[mW]" };
                string[] SOARawDataName = new[] { "If[mA]", "PoFront[mW]", "PoBack[mW]", "Vf[V]" };
                string[] OSARawDataName = new[] { "Wvl[nm]", "WvPo[dBm]" };
                string[] FFPRawDataName = new[] { "Pos[°]", "ReadValue[uW]", "FitValue[uW]", "Integration", };

                #region 右平台

                dgv.Columns.Add("RightStation", "RightStation");

                #region LIV

                if (tmp.RightLIVCurrentData != null && tmp.RightLIVCurrentData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-1");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-1");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-1");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-1");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-1");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-1");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-1");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightLIVCurrentData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightLIVCurrentData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList[i];
                    }
                }

                if (tmp.RightLIVCurrentData2 != null && tmp.RightLIVCurrentData2.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-2");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-2");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-2");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-2");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-2");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-2");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-2");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightLIVCurrentData2.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightLIVCurrentData2.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData2[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData2[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList2[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData2[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList2[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData2[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList2[i];
                    }
                }

                if (tmp.RightLIVCurrentData3 != null && tmp.RightLIVCurrentData3.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-3");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-3");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-3");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-3");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-3");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-3");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-3");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightLIVCurrentData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightLIVCurrentData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData3[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData3[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList3[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData3[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList3[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData3[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList3[i];
                    }
                }

                if (tmp.RightLIVCurrentData4 != null && tmp.RightLIVCurrentData4.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-4");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-4");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-4");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-4");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-4");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-4");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-4");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightLIVCurrentData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightLIVCurrentData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightLIVCurrentData4[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightLIVPDData4[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSeList4[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightLIVRearPDData4[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightRearSeList4[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightLIVVoltData4[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightRdList4[i];
                    }
                }

                #endregion

                #region EA

                if (tmp.RightEAVoltData != null && tmp.RightEAVoltData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-1");
                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-1");
                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-1");
                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-1");
                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-1");
                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-1");
                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-1");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightEAVoltData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightEAVoltData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightEAVoltData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightEAPDData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightEAATTData[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightEACurrentData[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightEASeData[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightEARdData[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightEARearPDData[i];
                    }
                }

                if (tmp.RightEAVoltData2 != null && tmp.RightEAVoltData2.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-2");
                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-2");
                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-2");
                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-2");
                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-2");
                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-2");
                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-2");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightEAVoltData2.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightEAVoltData2.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightEAVoltData2[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightEAPDData2[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightEAATTData2[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightEACurrentData2[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightEASeData2[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightEARdData2[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightEARearPDData2[i];
                    }
                }

                if (tmp.RightEAVoltData3 != null && tmp.RightEAVoltData3.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-3");
                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-3");
                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-3");
                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-3");
                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-3");
                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-3");
                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-3");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightEAVoltData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightEAVoltData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightEAVoltData3[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightEAPDData3[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightEAATTData3[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightEACurrentData3[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.RightEASeData3[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.RightEARdData3[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.RightEARearPDData3[i];
                    }
                }

                #endregion

                #region SOA

                if (tmp.RightSOACurrentData != null && tmp.RightSOACurrentData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-1");
                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-1");
                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-1");
                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-1");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightSOACurrentData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightSOACurrentData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightSOACurrentData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightSOAPDData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSOARearPDData[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightSOAVoltData[i];

                    }
                }

                if (tmp.RightSOACurrentData2 != null && tmp.RightSOACurrentData2.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-2");
                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-2");
                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-2");
                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-2");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightSOACurrentData2.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightSOACurrentData2.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightSOACurrentData2[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightSOAPDData2[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSOARearPDData2[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightSOAVoltData2[i];

                    }
                }

                if (tmp.RightSOACurrentData3 != null && tmp.RightSOACurrentData3.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-3");
                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-3");
                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-3");
                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-3");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.RightSOACurrentData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.RightSOACurrentData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightSOACurrentData3[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightSOAPDData3[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.RightSOARearPDData3[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.RightSOAVoltData3[i];

                    }
                }
                #endregion

                #region WL
                if (tmp.RightFixtumWLData != null && tmp.RightFixtumWLData.Count > 0)
                {
                    for (int j = 0; j < tmp.RightFixtumWLData.Count; j++)
                    {
                        if (tmp.RightFixtumWLData[j] == null) continue;

                        ColArray[0] = (dgv.Columns.Count + 1).ToString();
                        ColArray[1] = (dgv.Columns.Count + 2).ToString();
                        ColArray[2] = (dgv.Columns.Count + 3).ToString();
                        ColArray[3] = (dgv.Columns.Count + 4).ToString();

                        dgv.Columns.Add(ColArray[0], OSARawDataName[0] + "-" + (j + 1));
                        dgv.Columns.Add(ColArray[1], OSARawDataName[1] + "-" + (j + 1));

                        dgv.Columns.Add(ColArray[2], "");
                        dgv.Columns.Add(ColArray[3], "");

                        while (true)
                        {
                            if (dgv.Rows.Count > tmp.RightFixtumWLData[j].Count) break;
                            dgv.Rows.Add();
                        }

                        for (int i = 0; i < tmp.RightFixtumWLData[j].Count; i++)
                        {
                            dgv.Rows[i].Cells[ColArray[0]].Value = tmp.RightFixtumWLData[j][i];
                            dgv.Rows[i].Cells[ColArray[1]].Value = tmp.RightFixtumPowerData[j][i];

                        }
                    }
                }

                #endregion

                #region FFP

                if (tmp.PosXData != null && tmp.PosXData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-H");
                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-H");
                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-H");
                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-H");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.PosXData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.PosXData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.PosXData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.ReadValueXData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.FitValueXData[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.IntegrationXData[i];
                      
                    }
                }

                if (tmp.PosYData != null && tmp.PosYData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-V");
                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-V");
                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-V");
                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-V");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.PosYData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.PosYData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.PosYData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.ReadValueYData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.FitValueYData[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.IntegrationYData[i];

                    }
                }

                #endregion

                #endregion

                #region 左平台

                dgv.Columns.Add("LeftStation", "LeftStation");

                #region LIV

                if (tmp.LeftLIVCurrentData != null && tmp.LeftLIVCurrentData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-1");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-1");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-1");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-1");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-1");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-1");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-1");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftLIVCurrentData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList[i];
                    }
                }

                if (tmp.LeftLIVCurrentData2 != null && tmp.LeftLIVCurrentData2.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-2");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-2");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-2");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-2");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-2");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-2");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-2");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData2.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftLIVCurrentData2.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData2[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData2[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList2[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData2[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList2[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData2[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList2[i];
                    }
                }

                if (tmp.LeftLIVCurrentData3 != null && tmp.LeftLIVCurrentData3.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-3");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-3");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-3");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-3");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-3");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-3");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-3");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftLIVCurrentData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData3[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData3[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList3[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData3[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList3[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData3[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList3[i];
                    }
                }

                if (tmp.LeftLIVCurrentData4 != null && tmp.LeftLIVCurrentData4.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], LIVRawDataName[0] + "-4");
                    dgv.Columns.Add(ColArray[1], LIVRawDataName[1] + "-4");
                    dgv.Columns.Add(ColArray[2], LIVRawDataName[2] + "-4");
                    dgv.Columns.Add(ColArray[3], LIVRawDataName[3] + "-4");
                    dgv.Columns.Add(ColArray[4], LIVRawDataName[4] + "-4");
                    dgv.Columns.Add(ColArray[5], LIVRawDataName[5] + "-4");
                    dgv.Columns.Add(ColArray[6], LIVRawDataName[6] + "-4");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftLIVCurrentData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftLIVCurrentData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftLIVCurrentData4[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftLIVPDData4[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSeList4[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftLIVRearPDData4[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftRearSeList4[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftLIVVoltData4[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftRdList4[i];
                    }
                }

                #endregion

                #region EA

                if (tmp.LeftEAVoltData != null && tmp.LeftEAVoltData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-1");
                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-1");
                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-1");
                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-1");
                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-1");
                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-1");
                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-1");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftEAVoltData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftEAVoltData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftEAVoltData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftEAPDData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftEAATTData[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftEACurrentData[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftEASeData[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftEARdData[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftEARearPDData[i];
                    }
                }

                if (tmp.LeftEAVoltData2 != null && tmp.LeftEAVoltData2.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-2");
                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-2");
                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-2");
                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-2");
                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-2");
                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-2");
                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-2");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftEAVoltData2.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftEAVoltData2.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftEAVoltData2[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftEAPDData2[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftEAATTData2[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftEACurrentData2[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftEASeData2[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftEARdData2[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftEARearPDData2[i];
                    }
                }

                if (tmp.LeftEAVoltData3 != null && tmp.LeftEAVoltData3.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();
                    ColArray[6] = (dgv.Columns.Count + 7).ToString();
                    ColArray[7] = (dgv.Columns.Count + 8).ToString();
                    ColArray[8] = (dgv.Columns.Count + 9).ToString();

                    dgv.Columns.Add(ColArray[0], EARawDataName[0] + "-3");
                    dgv.Columns.Add(ColArray[1], EARawDataName[1] + "-3");
                    dgv.Columns.Add(ColArray[2], EARawDataName[2] + "-3");
                    dgv.Columns.Add(ColArray[3], EARawDataName[3] + "-3");
                    dgv.Columns.Add(ColArray[4], EARawDataName[4] + "-3");
                    dgv.Columns.Add(ColArray[5], EARawDataName[5] + "-3");
                    dgv.Columns.Add(ColArray[6], EARawDataName[6] + "-3");

                    dgv.Columns.Add(ColArray[7], "");
                    dgv.Columns.Add(ColArray[8], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftEAVoltData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftEAVoltData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftEAVoltData3[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftEAPDData3[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftEAATTData3[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftEACurrentData3[i];
                        dgv.Rows[i].Cells[ColArray[4]].Value = tmp.LeftEASeData3[i];
                        dgv.Rows[i].Cells[ColArray[5]].Value = tmp.LeftEARdData3[i];
                        dgv.Rows[i].Cells[ColArray[6]].Value = tmp.LeftEARearPDData3[i];
                    }
                }

                #endregion

                #region SOA

                if (tmp.LeftSOACurrentData != null && tmp.LeftSOACurrentData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-1");
                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-1");
                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-1");
                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-1");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftSOACurrentData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftSOACurrentData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftSOACurrentData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftSOAPDData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSOARearPDData[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftSOAVoltData[i];

                    }
                }

                if (tmp.LeftSOACurrentData2 != null && tmp.LeftSOACurrentData2.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-2");
                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-2");
                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-2");
                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-2");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftSOACurrentData2.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftSOACurrentData2.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftSOACurrentData2[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftSOAPDData2[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSOARearPDData2[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftSOAVoltData2[i];

                    }
                }

                if (tmp.LeftSOACurrentData3 != null && tmp.LeftSOACurrentData3.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();
                    ColArray[4] = (dgv.Columns.Count + 5).ToString();
                    ColArray[5] = (dgv.Columns.Count + 6).ToString();

                    dgv.Columns.Add(ColArray[0], SOARawDataName[0] + "-3");
                    dgv.Columns.Add(ColArray[1], SOARawDataName[1] + "-3");
                    dgv.Columns.Add(ColArray[2], SOARawDataName[2] + "-3");
                    dgv.Columns.Add(ColArray[3], SOARawDataName[3] + "-3");

                    dgv.Columns.Add(ColArray[4], "");
                    dgv.Columns.Add(ColArray[5], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftSOACurrentData3.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftSOACurrentData3.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftSOACurrentData3[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftSOAPDData3[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftSOARearPDData3[i];
                        dgv.Rows[i].Cells[ColArray[3]].Value = tmp.LeftSOAVoltData3[i];

                    }
                }
                #endregion

                #region WL
                if (tmp.LeftFixtumWLData != null && tmp.LeftFixtumWLData.Count > 0)
                {
                    for (int j = 0; j < tmp.LeftFixtumWLData.Count; j++)
                    {
                        if (tmp.LeftFixtumWLData[j] == null) continue;

                        ColArray[0] = (dgv.Columns.Count + 1).ToString();
                        ColArray[1] = (dgv.Columns.Count + 2).ToString();
                        ColArray[2] = (dgv.Columns.Count + 3).ToString();
                        ColArray[3] = (dgv.Columns.Count + 4).ToString();

                        dgv.Columns.Add(ColArray[0], OSARawDataName[0] + "-" + (j + 1));
                        dgv.Columns.Add(ColArray[1], OSARawDataName[1] + "-" + (j + 1));

                        dgv.Columns.Add(ColArray[2], "");
                        dgv.Columns.Add(ColArray[3], "");

                        while (true)
                        {
                            if (dgv.Rows.Count > tmp.LeftFixtumWLData[j].Count) break;
                            dgv.Rows.Add();
                        }

                        for (int i = 0; i < tmp.LeftFixtumWLData[j].Count; i++)
                        {
                            dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftFixtumWLData[j][i];
                            dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftFixtumPowerData[j][i];

                        }
                    }
                }

                #endregion

                #region FFP

                if (tmp.LeftPosXData != null && tmp.LeftPosXData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-H");
                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-H");
                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-H");
                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-H");

                    dgv.Columns.Add(ColArray[4], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftPosXData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftPosXData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftPosXData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftReadValueXData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftIntegrationXData[i];

                    }
                }

                if (tmp.LeftPosYData != null && tmp.LeftPosYData.Count > 0)
                {
                    ColArray[0] = (dgv.Columns.Count + 1).ToString();
                    ColArray[1] = (dgv.Columns.Count + 2).ToString();
                    ColArray[2] = (dgv.Columns.Count + 3).ToString();
                    ColArray[3] = (dgv.Columns.Count + 4).ToString();

                    dgv.Columns.Add(ColArray[0], FFPRawDataName[0] + "-V");
                    dgv.Columns.Add(ColArray[1], FFPRawDataName[1] + "-V");
                    dgv.Columns.Add(ColArray[2], FFPRawDataName[2] + "-V");
                    dgv.Columns.Add(ColArray[3], FFPRawDataName[3] + "-V");

                    dgv.Columns.Add(ColArray[4], "");

                    while (true)
                    {
                        if (dgv.Rows.Count > tmp.LeftPosYData.Count) break;
                        dgv.Rows.Add();
                    }

                    for (int i = 0; i < tmp.LeftPosYData.Count; i++)
                    {
                        dgv.Rows[i].Cells[ColArray[0]].Value = tmp.LeftPosYData[i];
                        dgv.Rows[i].Cells[ColArray[1]].Value = tmp.LeftReadValueYData[i];
                        dgv.Rows[i].Cells[ColArray[2]].Value = tmp.LeftIntegrationYData[i];

                    }
                }

                #endregion
                #endregion

                using (StreamWriter sw = new StreamWriter(savePath + "\\" + tmp.SN + "_" + (tmp.Index).ToString() + "_" + DateTime.Now.ToString("MMddHHmmss") + ".csv", false))
                {
                    string strLine = string.Empty;
                    for (int j = 0; j < dgv.ColumnCount; j++)
                    {
                        strLine += dgv.Columns[j].HeaderText + ",";
                    }
                    sw.WriteLine(strLine);
                    //表的内容
                    for (int j = 0; j < dgv.Rows.Count; j++)
                    {
                        strLine = string.Empty;
                        int colCount = dgv.Columns.Count;
                        for (int k = 0; k < colCount; k++)
                        {
                            if (k > 0 && k < colCount)
                                strLine += ",";
                            if (dgv.Rows[j].Cells[k].Value == null)
                                strLine += "";
                            else
                            {
                                string cell = dgv.Rows[j].Cells[k].Value.ToString().Trim();
                                cell = cell.Replace("\"", "\"\"");
                                strLine += cell;
                            }
                        }
                        sw.WriteLine(strLine);
                    }
                    sw.Close();
                }


                return true;
            }
            catch (Exception exp)
            {
                GlobalTool.LogView.LogInfor(string.Format("导出CSV文件失败：{0}", new object[] { exp.Message }),
                    string.Format("Export CSV File Fail：{0}", new object[] { exp.Message }), Color.Red);
                return false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.Enabled = false;
            try
            {
                int startIndex = Convert.ToInt32(textBox1.Text);
                int endIndex = Convert.ToInt32(textBox2.Text);
                SaveRowDataPath = textBox3.Text + "\\SingleTotalRawData";
                Directory.CreateDirectory(SaveRowDataPath);
                int exportCount = 0;

                FrmRunStatusBar runningBar = new FrmRunStatusBar("解析数据", "正在解析数据，请稍等……");
                runningBar.BackColor = Color.White;
                runningBar.UserCustomEvent += (obj) =>
                {
                    try
                    {
                        DataSet ds = new DataSet();
                        using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + MdbFile))
                        {
                            conn.Open();
                            string sql = "select  测试数据  from  生产数据  order by [ID] asc";
                            OleDbDataAdapter adapter = new OleDbDataAdapter();
                            adapter.SelectCommand = new OleDbCommand(sql, conn);
                            adapter.Fill(ds);

                        }

                        if (ds.Tables.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                byte[] bFile = (byte[])ds.Tables[0].Rows[i][0];//读取之后转换成二进制字节数组
                                cPartInformation tmp = (cPartInformation)GlobalTool.BytesToObject(bFile);
                                if (tmp.Index >= startIndex && tmp.Index <= endIndex)
                                {
                                    exportCount++;
                                    if (!SaveRawData(tmp, SaveRowDataPath))
                                    {
                                        btn.Enabled = true;
                                        return;
                                    }
                                }
                            }
                        }

                        //using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + MdbFile))
                        //{
                        //    conn.Open();
                        //    OleDbCommand com = conn.CreateCommand();
                        //    com.CommandText = "select  测试数据  from  生产数据  order by [ID] asc";
                        //    OleDbDataReader dr1 = com.ExecuteReader();
                        //    while (dr1.Read())
                        //    {
                        //        byte[] bFile = (byte[])dr1[0]; //读取之后转换成二进制字节数组
                        //        cPartInformation tmp = (cPartInformation)BytesToObject(bFile);
                        //        if (tmp.Index >= startIndex && tmp.Index <= endIndex)
                        //        {
                        //            exportCount++;
                        //            if (!SaveRawData(tmp, SaveRowDataPath))
                        //            {
                        //                btn.Enabled = true;
                        //                return;
                        //            }
                        //        }
                        //    }
                        //    dr1.Close();
                        //    conn.Close();
                        //}
                    }
                    catch (Exception exp)
                    {
                        GlobalTool.LogView.LogInfor(string.Format("获取测试数据失败：{0}", new object[] { exp.Message }),
                            string.Format("Failed to obtain test data：{0}", new object[] { exp.Message }), Color.Red);
                    }
                };
                runningBar.ShowDialog();

                string msg = string.Format("文件导出结束,导出数量：{0} 个", new object[] { exportCount });
                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            btn.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog sof = new FolderBrowserDialog();
            if (sof.ShowDialog() == DialogResult.OK)
            {
                SaveRowDataPath = sof.SelectedPath;
                textBox3.Text = SaveRowDataPath;
            }
        }

        public static object BytesToObject(byte[] Bytes)
        {
            using (MemoryStream ms = new MemoryStream(Bytes))
            {
                IFormatter formatter = new BinaryFormatter(); return formatter.Deserialize(ms);
            }
        }

    }
}
