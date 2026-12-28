using Aspose.Cells;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class RunLogQury : Form
    {

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int pageSize =500;

        /// <summary>
        /// 总记录数
        /// </summary>
        public int recordCount = 0;

        /// <summary>
        /// 总页数
        /// </summary>
        public int pageCount = 0;

        /// <summary>
        /// 当前页
        /// </summary>
        public int currentPage = 0;

        public RunLogQury()
        {
            InitializeComponent();
        }
        private Task t = null;
        DataTable dt = new DataTable();
        private void LoadLogInfor()
        {
            t = new Task(new Action(() =>
            {
                dt = new DataTable();
                dt.Columns.Add("Time",typeof(DateTime));
                dt.Columns.Add("InformationType"); // 信息类型
                dt.Columns.Add("FunctionName"); // 函数名称
                dt.Columns.Add("Information"); // 信息
                System.IO.DirectoryInfo dir = new DirectoryInfo("C:\\LIV\\Log");
                FileInfo[] allFiles = dir.GetFiles(".", System.IO.SearchOption.AllDirectories);
                List<string> filemsg = new List<string>();
                foreach (System.IO.FileInfo file in allFiles)
                {
                    if (file.Extension == ".log")
                    {
                        if (DateTime.Now.Subtract(file.CreationTime).TotalDays < 2)
                        {
                            filemsg.Add(new StreamReader(file.FullName, Encoding.UTF8).ReadToEnd());
                        }
                    }
                }
                for (int n = 0; n < filemsg.Count; n++)
                {
                    string[] LINES = filemsg[n].Split('\r');                   
                    for (int i = 1; i < LINES.Length; i++)
                    {
                        string[] infor = LINES[i].Split(',');
                        string Msg = string.Empty;
                        for (int j = 3; j < infor.Length; j++)
                        {
                            Msg += infor[j];
                        }
                        try
                        {
                            dt.Rows.Add(new object[] { infor[0], infor[1], infor[2], Msg });
                        }
                        catch
                        { }
                    }
                }
            }));
            t.Start();
            t.Wait();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
              var tmprow=  dt.Select(string.Format("Time>'{0}'and Time<'{1}'", new object[] { dateTimePicker1.Value, dateTimePicker2.Value }));
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = tmprow.CopyToDataTable();

            }
            catch(Exception exp)
            { }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridViewToCSV(dt.Select(string.Format("Time>'{0}'and Time<'{1}'", new object[] { dateTimePicker1.Value, dateTimePicker2.Value })).CopyToDataTable());
        }

        public static void DataTableExport(DataTable data, string filepath)
        {
            try
            {
                //Workbook book = new Workbook("E:\\test.xlsx"); //打开工作簿
                Workbook book = new Workbook(); //创建工作簿
                Worksheet sheet = book.Worksheets[0]; //创建工作表
                Cells cells = sheet.Cells; //单元格
                                           //创建样式
                Aspose.Cells.Style style = book.Styles[book.Styles.Add()];
                style.Borders[Aspose.Cells.BorderType.LeftBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 左边界线  
                style.Borders[Aspose.Cells.BorderType.RightBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 右边界线  
                style.Borders[Aspose.Cells.BorderType.TopBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 上边界线  
                style.Borders[Aspose.Cells.BorderType.BottomBorder].LineStyle = Aspose.Cells.CellBorderType.Thin; //应用边界线 下边界线   
                style.HorizontalAlignment = TextAlignmentType.Left; //单元格内容的水平对齐方式文字居中
                style.Font.Name = "宋体"; //字体
                style.Font.IsBold = true; //设置粗体
                style.Font.Size = 11; //设置字体大小
                                      //style.ForegroundColor = System.Drawing.Color.FromArgb(153, 204, 0); //背景色
                                      //style.Pattern = Aspose.Cells.BackgroundType.Solid; //背景样式
                                      //style.IsTextWrapped = true; //单元格内容自动换行

                //表格填充数据
                int Colnum = data.Columns.Count;//表格列数 
                int Rownum = data.Rows.Count;//表格行数 
                                             //生成行 列名行 
                for (int i = 0; i < Colnum; i++)
                {
                    cells[0, i].PutValue(data.Columns[i].ColumnName); //添加表头
                    cells[0, i].SetStyle(style); //添加样式
                                                 //cells.SetColumnWidth(i, data.Columns[i].ColumnName.Length * 2 + 1.5); //自定义列宽
                                                 //cells.SetRowHeight(0, 30); //自定义高
                }
                //生成数据行 
                for (int i = 0; i < Rownum; i++)
                {
                    for (int k = 0; k < Colnum; k++)
                    {
                        cells[1 + i, k].PutValue(data.Rows[i][k].ToString()); //添加数据
                        cells[1 + i, k].SetStyle(style); //添加样式
                    }
                    
                }
                sheet.AutoFitColumns(); //自适应宽
                book.Save(filepath); //保存
                GC.Collect();
                MessageBox.Show("Data export：" + filepath.ToString(), "finish", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "export error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public static bool dataGridViewToCSV(DataTable dataGridView)
        {
            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("No Data can be exported!", "Tips:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = "d:\\";
            saveFileDialog.Filter = "Excel files(*.xls)|*.xls|All files(*.*)|*.*";
            saveFileDialog.FilterIndex = 0;
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.CreatePrompt = true;
            saveFileDialog.FileName = null;
            saveFileDialog.Title = "Save";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                DataTableExport(dataGridView, saveFileDialog.FileName);
            }
            return true;
        }
        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            Rectangle rectangle = new Rectangle(e.RowBounds.Location.X,
                                                e.RowBounds.Location.Y,
                                                dgv.RowHeadersWidth - 4,
                                                e.RowBounds.Height);


            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
                                    dgv.RowHeadersDefaultCellStyle.Font,
                                    rectangle,
                                    dgv.RowHeadersDefaultCellStyle.ForeColor,
                                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }
        private void RunLogQury_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now.AddDays(-1);
            dateTimePicker2.Value = DateTime.Now.AddDays(1);
            LoadLogInfor();
        }

        private void dataGridView1_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            e.Row.HeaderCell.Value = string.Format("{0}", e.Row.Index + 1);
        }
    }
}
