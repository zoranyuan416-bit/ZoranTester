using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class FrmPowerDetectCaliration : Form
    {
        public FrmPowerDetectCaliration()
        {
            InitializeComponent();
        }

        private void FrmPowerDetectCaliration_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 20; i++)
            {
                dataGridView1.Rows.Add();
                dataGridView2.Rows.Add();
                dataGridView3.Rows.Add();
                dataGridView4.Rows.Add();
            }
            #region RightFront
            UpdataUI(dataGridView1, GlobalTool.EquipSetting.RightStationFrontPdSeed);
            UpdataUI(dataGridView2, GlobalTool.EquipSetting.RightStationRearPdSeed);
            UpdataUI(dataGridView3, GlobalTool.EquipSetting.LeftStationFrontPdSeed);
            UpdataUI(dataGridView4, GlobalTool.EquipSetting.LeftStationRearPdSeed);
            #endregion     
        }

        private List<EQPdSetting> UpdateUIToConfig(System.Windows.Forms.DataGridView dgv)
        {
            List<EQPdSetting> tmp=new List<EQPdSetting>();
            for (int i = 0; i < 20; i++)
            {
                tmp.Add(new EQPdSetting() {CenterWl=Convert.ToDouble( dgv.Rows[i].Cells[0].Value),PdOffset=0,PdSeed=Convert.ToDouble( dgv.Rows[i].Cells[1].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            for (int i = 0; i < 20; i++)
            {
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[0].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[1].Value) });
                tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            for (int i = 0; i < 20; i++)
            {
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[0].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[1].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            for (int i = 0; i < 20; i++)
            {
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[0].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[1].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            for (int i = 0; i < 20; i++)
            {
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[0].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[1].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            for (int i = 0; i < 20; i++)
            {
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[0].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[1].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
                tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            for (int i = 0; i < 20; i++)
            {
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[0].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[1].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[2].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[3].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[4].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[5].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[6].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[7].Value) });
                //tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[8].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[9].Value) });
               // tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[10].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[11].Value) });
               tmp.Add(new EQPdSetting() { CenterWl = Convert.ToDouble(dgv.Rows[i].Cells[12].Value), PdOffset = 0, PdSeed = Convert.ToDouble(dgv.Rows[i].Cells[13].Value) });
            }
            return tmp;
        }
        public void UpdataUI(System.Windows.Forms.DataGridView dgv, List<EQPdSetting> tmp)
        {
            for (int i = 0; i < tmp.Count; i++)
            {
                if (i < 20)
                {

                    dgv.Rows[i].Cells[0].Value = tmp[i].CenterWl;
                    dgv.Rows[i].Cells[1].Value = tmp[i].PdSeed;
                }
                else
                {
                    if (i >= 20 && i < 40)
                    {
                        dgv.Rows[i - 20].Cells[2].Value = tmp[i].CenterWl;
                        dgv.Rows[i - 20].Cells[3].Value = tmp[i].PdSeed;

                    }
                    else
                    {
                        if (i >= 40 && i < 60)
                        {
                            dgv.Rows[i - 40].Cells[4].Value = tmp[i].CenterWl;
                            dgv.Rows[i - 40].Cells[5].Value = tmp[i].PdSeed;
                        }
                        else
                        {
                            if (i >= 60 && i < 80)
                            {
                                dgv.Rows[i - 60].Cells[6].Value = tmp[i].CenterWl;
                                dgv.Rows[i - 60].Cells[7].Value = tmp[i].PdSeed;
                            }
                            else
                            {
                                if (i >= 80 && i < 100)
                                {
                                    dgv.Rows[i - 80].Cells[8].Value = tmp[i].CenterWl;
                                    dgv.Rows[i - 80].Cells[9].Value = tmp[i].PdSeed;
                                }
                                else
                                {
                                    if (i >= 100 && i < 120)
                                    {
                                        dgv.Rows[i - 100].Cells[10].Value = tmp[i].CenterWl;
                                        dgv.Rows[i - 100].Cells[11].Value = tmp[i].PdSeed;
                                    }
                                    else
                                    {
                                        if (i >= 120 && i < 140)
                                        {
                                            dgv.Rows[i - 120].Cells[12].Value = tmp[i].CenterWl;
                                            dgv.Rows[i - 120].Cells[13].Value = tmp[i].PdSeed;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }
        List<double> DefultValue = new List<double>();
        List<double> DefultWLValue = new List<double>();
        private void button2_Click(object sender, EventArgs e)
        {
            List<EQPdSetting> tmp = new List<EQPdSetting>();
            DefultValue.AddRange(new double[] {
                3.562,3.476,3.393,3.353,3.276,3.202,3.132,3.098,3.032,2.969,2.908,2.879,2.822,2.767,2.714,2.664,2.615,2.568,2.545,2.5,
                2.457,2.415,2.375,2.336,2.298,2.262,2.244,2.209,2.176,2.143,2127,2.08,2.05,2.036,2.007,1.979,1952,1.926,1.9,1.875,1.851,
                1.839,1.815,1.781,1.759,1.748,1.727,1.696,1.686,1.667,1.647,1.619,1.61,1.592,1.575,1.557,1.549,1.532,1.516,1.5,1.492,1.477,
                1.462,1.454,1.439,1.432,1.418,1.411,1.397,1.39,1.377,1.37,1.357,1.351,1.338,1.332,1.326,1.313,1.307,1.301,1.295,1.284,1.278,
                1.272,1.261,1.256,1.25,1.239,1.234,1.223,1.223,1.213,1.208,1.197,1.192,1.183,1.173,1.173,1.168,1.163,1.154,1.149,1.145,1.135,
                1.131,1.126,1.118,1.113,1.105,1.1,1.096,1.088,1.084,1.075,1.067,1.063,1.059,1.052,1.048,1.04,1.036,1.029,1.025,1.018,1.014,1.007,
                1,0.993,0.99,0.986,0.986,0.986,0.993,1.004,1.025,1.048,1.08,1.126,1.178,1.208,1.261,1.319,1.37,1.404,1.454,1.508,1.549,1.583,
                1.529,1.676,1.707,1.759,1.804,1.851,1.9,1.952,2.021,2.096,2.127,2.192, });
           
            DefultWLValue.AddRange(new double[] {
                900,905,910,915,920,925,930,935,940,945,950,955,960,965,970,975,980,985,990,995,
                1000,1005,1010,1015,1020,1025,1030,1035,1040,1045,1050,1055,1060,1065,1070,1075,1080,1085,1090,1095,
                1100,1105,1110,1115,1120,1125,1130,1135,1140,1145,1150,1155,1160,1165,1170,1175,1180,1185,1190,1195,
                1200,1205,1210,1215,1220,1225,1230,1235,1240,1245,1250,1255,1260,1265,1270,1275,1280,1285,1290,1295,
                1300,1305,1310,1315,1320,1325,1330,1335,1340,1345,1350,1355,1360,1365,1370,1375,1380,1385,1390,1395,
                1400,1405,1410,1415,1420,1425,1430,1435,1440,1445,1450,1455,1460,1465,1470,1475,1480,1485,1490,1495,
                1500,1505,1510,1515,1520,1525,1530,1535,1540,1545,1550,1555,1560,1565,1570,1575,1580,1585,1590,1595,
                1600,1605,1610,1615,1620,1625,1630,1635,1640,1645,1550,1655,1660,1665,1670,1675,1580,1685,1690,1695,
            });

            dataGridView1.Rows.Clear();
            dataGridView2.Rows.Clear();
            dataGridView3.Rows.Clear();
            dataGridView4.Rows.Clear();
            for (int i = 0; i < 20; i++)
            {
                dataGridView1.Rows.Add();
                dataGridView2.Rows.Add();
                dataGridView3.Rows.Add();
                dataGridView4.Rows.Add();
            }
            for (int i = 0; i < DefultValue.Count; i++)
            {
                if (i < 20)
                {

                    dataGridView1.Rows[i].Cells[0].Value = DefultWLValue[i];
                    dataGridView1.Rows[i].Cells[1].Value = DefultValue[i];

                    dataGridView2.Rows[i].Cells[0].Value = DefultWLValue[i];
                    dataGridView2.Rows[i].Cells[1].Value = 1;

                    dataGridView3.Rows[i].Cells[0].Value = DefultWLValue[i];
                    dataGridView3.Rows[i].Cells[1].Value = DefultValue[i];

                    dataGridView4.Rows[i].Cells[0].Value = DefultWLValue[i];
                    dataGridView4.Rows[i].Cells[1].Value = DefultValue[i];
                }
                else
                {
                    if (i >= 20 && i < 40)
                    {
                        dataGridView1.Rows[i - 20].Cells[2].Value = DefultWLValue[i];
                        dataGridView1.Rows[i - 20].Cells[3].Value = DefultValue[i];

                        dataGridView2.Rows[i - 20].Cells[2].Value = DefultWLValue[i];
                        dataGridView2.Rows[i - 20].Cells[3].Value = 1;

                        dataGridView3.Rows[i - 20].Cells[2].Value = DefultWLValue[i];
                        dataGridView3.Rows[i - 20].Cells[3].Value = DefultValue[i];

                        dataGridView4.Rows[i - 20].Cells[2].Value = DefultWLValue[i];
                        dataGridView4.Rows[i - 20].Cells[3].Value = DefultValue[i];
                    }
                    else
                    {
                        if (i >= 40 && i < 60)
                        {
                            dataGridView1.Rows[i - 40].Cells[4].Value = DefultWLValue[i];
                            dataGridView1.Rows[i - 40].Cells[5].Value = DefultValue[i];

                            dataGridView2.Rows[i - 40].Cells[4].Value = DefultWLValue[i];
                            dataGridView2.Rows[i - 40].Cells[5].Value = 1;

                            dataGridView3.Rows[i - 40].Cells[4].Value = DefultWLValue[i];
                            dataGridView3.Rows[i - 40].Cells[5].Value = DefultValue[i];

                            dataGridView4.Rows[i - 40].Cells[4].Value = DefultWLValue[i];
                            dataGridView4.Rows[i - 40].Cells[5].Value = DefultValue[i];
                        }
                        else
                        {
                            if (i >= 60 && i < 80)
                            {
                                dataGridView1.Rows[i - 60].Cells[6].Value = DefultWLValue[i];
                                dataGridView1.Rows[i - 60].Cells[7].Value = DefultValue[i];

                                dataGridView2.Rows[i - 60].Cells[6].Value = DefultWLValue[i];
                                dataGridView2.Rows[i - 60].Cells[7].Value = 1;

                                dataGridView3.Rows[i - 60].Cells[6].Value = DefultWLValue[i];
                                dataGridView3.Rows[i - 60].Cells[7].Value = DefultValue[i];

                                dataGridView4.Rows[i - 60].Cells[6].Value = DefultWLValue[i];
                                dataGridView4.Rows[i - 60].Cells[7].Value = DefultValue[i];
                            }
                            else
                            {
                                if (i >= 80 && i < 100)
                                {
                                    dataGridView1.Rows[i - 80].Cells[8].Value = DefultWLValue[i];
                                    dataGridView1.Rows[i - 80].Cells[9].Value = DefultValue[i];

                                    dataGridView2.Rows[i - 80].Cells[8].Value = DefultWLValue[i];
                                    dataGridView2.Rows[i - 80].Cells[9].Value = 1;

                                    dataGridView3.Rows[i - 80].Cells[8].Value = DefultWLValue[i];
                                    dataGridView3.Rows[i - 80].Cells[9].Value = DefultValue[i];

                                    dataGridView4.Rows[i - 80].Cells[8].Value = DefultWLValue[i];
                                    dataGridView4.Rows[i - 80].Cells[9].Value = DefultValue[i];
                                }
                                else
                                {
                                    if (i >= 100 && i < 120)
                                    {
                                        dataGridView1.Rows[i - 100].Cells[10].Value = DefultWLValue[i];
                                        dataGridView1.Rows[i - 100].Cells[11].Value = DefultValue[i];



                                        dataGridView2.Rows[i - 100].Cells[10].Value = DefultWLValue[i];
                                        dataGridView2.Rows[i - 100].Cells[11].Value = 1;

                                        dataGridView3.Rows[i - 100].Cells[10].Value = DefultWLValue[i];
                                        dataGridView3.Rows[i - 100].Cells[11].Value = DefultValue[i];

                                        dataGridView4.Rows[i - 100].Cells[10].Value = DefultWLValue[i];
                                        dataGridView4.Rows[i - 100].Cells[11].Value = DefultValue[i];
                                    }
                                    else
                                    {
                                        if (i >= 120 && i < 140)
                                        {
                                            dataGridView1.Rows[i - 120].Cells[12].Value = DefultWLValue[i];
                                            dataGridView1.Rows[i - 120].Cells[13].Value = DefultValue[i];
                                            dataGridView2.Rows[i - 120].Cells[12].Value = DefultWLValue[i];
                                            dataGridView2.Rows[i - 120].Cells[13].Value = 1;

                                            dataGridView3.Rows[i - 120].Cells[12].Value = DefultWLValue[i];
                                            dataGridView3.Rows[i - 120].Cells[13].Value = DefultValue[i];

                                            dataGridView4.Rows[i - 120].Cells[12].Value = DefultWLValue[i];
                                            dataGridView4.Rows[i - 120].Cells[13].Value = DefultValue[i];
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalTool.EquipSetting.RightStationFrontPdSeed.Clear();
            GlobalTool.EquipSetting.RightStationRearPdSeed.Clear();
            GlobalTool.EquipSetting.LeftStationRearPdSeed.Clear();
            GlobalTool.EquipSetting.LeftStationFrontPdSeed.Clear();
            
           GlobalTool.EquipSetting.RightStationFrontPdSeed= UpdateUIToConfig(dataGridView1);
           GlobalTool.EquipSetting.RightStationRearPdSeed= UpdateUIToConfig(dataGridView2);

           GlobalTool.EquipSetting.LeftStationFrontPdSeed = UpdateUIToConfig(dataGridView3);
           GlobalTool.EquipSetting.LeftStationRearPdSeed = UpdateUIToConfig(dataGridView4);
           try
           {
               STE.Common.XML.XMLHelper.Serializer(GlobalTool.Path_Equipment_Setting, GlobalTool.EquipSetting, GlobalTool.EquipSetting.GetType());
                MyMessageBox.Show("Success");
               this.Close();
           }
           catch (Exception ex)
           {

                MyMessageBox.Show("Save Config Failed!" + ex.Message);
           }
        }
    }
}
