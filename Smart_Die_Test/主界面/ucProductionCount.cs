using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Globalization;

namespace Smart_Die_Test
{
    public partial class ucProductionCount : UserControl
    {


        public ucProductionCount()
        {
            InitializeComponent();
        }
        List<Label> lstlbTime = new List<Label>();
        List<Label> lstlbPriod = new List<Label>();
        //List<Label> lstlbAutoRunTime = new List<Label>();
        List<Label> lstlbCount = new List<Label>();
        List<Label> lstlbCy = new List<Label>();
        public void AddCount(double CyTime)
        {
            try
            {
                int H = DateTime.Now.Hour;
                for (int i = 0; i < lstlbPriod.Count; i++)
                {
                    int StartH = Convert.ToInt16(lstlbPriod[i].Text.Trim().Split('~')[0].Split(':')[0]);
                    int EndH = Convert.ToInt16(lstlbPriod[i].Text.Trim().Split('~')[1].Split(':')[0]);
                    if (H >= StartH && H < EndH)
                    {
                        string datestring = DateTime.Now.ToString("MM-dd");
                        if (datestring.Trim() != lstlbTime[i].Text.Trim())
                        {
                            lstlbTime[i].Text = datestring;
                            lstlbCount[i].Text = "0";
                        }
                        lstlbCy[i].Text = CyTime.ToString("0.00");
                        lstlbCount[i].Text = (Convert.ToInt64(lstlbCount[i].Text) + 1).ToString();
                        break;

                    }
                }
            }
            catch
            { }
            try
            {
                if (System.IO.File.Exists("C:\\LIV\\Config\\ProductionCount.dat")) System.IO.File.Delete("C:\\LIV\\Config\\ProductionCount.dat");
                for (int i = 0; i < lstlbTime.Count; i++)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter("C:\\LIV\\Config\\ProductionCount.dat", true))
                    {
                        sw.WriteLine(lstlbTime[i].Text + "," + lstlbPriod[i].Text + "," + lstlbCount[i].Text + "," + lstlbCy[i].Text);
                    }
                }
            }
            catch
            { }

            try
            {
                new Task(new Action(() =>
                {
                    string file = "C:\\LIV\\Config\\机台运行辅助信息.mdb";
                    if (System.IO.File.Exists(file))
                    {
                        OleDbConnection conn;
                        conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + file);
                        conn.Open();

                        OleDbCommand command = new OleDbCommand("INSERT INTO 产能统计 ([TestTime],[Count],[CPU]) VALUES(@TestTime,@序列,@CPU)", conn);

                        command.Parameters.Add("@TestTime", OleDbType.Char, 50).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        command.Parameters.Add("@序列", OleDbType.Char, 50).Value = 1;
                        command.Parameters.Add("@CPU", OleDbType.Char, 50).Value = GlobalTool.GetCpuInfo();
                        command.ExecuteNonQuery();

                        conn.Close();
                        conn.Dispose();
                        UpdateInfor();
                    }

                })).Start();




            }
            catch
            { }
        }

        public void DELETEiNOR()
        {
            try
            {
                string file = "C:\\LIV\\Config\\机台运行辅助信息.mdb";
                if (System.IO.File.Exists(file))
                {
                    DateTime dt = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(-5);
                    string sql = "DELETE  FROM  产能统计  Where" + " [TestTime]<#" + dt.ToString("yyyy-MM-dd") + "#";

                    OleDbConnection conn;
                    conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + file);
                    conn.Open();

                    OleDbCommand commanddellete = new OleDbCommand(sql, conn);
                    commanddellete.ExecuteNonQuery();

                    sql = "DELETE  FROM  档案记录  Where" + " [IsLotEnd]='1'";
                    commanddellete = new OleDbCommand(sql, conn);
                    commanddellete.ExecuteNonQuery();


                    sql = "DELETE  FROM  热忱温度历史记录  Where" + " [时间]<#" + dt.ToString("yyyy/MM/dd") + "#";
                    commanddellete = new OleDbCommand(sql, conn);
                    commanddellete.ExecuteNonQuery();

                    sql = "DELETE  FROM  温湿度历史数据  Where" + " [时间]<#" + dt.ToString("yyyy/MM/dd") + "#";
                    commanddellete = new OleDbCommand(sql, conn);
                    commanddellete.ExecuteNonQuery();
                    commanddellete.Dispose();
                }
            }
            catch (Exception)
            {

            }
        }

        public void Refresh()
        {
            lstlbPriod.Add(lbTimePriod1);
            lstlbPriod.Add(lbTimePriod2);
            lstlbPriod.Add(lbTimePriod3);
            lstlbPriod.Add(lbTimePriod4);
            lstlbPriod.Add(lbTimePriod5);
            lstlbPriod.Add(lbTimePriod6);
            lstlbPriod.Add(lbTimePriod7);
            lstlbPriod.Add(lbTimePriod8);
            lstlbPriod.Add(lbTimePriod9);
            lstlbPriod.Add(lbTimePriod10);
            lstlbPriod.Add(lbTimePriod11);
            lstlbPriod.Add(lbTimePriod12);
            lstlbPriod.Add(lbTimePriod13);
            lstlbPriod.Add(lbTimePriod14);
            lstlbPriod.Add(lbTimePriod15);
            lstlbPriod.Add(lbTimePriod16);
            lstlbPriod.Add(lbTimePriod17);
            lstlbPriod.Add(lbTimePriod18);
            lstlbPriod.Add(lbTimePriod19);
            lstlbPriod.Add(lbTimePriod20);
            lstlbPriod.Add(lbTimePriod21);
            lstlbPriod.Add(lbTimePriod22);
            lstlbPriod.Add(lbTimePriod23);
            lstlbPriod.Add(lbTimePriod24);

            lstlbTime.Add(lbTime1);
            lstlbTime.Add(lbTime2);
            lstlbTime.Add(lbTime3);
            lstlbTime.Add(lbTime4);
            lstlbTime.Add(lbTime5);
            lstlbTime.Add(lbTime6);
            lstlbTime.Add(lbTime7);
            lstlbTime.Add(lbTime8);
            lstlbTime.Add(lbTime9);
            lstlbTime.Add(lbTime10);
            lstlbTime.Add(lbTime11);
            lstlbTime.Add(lbTime12);
            lstlbTime.Add(lbTime13);
            lstlbTime.Add(lbTime14);
            lstlbTime.Add(lbTime15);
            lstlbTime.Add(lbTime16);
            lstlbTime.Add(lbTime17);
            lstlbTime.Add(lbTime18);
            lstlbTime.Add(lbTime19);
            lstlbTime.Add(lbTime20);
            lstlbTime.Add(lbTime21);
            lstlbTime.Add(lbTime22);
            lstlbTime.Add(lbTime23);
            lstlbTime.Add(lbTime24);

            lstlbCy.Add(lbCy1);
            lstlbCy.Add(lbCy2);
            lstlbCy.Add(lbCy3);
            lstlbCy.Add(lbCy4);
            lstlbCy.Add(lbCy5);
            lstlbCy.Add(lbCy6);
            lstlbCy.Add(lbCy7);
            lstlbCy.Add(lbCy8);
            lstlbCy.Add(lbCy9);
            lstlbCy.Add(lbCy10);
            lstlbCy.Add(lbCy11);
            lstlbCy.Add(lbCy12);
            lstlbCy.Add(lbCy13);
            lstlbCy.Add(lbCy14);
            lstlbCy.Add(lbCy15);
            lstlbCy.Add(lbCy16);
            lstlbCy.Add(lbCy17);
            lstlbCy.Add(lbCy18);
            lstlbCy.Add(lbCy19);
            lstlbCy.Add(lbCy20);
            lstlbCy.Add(lbCy21);
            lstlbCy.Add(lbCy22);
            lstlbCy.Add(lbCy23);
            lstlbCy.Add(lbCy24);


            lstlbCount.Add(lbCount1);
            lstlbCount.Add(lbCount2);
            lstlbCount.Add(lbCount3);
            lstlbCount.Add(lbCount4);
            lstlbCount.Add(lbCount5);
            lstlbCount.Add(lbCount6);
            lstlbCount.Add(lbCount7);
            lstlbCount.Add(lbCount8);
            lstlbCount.Add(lbCount9);
            lstlbCount.Add(lbCount10);
            lstlbCount.Add(lbCount11);
            lstlbCount.Add(lbCount12);
            lstlbCount.Add(lbCount13);
            lstlbCount.Add(lbCount14);
            lstlbCount.Add(lbCount15);
            lstlbCount.Add(lbCount16);
            lstlbCount.Add(lbCount17);
            lstlbCount.Add(lbCount18);
            lstlbCount.Add(lbCount19);
            lstlbCount.Add(lbCount20);
            lstlbCount.Add(lbCount21);
            lstlbCount.Add(lbCount22);
            lstlbCount.Add(lbCount23);
            lstlbCount.Add(lbCount24);


            try
            {
                string[] lines = System.IO.File.ReadAllLines("C:\\LIV\\Config\\ProductionCount.dat");
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] infor = lines[i].Split(',');
                    lstlbTime[i].Text = infor[0];
                    lstlbPriod[i].Text = infor[1];
                    //lstlbAutoRunTime[i].Text = infor[2];
                    lstlbCount[i].Text = infor[2];
                    lstlbCy[i].Text = infor[3];
                }
            }
            catch
            { }
        }
        private void ucProductionCount_Load(object sender, EventArgs e)
        {

        }


        public void UpdateInfor()
        {
            try
            {
                DataSet ds = new DataSet();
                string file = "C:\\LIV\\Config\\机台运行辅助信息.mdb";
                if (System.IO.File.Exists(file))
                {
                    using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + "C:\\LIV\\Config\\机台运行辅助信息.mdb"))
                    {
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();
                        DateTime dt = Convert.ToDateTime(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") + " " + GlobalTool.SysIni.ProuductCountStartTime);
                        DateTime dt1 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + GlobalTool.SysIni.ProuductCountEndTime);
                        string sql = "SELECT * FROM 产能统计 Where  CPU='" + GlobalTool.GetCpuInfo() + "'and TestTime>#" + dt.ToString("yyyy-MM-dd HH:mm:ss") + "# AND TestTime <#" + dt1.ToString("yyyy-MM-dd HH:mm:ss") + "#";
                        OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                        od.Fill(ds);
                        conn.Close();
                    }
                }
                    
                int rowCount = ds.Tables[0].Rows.Count;
                label8.Invoke(new Action(() => { label8.Text = rowCount.ToString(); }));
                if (System.IO.File.Exists(file))
                {
                    using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + "C:\\LIV\\Config\\机台运行辅助信息.mdb"))
                    {
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();
                        DateTime dt = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        DateTime dt1 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + GlobalTool.SysIni.ProuductCountEndTime);

                        string sql = "SELECT * FROM 产能统计 Where  CPU='" + GlobalTool.GetCpuInfo() + "'and TestTime>#" + dt1.ToString("yyyy-MM-dd HH:mm:ss") + "# AND TestTime <#" + dt.ToString("yyyy-MM-dd HH:mm:ss") + "#";
                        OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                        ds.Clear();
                        od.Fill(ds);
                        conn.Close();
                    }
                }
                    
                rowCount = ds.Tables[0].Rows.Count;
                label9.Invoke(new Action(() => { label9.Text = rowCount.ToString(); }));




            }
            catch (Exception exp)
            { }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (SaveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    for (int i = 0; i < lstlbTime.Count; i++)
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(SaveFile.FileName, true))
                        {
                            sw.WriteLine(lstlbTime[i].Text + "," + lstlbPriod[i].Text + "," + lstlbCount[i].Text + "," + lstlbCy[i].Text);
                        }
                    }
                }
                catch
                { }
            }
            MyMessageBox.Show("产能导出成功！");

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                int H = DateTime.Now.Hour;
                string datestring = DateTime.Now.ToString("MM-dd");
                for (int i = 0; i < lstlbPriod.Count; i++)
                {
                    int StartH = Convert.ToInt16(lstlbPriod[i].Text.Trim().Split('~')[0].Split(':')[0]);
                    int EndH = Convert.ToInt16(lstlbPriod[i].Text.Trim().Split('~')[1].Split(':')[0]);
                    if (H >= StartH && H < EndH)
                    {
                        if (datestring.Trim() != lstlbTime[i].Text.Trim())
                        {
                            lstlbTime[i].Text = datestring;
                            lstlbCount[i].Text = "0";
                        }
                    }
                }
            }
            catch
            { }
        }
    }
}
