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

namespace Smart_Die_Test
{
    public partial class RecalculateTool : Form
    {
        public RecalculateTool()
        {
            InitializeComponent();
        }
        #region Single
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                label1.Text = openFile.FileName;
                UpdateDate();
            }
        }
        private void UpdateDate()
        {

            try
            {
                //dataGridView1.Rows.Clear();
                //dataGridView1.Columns.Clear();
                dataGridView1.DataSource = LoadCSV(label1.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private DataTable LoadCSV(string filePath)
        {
            DataTable dt = new DataTable();

            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                bool isFirstRow = true;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] values = line.Split(',');

                    if (isFirstRow)
                    {
                        // 第一行作为列标题
                        foreach (string colName in values)
                        {
                            dt.Columns.Add(colName.Trim());
                        }
                        isFirstRow = false;
                    }
                    else
                    {
                        dt.Rows.Add(values);
                    }
                }
            }

            return dt;
        }
        private TestPlanParmeter LoadingTestPlanConfig(FileInfo fileInfo)
        {
            try
            {
                TestPlanParmeter tst = new TestPlanParmeter();
                if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref tst, fileInfo.FullName) == false)
                {
                    MyMessageBox.Show("测试条件选择错误，请检查！");
                    return null;
                }

                try
                {
                    if (tst == null)
                    {
                        MyMessageBox.Show("产品档案配置错误，请检查产品里面的计划配置！", "Tips");
                        return null;
                    }
                    if (tst.TestItemList == null || tst.TestItemList.Count <= 0)
                    {
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的测试项目文件", "Tips");
                        return null;
                    }

                    if (tst.RankSpecTable == null || tst.RankSpecTable.Rows.Count <= 0)
                    {
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的测试分选项目", "Tips");
                        return null;
                    }

                    if (tst.RankTypeTable == null || tst.RankTypeTable.Rows.Count <= 0)
                    {
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的分Bin项目", "Tips");
                        return null;
                    }

                    if (tst.SheetAreaCollectIni == null)
                    {
                        MyMessageBox.Show("测试条件配置错误！请检测测试计划里面的收纳配置文件", "Tips");
                        return null;
                    }
                }
                catch
                {
                    return null;
                }
                return tst;
            }
            catch (Exception e)
            {
                MyMessageBox.Show("测试条件载入失败！" + e.Message, "Tips");
                return null;
            }
        }

        #endregion

        List<double> ld_curr = new List<double>();
        List<double> ld_volt = new List<double>();
        List<double> ld_power = new List<double>();
        List<double> mpd_i = new List<double>();
        Dictionary<string, double> dicResult = new Dictionary<string, double>();
        private void button2_Click(object sender, EventArgs e)
        {
            ld_curr = new List<double>();
            ld_volt = new List<double>();
            ld_power = new List<double>();
            mpd_i = new List<double>();
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    // 跳过空行（DataGridView 默认最后一行可能是空的）
                    if (row.IsNewRow) continue;

                    // 按列索引取值并转换成 double
                    if (double.TryParse(row.Cells[0].Value?.ToString(), out double curr))
                        ld_curr.Add(curr*1000);

                    if (double.TryParse(row.Cells[1].Value?.ToString(), out double volt))
                        ld_volt.Add(volt);

                    if (double.TryParse(row.Cells[2].Value?.ToString(), out double power))
                        ld_power.Add(power*1000);

                    if (double.TryParse(row.Cells[3].Value?.ToString(), out double mpd))
                        mpd_i.Add(mpd);
                }
                ReCalculate();
                dicResult = Algorithm_New.CalculationItem;
                DataTable dt = new DataTable();
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Value", typeof(double));

                foreach (var kvp in dicResult)
                {
                    dt.Rows.Add(kvp.Key, kvp.Value);
                }
                dataGridView2.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        TestPlanParmeter currentTestplan = null;
        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                label2.Text = openFile.FileName;
                var TestPlanFile = new FileInfo(label2.Text);
                currentTestplan= LoadingTestPlanConfig(TestPlanFile);
            }
            
        }
        Algorithm_New algTem = new Algorithm_New();

        private void ReCalculate()
        {
            algTem.InitialDataFormat(currentTestplan.TestItemList.ToArray());

            algTem.WorkType = DATAStation.RightStage;
            algTem.PowerData = ld_power;
            algTem.CurrentData = ld_curr;
            algTem.RearPowerData = mpd_i;
            algTem.VoltageData = ld_volt;

            algTem.LIVTestCalIth(1);
            algTem.LIVTestCalIth2(1);
            algTem.LIVTestCal(1);
            #region Ith2P

            #endregion
        }

        private void RecalculateTool_Load(object sender, EventArgs e)
        {

        }
    }
}
