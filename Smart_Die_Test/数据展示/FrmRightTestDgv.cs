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
    public partial class FrmRightTestDgv : WeifenLuo.WinFormsUI.Docking.DockContent
    {
        public FrmRightTestDgv(string Name)
        {
            InitializeComponent();
            this.Text = Name;
        }

        private void FrmRightTestDgv_Load(object sender, EventArgs e)
        {

        }
    }
}
