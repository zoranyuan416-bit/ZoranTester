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
    public partial class FrmClearStage : Form
    {
        public FrmClearStage()
        {
            InitializeComponent();
        }

        private void btn_LeftStation_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmClearStage_FormClosing(object sender, FormClosingEventArgs e)
        {
            //关闭载台的破真空
            GlobalTool.SetOutPut(OutPutNameType.Meteriel_A_Air_1, false);
            GlobalTool.SetOutPut(OutPutNameType.Meteriel_B_Air_1, false);

        }
    }
}
