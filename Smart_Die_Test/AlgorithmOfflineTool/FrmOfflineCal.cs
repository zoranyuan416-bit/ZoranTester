using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestPlanConfiguration;

namespace Smart_Die_Test.AlgorithmOfflineTool
{
    public partial class FrmOfflineCal : Form
    {
        public FrmOfflineCal()
        {
            InitializeComponent();
        }
        public static Dictionary<string, List<string>> dicRanks = new Dictionary<string, List<string>>();

        Dictionary<eCalType, List<PathClass>> dicPath = new Dictionary<eCalType, List<PathClass>>();
        private BindingList<CalculationResultItem> calculationResults
    = new BindingList<CalculationResultItem>();
        public class CalculationResultItem
        {
            public string Name { get; set; }

            public double Value { get; set; }

            public double Min { get; set; }
            public double Max { get; set; }

        }
        public double PowerGian
        {
            get
            {
                try
                {
                    return Convert.ToDouble(tb_PowerGain.Text);
                }
                catch (Exception)
                {
                    return 1;
                }
            }
        }



        public string FileName { get { return tb_SummaryName.Text; } }
        private void FrmOfflineCal_Load(object sender, EventArgs e)
        {
            //dataGridView1.AutoGenerateColumns = true;

            //dataGridView1.Columns.Clear();
            //dataGridView1.Columns.Add("Name", "Name");
            //dataGridView1.Columns.Add("Value", "Value");
            //dataGridView1.Columns.Add("Min", "Min");
            //dataGridView1.Columns.Add("Max", "Max");

            //dataGridView1.Columns["Name"].HeaderText = "Name";
            //dataGridView1.Columns["Value"].HeaderText = "Result";
            //dataGridView1.Columns["Min"].HeaderText = "Min";
            //dataGridView1.Columns["Max"].HeaderText = "Max";

            //dataGridView1.Columns["Name"].Width = 150;
            //dataGridView1.Columns["Value"].Width = 150;
            //dataGridView1.Columns["Min"].Width = 150;
            //dataGridView1.Columns["Max"].Width = 150;
            dataGridView1.DataSource = calculationResults;
            tb_SummaryName.Text = "Summary";
            tb_PowerGain.Text = "1";
            GetRankTest();
        }

        private void cbx_LIV_Click(object sender, EventArgs e)
        {
            bool isChecked = (sender as CheckBox).Checked;
            bool ifFileEmpty = dicPath.Keys.Contains(eCalType.LIV);
            if (isChecked)
            {
                if (ifFileEmpty)
                {
                    var result = MessageBox.Show("Need to replace the LIV file?", "Tips", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes)
                    {
                        return;
                    }
                }
                OpenFileDialog ofd = new OpenFileDialog()
                {
                    Multiselect = true,
                };
                if (ofd.ShowDialog() != DialogResult.Cancel)
                {
                    foreach (var item in ofd.FileNames)
                    {
                        if (!dicPath.ContainsKey(eCalType.LIV))
                        {
                            dicPath[eCalType.LIV] = new List<PathClass>();
                        }
                        dicPath[eCalType.LIV].Add(new PathClass() { Name = eCalType.LIV.ToString(), Path = item });
                        dgv_Path.DataSource = null;
                        dgv_Path.DataSource = dicPath.Values.SelectMany(x => x).ToArray();
                    }

                    Application.DoEvents();
                    this.Refresh();
                }
            }
        }

        private void cbx_OSA_Click(object sender, EventArgs e)
        {
            bool isChecked = (sender as CheckBox).Checked;
            bool ifFileEmpty = dicPath.Keys.Contains(eCalType.OSA);
            if (isChecked)
            {
                if (!ifFileEmpty)
                {
                    var result = MessageBox.Show("Need to replace the OSA file?", "Tips", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes)
                    {
                        return;
                    }
                }
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.Yes)
                {
                    //dicPath[eCalType.OSA] = new PathClass() { Name = eCalType.OSA.ToString(), Path = ofd.FileName };
                    //dgv_Path.DataSource = null;
                    //dgv_Path.DataSource = dicPath.Values;
                    //Application.DoEvents();
                    //this.Refresh();
                }
            }
        }

        private void cbx_FFP_Click(object sender, EventArgs e)
        {
            bool isChecked = (sender as CheckBox).Checked;
            bool ifFileEmpty = dicPath.Keys.Contains(eCalType.FFP);
            if (isChecked)
            {
                if (!ifFileEmpty)
                {
                    var result = MessageBox.Show("Need to replace the FFP file?", "Tips", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes)
                    {
                        return;
                    }
                }
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.Yes)
                {
                    //dicPath[eCalType.FFP] = new PathClass() { Name = eCalType.FFP.ToString(), Path = ofd.FileName };
                    //dgv_Path.DataSource = null;
                    //dgv_Path.DataSource = dicPath.Values;
                    //Application.DoEvents();
                    //this.Refresh();
                }
            }
        }

        private void btn_CalR_Click(object sender, EventArgs e)
        {
            Recal(true);
        }

        private void btn_CalL_Click(object sender, EventArgs e)
        {
            Recal(false);
        }

        private void Recal(bool isRight)
        {
            Dictionary<string, Dictionary<string, double>> calculationItems = new Dictionary<string, Dictionary<string, double>>();

            if (dicPath.Keys.Contains(eCalType.LIV))
            {
                if (!Directory.Exists("D:\\ProductionData\\ManualCalculate"))
                {
                    Directory.CreateDirectory("D:\\ProductionData\\ManualCalculate");
                }
                using (StreamWriter sw = new StreamWriter($"D:\\ProductionData\\ManualCalculate\\{FileName}.csv"))
                {
                    string result =
                        "sn," +
                        "Ith," +
                        "Iop1," +
                        "Iop2," +
                        "Iop_DC," +
                        "PCE1," +
                        "PCE2," +
                        "PCE," +
                        "Vop_dc," +
                        "Res_d," +
                        "mPDI_1000mA," +
                        "Reverse_Voltage," +
                        "Kinkpwr,Kinkcur," +
                        "ModeHop_Pwr_Low," +
                        "ModeHop_Cur_Low," +
                        "ModeHop_Pwr," +
                        "ModeHop_Cur";
                    sw.WriteLine(result);

                    foreach (var item in dicPath[eCalType.LIV])
                    {
                        string path = item.Path;
                        List<double> CURRENT = new List<double>();
                        List<double> VOLT = new List<double>();
                        List<double> RD = new List<double>();
                        List<double> POWER = new List<double>();
                        List<double> SE = new List<double>();
                        List<double> MPDI = new List<double>();
                        int a = 110;
                        using (System.IO.StreamReader sr = new System.IO.StreamReader(path))
                        {
                            string line;
                            sr.ReadLine();
                            sr.ReadLine();

                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] data = line.Split(',');
                                if (data.Length >= 5)
                                {
                                    if (double.TryParse(data[0], out double current) &&
                                        double.TryParse(data[2], out double volt) &&
                                        double.TryParse(data[4], out double rd) &&
                                        double.TryParse(data[1], out double power) &&
                                        double.TryParse(data[3], out double se) &&
                                        double.TryParse(data[8], out double mpdi))
                                    {
                                        CURRENT.Add(current);
                                        VOLT.Add(volt);
                                        RD.Add(rd);
                                        POWER.Add(power * PowerGian);
                                        SE.Add(se);
                                        MPDI.Add(mpdi);
                                    }
                                }
                            }
                        }

                        Algorithm_New Algorithm = isRight ? GlobalTool.RightAlgorithm : GlobalTool.LeftAlgorithm;
                        Algorithm.WorkType = isRight ? DATAStation.RightStage : DATAStation.LeftStage;
                        Algorithm.WstStation = isRight ? WorkStation.RightStageA : WorkStation.LeftStageA;
                        Algorithm.RearPowerData = MPDI;
                        Algorithm.PowerData = POWER;
                        Algorithm.VoltageData = VOLT;
                        Algorithm.CurrentData = CURRENT;
                        double Ith = Algorithm.LIVTestCalIth(1);
                        Algorithm.LIVTestCalIth2(1);
                        Algorithm.LIVTestCal(1, "ABC123");

                        //dgv_R_LIV.DataSource = null;
                        //dgv_R_LIV.DataSource = Algorithm_New.CalculationItem.Select(dic => new { key = dic.Key, value = dic.Value }).ToList();

                        //显示到DataGridView
                        ShowCalculationResult(
                            isRight);
                        string fileName = Path.GetFileNameWithoutExtension(path);

                        string sn = fileName.Length >= 6
                            ? fileName.Substring(0, 6)
                            : fileName;
                        if (!isRight)
                        {
                            result =
                                $"{sn}," +
                                $"{Algorithm_New.CalculationItem["Ith2P_2"]}," +
                                $"{Algorithm_New.CalculationItem["Iop1_2"]}," +
                                $"{Algorithm_New.CalculationItem["Iop2_2"]}," +
                                $"{Algorithm_New.CalculationItem["Iop3_2"]}," +
                                $"{Algorithm_New.CalculationItem["PCE1_2"]}," +
                                $"{Algorithm_New.CalculationItem["PCE2_2"]}," +
                                $"{Algorithm_New.CalculationItem["PCE_2"]}," +
                                $"{Algorithm_New.CalculationItem["Vop3_2"]}," +
                                $"{Algorithm_New.CalculationItem["Rs_2"]}," +
                                $"{Algorithm_New.CalculationItem["BRspf2_2"]}," +
                                $"{Algorithm_New.CalculationItem["Reverse_Voltage_2"]}," +
                                $"{Algorithm_New.CalculationItem["Pk2_2"]}," +
                                $"{Algorithm_New.CalculationItem["Ik2_2"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Pwr_Low_2"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Cur_Low_2"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Pwr_2"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Cur_2"]}"
                                ;

                        }
                        else
                        {
                            result =
                                $"{sn}," +
                                $"{Algorithm_New.CalculationItem["Ith2P"]}," +
                                $"{Algorithm_New.CalculationItem["Iop1"]}," +
                                $"{Algorithm_New.CalculationItem["Iop2"]}," +
                                $"{Algorithm_New.CalculationItem["Iop3"]}," +
                                $"{Algorithm_New.CalculationItem["PCE1"]}," +
                                $"{Algorithm_New.CalculationItem["PCE2"]}," +
                                $"{Algorithm_New.CalculationItem["PCE"]}," +
                                $"{Algorithm_New.CalculationItem["Vop3"]}," +
                                $"{Algorithm_New.CalculationItem["Rs"]}," +
                                $"{Algorithm_New.CalculationItem["BRspf2"]}," +
                                $"{Algorithm_New.CalculationItem["Reverse_Voltage"]}," +
                                $"{Algorithm_New.CalculationItem["Pk2"]}," +
                                $"{Algorithm_New.CalculationItem["Ik2"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Pwr_Low"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Cur_Low"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Pwr"]}," +
                                $"{Algorithm_New.CalculationItem["ModeHop_Cur"]}"
                                ;
                        }

                        sw.WriteLine(result);
                    }
                }

                MessageBox.Show("Done");

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgv_Path.DataSource = null;
            dicPath.Clear();
            this.Refresh();
        }
        private  void GetRankTest()
        {
            dicRanks = new Dictionary<string, List<string>>();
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
        private void ShowCalculationResult(bool isRight)
        {

            calculationResults.Clear();


            string suffix =
                isRight ? "" : "_2";



            string[] displayItems =
            {
        "Ith2P",
        "Iop1",
        "Iop2",
        "Iop3",
        "PCE1",
        "PCE2",
        "PCE",
        "Vop3",
        "Rs",
        "BRspf2",
        "Reverse_Voltage",
        "Pk2",
        "Ik2",
        "ModeHop_Pwr_Low",
        "ModeHop_Cur_Low",
        "ModeHop_Pwr",
        "ModeHop_Cur"
    };



            foreach (string item in displayItems)
            {

                string key =
                    item + suffix;

                //获取最大最小值

                if (Algorithm_New.CalculationItem.ContainsKey(key))
                {
                    string Maxinfo = "99999";
                    string Mininfo = "-99999";

                    for (int n = 0; n < dicRanks[dicRanks.Keys.ToArray()[0]].Count; n++)
                    {
                        if (dicRanks[dicRanks.Keys.ToArray()[0]][n].Split(',')[0] == (key.Replace("_2","_L")))
                        {

                            string inf = dicRanks[dicRanks.Keys.ToArray()[0]][n];
                             Mininfo = inf.Split(',')[2];
                             Maxinfo = inf.Split(',')[3];
                        }
                    }


                    calculationResults.Add(
                        new CalculationResultItem()
                        {
                            Name = item,
                            Value = Algorithm_New.CalculationItem[key],
                            Min=Convert.ToDouble( Mininfo),
                            Max = Convert.ToDouble(Maxinfo),
                        });
                }

            }


            dataGridView1.Refresh();
        }
    }
    public class PathClass
    {
        public string Path { get; set; }
        public string Name { get; set; }
    }
    public enum eCalType
    {
        LIV,
        OSA,
        FFP
    }
}

