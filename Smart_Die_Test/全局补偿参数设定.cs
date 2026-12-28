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
    public partial class 全局补偿参数设定 : Form
    {
        public 全局补偿参数设定()
        {
            InitializeComponent();
        }
        private  List<GlobleCorrelation> TmpGlobleCorrelations = new List<GlobleCorrelation>();
        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i < TmpGlobleCorrelations.Count; i++)
            {
                dataGridView1.Rows.Add(new object[] { GlobalTool.GlobleCorrelations[i].TestItemName,
                   TmpGlobleCorrelations[i].CorrelationK,
                   TmpGlobleCorrelations[i].CorrelationB,
                   TmpGlobleCorrelations[i].BCorrelationK,
                   TmpGlobleCorrelations[i].BCorrelationB,
                });
            }
            GlobalTool.GlobleCorrelations.Clear();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                GlobalTool.GlobleCorrelations.Add(new GlobleCorrelation()
                {
                    TestItemName = dataGridView1.Rows[i].Cells[0].Value.ToString(),
                    CorrelationK = Convert.ToDouble(dataGridView1.Rows[i].Cells[1].Value),
                    CorrelationB = Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value),
                    BCorrelationK = Convert.ToDouble(dataGridView1.Rows[i].Cells[3].Value),
                    BCorrelationB = Convert.ToDouble(dataGridView1.Rows[i].Cells[4].Value),
                });
            }
            IAutomationDevice.mGlobal.TryToSave<List<GlobleCorrelation>>(GlobalTool.GlobleCorrelations, GlobalTool.Path_GlobleCorrelations);
            MyMessageBox.Show("保存成功！");
        }

        private void 全局补偿参数设定_Load(object sender, EventArgs e)
        {
            button27.Visible = true;
            button26.Visible = true;
            dataGridView1.Rows.Clear();
            for (int i = 0; i < GlobalTool.GlobleCorrelations.Count; i++)
            {
                dataGridView1.Rows.Add(new object[] { GlobalTool.GlobleCorrelations[i].TestItemName,
                    GlobalTool.GlobleCorrelations[i].CorrelationK,
                    GlobalTool.GlobleCorrelations[i].CorrelationB,
                    GlobalTool.GlobleCorrelations[i].BCorrelationK,
                    GlobalTool.GlobleCorrelations[i].BCorrelationB,
                });
                TmpGlobleCorrelations.Add(GlobalTool.GlobleCorrelations[i]);
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            System.Windows.Forms.DataGridView dgv = (System.Windows.Forms.DataGridView)sender;
            //隔行换色
            dgv.RowsDefaultCellStyle.BackColor = Color.White;//设置背景为白色
            dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(242)))), (((int)(((byte)242)))));//青色

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button26_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i < TmpGlobleCorrelations.Count; i++)
            {
                dataGridView1.Rows.Add(new object[] { GlobalTool.GlobleCorrelations[i].TestItemName,
                   TmpGlobleCorrelations[i].CorrelationK,
                   TmpGlobleCorrelations[i].CorrelationB,
                   TmpGlobleCorrelations[i].BCorrelationK,
                   TmpGlobleCorrelations[i].BCorrelationB,
                });
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i <TmpGlobleCorrelations.Count; i++)
            {
                if (TmpGlobleCorrelations[i].CorrelationK != 1 ||TmpGlobleCorrelations[i].CorrelationB != 0 ||TmpGlobleCorrelations[i].BCorrelationK != 1 ||TmpGlobleCorrelations[i].BCorrelationB != 0)
                {
                    dataGridView1.Rows.Add(new object[] {TmpGlobleCorrelations[i].TestItemName,
                   TmpGlobleCorrelations[i].CorrelationK,
                   TmpGlobleCorrelations[i].CorrelationB,
                   TmpGlobleCorrelations[i].BCorrelationK,
                   TmpGlobleCorrelations[i].BCorrelationB,
                });
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                if (e.RowIndex != -1)
                {
                    for (int i = 0; i < TmpGlobleCorrelations.Count; i++)
                    {
                        if (GlobalTool.GlobleCorrelations[i].TestItemName == dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString())
                        {
                            try
                            {
                                TmpGlobleCorrelations[i].CorrelationK = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
                                TmpGlobleCorrelations[i].CorrelationB = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString());
                                TmpGlobleCorrelations[i].BCorrelationK = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
                                TmpGlobleCorrelations[i].BCorrelationB = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString());
                            }
                            catch
                            { }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
