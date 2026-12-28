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
    public partial class FrmDataShowTotoalDgv : WeifenLuo.WinFormsUI.Docking.DockContent
    {
        public FrmDataShowTotoalDgv(string Name)
        {
            InitializeComponent();
            this.Text = Name;
        }
    

        private void FrmDataShowTotoalDgv_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView6_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

        }

        private void dataGridView6_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex > dataGridView6.Rows.Count - 1)
            {
                return;
            }
            DataGridViewRow dr = (sender as DataGridView).Rows[e.RowIndex];
            if (dr.Cells[2].Value != null)
            {
                if (dr.Cells[2].Value.ToString() == "NG")
                    dr.DefaultCellStyle.ForeColor = Color.Red;
                else if (dr.Cells[2].Value.ToString() == "NG2")
                    dr.DefaultCellStyle.ForeColor = Color.Purple;
                else
                    dr.DefaultCellStyle.ForeColor = Color.Black;
            }
        }
    }
}
