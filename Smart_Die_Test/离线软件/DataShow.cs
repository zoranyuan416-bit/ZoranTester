using Aspose.Cells;
using MathNet.Numerics.Statistics;
using Smart_Die_Test.测试条件设定;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class DataShow : Form
    {
        public DataShow()
        {
            InitializeComponent();


        }
        public DataGridViewRow CurrentRow = null;
        Dictionary<int, cPartInformation> MdbData = new Dictionary<int, cPartInformation>();
        private void DataShow_Load(object sender, EventArgs e)
        {
            Type dgvType = this.dataGridView2.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(this.dataGridView2, true, null);

            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            try
            {
                if (IAutomationDevice.mGlobal.ToTryLoad<List<GlobleCorrelation>>(ref GlobalTool.GlobleCorrelations, GlobalTool.Path_GlobleCorrelations) == false)
                    GlobalTool.GlobleCorrelations = new List<GlobleCorrelation>();
            }
            catch
            { }
        }

        private void GetMdbInfo(string Mdbfile, ref string WaferNo, ref string TypeNo, ref string LotNo, ref string TestTime)
        {
            try
            {
                OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Mdbfile);
                conn.Open();
                string sql = "SELECT COUNT(1) FROM 生产数据";
                OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                DataSet ds = new DataSet();
                od.Fill(ds);
                int rowCount = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
                OleDbCommand com = conn.CreateCommand();
                com.CommandText = "select  [开始时间],[Lot],[Wafer],[Type]  from  生产数据";
                OleDbDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    TestTime = ((dr[0].ToString()));
                    WaferNo = ((dr[2].ToString()));
                    LotNo = ((dr[1].ToString()));
                    TypeNo = ((dr[3].ToString()));
                    break;
                }
            }
            catch (Exception exp)
            { }
            return;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;
                textBox1.Text = folderBrowserDialog1.SelectedPath;
                dataGridView2.Rows.Clear();

                List<System.IO.FileInfo> tmp = GetAllFileInfo(new DirectoryInfo(folderBrowserDialog1.SelectedPath));

                int TotalCount = 0;
                int StartCount = 0;
                int EndCount = 0;
                string WaferNo = "";
                string TypeNo = "";
                string LotNo = "";
                string TestTime = "";

                FrmRunStatusBar runningBar = new FrmRunStatusBar("获取MDB列表", "正在获取MDB列表，请稍等……");
                runningBar.BackColor = Color.White;
                runningBar.UserCustomEvent += (obj) =>
                {
                    for (int i = 0; i < tmp.Count; i++)
                    {
                        GetMdbInfo(tmp[i].FullName, ref WaferNo, ref TypeNo, ref LotNo, ref TestTime);
                        TotalCount = GetProductionCount(tmp[i].FullName, ref StartCount, ref EndCount);

                        this.Invoke(new Action(() =>
                        {
                            dataGridView2.Rows.Add();
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[0].Value = TypeNo;
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[1].Value = LotNo;
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[2].Value = WaferNo;
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[3].Value = TotalCount;
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[4].Value = string.Format("{0}~{1}", new object[] { StartCount, EndCount });
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[5].Value = tmp[i].CreationTime;
                            dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[6].Value = tmp[i].FullName;
                        }));
                    }
                };
                runningBar.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        List<System.IO.FileInfo> GetAllFileInfo(System.IO.DirectoryInfo dir)
        {
            List<System.IO.FileInfo> FileList = new List<System.IO.FileInfo>();
            System.IO.FileInfo[] allFile = dir.GetFiles();
            foreach (System.IO.FileInfo file in allFile)
            {
                if (file.Extension == ".mdb")
                    FileList.Add(file);
            }
            return FileList;
        }

        #region Mdb
        private int GetProductionCount(string Mdbfile, ref int StartCount, ref int EndCount)
        {
            int rowCount = 0;
            StartCount = 0;
            EndCount = 0;
            try
            {
                using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Mdbfile))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(1) FROM 生产数据";
                    OleDbDataAdapter od = new OleDbDataAdapter(sql, conn);
                    DataSet ds = new DataSet();
                    od.Fill(ds);
                    rowCount = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
                    OleDbCommand com = conn.CreateCommand();
                    com.CommandText = "select Top 1  测试数据  from  生产数据 order by [ID] asc ";
                    OleDbDataReader dr1 = com.ExecuteReader();
                    while (dr1.Read())
                    {
                        byte[] bFile = (byte[])dr1[0]; //读取之后转换成二进制字节数组
                        cPartInformation tmp = (cPartInformation)GlobalTool.BytesToObject(bFile);
                        StartCount = tmp.Index;
                        break;
                    }
                    com = conn.CreateCommand();
                    com.CommandText = "select Top 1  测试数据  from  生产数据 order by [ID] Desc ";
                    dr1 = com.ExecuteReader();
                    while (dr1.Read())
                    {
                        byte[] bFile = (byte[])dr1[0]; //读取之后转换成二进制字节数组
                        cPartInformation tmp = (cPartInformation)GlobalTool.BytesToObject(bFile);
                        EndCount = tmp.Index;
                        break;
                    }
                    dr1.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            { }
            return rowCount;
        }
        #endregion

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentRow == null)
                    return;
                try
                {
                    System.IO.Directory.Delete(Application.StartupPath + "\\Temp\\");
                }
                catch
                { }

                string waferno = CurrentRow.Cells[2].Value.ToString();
                string LotNo = CurrentRow.Cells[1].Value.ToString();
                string TypeNo = CurrentRow.Cells[0].Value.ToString();
                string FilePath = CurrentRow.Cells[6].Value.ToString();
                string FileTime = CurrentRow.Cells[5].Value.ToString();
                int TotalCount = Convert.ToInt32(CurrentRow.Cells[3].Value.ToString());
                int StartCount = Convert.ToInt32(CurrentRow.Cells[4].Value.ToString().Split('~')[0]);
                int EndCount = Convert.ToInt32(CurrentRow.Cells[4].Value.ToString().Split('~')[1]);
                OutputCSV frm = new OutputCSV(waferno, TypeNo, LotNo, FileTime, TotalCount, StartCount, EndCount, FilePath);
                frm.ShowDialog();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            CurrentRow = this.dataGridView2.CurrentRow;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (CurrentRow == null)
                return;
            string waferno = CurrentRow.Cells[2].Value.ToString();
            string LotNo = CurrentRow.Cells[1].Value.ToString();
            string TypeNo = CurrentRow.Cells[0].Value.ToString();
            string FilePath = CurrentRow.Cells[6].Value.ToString();
            string FileTime = CurrentRow.Cells[5].Value.ToString();
            int TotalCount = Convert.ToInt32(CurrentRow.Cells[3].Value.ToString());
            int StartCount = Convert.ToInt32(CurrentRow.Cells[4].Value.ToString().Split('~')[0]);
            int EndCount = Convert.ToInt32(CurrentRow.Cells[4].Value.ToString().Split('~')[1]);
            实测曲线CSV格式文件输出 frm = new 实测曲线CSV格式文件输出(waferno, TypeNo, LotNo, FileTime, TotalCount, StartCount, EndCount, FilePath);
            frm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (CurrentRow == null)
                return;
            string waferno = CurrentRow.Cells[2].Value.ToString();
            string LotNo = CurrentRow.Cells[1].Value.ToString();
            string TypeNo = CurrentRow.Cells[0].Value.ToString();
            string FilePath = CurrentRow.Cells[6].Value.ToString();
            string FileTime = CurrentRow.Cells[5].Value.ToString();
            int TotalCount = Convert.ToInt32(CurrentRow.Cells[3].Value.ToString());
            int StartCount = Convert.ToInt32(CurrentRow.Cells[4].Value.ToString().Split('~')[0]);
            int EndCount = Convert.ToInt32(CurrentRow.Cells[4].Value.ToString().Split('~')[1]);
            实测曲线显示选择 frm = new 实测曲线显示选择(waferno, TypeNo, LotNo, FileTime, TotalCount, StartCount, EndCount, FilePath);
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认复制记录？", "Tips", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (CurrentRow != null)
                {
                    SaveFileDialog sof = new SaveFileDialog();
                    sof.Filter = "数据库|*.mdb";
                    if (sof.ShowDialog() == DialogResult.OK)
                    {
                        string FileTime = CurrentRow.Cells[6].Value.ToString();
                        if (System.IO.File.Exists(FileTime))
                            System.IO.File.Copy(FileTime, sof.FileName);
                        MessageBox.Show("记录已复制！");
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认删除次记录？", "Tips", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (CurrentRow != null)
                {
                    string FileTime = CurrentRow.Cells[6].Value.ToString();
                    if (System.IO.File.Exists(FileTime))
                        System.IO.File.Delete(FileTime);
                    MessageBox.Show("记录已删除！");
                    dataGridView2.Rows.RemoveAt(CurrentRow.Index);
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (GlobalTool.MachineIsEML)
            {
                Smart_Die_Test.测试条件设定.测试条件设定界面 frm = new 测试条件设定.测试条件设定界面();
                frm.ShowDialog();
            }
            else
            {
                Smart_Die_Test.测试条件设定.测试条件设定界面DFB frm = new 测试条件设定.测试条件设定界面DFB();
                frm.ShowDialog();
            }

     
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }

}
