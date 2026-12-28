using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class FrmAllDataDgv : WeifenLuo.WinFormsUI.Docking.DockContent
    {
        public FrmAllDataDgv(string Name)
        {
            InitializeComponent();
            this.Text = Name;
            //dgvLeftSumData.ColumnAdded += FrmAllDataDgv_ColumnAdded;
            //dgvRightSumData.ColumnAdded += FrmAllDataDgv_ColumnAdded;
            dgvTotalSumData.ColumnAdded += FrmAllDataDgv_ColumnAdded;

        }

        private void FrmAllDataDgv_Load(object sender, EventArgs e)
        {
            Type dgvType = this.dgvTotalSumData.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(this.dgvTotalSumData, true, null);
            pi.SetValue(this.dgvLeftSumData, true, null);
            pi.SetValue(this.dgvRightSumData, true, null);

        }

        private void FrmAllDataDgv_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.FillWeight = 30;
        }


        private void dataGridView5_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex > dgvTotalSumData.Rows.Count - 1)
            {
                return;
            }
            DataGridViewRow dr = (sender as DataGridView).Rows[e.RowIndex];
            if (dr.Cells[2].Value != null)
            {
                if (dr.Cells[2].Value.ToString() == "NG")
                    dr.Cells[2].Style.ForeColor = Color.Red;
                else if (dr.Cells[2].Value.ToString() == "NG2")
                    dr.Cells[2].Style.ForeColor = Color.Purple;
                else
                    dr.Cells[2].Style.ForeColor = Color.Black;
            }
        }


        public void UpDateDataGridSum(DataTable DtTotalSum, DataTable DtRightSum, DataTable DtLeftSum)
        {
            this.Invoke(new Action(() =>
            {
                try
                {
                    dgvTotalSumData.Rows.Clear();
                    dgvTotalSumData.Columns.Clear();
                    dgvRightSumData.Rows.Clear();
                    dgvRightSumData.Columns.Clear();
                    dgvLeftSumData.Rows.Clear();
                    dgvLeftSumData.Columns.Clear();

                    dgvTotalSumData.DataSource = DtTotalSum;
                    dgvRightSumData.DataSource = DtRightSum;
                    dgvLeftSumData.DataSource = DtLeftSum;
                }
                catch (Exception e)
                {

                }
            }));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgvTotalSumData.Rows.Clear();
            dgvTotalSumData.Columns.Clear();
            DataGridViewColumn col;
            DataGridViewRow row;
            DataGridViewCell cell = new DataGridViewTextBoxCell();

            for (int i = 0; i < 600; i++)
            {
                col = new DataGridViewColumn();
                col.HeaderText = "col" + i.ToString();
                col.CellTemplate = cell;
                dgvTotalSumData.Columns.Add(col);
            }

            for (int i = 0; i < 20; i++)
            {
                row = new DataGridViewRow();
                for (int j = 0; j < 6; j++)
                {
                    cell = new DataGridViewTextBoxCell();
                    cell.Value = "item" + i.ToString() + j.ToString();
                    row.Cells.Add(cell);
                }
                dgvTotalSumData.Rows.Add(row);

            }

        }
    }
}
