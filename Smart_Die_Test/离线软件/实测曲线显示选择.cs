using ICSharpCode.SharpZipLib.Zip;
using Smart_Die_Test.测试条件设定;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class 实测曲线显示选择 : Form
    {
        private string MdbFile = string.Empty;
        public 实测曲线显示选择(string waferNo, string TypNo, string LotNo, string FileTime, int TotalCount, int StartCount, int EndCount, string _MdbFile)
        {
            InitializeComponent();
            label8.Text = waferNo;
            label9.Text = TypNo;
            label10.Text = LotNo;
            label11.Text = FileTime;
            label12.Text = TotalCount.ToString();
            textBox1.Text = StartCount.ToString();

            MdbFile = _MdbFile;
        }
        Dictionary<int, cPartInformation> MdbSummaryData = new Dictionary<int, cPartInformation>();
        List<int> SerLST = new List<int>();



        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string plan = testPlanPath;
                if (checkBox1.Checked)
                    plan = textBox2.Text;

                if (!GlobalTool.UpDateReCalTestPlan(plan))
                {
                    MessageBox.Show("测试计划读取失败,请检查路径：" + plan);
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

                FrmDataShow.Instance.Close();
                Screen[] sc = Screen.AllScreens;
                for (int i = 0; i < Screen.AllScreens.Length; i++)
                {
                    if (sc[i].Primary == false)
                    {
                        FrmDataShow.Instance.Location = new Point(sc[i].Bounds.Left, sc[i].Bounds.Top);
                    }
                }

                FrmDataShow.Instance.RightTestQueue = GlobalTool.CurrentTestPlanParameter.RightStageMeasSequence;
                FrmDataShow.Instance.LeftTestQueue = GlobalTool.CurrentTestPlanParameter.LeftStageMeasSequence;
                FrmDataShow.Instance.Show();
                FrmDataShow.Instance.UpdateLayOut(DefaultLayOutFile);
                FrmDataShow.Instance.GraphPath = System.IO.Path.GetDirectoryName(DefaultLayOutFile);

                FrmRunStatusBar runningBar = new FrmRunStatusBar("解析数据", "正在解析数据，请稍等……");
                runningBar.BackColor = Color.White;
                runningBar.UserCustomEvent += (obj) =>
                {
                    try
                    {
                        MdbSummaryData.Clear();
                        SerLST = new List<int>();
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
                                MdbSummaryData.Add(tmp.Index, tmp);
                                SerLST.Add(tmp.Index);
                            }
                        }

                        //using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + MdbFile))
                        //{
                        //    conn.Open();
                        //    OleDbCommand com = conn.CreateCommand();

                        //    com.CommandText = "select  测试数据  from  生产数据  order by [ID] asc";
                        //    OleDbDataReader dr2 = com.ExecuteReader();
                        //    SerLST = new List<int>();
                        //    while (dr2.Read())
                        //    {
                        //        byte[] bFile = (byte[])dr2[0];//读取之后转换成二进制字节数组
                        //        cPartInformation tmp = (cPartInformation)GlobalTool.BytesToObject(bFile);
                        //        MdbSummaryData.Add(tmp.Index, tmp);
                        //        SerLST.Add(tmp.Index);
                        //    }
                        //    dr2.Close();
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

                GlobalTool.InitialLstView();

                ShowData(MdbSummaryData[SerLST.Min()]);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void ShowData(cPartInformation tmp)
        {
            try
            {
                //重新计算
                if (checkBox1.Checked)
                {
                    GlobalTool.ReCalAlgorithm(ref tmp, DATAStation.RightStage);
                    GlobalTool.ReCalAlgorithm(ref tmp, DATAStation.LeftStage);
                    GlobalTool.ReCalRationItem(ref tmp);
                }

                string JudgPaln = "";
                string NgInfo = "";
                tmp.TotalRank = WorkFlow.JudgAllTestItemNew(tmp, ref JudgPaln, ref NgInfo);
                tmp.JustPlan = JudgPaln;
                tmp.NgInfo = NgInfo;

                WorkFlow.UpdateChart(tmp, DATAStation.LeftStage);
                WorkFlow.UpdateChart(tmp, DATAStation.RightStage);

                ((FrmDataShowTotoalDgv)FrmDataShow.Instance.ChartFrm.Find(e => ((Form)e).Text == GlobalTool.TotalRank)).label11.Text = tmp.TotalBinCode;
                WorkFlow.SaveBAckUpCSV(tmp);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private string DefaultLayOutFile = Application.StartupPath + "\\Temp\\Graphic.config";

        private string testPlanPath = "";
        private void 实测曲线显示选择_Load(object sender, EventArgs e)
        {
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


                        textBox2.Text = GlobalTool.GetLocalFile(tmp, "TestPlan-Temp");
                        var testPlanTemp = new TestPlanParmeter();
                        IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref testPlanTemp, textBox2.Text);
                        testPlanTemp.TestItemCorrraltionFile = GlobalTool.GetLocalFile(tmp1, "relative-Temp", ".semight");
                        IAutomationDevice.mGlobal.TryToSave<TestPlanParmeter>(testPlanTemp, textBox2.Text);
                    }
                    else
                    {
                        MessageBox.Show("创建本地测试计划文件失败！请检查");
                    }

                    byte[] tmp2 = (byte[])dss.Tables[0].Rows[0][1];
                    try
                    {
                        System.IO.DirectoryInfo MainDir = new System.IO.DirectoryInfo(Application.StartupPath + "\\Temp");
                        MainDir.Create();
                        if (!System.IO.File.Exists(MainDir + "\\Graphic.config"))
                        {
                            using (System.IO.FileStream fs = new System.IO.FileStream(MainDir + "\\Graphic.config", System.IO.FileMode.OpenOrCreate))
                            {
                                fs.Write(tmp2, 0, tmp2.Length);
                            }
                            DefaultLayOutFile = MainDir + "\\Graphic.config";
                        }
                    }
                    catch
                    { }

                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (!FrmDataShow.Instance.IsHandleCreated) return;
                if (SerLST.Count <= 0) return;
                if (Convert.ToInt32(textBox1.Text) < SerLST.Min()) return;
                int index = Convert.ToInt32(textBox1.Text) - 1;
                if (index < SerLST.Min()) return;
                textBox1.Text = index.ToString();
                if (MdbSummaryData.ContainsKey(index) == false) return;
                ShowData(MdbSummaryData[index]);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string path = "C:\\Users\\xuguang.yuan\\Videos\\SMSR验证\\数据集4\\Rawdata4";
            foreach (var item in MdbSummaryData)
            {
                string sn = item.Value.SN;
                string file = path + "\\" + sn + ".csv";
                try
                {
                    using (StreamWriter sw=new StreamWriter(file,true))
                    {
                        var wl = item.Value.RightFixtumWLData[0];
                        var power = item.Value.RightFixtumPowerData[0];
                        sw.WriteLine("WL1,Power1");
                        for (int i = 0; i < wl.Count; i++)
                        {
                            sw.WriteLine($"{wl[i]},{power[i]}");
                        }
                    }
                }
                catch (Exception ex)
                {

                }

            }

            try
            {
                if (!FrmDataShow.Instance.IsHandleCreated) return;
                if (SerLST.Count <= 0) return;
                if (Convert.ToInt32(textBox1.Text) > SerLST.Max()) return;
                int index = Convert.ToInt32(textBox1.Text) + 1;
                if (index > SerLST.Max()) return;
                textBox1.Text = index.ToString();
                if (MdbSummaryData.ContainsKey(index) == false) return;
                ShowData(MdbSummaryData[index]);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (GlobalTool.MachineIsEML)
            {
                Smart_Die_Test.测试条件设定.测试条件设定界面 frm = new 测试条件设定.测试条件设定界面();
                frm.MDBFilePath = MdbFile;
                frm.ShowDialog();
                //if (IAutomationDevice.mGlobal.ToTryLoad<TestPlanParmeter>(ref GlobalTool.CurrentTestPlanParameter, fileInfo.FullName) == false)
                //{
                //    label11.Text = "NULL";
                //    MyMessageBox.Show("测试条件选择错误，请检查！");
                //    return;
                //}
            }
            else
            {
                Smart_Die_Test.测试条件设定.测试条件设定界面DFB frm = new 测试条件设定.测试条件设定界面DFB();
                frm.MDBFilePath = MdbFile;
                frm.ShowDialog();
            }
        }

        private void 实测曲线显示选择_FormClosing(object sender, FormClosingEventArgs e)
        {
            FrmDataShow.Instance.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GlobalTool.InitialLstView();
        }
    }
}
