using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class FrmSelectLoadType : Form
    {
        public FrmSelectLoadType()
        {
            InitializeComponent();
        }
        string barCode=string.Empty;
        private void btn_Enter_Click(object sender, EventArgs e)
        {
            //
            barCode = tbx_BarCode.Text.Trim().Replace("\r", "").Replace("\n", "");
            //
            if (barCode != "METAL" && barCode != "WAFFLE")
            {
                MessageBox.Show("Invalid input. Please scan \"METAL\" or \"WAFFLE\".");
                return;
            }
            if (barCode == "METAL")
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                // Load metal die
            }
            else if (barCode == "WAFFLE")
            {
                this.DialogResult = DialogResult.Yes;
                this.Close();
                // Load waffle die
            }
        }

        private void tbx_BarCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                btn_Enter.PerformClick();
            }
        }

        private void FrmSelectLoadType_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void FrmSelectLoadType_Load(object sender, EventArgs e)
        {
            tbx_BarCode.Focus();
        }
    }
}
