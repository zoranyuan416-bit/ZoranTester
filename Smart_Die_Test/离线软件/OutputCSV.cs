using Aspose.Cells;
using MathNet.Numerics.Statistics;
using Smart_Die_Test.测试条件设定;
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
using Microsoft.WindowsAPICodePack.Dialogs;

namespace Smart_Die_Test
{
    public partial class OutputCSV : Form
    {
        private string MdbFile = string.Empty;
        string _Wafer = "";
        string _TypeString = "";
        string _LotNo = "";
        string _FileTime = "";

        public OutputCSV(string waferNo, string TypNo, string LotNo, string FileTime, int TotalCount, int StartCount, int EndCount, string _MdbFile)
        {
            InitializeComponent();
            label8.Text = waferNo;
            label9.Text = TypNo;
            label10.Text = LotNo;
            label11.Text = FileTime;
            label12.Text = TotalCount.ToString();
            textBox1.Text = StartCount.ToString();
            textBox2.Text = EndCount.ToString();
            _Wafer = waferNo;
            _TypeString = TypNo;
            _LotNo = LotNo;
            _FileTime = FileTime;
            GlobalTool.Wafer = _Wafer;
            GlobalTool.LotNo = _LotNo;
            GlobalTool.SystemFileStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            GlobalTool.TypeString = _TypeString;

            MdbFile = _MdbFile;
        }

        private string testPlanPath = "";
        private void OutputCSV_Load(object sender, EventArgs e)
        {
            textBox3.Text = GlobalTool.DataSavePathString;
            DataSet dss = new DataSet();
            try
            {
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + MdbFile))
                {
                    conn.Open();
                    OleDbCommand com = conn.CreateCommand();
                    string sql = "select  * from  Others ";
                    OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                    od.Fill(dss);
                    conn.Close();
                    byte[] tmp = (byte[])dss.Tables[0].Rows[0][4];

                    testPlanPath = GlobalTool.GetLocalFile(tmp, "TestPlan");
                    if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref GlobalTool.CurrentTestPlanParameter, testPlanPath))
                    {
                        byte[] tmp1 = (byte[])dss.Tables[0].Rows[0][2];
                        GlobalTool.CurrentTestPlanParameter.TestItemCorrraltionFile = GlobalTool.GetLocalFile(tmp1, "relative", ".semight");
                        IAutomationDevice.mGlobal.TryToSave<TestPlanParmeter>(GlobalTool.CurrentTestPlanParameter, testPlanPath);

                        textBox4.Text = GlobalTool.GetLocalFile(tmp, "TestPlan-Temp");
                        var testPlanTemp = new TestPlanParmeter();
                        IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref testPlanTemp, textBox4.Text);
                        testPlanTemp.TestItemCorrraltionFile = GlobalTool.GetLocalFile(tmp1, "relative-Temp", ".semight");
                        IAutomationDevice.mGlobal.TryToSave<TestPlanParmeter>(testPlanTemp, textBox4.Text);
                    }
                    else
                    {
                        MessageBox.Show("创建本地测试计划文件失败！请检查");
                    }
                }


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;//设置为选择文件夹
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                if (string.IsNullOrEmpty(dialog.FileName))
                {
                    MessageBox.Show(this, "文件夹路径不能为空", "提示");
                    return;
                }
                GlobalTool.DataSavePathString = dialog.FileName;
                textBox3.Text = GlobalTool.DataSavePathString;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.Enabled = false;
            try
            {
                string plan = testPlanPath;
                if (checkBox1.Checked)
                {
                    plan = textBox4.Text;
                }

                if (!GlobalTool.UpDateReCalTestPlan(plan))
                {
                    MessageBox.Show("测试计划读取失败,请检查路径：" + plan);
                    btn.Enabled = true;
                    return;
                }

                GlobalTool.CalculationItemCondition.Clear();
                GlobalTool.CalculationItemUserDefName.Clear();
                GlobalTool.CalculationItemUnit.Clear();
                string[] readdata = GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray();
                for (int i = 0; i < readdata.Length; i++)
                {
                    try
                    {
                        string[] infor = readdata[i].Split(',');
                        if (GlobalTool.CalculationItemCondition.ContainsKey(infor[2]) == false)
                        {
                            GlobalTool.CalculationItemCondition.Add(infor[2], Convert.ToBoolean((infor[5])));
                        }

                        if (GlobalTool.CalculationItemUserDefName.ContainsKey(infor[2]) == false)
                        {
                            GlobalTool.CalculationItemUserDefName.Add(infor[2], infor[1] == null ? "" : infor[1]);
                            GlobalTool.CalculationItemUnit.Add(infor[2], infor[3] == null ? "" : infor[3]);
                        }
                    }
                    catch
                    { }
                }

                GlobalTool.InitialLstView();

                FrmRunStatusBar runningBar = new FrmRunStatusBar("解析数据", "正在解析数据，请稍等……");
                runningBar.BackColor = Color.White;
                runningBar.UserCustomEvent += (obj) =>
                {
                    GlobalTool.SystemFileStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                    GlobalTool.SearchProductInfoTest(new List<string>() { MdbFile }, checkBox1.Checked,true);

                };
                runningBar.ShowDialog();
                MessageBox.Show("输出成功！", "提示");
                btn.Enabled = true;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                btn.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (GlobalTool.MachineIsEML)
            {
                Smart_Die_Test.测试条件设定.测试条件设定界面 frm = new 测试条件设定.测试条件设定界面();
                frm.MDBFilePath = MdbFile;
                frm.ShowDialog();
            }
            else
            {
                Smart_Die_Test.测试条件设定.测试条件设定界面DFB frm = new 测试条件设定.测试条件设定界面DFB();
                frm.MDBFilePath = MdbFile;
                frm.ShowDialog();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.Enabled = false;
            try
            {
                string plan = testPlanPath;
                if (checkBox1.Checked)
                {
                    plan = textBox4.Text;
                }

                if (!GlobalTool.UpDateReCalTestPlan(plan))
                {
                    MessageBox.Show("测试计划读取失败,请检查路径：" + plan);
                    btn.Enabled = true;
                    return;
                }

                GlobalTool.CalculationItemCondition.Clear();
                GlobalTool.CalculationItemUserDefName.Clear();
                GlobalTool.CalculationItemUnit.Clear();
                string[] readdata = GlobalTool.CurrentTestPlanParameter.TestItemList.ToArray();
                for (int i = 0; i < readdata.Length; i++)
                {
                    try
                    {
                        string[] infor = readdata[i].Split(',');
                        if (GlobalTool.CalculationItemCondition.ContainsKey(infor[2]) == false)
                        {
                            GlobalTool.CalculationItemCondition.Add(infor[2], Convert.ToBoolean((infor[5])));
                        }

                        if (GlobalTool.CalculationItemUserDefName.ContainsKey(infor[2]) == false)
                        {
                            GlobalTool.CalculationItemUserDefName.Add(infor[2], infor[1] == null ? "" : infor[1]);
                            GlobalTool.CalculationItemUnit.Add(infor[2], infor[3] == null ? "" : infor[3]);
                        }
                    }
                    catch
                    { }
                }

                GlobalTool.InitialLstView();


                OpenFileDialog op = new OpenFileDialog();
                op.Filter = "*|*.mdb";
                op.Multiselect = true;
                if (op.ShowDialog() == DialogResult.OK)
                {
                    if (op.FileNames.Length > 0)
                    {
                        FrmRunStatusBar runningBar = new FrmRunStatusBar("解析数据", "正在解析数据，请稍等……");
                        runningBar.BackColor = Color.White;
                        runningBar.UserCustomEvent += (obj) =>
                        {
                            GlobalTool.SystemFileStarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                            GlobalTool.SearchProductInfoTest(op.FileNames.ToList(), checkBox1.Checked);

                        };
                        runningBar.ShowDialog();
                        MessageBox.Show("输出成功！", "提示");
                    }
                }
                btn.Enabled = true;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                btn.Enabled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
